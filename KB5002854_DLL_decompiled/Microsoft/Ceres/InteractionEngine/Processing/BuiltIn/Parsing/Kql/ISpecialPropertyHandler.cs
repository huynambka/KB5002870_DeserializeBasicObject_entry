using Microsoft.Ceres.NlpBase.RichTypes.QueryTree;

namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.Kql;

public interface ISpecialPropertyHandler
{
	TreeNode CheckForSpecialProperty(string name, string value, PropertyOperator op, bool excluded);
}
