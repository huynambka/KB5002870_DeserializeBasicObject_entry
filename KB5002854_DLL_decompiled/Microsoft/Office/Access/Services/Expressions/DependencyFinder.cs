using System;
using System.Collections.Generic;
using Microsoft.Office.Access.Services.Expressions.Tree;

namespace Microsoft.Office.Access.Services.Expressions;

internal sealed class DependencyFinder : TreeVisitor
{
	private HashSet<string> m_dependencies;

	public ICollection<string> Dependencies => m_dependencies;

	public DependencyFinder()
	{
		m_dependencies = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
	}

	public override TreeNode Visit(FieldReference node)
	{
		m_dependencies.Add(node.Name);
		return node;
	}

	public override TreeNode Visit(Parameter node)
	{
		m_dependencies.Add(node.Name);
		return node;
	}
}
