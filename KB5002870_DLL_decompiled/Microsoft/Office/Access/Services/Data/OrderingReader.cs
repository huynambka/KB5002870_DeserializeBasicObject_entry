using System;
using System.Collections.Generic;
using System.Xml;
using System.Xml.Schema;
using Microsoft.Office.Access.Services.Expressions;

namespace Microsoft.Office.Access.Services.Data;

internal sealed class OrderingReader : IDisposable
{
	private const string OrderingElementName = "Ordering";

	private const string OrderElementName = "Order";

	private const string OrderExpressionElementName = "OrderExpression";

	private const string ExpressionElementName = "Expression";

	private const string OrderDirectionAttributeName = "Direction";

	private const string OrderNameAttributeName = "Name";

	private const string OrderDirectionAttributeAscending = "Ascending";

	private const string OrderDirectionAttributeDescending = "Descending";

	private XmlReader m_xmlReader;

	private bool m_validOrderElement;

	private string m_columnName;

	private bool m_isAscending;

	private SqlString m_expressionSql;

	private Expression m_expression;

	internal string ColumnName
	{
		get
		{
			if (!m_validOrderElement)
			{
				throw new InvalidOperationException();
			}
			return m_columnName;
		}
	}

	internal bool IsAscending
	{
		get
		{
			if (!m_validOrderElement)
			{
				throw new InvalidOperationException();
			}
			return m_isAscending;
		}
	}

	internal SqlString ExpressionSql
	{
		get
		{
			if (!m_validOrderElement)
			{
				throw new InvalidOperationException();
			}
			return m_expressionSql;
		}
	}

	internal Expression Expression
	{
		get
		{
			if (!m_validOrderElement)
			{
				throw new InvalidOperationException();
			}
			return m_expression;
		}
	}

	internal OrderingReader(string orderingXml)
	{
		try
		{
			m_xmlReader = Axl.CreateAxlReader(orderingXml, validate: true);
			do
			{
				if (!m_xmlReader.Read())
				{
					throw new DataException(AccessServerMessageId.OrderingException_InvalidSpecification);
				}
			}
			while (m_xmlReader.NodeType == XmlNodeType.XmlDeclaration);
			if (!m_xmlReader.IsStartElement("Ordering", "http://schemas.microsoft.com/office/accessservices/2010/12/application"))
			{
				throw new DataException(AccessServerMessageId.OrderingException_InvalidSpecification);
			}
		}
		catch (XmlSchemaValidationException ex)
		{
			throw new DataException(AccessServerMessageId.OrderingException_InvalidSpecification, ex);
		}
	}

	internal OrderItem GetOrderItem(IDictionary<string, FieldInfo> lookups)
	{
		if (!string.IsNullOrEmpty(ColumnName))
		{
			if (lookups != null && lookups.TryGetValue(ColumnName, out var value))
			{
				return new OrderItemLookupField(value.TableIdentifierForTerminalField, value.TerminalDisplayFieldName, IsAscending);
			}
			return new OrderItemField(ColumnName, IsAscending);
		}
		if (ExpressionSql != null && !string.IsNullOrEmpty(ExpressionSql.ToString()))
		{
			return new OrderItemExpression(ExpressionSql, Expression, IsAscending);
		}
		return null;
	}

	public void Dispose()
	{
		if (m_xmlReader != null)
		{
			m_xmlReader.Close();
			m_xmlReader = null;
		}
	}

	internal bool Read()
	{
		m_validOrderElement = false;
		m_columnName = string.Empty;
		m_expressionSql = SqlString.Empty;
		m_expression = null;
		try
		{
			if (!m_xmlReader.Read())
			{
				throw new DataException(AccessServerMessageId.OrderingException_InvalidSpecification);
			}
			if (m_xmlReader.NodeType == XmlNodeType.EndElement && m_xmlReader.LocalName == "Ordering")
			{
				return false;
			}
			if (!m_xmlReader.IsStartElement("Order", "http://schemas.microsoft.com/office/accessservices/2010/12/application") && !m_xmlReader.IsStartElement("OrderExpression", "http://schemas.microsoft.com/office/accessservices/2010/12/application"))
			{
				throw new DataException(AccessServerMessageId.OrderingException_InvalidSpecification);
			}
			if (m_xmlReader.IsStartElement("Order", "http://schemas.microsoft.com/office/accessservices/2010/12/application"))
			{
				ReadOrderField();
			}
			else if (m_xmlReader.IsStartElement("OrderExpression", "http://schemas.microsoft.com/office/accessservices/2010/12/application"))
			{
				ReadOrderExpression();
			}
		}
		catch (XmlSchemaValidationException ex)
		{
			throw new DataException(AccessServerMessageId.OrderingException_InvalidSpecification, ex);
		}
		m_validOrderElement = true;
		return true;
	}

	private void ReadOrderField()
	{
		m_columnName = StringUtilities.StripBracketing(m_xmlReader.GetAttribute("Name"));
		ReadSortDirection();
	}

	private void ReadOrderExpression()
	{
		ReadSortDirection();
		if (m_xmlReader.ReadToDescendant("Expression", "http://schemas.microsoft.com/office/accessservices/2010/12/application"))
		{
			m_expression = ExpressionService.ReadAxl(m_xmlReader, ExpressionContexts.Sql, null);
			m_expressionSql = m_expression.GetSqlExpression();
		}
	}

	private void ReadSortDirection()
	{
		m_isAscending = true;
		string attribute = m_xmlReader.GetAttribute("Direction");
		if (attribute != null)
		{
			m_isAscending = attribute.Equals("Ascending");
		}
	}
}
