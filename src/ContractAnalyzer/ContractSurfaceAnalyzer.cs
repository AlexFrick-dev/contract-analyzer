using System;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace ContractAnalyzer;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class ContractSurfaceAnalyzer : DiagnosticAnalyzer
{
    private static readonly DiagnosticDescriptor Rule = new(
        "CT001", "Public method missing from contract",
        "Declare '{0}' as a partial method in Contracts before implementing it",
        "Contracts", DiagnosticSeverity.Error, isEnabledByDefault: true);
    private static readonly DiagnosticDescriptor PropertyRule = new(
        "CT002", "Public property or indexer missing from contract",
        "Declare '{0}' as a partial property or indexer in Contracts before implementing it",
        "Contracts", DiagnosticSeverity.Error, isEnabledByDefault: true);
    private static readonly DiagnosticDescriptor EventRule = new(
        "CT006", "Public event missing from contract",
        "Declare '{0}' as a partial event in Contracts before implementing it",
        "Contracts", DiagnosticSeverity.Error, isEnabledByDefault: true);
    private static readonly DiagnosticDescriptor ConstructorRule = new(
        "CT003", "Public constructor missing from contract",
        "Declare a partial constructor for '{0}' in Contracts before implementing it",
        "Contracts", DiagnosticSeverity.Error, isEnabledByDefault: true);
    private static readonly DiagnosticDescriptor TypeRule = new(
        "CT004", "Public type has no valid contract declaration",
        "Public type '{0}' must be declared in Contracts; only class, struct, interface, and record types may also appear in Implementation",
        "Contracts", DiagnosticSeverity.Error, isEnabledByDefault: true);
    private static readonly DiagnosticDescriptor PrimaryConstructorRule = new(
        "CT005", "Primary constructor is not allowed in implementation",
        "Primary constructor on type '{0}' is not allowed in Implementation",
        "Contracts", DiagnosticSeverity.Error, isEnabledByDefault: true);
    private static readonly DiagnosticDescriptor BaseListRule = new(
        "CT007", "Public type declares a base list in Implementation",
        "Declare the base list for public type '{0}' in Contracts",
        "Contracts", DiagnosticSeverity.Error, isEnabledByDefault: true);

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics =>
        ImmutableArray.Create(Rule, PropertyRule, ConstructorRule, TypeRule, PrimaryConstructorRule, EventRule,
            BaseListRule);

    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.RegisterSyntaxNodeAction(AnalyzeMethod, SyntaxKind.MethodDeclaration);
        context.RegisterSyntaxNodeAction(AnalyzeProperty,
            SyntaxKind.PropertyDeclaration, SyntaxKind.IndexerDeclaration);
        context.RegisterSyntaxNodeAction(AnalyzeEventField, SyntaxKind.EventFieldDeclaration);
        context.RegisterSyntaxNodeAction(AnalyzeEvent, SyntaxKind.EventDeclaration);
        context.RegisterSyntaxNodeAction(AnalyzeConstructor, SyntaxKind.ConstructorDeclaration);
        context.RegisterSyntaxNodeAction(AnalyzeType,
            SyntaxKind.ClassDeclaration, SyntaxKind.StructDeclaration, SyntaxKind.InterfaceDeclaration,
            SyntaxKind.RecordDeclaration, SyntaxKind.RecordStructDeclaration,
            SyntaxKind.EnumDeclaration, SyntaxKind.DelegateDeclaration);
    }

    private static void AnalyzeMethod(SyntaxNodeAnalysisContext context)
    {
        var method = (MethodDeclarationSyntax)context.Node;
        if (GetFolder(context, method.SyntaxTree) != Folder.Implementation)
            return;

        var symbol = context.SemanticModel.GetDeclaredSymbol(method, context.CancellationToken);
        if (symbol?.DeclaredAccessibility != Accessibility.Public)
            return;

        var declaration = symbol.PartialDefinitionPart;
        if (declaration != null && declaration.DeclaringSyntaxReferences
                .Any(reference => GetFolder(context, reference.SyntaxTree) == Folder.Contracts))
            return;

        context.ReportDiagnostic(Diagnostic.Create(Rule, method.Identifier.GetLocation(), symbol.Name));
    }

    private static void AnalyzeProperty(SyntaxNodeAnalysisContext context)
    {
        if (GetFolder(context, context.Node.SyntaxTree) != Folder.Implementation)
            return;

        var symbol = context.Node switch
        {
            PropertyDeclarationSyntax property =>
                context.SemanticModel.GetDeclaredSymbol(property, context.CancellationToken),
            IndexerDeclarationSyntax indexer =>
                context.SemanticModel.GetDeclaredSymbol(indexer, context.CancellationToken),
            _ => null
        };

        if (symbol?.DeclaredAccessibility != Accessibility.Public)
            return;

        var declaration = symbol.PartialDefinitionPart;
        if (declaration != null && declaration.DeclaringSyntaxReferences
                .Any(reference => GetFolder(context, reference.SyntaxTree) == Folder.Contracts))
            return;

        var location = context.Node switch
        {
            PropertyDeclarationSyntax property => property.Identifier.GetLocation(),
            IndexerDeclarationSyntax indexer => indexer.ThisKeyword.GetLocation(),
            _ => context.Node.GetLocation()
        };
        context.ReportDiagnostic(Diagnostic.Create(PropertyRule, location, symbol.Name));
    }

    private static void AnalyzeConstructor(SyntaxNodeAnalysisContext context)
    {
        if (GetFolder(context, context.Node.SyntaxTree) != Folder.Implementation)
            return;

        var constructor = (ConstructorDeclarationSyntax)context.Node;
        var symbol = context.SemanticModel.GetDeclaredSymbol(constructor, context.CancellationToken);
        if (symbol?.MethodKind != MethodKind.Constructor || symbol.IsStatic ||
            symbol.DeclaredAccessibility != Accessibility.Public)
            return;

        var declaration = symbol.PartialDefinitionPart;
        if (declaration != null && declaration.DeclaringSyntaxReferences
                .Any(reference => GetFolder(context, reference.SyntaxTree) == Folder.Contracts))
            return;

        context.ReportDiagnostic(Diagnostic.Create(
            ConstructorRule, constructor.ParameterList.GetLocation(), symbol.ContainingType.Name));
    }

    private static void AnalyzeEventField(SyntaxNodeAnalysisContext context)
    {
        var eventField = (EventFieldDeclarationSyntax)context.Node;
        if (GetFolder(context, eventField.SyntaxTree) != Folder.Implementation)
            return;

        foreach (var variable in eventField.Declaration.Variables)
        {
            if (context.SemanticModel.GetDeclaredSymbol(variable, context.CancellationToken)
                    is not IEventSymbol symbol || symbol.DeclaredAccessibility != Accessibility.Public)
                continue;

            if (HasContractEventDeclaration(context, symbol))
                continue;

            context.ReportDiagnostic(Diagnostic.Create(
                EventRule, variable.Identifier.GetLocation(), symbol.Name));
        }
    }

    private static void AnalyzeEvent(SyntaxNodeAnalysisContext context)
    {
        var eventDeclaration = (EventDeclarationSyntax)context.Node;
        if (GetFolder(context, eventDeclaration.SyntaxTree) != Folder.Implementation)
            return;

        var symbol = context.SemanticModel.GetDeclaredSymbol(eventDeclaration, context.CancellationToken);
        if (symbol?.DeclaredAccessibility != Accessibility.Public ||
            HasContractEventDeclaration(context, symbol))
            return;

        context.ReportDiagnostic(Diagnostic.Create(
            EventRule, eventDeclaration.Identifier.GetLocation(), symbol.Name));
    }

    private static bool HasContractEventDeclaration(
        SyntaxNodeAnalysisContext context, IEventSymbol symbol)
    {
        var declaration = symbol.PartialDefinitionPart;
        return declaration != null && declaration.DeclaringSyntaxReferences
            .Any(reference => GetFolder(context, reference.SyntaxTree) == Folder.Contracts);
    }

    private static void AnalyzeType(SyntaxNodeAnalysisContext context)
    {
        if (GetFolder(context, context.Node.SyntaxTree) != Folder.Implementation)
            return;

        var symbol = context.SemanticModel.GetDeclaredSymbol(
            context.Node, context.CancellationToken) as INamedTypeSymbol;
        if (symbol == null)
            return;

        if (context.Node is TypeDeclarationSyntax typeDeclaration &&
            typeDeclaration.BaseList != null && IsPubliclyAccessible(symbol))
        {
            context.ReportDiagnostic(Diagnostic.Create(
                BaseListRule, typeDeclaration.BaseList.GetLocation(), symbol.Name));
        }

        var primaryConstructor = GetPrimaryConstructorParameterList(context.Node);
        if (primaryConstructor != null && IsPubliclyAccessible(symbol))
            context.ReportDiagnostic(Diagnostic.Create(
                PrimaryConstructorRule, primaryConstructor.GetLocation(), symbol.Name));

        if (symbol.DeclaredAccessibility != Accessibility.Public)
            return;

        var hasAllowedContractPart = context.Node is TypeDeclarationSyntax &&
            symbol.DeclaringSyntaxReferences.Any(reference =>
                GetFolder(context, reference.SyntaxTree) == Folder.Contracts &&
                reference.GetSyntax() is TypeDeclarationSyntax declaration &&
                declaration.Modifiers.Any(SyntaxKind.PartialKeyword));

        if (hasAllowedContractPart)
            return;

        var location = context.Node switch
        {
            TypeDeclarationSyntax declaration => declaration.Identifier.GetLocation(),
            EnumDeclarationSyntax declaration => declaration.Identifier.GetLocation(),
            DelegateDeclarationSyntax declaration => declaration.Identifier.GetLocation(),
            _ => context.Node.GetLocation()
        };
        context.ReportDiagnostic(Diagnostic.Create(TypeRule, location, symbol.Name));
    }

    private static bool IsPubliclyAccessible(INamedTypeSymbol symbol)
    {
        INamedTypeSymbol? current = symbol;
        while (current != null)
        {
            if (current.DeclaredAccessibility != Accessibility.Public)
                return false;

            current = current.ContainingType;
        }

        return true;
    }

    private static ParameterListSyntax? GetPrimaryConstructorParameterList(SyntaxNode node) => node switch
    {
        ClassDeclarationSyntax declaration => declaration.ParameterList,
        StructDeclarationSyntax declaration => declaration.ParameterList,
        RecordDeclarationSyntax declaration => declaration.ParameterList,
        _ => null
    };

    private enum Folder { Other, Contracts, Implementation }

    private static Folder GetFolder(SyntaxNodeAnalysisContext context, SyntaxTree tree)
    {
        var path = tree.FilePath.Replace('\\', '/');
        var options = context.Options.AnalyzerConfigOptionsProvider.GlobalOptions;
        if (options.TryGetValue("build_property.ProjectDir", out var directory) &&
            !string.IsNullOrEmpty(directory))
        {
            var root = directory.Replace('\\', '/').TrimEnd('/') + "/";
            if (path.StartsWith(root, StringComparison.OrdinalIgnoreCase))
                path = path.Substring(root.Length);
        }

        // The closest matching directory owns the file, including for linked sources.
        path = "/" + path;
        var contracts = path.LastIndexOf("/Contracts/", StringComparison.OrdinalIgnoreCase);
        var implementation = path.LastIndexOf("/Implementation/", StringComparison.OrdinalIgnoreCase);
        if (contracts > implementation)
            return Folder.Contracts;
        return implementation >= 0 ? Folder.Implementation : Folder.Other;
    }
}
