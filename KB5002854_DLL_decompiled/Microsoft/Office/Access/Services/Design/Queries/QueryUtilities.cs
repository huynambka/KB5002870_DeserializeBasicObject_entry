using System;
using System.Text.RegularExpressions;
using System.Xml;
using Microsoft.Office.Access.Services.Data;
using Microsoft.Office.Access.Services.Expressions;

namespace Microsoft.Office.Access.Services.Design.Queries;

internal sealed class QueryUtilities
{
	internal static bool IsNull(object value)
	{
		if (value != null)
		{
			return value == DBNull.Value;
		}
		return true;
	}

	internal static string GetAxlAttribute(XmlReader xmlReader, string name)
	{
		string attribute = xmlReader.GetAttribute(name, "http://schemas.microsoft.com/office/accessservices/2010/12/application");
		if (attribute != null)
		{
			return attribute;
		}
		return xmlReader.GetAttribute(name);
	}

	internal static string QualifyField(string sourceName, string fieldName)
	{
		if (string.IsNullOrEmpty(sourceName))
		{
			return fieldName;
		}
		return sourceName + "." + fieldName;
	}

	internal static string QualifyBracketField(string sourceName, string fieldName)
	{
		if (string.IsNullOrEmpty(sourceName))
		{
			return StringUtilities.Bracket(fieldName);
		}
		return StringUtilities.Bracket(sourceName) + "." + StringUtilities.Bracket(fieldName);
	}

	internal static bool ParseField(string field, out string sourceName, out string fieldName)
	{
		return StringUtilities.ParseObjectAndProperty(field, out sourceName, out fieldName);
	}

	internal static Expression ParseExpression(XmlReader reader, QueryReferenceResolver referenceResolver)
	{
		return ExpressionService.ReadAxl(reader, ExpressionContexts.Sql, referenceResolver);
	}

	internal static SqlString AddIndent(SqlString originalString)
	{
		if (originalString == null)
		{
			return null;
		}
		return SqlString.RegexReplace(originalString, "^", SqlString.Tab, RegexOptions.Multiline);
	}

	internal static bool IsEqualOrdering(string objectName, string orderingA, string orderingB)
	{
		return SqlIdentifierComparer.Comparer.Equals(SqlDataProvider.Default.GetOrderingTsql(orderingA, objectName, null).ToString(), SqlDataProvider.Default.GetOrderingTsql(orderingB, objectName, null).ToString());
	}
}
