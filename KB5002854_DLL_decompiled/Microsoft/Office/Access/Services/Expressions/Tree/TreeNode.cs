namespace Microsoft.Office.Access.Services.Expressions.Tree;

internal abstract class TreeNode
{
	public abstract bool TryPreEvaluateLiteral(out object value);
}
