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

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics =>
        ImmutableArray.Create(Rule);

    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.RegisterSyntaxNodeAction(AnalyzeMethod, SyntaxKind.MethodDeclaration);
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

    private static bool InFolder(SyntaxTree tree, string name) =>
        ("/" + tree.FilePath.Replace('\\', '/')).IndexOf(
            "/" + name + "/", StringComparison.OrdinalIgnoreCase) >= 0;
}
