using Microsoft.Office.Access.Services.Expressions.Tree;

namespace Microsoft.Office.Access.Services.Expressions;

internal sealed class FieldReferenceReplacer : TreeVisitor
{
	private FieldReferenceMap m_nameMap;

	public FieldReferenceReplacer(FieldReferenceMap nameMap)
	{
		m_nameMap = nameMap;
	}

	public override TreeNode Visit(FieldReference node)
	{
		string text = m_nameMap(node.Name);
		if (string.IsNullOrEmpty(text))
		{
			return node;
		}
		return new FieldReference(text, node.SqlType);
	}
}
