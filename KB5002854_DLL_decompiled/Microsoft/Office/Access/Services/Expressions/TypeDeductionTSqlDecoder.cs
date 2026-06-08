using System.Globalization;
using System.Text;
using Microsoft.Office.Access.Services.Expressions.Tree;

namespace Microsoft.Office.Access.Services.Expressions;

internal sealed class TypeDeductionTSqlDecoder : TSqlDecoder
{
	private int m_counter;

	private StringBuilder m_declarations;

	public TypeDeductionTSqlDecoder()
	{
		m_declarations = new StringBuilder(512);
	}

	public new static string DecodeTree(TreeNode rootNode)
	{
		TypeDeductionTSqlDecoder typeDeductionTSqlDecoder = new TypeDeductionTSqlDecoder();
		typeDeductionTSqlDecoder.VisitTreeNode(rootNode);
		string text = typeDeductionTSqlDecoder.m_declarations.ToString();
		string text2 = "SELECT " + typeDeductionTSqlDecoder.Expression.ToString();
		return text + text2;
	}

	public override TreeNode Visit(FieldReference node)
	{
		WriteIdentifier(node);
		return node;
	}

	public override TreeNode Visit(Parameter node)
	{
		WriteIdentifier(node);
		return node;
	}

	private void WriteIdentifier(Identifier node)
	{
		string newVariableName = GetNewVariableName();
		m_declarations.AppendFormat("DECLARE {0} {1};", newVariableName, string.Concat(node.SqlType, node.WidthString));
		base.Expression.Append(newVariableName);
	}

	private string GetNewVariableName()
	{
		m_counter++;
		return "@" + SqlSecurity.EnsureSafeVariableName("p" + m_counter.ToString(CultureInfo.InvariantCulture));
	}
}
