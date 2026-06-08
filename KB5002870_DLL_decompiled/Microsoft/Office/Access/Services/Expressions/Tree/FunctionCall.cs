using System;
using System.Collections.Generic;

namespace Microsoft.Office.Access.Services.Expressions.Tree;

internal class FunctionCall : TreeNode
{
	private IList<TreeNode> m_arguments;

	public Function Function { get; private set; }

	public bool NeedsParentheses { get; set; }

	public IList<TreeNode> Arguments => m_arguments;

	public TreeNode this[int index] => m_arguments[index];

	public int NumArguments => m_arguments.Count;

	public FunctionCall(Function function, IList<TreeNode> arguments)
	{
		if (arguments == null)
		{
			throw new ArgumentNullException("arguments");
		}
		if (arguments.IsReadOnly)
		{
			throw new ArgumentException("Arguments list must not be a read-only collection.", "arguments");
		}
		Function = function;
		m_arguments = arguments;
	}

	public override bool TryPreEvaluateLiteral(out object value)
	{
		value = null;
		return false;
	}
}
