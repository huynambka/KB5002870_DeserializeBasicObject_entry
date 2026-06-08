using System;
using System.Text;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.SyntaxTree;
using Microsoft.Ceres.NlpBase.RichTypes.QueryTree;
using Microsoft.Ceres.SearchCore.Services.Schema;

namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing;

public class FqlParser
{
	public TreeNode Parse(string query)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			Scanner scanner = new Scanner();
			scanner.SetSource(query, 0);
			FqlToAstParser fqlToAstParser = new FqlToAstParser();
			fqlToAstParser.scanner = scanner;
			FqlToAstParser fqlToAstParser2 = fqlToAstParser;
			if (!fqlToAstParser2.Parse())
			{
				throw new CommonEvaluationException((Exception)new ParseException(0, "unknown error when parsing query: " + query));
			}
			AstNode result = fqlToAstParser2.result;
			QueryTreeBuilder queryTreeBuilder = new QueryTreeBuilder();
			result.Accept(queryTreeBuilder);
			return queryTreeBuilder.Value;
		}
		catch (ParseException ex)
		{
			StringBuilder stringBuilder = new StringBuilder(128);
			stringBuilder.Append("Query failed: ").Append(ex.Message);
			ParseException ex2 = new ParseException(stringBuilder.ToString());
			ex2.Position = ex.Position;
			throw ex2;
		}
	}

	public TreeNode Parse(string query, ISchemaCatalogLookup schemaLookup, Guid tenantId, Guid siteCollectionId, string indexSystem)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			Scanner scanner = new Scanner();
			scanner.SetSource(query, 0);
			FqlToAstParser fqlToAstParser = new FqlToAstParser();
			fqlToAstParser.scanner = scanner;
			FqlToAstParser fqlToAstParser2 = fqlToAstParser;
			if (!fqlToAstParser2.Parse())
			{
				throw new CommonEvaluationException((Exception)new ParseException(0, "unknown error when parsing query: " + query));
			}
			AstNode result = fqlToAstParser2.result;
			QueryTreeBuilder queryTreeBuilder = new QueryTreeBuilder(schemaLookup, tenantId, siteCollectionId, indexSystem);
			result.Accept(queryTreeBuilder);
			return queryTreeBuilder.Value;
		}
		catch (ParseException ex)
		{
			StringBuilder stringBuilder = new StringBuilder(128);
			stringBuilder.Append("Query failed: ").Append(ex.Message);
			ParseException ex2 = new ParseException(stringBuilder.ToString());
			ex2.Position = ex.Position;
			throw ex2;
		}
	}
}
