using System;
using Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.Kql.SyntaxTree;
using Microsoft.Ceres.NlpBase.RichTypes.QueryTree;

namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.Kql;

public class KqlParser : IKqlParser
{
	public TreeNode Parse(string query, ParsingContext context)
	{
		string searchTerms;
		return Parse(query, context, out searchTerms);
	}

	public TreeNode Parse(string query, ParsingContext context, out string searchTerms)
	{
		if (query == null)
		{
			throw new ArgumentNullException("query");
		}
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		Scanner scanner = new Scanner();
		scanner.SetSource(query, 0);
		KqlToAstParser kqlToAstParser = new KqlToAstParser();
		kqlToAstParser.scanner = scanner;
		KqlToAstParser kqlToAstParser2 = kqlToAstParser;
		if (!kqlToAstParser2.Parse())
		{
			throw new ParseException(0, "Error when parsing query: " + query);
		}
		AstNode result = kqlToAstParser2.Result;
		QueryTreeBuilder queryTreeBuilder = new QueryTreeBuilder(context, kqlToAstParser2.FoundOperator);
		result.Accept(queryTreeBuilder);
		searchTerms = queryTreeBuilder.SearchTerms;
		return queryTreeBuilder.Value;
	}
}
