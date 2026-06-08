using System;
using System.Xml.Linq;
using Microsoft.Office.Access.Services.Design.Tables;
using Microsoft.Office.Access.Services.Expressions;

namespace Microsoft.Office.Access.Services.Design;

public class AxlExpression
{
	private XElement m_axlExpressionNode;

	private Expression m_axlExpressionResult;

	private Table m_contextTable;

	internal XElement AxlValue
	{
		get
		{
			return m_axlExpressionNode;
		}
		set
		{
			m_axlExpressionNode = value;
			m_axlExpressionResult = null;
		}
	}

	internal Expression ExpressionValue
	{
		get
		{
			if (m_axlExpressionResult == null && m_axlExpressionNode != null)
			{
				m_axlExpressionResult = ((m_contextTable != null) ? ExpressionService.ReadAxl(m_axlExpressionNode, ExpressionContexts.Sql, new TableReferenceAndTypeResolver(m_contextTable)) : ExpressionService.ReadAxl(m_axlExpressionNode, ExpressionContexts.Sql, new TableReferenceResolver()));
			}
			return m_axlExpressionResult;
		}
	}

	internal AxlExpression(Table table)
		: this(null, table)
	{
	}

	internal AxlExpression(XElement axlValue, Table table)
	{
		m_contextTable = table;
		m_axlExpressionNode = axlValue;
	}

	internal static bool EqualsDefinition(AxlExpression axlExpressionLhs, AxlExpression axlExpressionRhs)
	{
		if (axlExpressionLhs != null || axlExpressionRhs != null)
		{
			if (axlExpressionLhs != null && axlExpressionRhs != null)
			{
				return string.Equals(axlExpressionLhs.AxlValue.ToString(), axlExpressionRhs.AxlValue.ToString(), StringComparison.Ordinal);
			}
			return false;
		}
		return true;
	}
}
