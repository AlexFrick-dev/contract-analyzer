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

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics =>
        ImmutableArray.Create(Rule, PropertyRule);

    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.RegisterSyntaxNodeAction(AnalyzeMethod, SyntaxKind.MethodDeclaration);
        context.RegisterSyntaxNodeAction(AnalyzeProperty,
            SyntaxKind.PropertyDeclaration, SyntaxKind.IndexerDeclaration);
    }

    private static void AnalyzeMethod(SyntaxNodeAnalysisContext context)
    {
        var method = (MethodDeclarationSyntax)context.Node;
        if (!InFolder(method.SyntaxTree, "Implementation"))
            return;

        var symbol = context.SemanticModel.GetDeclaredSymbol(method, context.CancellationToken);
        if (symbol?.DeclaredAccessibility != Accessibility.Public)
            return;

        var declaration = symbol.PartialDefinitionPart;
        if (declaration != null && declaration.DeclaringSyntaxReferences
                .Any(reference => InFolder(reference.SyntaxTree, "Contracts")))
            return;

        context.ReportDiagnostic(Diagnostic.Create(Rule, method.Identifier.GetLocation(), symbol.Name));
    }

    private static void AnalyzeProperty(SyntaxNodeAnalysisContext context)
    {
        if (!InFolder(context.Node.SyntaxTree, "Implementation"))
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
                .Any(reference => InFolder(reference.SyntaxTree, "Contracts")))
            return;

        var location = context.Node switch
        {
            PropertyDeclarationSyntax property => property.Identifier.GetLocation(),
            IndexerDeclarationSyntax indexer => indexer.ThisKeyword.GetLocation(),
            _ => context.Node.GetLocation()
        };
        context.ReportDiagnostic(Diagnostic.Create(PropertyRule, location, symbol.Name));
    }

    private static bool InFolder(SyntaxTree tree, string name) =>
        ("/" + tree.FilePath.Replace('\\', '/')).IndexOf(
            "/" + name + "/", StringComparison.OrdinalIgnoreCase) >= 0;
}
