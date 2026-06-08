using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security;
using System.Text;
using Microsoft.Office.Access.Server.Query;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Access.Server;

internal sealed class Caml
{
	private const int EstimateOrderByClause = 30;

	internal static string OrderByClause(string field)
	{
		return OrderByClause(field, isAscending: true);
	}

	internal static string GetFieldRef(string fieldName, SPFieldType fieldType)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)fieldType == 7)
		{
			return GetLookupFieldRef(fieldName);
		}
		return GetFieldRef(fieldName);
	}

	internal static string GetFieldRef(string fieldName)
	{
		return string.Format(CultureInfo.InvariantCulture, "<FieldRef Name='{0}'/>", new object[1] { fieldName });
	}

	internal static string GetLookupFieldRef(string fieldName)
	{
		return string.Format(CultureInfo.InvariantCulture, "<FieldRef LookupId='true' Name='{0}'/>", new object[1] { fieldName });
	}

	internal static string GetValue(SPFieldType valueType, object value)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Invalid comparison between Unknown and I4
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		string text = SecurityElement.Escape(string.Format(CultureInfo.InvariantCulture, "{0}", new object[1] { value }));
		string text2 = string.Empty;
		if ((int)valueType == 4)
		{
			text2 = " IncludeTimeValue='True'";
		}
		return string.Format(CultureInfo.InvariantCulture, "<Value Type='{0}'{1}>{2}</Value>", new object[3]
		{
			((object)GetCamlType(valueType)).ToString(),
			text2,
			text
		});
	}

	internal static string OrderByClause(params string[] fields)
	{
		StringBuilder stringBuilder = new StringBuilder(fields.Length * 30);
		stringBuilder.Append("<OrderBy>");
		foreach (string fieldName in fields)
		{
			stringBuilder.Append(GetFieldRef(fieldName));
		}
		stringBuilder.Append("</OrderBy>");
		return stringBuilder.ToString();
	}

	internal static string OrderByClause(string field, bool isAscending)
	{
		string text = string.Empty;
		if (!isAscending)
		{
			text = " Ascending='FALSE'";
		}
		return string.Format(CultureInfo.InvariantCulture, "<OrderBy><FieldRef Name='{0}'{1}/></OrderBy>", new object[2] { field, text });
	}

	internal static string EqClause(string field, object value, SPFieldType type)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		if (value == null)
		{
			return IsNotNullClause(field);
		}
		if (value is bool)
		{
			value = (((bool)value) ? 1 : 0);
		}
		return string.Format(CultureInfo.InvariantCulture, "<Eq>{0}{1}</Eq>", new object[2]
		{
			GetFieldRef(field, type),
			GetValue(type, value)
		});
	}

	internal static string ExpiredClause(string field1)
	{
		return string.Format(CultureInfo.InvariantCulture, "<Leq>{0}<Value Type='DateTime'>{1}</Value></Leq>", new object[2]
		{
			GetFieldRef(field1),
			SPUtility.CreateISO8601DateTimeFromSystemDateTime(DateTime.UtcNow)
		});
	}

	internal static string IsNullClause(string field1)
	{
		return string.Format(CultureInfo.InvariantCulture, "<IsNull>{0}</IsNull>", new object[1] { GetFieldRef(field1) });
	}

	internal static string IsNotNullClause(string field1)
	{
		return string.Format(CultureInfo.InvariantCulture, "<IsNotNull>{0}</IsNotNull>", new object[1] { GetFieldRef(field1) });
	}

	internal static string AndClause(params string[] subClauses)
	{
		return subClauses.Length switch
		{
			0 => "", 
			1 => subClauses[0], 
			2 => AndClause(subClauses[0], subClauses[1]), 
			3 => AndClause(AndClause(subClauses[0], subClauses[1]), subClauses[2]), 
			4 => AndClause(AndClause(subClauses[0], subClauses[1]), AndClause(subClauses[2], subClauses[3])), 
			5 => AndClause(AndClause(AndClause(subClauses[0], subClauses[1]), AndClause(subClauses[2], subClauses[3])), subClauses[4]), 
			6 => AndClause(AndClause(AndClause(subClauses[0], subClauses[1]), AndClause(subClauses[2], subClauses[3])), AndClause(subClauses[4], subClauses[5])), 
			_ => throw new InvalidOperationException("AndClause only supports up to a maximum of 8 subClauses."), 
		};
	}

	internal static string AndClause(string where1, string where2)
	{
		if (where1 == null && where2 == null)
		{
			return null;
		}
		if (where1 == null)
		{
			return where2;
		}
		if (where2 == null)
		{
			return where1;
		}
		return string.Format(CultureInfo.InvariantCulture, "<And>{0}{1}</And>", new object[2] { where1, where2 });
	}

	internal static string OrClause(string where1, string where2)
	{
		return string.Format(CultureInfo.InvariantCulture, "<Or>{0}{1}</Or>", new object[2] { where1, where2 });
	}

	internal static string OrClause(IEnumerable<string> clauses, out bool maxValuesExceeded)
	{
		maxValuesExceeded = false;
		using IEnumerator<string> enumerator = clauses.GetEnumerator();
		if (!enumerator.MoveNext())
		{
			return null;
		}
		int valueCount = 0;
		StringBuilder stringBuilder = new StringBuilder();
		BuildOrClause(stringBuilder, enumerator, ref valueCount);
		if (valueCount > 20)
		{
			maxValuesExceeded = true;
			return null;
		}
		return stringBuilder.ToString();
	}

	internal static string WhereClause(string where1)
	{
		if (where1 == null)
		{
			return null;
		}
		return string.Format(CultureInfo.InvariantCulture, "<Where>{0}</Where>", new object[1] { where1 });
	}

	internal static string WhereOrClause(string where1, string where2)
	{
		if (string.IsNullOrEmpty(where1))
		{
			return string.Format(CultureInfo.InvariantCulture, "<Where>{0}</Where>", new object[1] { where2 });
		}
		if (string.IsNullOrEmpty(where2))
		{
			return string.Format(CultureInfo.InvariantCulture, "<Where>{0}</Where>", new object[1] { where1 });
		}
		return string.Format(CultureInfo.InvariantCulture, "<Where><Or>{0}{1}</Or></Where>", new object[2] { where1, where2 });
	}

	internal static SPFieldType GetCamlType(SPFieldType valueType)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Invalid comparison between Unknown and I4
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Invalid comparison between Unknown and I4
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		if ((int)valueType != 7)
		{
			if ((int)valueType == 20)
			{
				return (SPFieldType)2;
			}
			return valueType;
		}
		return (SPFieldType)1;
	}

	internal static object ConvertValue(object value, SPFieldType sourceFieldType)
	{
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected I4, but got Unknown
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Expected O, but got Unknown
		if (value == null)
		{
			return value;
		}
		try
		{
			switch (sourceFieldType - 1)
			{
			case 7:
				return QueryUtilities.CoerceValueToBool(value, treatNullAsFalse: false, throwQueryExceptionOnCalcError: false) ? 1 : 0;
			case 0:
			case 4:
				if (value is DateTime dateTime2)
				{
					return (int)dateTime2.ToOADate();
				}
				return Convert.ToInt64(value, CultureInfo.InvariantCulture);
			case 8:
			case 9:
				if (value is DateTime dateTime)
				{
					return dateTime.ToOADate();
				}
				return Convert.ToDouble(value, CultureInfo.InvariantCulture);
			case 13:
				return new Guid((string)value);
			case 10:
			{
				string text = value as string;
				if (text != null)
				{
					if (text.Length <= 2 || !text.StartsWith("#", StringComparison.Ordinal) || !text.EndsWith("#", StringComparison.Ordinal))
					{
						SPFieldUrlValue val = new SPFieldUrlValue(text);
						text = val.Url;
					}
					else
					{
						text = text.Substring(1, text.Length - 2);
					}
				}
				return text;
			}
			case 3:
				if (value is int)
				{
					return QueryUtilities.DateTimeToISO8601DateTime(DateTime.FromOADate((int)value));
				}
				if (value is double)
				{
					return QueryUtilities.DateTimeToISO8601DateTime(DateTime.FromOADate((double)value));
				}
				return QueryUtilities.DateTimeToISO8601DateTime((DateTime)value);
			default:
				return value;
			}
		}
		catch (FormatException ex)
		{
			ULS.SendTraceTag(1681274997u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Unexpected, "BaseAstTranslator.ConvertValue: Cannot convert value '{0}' to '{1}'. {{{2}}}", value, ((object)sourceFieldType).ToString(), ex);
			throw new QueryException(AccessServerMessageId.QueryException_InvalidExpression);
		}
		catch (InvalidCastException ex2)
		{
			ULS.SendTraceTag(1681274998u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Unexpected, "BaseAstTranslator.ConvertValue: Cannot convert value '{0}' to '{1}'. {{{2}}}", value, ((object)sourceFieldType).ToString(), ex2);
			throw new QueryException(AccessServerMessageId.QueryException_InvalidExpression);
		}
	}

	private static void BuildOrClause(StringBuilder sb, IEnumerator<string> clauseEnumerator, ref int valueCount)
	{
		string current = clauseEnumerator.Current;
		if (!clauseEnumerator.MoveNext())
		{
			sb.Append(current);
		}
		else if (++valueCount <= 20)
		{
			sb.Append("<Or>");
			sb.Append(current);
			BuildOrClause(sb, clauseEnumerator, ref valueCount);
			sb.Append("</Or>");
		}
	}
}
