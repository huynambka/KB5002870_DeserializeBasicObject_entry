using Microsoft.Ceres.NlpBase.RichTypes.QueryTree;

namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing;

public interface ISpecialPropertyHandler
{
	TreeNode HandlePathSiteNormalization(TreeNode queryTree);
}
