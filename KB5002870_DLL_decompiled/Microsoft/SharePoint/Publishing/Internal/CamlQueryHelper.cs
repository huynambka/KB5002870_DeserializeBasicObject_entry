using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.Internal;

internal class CamlQueryHelper
{
	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	public enum OperationType
	{
		And,
		Eq,
		Geq,
		Gt,
		IsNotNull,
		IsNull,
		Leq,
		Lt,
		Neq,
		Or
	}

	private class WhereClauseInfo
	{
		internal OperationType operationType;

		internal SPFieldType fieldType;

		internal string fieldName;

		internal string fieldValue;
	}

	private class OrderInfo
	{
		internal bool builtIn;

		internal CamlHelper.BuiltInOrderBy builtInOrderBy;

		internal string fieldName;

		internal bool sortAscending;

		internal OrderInfo()
		{
		}

		internal OrderInfo(CamlHelper.BuiltInOrderBy orderBy)
		{
			builtIn = true;
			builtInOrderBy = orderBy;
		}
	}

	private const string WhereBeginElement = "<where>";

	private const string WhereEndElement = "</where>";

	private List<WhereClauseInfo> whereClauses = new List<WhereClauseInfo>();

	private List<OrderInfo> orderClauses = new List<OrderInfo>();

	private string baseWhere;

	public string QueryAsString
	{
		get
		{
			//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
			string text = string.Empty;
			string text2 = string.Empty;
			bool flag = true;
			foreach (OrderInfo orderClause in orderClauses)
			{
				if (orderClause.builtIn)
				{
					switch (orderClause.builtInOrderBy)
					{
					case CamlHelper.BuiltInOrderBy.ID:
						text = ContentIterator.ItemEnumerationOrderByID;
						break;
					case CamlHelper.BuiltInOrderBy.Path:
						text = ContentIterator.ItemEnumerationOrderByPath;
						break;
					case CamlHelper.BuiltInOrderBy.NVPField:
						text = ContentIterator.ItemEnumerationOrderByNVPField;
						break;
					}
				}
				else
				{
					if (flag)
					{
						text = "<OrderBy>";
						flag = false;
					}
					text += string.Format(CultureInfo.InvariantCulture, "<FieldRef Name=\"{0}\" Ascending=\"{1}\"></FieldRef>", new object[2]
					{
						SPHttpUtility.HtmlEncode(orderClause.fieldName),
						orderClause.sortAscending.ToString().ToUpperInvariant()
					});
				}
			}
			if (!string.IsNullOrEmpty(text) && !orderClauses[0].builtIn)
			{
				text += "</OrderBy>";
			}
			foreach (WhereClauseInfo whereClause in whereClauses)
			{
				switch (whereClause.operationType)
				{
				case OperationType.And:
				case OperationType.Or:
					text2 = string.Format(CultureInfo.InvariantCulture, "<{0}> {1} </{0}>", new object[2]
					{
						whereClause.operationType.ToString(),
						text2
					});
					break;
				case OperationType.IsNotNull:
				case OperationType.IsNull:
					text2 += string.Format(CultureInfo.InvariantCulture, "<{0}><FieldRef Name=\"{1}\"/></{0}>", new object[2]
					{
						whereClause.operationType.ToString(),
						SPHttpUtility.HtmlEncode(whereClause.fieldName)
					});
					break;
				default:
					text2 += string.Format(CultureInfo.InvariantCulture, "<{0}><FieldRef Name=\"{1}\"/><Value Type=\"{2}\">{3}</Value></{0}>", whereClause.operationType.ToString(), SPHttpUtility.HtmlEncode(whereClause.fieldName), ((object)whereClause.fieldType).ToString(), SPHttpUtility.HtmlEncode(whereClause.fieldValue));
					break;
				}
			}
			if (!string.IsNullOrEmpty(baseWhere))
			{
				text2 = ((!string.IsNullOrEmpty(text2)) ? string.Format(CultureInfo.InvariantCulture, "<{0}> {1}{2} </{0}>", new object[3]
				{
					OperationType.And.ToString(),
					text2,
					baseWhere
				}) : baseWhere);
			}
			if (!string.IsNullOrEmpty(text2))
			{
				text2 = string.Format(CultureInfo.InvariantCulture, "<Where>{0}</Where>", new object[1] { text2 });
			}
			return string.Format(CultureInfo.InvariantCulture, "{0} {1}", new object[2] { text, text2 });
		}
	}

	public SPQuery Query
	{
		get
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected O, but got Unknown
			SPQuery val = new SPQuery();
			val.Query = QueryAsString;
			return val;
		}
	}

	internal CamlQueryHelper()
	{
	}

	internal CamlQueryHelper(SPQuery query)
	{
		if (query == null || string.IsNullOrEmpty(query.Query))
		{
			return;
		}
		string query2 = query.Query;
		string value = null;
		int num = query2.IndexOf("<where>", StringComparison.OrdinalIgnoreCase);
		int num2 = -1;
		checked
		{
			if (num >= 0)
			{
				num += "<where>".Length;
				if (query2.Length > num)
				{
					num2 = query2.IndexOf("</where>", num, StringComparison.OrdinalIgnoreCase);
				}
			}
			if (num2 >= 0)
			{
				value = query2.Substring(num, num2 - num);
				value = value.Trim();
			}
			if (!string.IsNullOrEmpty(value))
			{
				baseWhere = value;
			}
		}
	}

	public void AddWhereClause(OperationType operationType)
	{
		if (operationType != OperationType.Or && operationType != OperationType.And)
		{
			throw new ArgumentOutOfRangeException("operationType");
		}
		AddWhereClause(operationType, null, (SPFieldType)0, null);
	}

	public void AddWhereClause(OperationType operationType, string fieldName, SPFieldType fieldType)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		if (operationType != OperationType.IsNotNull && operationType != OperationType.IsNull)
		{
			throw new ArgumentOutOfRangeException("operationType");
		}
		AddWhereClause(operationType, fieldName, fieldType, null);
	}

	public void AddWhereClause(OperationType operationType, string fieldName, SPFieldType fieldType, string fieldValue)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		WhereClauseInfo whereClauseInfo = new WhereClauseInfo();
		whereClauseInfo.operationType = operationType;
		whereClauseInfo.fieldName = fieldName;
		whereClauseInfo.fieldType = fieldType;
		whereClauseInfo.fieldValue = fieldValue;
		whereClauses.Add(whereClauseInfo);
	}

	public void AddOrderByClause(CamlHelper.BuiltInOrderBy orderBy)
	{
		if (orderClauses.Count > 0)
		{
			throw new ArgumentOutOfRangeException("orderBy");
		}
		switch (orderBy)
		{
		case CamlHelper.BuiltInOrderBy.ID:
		case CamlHelper.BuiltInOrderBy.Path:
		case CamlHelper.BuiltInOrderBy.NVPField:
		{
			OrderInfo item = new OrderInfo(orderBy);
			orderClauses.Add(item);
			break;
		}
		default:
			throw new ArgumentOutOfRangeException("orderBy");
		case CamlHelper.BuiltInOrderBy.None:
			break;
		}
	}

	public void AddOrderByClause(string fieldName, bool sortAscending)
	{
		foreach (OrderInfo orderClause in orderClauses)
		{
			if (orderClause.builtIn)
			{
				throw new ArgumentOutOfRangeException("fieldName");
			}
		}
		OrderInfo orderInfo = new OrderInfo();
		orderInfo.builtIn = false;
		orderInfo.fieldName = fieldName;
		orderInfo.sortAscending = sortAscending;
		orderClauses.Add(orderInfo);
	}
}
