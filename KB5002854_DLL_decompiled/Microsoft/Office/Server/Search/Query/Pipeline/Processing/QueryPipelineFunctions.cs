using Microsoft.Ceres.Evaluation.Operators.Expressions.FunctionPlugIn;
using Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing;
using Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.Kql;
using Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.Kql.SyntaxTree;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Processing;

[FunctionClassInfo(typeof(QueryPipelineFunctions), "Query pipeline functions class")]
public static class QueryPipelineFunctions
{
	[FunctionInfo("Gets the query text without keyword syntax.")]
	[Groups("String")]
	public static string TryGetNoSyntaxQueryText(string query)
	{
		if (string.IsNullOrEmpty(query))
		{
			return null;
		}
		Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.Kql.Scanner scanner = new Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.Kql.Scanner();
		scanner.SetSource(query, 0);
		KqlToAstParser kqlToAstParser = new KqlToAstParser();
		kqlToAstParser.scanner = scanner;
		KqlToAstParser kqlToAstParser2 = kqlToAstParser;
		try
		{
			if (!kqlToAstParser2.Parse())
			{
				return null;
			}
		}
		catch (ParseException)
		{
			return null;
		}
		AstNode result = kqlToAstParser2.Result;
		TryGetNoSyntaxQueryTextVisitor tryGetNoSyntaxQueryTextVisitor = new TryGetNoSyntaxQueryTextVisitor();
		result.Accept(tryGetNoSyntaxQueryTextVisitor);
		if (tryGetNoSyntaxQueryTextVisitor.HasSyntax)
		{
			return null;
		}
		return query.Trim();
	}
}
