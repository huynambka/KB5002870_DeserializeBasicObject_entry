using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.CMIS.Data;
using Microsoft.SharePoint.CMIS.Data.Exception;

namespace Microsoft.SharePoint.CMIS.Core;

internal class WhereClause : ClauseBase
{
	public WhereClause(string clause, SQLParser sqlParser)
		: base(clause, sqlParser)
	{
	}

	public override void CheckSyntax()
	{
		base.CheckSyntax();
		if (parentSQLParser.isFullTextQuery)
		{
			CheckContainsIsolation((WhereStateUnit)base.RootUnit);
		}
	}

	private void CheckContainsIsolation(WhereStateUnit next)
	{
		if (base.RootUnit != null)
		{
			WhereStateUnit whereStateUnit = (WhereStateUnit)base.RootUnit;
			if (!whereStateUnit.IsLeaf || whereStateUnit.PreviousSibbling != null || whereStateUnit.nextSibbling != null)
			{
				throw new SQLParserSyntaxException(CMISResourcesHelper.GetResourceString("ContainsMustBeIsolated"));
			}
		}
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("Where Clause: ");
		stringBuilder.Append(base.ToString());
		return stringBuilder.ToString();
	}

	public override Exception CreateException(string message)
	{
		string message2 = CMISResourcesHelper.GetResourceString("ExceptionIsThrownInWhereClause") + message;
		return new WhereClauseSyntaxException(message2);
	}

	public string ValidateWhereAndOrderByClauseCaml(string caml)
	{
		//IL_0329: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(caml))
		{
			return caml;
		}
		string text = caml.Trim().ToLowerInvariant();
		string text2 = text;
		if (!text.StartsWith("<query>", StringComparison.Ordinal) && !text.StartsWith("<where>", StringComparison.Ordinal))
		{
			text2 = string.Format(CultureInfo.InvariantCulture, "<Where>{0}</Where>", new object[1] { text });
		}
		text2 = text2.ToLowerInvariant();
		string[] array = new string[40]
		{
			"<Query>", "</Query>", "<Where>", "</Where>", "<OrderBy>", "</OrderBy>", "<BeginsWith>", "</BeginsWith>", "<Contains>", "</Contains>",
			"<And>", "</And>", "<Or>", "</Or>", "<Value Type='Text'>", "</Value>", "<FieldRef Name=", "<Eq>", "</Eq>", "<Neq>",
			"</Neq>", "<Geq>", "</Geq>", "<Leq>", "</Leq>", "<Gt>", "</Gt>", "<Lt>", "</Lt>", "<IsNull>",
			"</IsNull>", "<IsNotNull>", "</IsNotNull>", "<GroupBy>", "</GroupBy>", "Ascending=", "<Value Type='DateTime'", "IncludeTimeValue='False'", "IncludeTimeValue='True'", "<Value Type='ContentTypeId'"
		};
		string[] array2 = array;
		foreach (string text3 in array2)
		{
			text2 = text2.Replace(text3.ToLowerInvariant(), text3);
		}
		XmlDocument xmlDocument = new XmlDocument();
		using (StringReader input = new StringReader(text2))
		{
			XmlTextReader xmlTextReader = new XmlTextReader(input);
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		XmlNodeList elementsByTagName = xmlDocument.GetElementsByTagName("Value");
		foreach (XmlNode item in elementsByTagName)
		{
			string innerText = item.InnerText;
			if (DateTime.TryParse(innerText, out var result))
			{
				string newValue = result.ToString("s", CultureInfo.InvariantCulture);
				text2 = text2.Replace(innerText, newValue);
			}
		}
		List<string> list = ExtractCmisFieldNames(text2);
		foreach (string item2 in list)
		{
			CmisPropertyContainer defaultInstance = CmisPropertyContainer.GetDefaultInstance(parentSQLParser.targetList);
			string sPFieldName = defaultInstance.GetSPFieldName(item2);
			if (string.IsNullOrEmpty(sPFieldName))
			{
				ULS.SendTraceTag(373407u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "WhereClause::ValidateWhereAndOrderByClauseCaml() - field name is null or empty. Throwing.");
				throw new InvalidArgumentException("statement", (string)null);
			}
			string oldValue = string.Format(CultureInfo.InvariantCulture, "<FieldRef Name='{0}' ", new object[1] { item2 });
			string newValue2 = string.Format(CultureInfo.InvariantCulture, "<FieldRef Name='{0}' ", new object[1] { sPFieldName });
			text2 = text2.Replace(oldValue, newValue2);
		}
		return text2;
	}

	private List<string> ExtractCmisFieldNames(string caml)
	{
		List<string> list = new List<string>();
		string text = caml.ToLowerInvariant();
		string text2 = "fieldref name=";
		string value = "/>";
		int num = 0;
		checked
		{
			while (true)
			{
				num = text.IndexOf(text2, num, StringComparison.Ordinal);
				if (num == -1)
				{
					break;
				}
				num += text2.Length;
				int num2 = text.IndexOf(value, num, StringComparison.Ordinal);
				if (num2 == -1)
				{
					ULS.SendTraceTag(373408u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "WhereClause::ExtractCmisFieldNames() - cannot find markEnd. Throwing.");
					throw CreateException(CMISResourcesHelper.GetResourceString("CmisExtractFieldnameFailed"));
				}
				string text3 = text.Substring(num, num2 - num).Trim();
				if (text3.StartsWith("'", StringComparison.Ordinal))
				{
					int num3 = text3.IndexOf('\'', 1);
					if (num3 == -1)
					{
						ULS.SendTraceTag(373409u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "WhereClause::ExtractCmisFieldNames() - mismatched quotes. Throwing.");
						throw CreateException(CMISResourcesHelper.GetResourceString("CmisExtractFieldnameFailed"));
					}
					text3 = text3.Substring(0, num3 + 1);
				}
				else if (text3.StartsWith("\"", StringComparison.Ordinal))
				{
					int num4 = text3.IndexOf('"', 1);
					if (num4 == -1)
					{
						ULS.SendTraceTag(373410u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "WhereClause::ExtractCmisFieldNames() - mismatched double quotes. Throwing.");
						throw CreateException(CMISResourcesHelper.GetResourceString("CmisExtractFieldnameFailed"));
					}
					text3 = text3.Substring(0, num4 + 1);
				}
				text3 = StringHelper.TrimString(text3);
				list.Add(text3);
			}
			return list;
		}
	}

	public void ValidateQueryCaml(SPQuery query)
	{
		if (!string.IsNullOrEmpty(query.Query))
		{
			query.Query = ValidateWhereAndOrderByClauseCaml(query.Query);
			if (parentSQLParser.SQLOrderbyClause != null && parentSQLParser.SQLOrderbyClause.RootUnit != null)
			{
				string query2 = CoreServiceHelper.RemoveXmlElementName(query.Query, "Query");
				query.Query = query2;
			}
			ULS.SendTraceTag(373411u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Verbose, CMISResourcesHelper.GetResourceString("CmisValidatedCaml") + query.Query);
		}
	}

	private static int GetEndingParenthese(string statement, int leftParenthesePos)
	{
		InnerLogicErrorException.Assert(!string.IsNullOrEmpty(statement));
		InnerLogicErrorException.Assert(leftParenthesePos >= 0 && leftParenthesePos < statement.Length);
		InnerLogicErrorException.Assert(statement[leftParenthesePos] == '(');
		int num = 0;
		checked
		{
			for (int i = leftParenthesePos + 1; i < statement.Length; i++)
			{
				if (statement[i] == '(')
				{
					num++;
				}
				else if (statement[i] == ')')
				{
					if (num == 0)
					{
						return i;
					}
					num--;
				}
			}
			InnerLogicErrorException.Assert(false);
			return -1;
		}
	}

	internal static string TrimOutermostParenthese(string statement)
	{
		statement = statement.Trim();
		checked
		{
			if (statement[0] == '(')
			{
				int endingParenthese = GetEndingParenthese(statement, 0);
				if (endingParenthese == statement.Length - 1)
				{
					statement = statement.Substring(1);
					statement = statement.Substring(0, statement.Length - 1);
				}
			}
			return statement;
		}
	}

	internal static void CombineResult(Dictionary<int, SPListItem> previousResult, StateUnit.StateUnitLogic logicWithPrevious, Dictionary<int, SPListItem> thisResult)
	{
		if (logicWithPrevious == StateUnit.StateUnitLogic.And)
		{
			List<int> list = new List<int>();
			foreach (int key in thisResult.Keys)
			{
				if (!previousResult.ContainsKey(key))
				{
					list.Add(key);
				}
			}
			{
				foreach (int item in list)
				{
					thisResult.Remove(item);
				}
				return;
			}
		}
		SQLParserCodeBugException.Assert(logicWithPrevious == StateUnit.StateUnitLogic.Or);
		foreach (int key2 in previousResult.Keys)
		{
			if (!thisResult.ContainsKey(key2))
			{
				thisResult.Add(key2, previousResult[key2]);
			}
		}
	}

	public SPListItem[] Execute()
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected O, but got Unknown
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Expected O, but got Unknown
		if (base.RootUnit == null)
		{
			string caml = ((FromStateUnit)parentSQLParser.SQLFromClause.RootUnit).Caml;
			string text = "<where>" + caml + "</where>";
			if (parentSQLParser.SQLOrderbyClause.RootUnit != null)
			{
				text = "<query>" + text + parentSQLParser.SQLOrderbyClause.Caml + "</query>";
			}
			SPQuery val = new SPQuery();
			val.ViewAttributes = "Scope='RecursiveAll'";
			val.Query = text;
			ValidateQueryCaml(val);
			SPListItemCollection items = parentSQLParser.targetList.GetItems(val);
			return ((IEnumerable)items).Cast<SPListItem>().ToArray();
		}
		Dictionary<int, SPListItem> thisResult = new Dictionary<int, SPListItem>();
		((WhereStateUnit)base.RootUnit).Execute(null, paramPreviousCamlSpecified: false, null, paramPreviousResultSpecified: false, StateUnit.StateUnitLogic.NotSet, out var thisCaml, out var thisCamlSpecified, out thisResult, out var thisResultSpecified);
		SQLParserCodeBugException.Assert(!thisCamlSpecified || !thisResultSpecified);
		if (thisResultSpecified)
		{
			List<SPListItem> list = new List<SPListItem>();
			foreach (SPListItem value in thisResult.Values)
			{
				if (parentSQLParser.SQLFromClause.IsItemConformToFromClause(value))
				{
					list.Add(value);
				}
			}
			if (parentSQLParser.SQLOrderbyClause.RootUnit != null)
			{
				return parentSQLParser.SQLOrderbyClause.SortOrder(list.ToArray(), ((OrderbyStateUnit)parentSQLParser.SQLOrderbyClause.RootUnit).IsAscending);
			}
			return list.ToArray();
		}
		SQLParserCodeBugException.Assert(thisCamlSpecified);
		string query = string.Format(CultureInfo.InvariantCulture, "<where><and>{0}{1}</and></where>", new object[2]
		{
			thisCaml,
			parentSQLParser.SQLFromClause.Caml
		});
		SPQuery val2 = new SPQuery();
		val2.Query = query;
		val2.ViewAttributes = "Scope='RecursiveAll'";
		ValidateQueryCaml(val2);
		SPListItemCollection items2 = parentSQLParser.targetList.GetItems(val2);
		SPListItem[] array = ((IEnumerable)items2).Cast<SPListItem>().ToArray();
		if (parentSQLParser.SQLOrderbyClause.RootUnit != null)
		{
			return parentSQLParser.SQLOrderbyClause.SortOrder(array.ToArray(), ((OrderbyStateUnit)parentSQLParser.SQLOrderbyClause.RootUnit).IsAscending);
		}
		return array;
	}

	protected override StateUnit ExtractStateUnit()
	{
		string text = NormalizeQuotaAndPredicate(SqlSentenceStatement);
		if (text.EndsWith(" where", StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(373440u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "WhereClause::ExtractStateUnit() - Where clause is missing. Throwing.");
			throw CreateException(CMISResourcesHelper.GetResourceString("CmisWhereClauseIsNull"));
		}
		int num = text.IndexOf(" where ", StringComparison.OrdinalIgnoreCase);
		if (num == -1)
		{
			return null;
		}
		string text2 = text.Substring(checked(num + " where ".Length));
		int num2 = text2.IndexOf(" order by ", StringComparison.OrdinalIgnoreCase);
		if (num2 != -1)
		{
			text2 = text2.Substring(0, num2);
		}
		text2 = text2.Replace("<=*", "<=").Replace(">=*", ">=").Replace("<*", "<")
			.Replace(">*", ">");
		text2 = TrimOutermostParenthese(text2);
		WhereStateUnit whereStateUnit = new WhereStateUnit(this, text2, null, null);
		whereStateUnit.CheckSyntax();
		WhereStateUnit whereStateUnit2 = whereStateUnit;
		while (whereStateUnit2.PreviousSibbling != null)
		{
			whereStateUnit2 = (WhereStateUnit)whereStateUnit2.PreviousSibbling;
		}
		base.RootUnit = whereStateUnit2;
		return base.RootUnit;
	}
}
