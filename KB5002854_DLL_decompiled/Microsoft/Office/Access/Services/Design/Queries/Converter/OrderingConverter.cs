using System;
using System.Collections.Generic;
using System.Xml.Linq;
using Microsoft.Office.Access.Services.Design.Queries.QueryObject;
using Microsoft.Office.Access.Services.Expressions;

namespace Microsoft.Office.Access.Services.Design.Queries.Converter;

internal static class OrderingConverter
{
	internal static bool ContainsOrders(Microsoft.Office.Access.Services.Design.Queries.QueryObject.QueryObject queryObject)
	{
		return queryObject.Ordering.Count > 0;
	}

	internal static string ConvertToXml(Microsoft.Office.Access.Services.Design.Queries.QueryObject.QueryObject queryObject)
	{
		return GetOrdersReplaceOrderFieldsWithDisplayNames(queryObject);
	}

	internal static SqlString ConvertToSql(Microsoft.Office.Access.Services.Design.Queries.QueryObject.QueryObject queryObject)
	{
		return QueryUtilities.AddIndent(GetOrders(queryObject).SeparateBy(",\r\n"));
	}

	private static IEnumerable<SqlString> GetOrders(Microsoft.Office.Access.Services.Design.Queries.QueryObject.QueryObject queryObject)
	{
		foreach (QueryObjectOrder order in queryObject.Ordering)
		{
			QueryObjectOutputBase output = order.OrderElement;
			_ = SqlString.Empty;
			QueryObjectOutputDirect directOutput = output as QueryObjectOutputDirect;
			QueryObjectOutputCalculated calculatedOutput = output as QueryObjectOutputCalculated;
			SqlString orderField;
			if (directOutput != null)
			{
				orderField = SqlString.QualifiedIdentifier(directOutput.Source.DisplayName, directOutput.Name);
			}
			else
			{
				if (calculatedOutput == null)
				{
					throw new InvalidOperationException("Expecting output in the QueryObjectOrder to be of type of QueryObjectOutputDirect or QueryObjectOutputCalculated.");
				}
				orderField = calculatedOutput.Expression.GetSqlExpression();
			}
			if (order.Ascending)
			{
				yield return SqlString.Format("{0} ASC", orderField);
			}
			else
			{
				yield return SqlString.Format("{0} DESC", orderField);
			}
		}
	}

	private static string GetOrdersReplaceOrderFieldsWithDisplayNames(Microsoft.Office.Access.Services.Design.Queries.QueryObject.QueryObject queryObject)
	{
		XName name = Axl.AxlNamespace + "Ordering";
		XName name2 = "Direction";
		XElement xElement = new XElement(name);
		foreach (QueryObjectOrder item in queryObject.Ordering)
		{
			QueryObjectOutputBase orderElement = item.OrderElement;
			QueryObjectOutputDirect queryObjectOutputDirect = orderElement as QueryObjectOutputDirect;
			QueryObjectOutputCalculated queryObjectOutputCalculated = orderElement as QueryObjectOutputCalculated;
			XElement xElement2 = null;
			if (queryObjectOutputDirect != null)
			{
				xElement2 = GetOrderElement(queryObjectOutputDirect.DisplayName);
			}
			else
			{
				if (queryObjectOutputCalculated == null)
				{
					throw new InvalidOperationException("Expecting output in the QueryObjectOrder to be of type of QueryObjectOutputDirect or QueryObjectOutputCalculated.");
				}
				if (!string.IsNullOrEmpty(queryObjectOutputCalculated.DisplayName))
				{
					xElement2 = GetOrderElement(queryObjectOutputCalculated.DisplayName);
				}
				else
				{
					XElement sqlStatementForExpressionNotInOutputs = GetSqlStatementForExpressionNotInOutputs(queryObject, item.ExpressionAxl);
					xElement2 = GetOrderExpressionElement(sqlStatementForExpressionNotInOutputs);
				}
			}
			xElement2.Add(new XAttribute(name2, item.Ascending ? "Ascending" : "Descending"));
			xElement.Add(xElement2);
		}
		return xElement.ToString();
	}

	private static XElement GetOrderElement(string displayName)
	{
		XName name = Axl.AxlNamespace + "Order";
		XName name2 = "Name";
		XElement xElement = new XElement(name);
		xElement.Add(new XAttribute(name2, displayName));
		return xElement;
	}

	private static XElement GetOrderExpressionElement(XElement expressionElement)
	{
		XName name = Axl.AxlNamespace + "OrderExpression";
		XElement xElement = new XElement(name);
		xElement.Add(new XElement(expressionElement));
		return xElement;
	}

	private static XElement GetSqlStatementForExpressionNotInOutputs(Microsoft.Office.Access.Services.Design.Queries.QueryObject.QueryObject queryObject, string expressionXml)
	{
		FieldReferenceMap nameMap = queryObject.Outputs.FindMatchingDisplayName;
		XElement expressionAxl = XElement.Parse(expressionXml);
		return ExpressionAxlReader.ReplaceFieldNames(expressionAxl, nameMap);
	}
}
