using System;
using System.Text;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.Gql.SyntaxTree;
using Microsoft.Ceres.NlpBase.RichTypes.QueryTree;

namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.Gql;

public class GqlParser
{
	public TreeNode Parse(string query)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			Scanner scanner = new Scanner();
			scanner.SetSource(query, 0);
			GqlToAstParser gqlToAstParser = new GqlToAstParser();
			gqlToAstParser.scanner = scanner;
			GqlToAstParser gqlToAstParser2 = gqlToAstParser;
			if (!gqlToAstParser2.Parse())
			{
				throw new CommonEvaluationException((Exception)new ParseException(0, "unknown error when parsing query: " + query));
			}
			AstNode result = gqlToAstParser2.result;
			QueryTreeBuilder queryTreeBuilder = new QueryTreeBuilder();
			result.Accept(queryTreeBuilder);
			return queryTreeBuilder.Value;
		}
		catch (ParseException ex)
		{
			StringBuilder stringBuilder = new StringBuilder(128);
			stringBuilder.Append("Query '").Append(query).Append("' failed: ")
				.Append(ex.Message);
			ParseException ex2 = new ParseException(stringBuilder.ToString());
			ex2.Position = ex.Position;
			throw ex2;
		}
	}
}
