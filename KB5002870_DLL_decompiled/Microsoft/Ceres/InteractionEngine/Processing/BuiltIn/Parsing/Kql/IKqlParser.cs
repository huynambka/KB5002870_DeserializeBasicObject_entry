using Microsoft.Ceres.NlpBase.RichTypes.QueryTree;

namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.Kql;

public interface IKqlParser
{
	TreeNode Parse(string query, ParsingContext context);

	TreeNode Parse(string query, ParsingContext context, out string searchTerms);
}
