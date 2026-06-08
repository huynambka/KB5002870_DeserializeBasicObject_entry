using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.CMIS.Data;
using Microsoft.SharePoint.CMIS.Data.Exception;

namespace Microsoft.SharePoint.CMIS.Core;

internal class OrderbyClause : ClauseBase
{
	private string camlField;

	public string Caml
	{
		get
		{
			if (base.RootUnit == null)
			{
				return null;
			}
			if (camlField == null)
			{
				StringBuilder stringBuilder = new StringBuilder();
				string format = "<FieldRef Name='{0}' Ascending='{1}' />";
				for (StateUnit stateUnit = base.RootUnit; stateUnit != null; stateUnit = stateUnit.nextSibbling)
				{
					string value = string.Format(CultureInfo.CurrentCulture, format, new object[2] { stateUnit.Key, stateUnit.Value });
					stringBuilder.AppendLine(value);
				}
				camlField = "<OrderBy>" + stringBuilder.ToString() + "</OrderBy>";
				ULS.SendTraceTag(373443u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Verbose, CMISResourcesHelper.GetResourceString("CmisOrderbyCamlIs") + camlField);
			}
			return camlField;
		}
	}

	public OrderbyClause(string clause, SQLParser sqlParser)
		: base(clause, sqlParser)
	{
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("Orderby Clause: ");
		stringBuilder.Append(base.ToString());
		return stringBuilder.ToString();
	}

	public override Exception CreateException(string message)
	{
		string message2 = CMISResourcesHelper.GetResourceString("ExceptionIsThrownInOrderbyClause") + message;
		return new OrderbyClauseSyntaxException(message2);
	}

	internal SPListItem[] SortOrder(Dictionary<int, SPListItem> dict, bool ascending)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		if (base.RootUnit.nextSibbling != null)
		{
			ULS.SendTraceTag(373441u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "OrderByClause::SortOrder() - cannot order by multiple columns. Throwing.");
			throw new InvalidArgumentException("statement/orderby", CMISResourcesHelper.GetResourceString("CmisCannotOrderbyMultiColumn"));
		}
		return SortOrder(dict.Values.ToArray(), ascending);
	}

	internal SPListItem[] SortOrder(SPListItem[] items, bool ascending)
	{
		if (base.RootUnit.nextSibbling != null)
		{
			ULS.SendTraceTag(373442u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "OrderbyClause::SortOrder() - cannot order by multiple columns. Throwing.");
			throw CreateException(CMISResourcesHelper.GetResourceString("CmisCannotOrderbyMultiColumn"));
		}
		string key = base.RootUnit.Key;
		SortedDictionary<string, SPListItem> sortedDictionary = new SortedDictionary<string, SPListItem>();
		foreach (SPListItem val in items)
		{
			CmisPropertyContainer cmisPropertyContainer = new CmisPropertyContainer(val);
			ICmisPropertyReadable cmisPropertyReadable = cmisPropertyContainer.GetCmisPropertyReadable(key);
			cmisPropertyReadable.TargetListItemVersion = val.Versions[0];
			object[] value = cmisPropertyReadable.GetValue();
			SQLParserCodeBugException.Assert(value.Length > 0);
			string text = value[0].ToString();
			if (sortedDictionary.ContainsKey(text))
			{
				text += ClauseBase.GetRandomKey();
			}
			sortedDictionary.Add(text, val);
		}
		List<SPListItem> list = new List<SPListItem>();
		checked
		{
			if (ascending)
			{
				for (int j = 0; j < sortedDictionary.Count; j++)
				{
					string key2 = sortedDictionary.Keys.ElementAt(j);
					list.Add(sortedDictionary[key2]);
				}
			}
			else
			{
				for (int num = sortedDictionary.Count - 1; num >= 0; num--)
				{
					string key3 = sortedDictionary.Keys.ElementAt(num);
					list.Add(sortedDictionary[key3]);
				}
			}
			return list.ToArray();
		}
	}

	public override void CheckSyntax()
	{
		base.CheckSyntax();
		if (parentSQLParser.SQLFromClause == null)
		{
			return;
		}
		HashSet<string> hashSet = new HashSet<string>();
		StateUnit stateUnit = parentSQLParser.SQLFromClause.RootUnit;
		while (stateUnit != null)
		{
			string tableAlias = ((FromStateUnit)stateUnit).TableAlias;
			if (string.IsNullOrEmpty(tableAlias))
			{
				stateUnit = stateUnit.nextSibbling;
				continue;
			}
			hashSet.Add(tableAlias.ToUpperInvariant());
			stateUnit = stateUnit.nextSibbling;
		}
		for (StateUnit stateUnit2 = base.RootUnit; stateUnit2 != null; stateUnit2 = stateUnit2.nextSibbling)
		{
			string tableQualifier = ((OrderbyStateUnit)stateUnit2).TableQualifier;
			if (!string.IsNullOrEmpty(tableQualifier) && !hashSet.Contains(tableQualifier.ToUpperInvariant()))
			{
				ULS.SendTraceTag(2623248u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "SelectClause::CheckSyntax() - Qualifier not valid. Throwing.");
				throw CreateException(CMISResourcesHelper.GetResourceString("CmisSelectStateQualifierNotValid"));
			}
		}
	}

	protected override StateUnit ExtractStateUnit()
	{
		string text = NormalizeQuotaAndPredicate(SqlSentenceStatement);
		if (text.EndsWith(" order by", StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(373444u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "OrderbyClause::ExtractStateUnit() - normalized statement ends with 'order by'. Throwing.");
			throw CreateException(CMISResourcesHelper.GetResourceString("CmisOrderbyError"));
		}
		int num = text.IndexOf(" order by ", StringComparison.OrdinalIgnoreCase);
		if (num == -1)
		{
			return null;
		}
		checked
		{
			string text2 = text.Substring(num + " order by ".Length);
			string[] array = text2.Split(',');
			if (array.Length < 1)
			{
				ULS.SendTraceTag(373445u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "OrderbyClause::ExtractStateUnit() - order by column not specified. Throwing.");
				throw new OrderbyClauseSyntaxException(CMISResourcesHelper.GetResourceString("CmisThereIsNoOrderbyColumn"));
			}
			StateUnit stateUnit = new OrderbyStateUnit(this);
			stateUnit.Key = array[0];
			stateUnit.CheckSyntax();
			base.RootUnit = stateUnit;
			for (int i = 1; i < array.Length; i++)
			{
				string key = NormalizeQuota(array[i]);
				StateUnit stateUnit2 = new OrderbyStateUnit(this);
				stateUnit2.Key = key;
				stateUnit.nextSibbling = stateUnit2;
				stateUnit.CheckSyntax();
				stateUnit = stateUnit.nextSibbling;
			}
			return base.RootUnit;
		}
	}
}
