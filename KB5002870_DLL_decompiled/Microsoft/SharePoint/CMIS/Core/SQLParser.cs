using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.CMIS.Data;
using Microsoft.SharePoint.CMIS.Data.Exception;

namespace Microsoft.SharePoint.CMIS.Core;

public sealed class SQLParser : CoreServiceBase
{
	public Dictionary<cmisObjectType, SPListItem> helperDict;

	private string targetListURLField;

	internal Dictionary<string, string> normalizeDictionary = new Dictionary<string, string>();

	internal Dictionary<int, decimal> scoreDictionary = new Dictionary<int, decimal>();

	private SelectClause sqlSelectClauseField;

	private FromClause sqlFromClauseField;

	private WhereClause sqlWhereClauseField;

	private OrderbyClause sqlOrderByClauseField;

	internal bool isFullTextQuery;

	internal int maxItems;

	internal int skipCount;

	internal SPList targetList;

	public string TargetListURL
	{
		get
		{
			if (targetList == null)
			{
				return null;
			}
			if (!string.IsNullOrEmpty(targetListURLField))
			{
				return targetListURLField;
			}
			string url = targetList.ParentWeb.Url;
			string defaultViewUrl = targetList.DefaultViewUrl;
			int num = defaultViewUrl.IndexOf(targetList.Title, StringComparison.OrdinalIgnoreCase);
			if (num == -1)
			{
				ULS.SendTraceTag(373452u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, CMISResourcesHelper.GetResourceString("CmisCannotGetTargetListURL"));
				return url;
			}
			string text = defaultViewUrl.Substring(0, num).Trim('/') + "/" + targetList.Title;
			targetListURLField = CoreServiceHelper.GetHostURL(url).TrimEnd('/') + "/" + text.Trim('/');
			return targetListURLField;
		}
	}

	internal SelectClause SQLSelectClause
	{
		get
		{
			SQLParserCodeBugException.Assert(sqlSelectClauseField != null);
			return sqlSelectClauseField;
		}
	}

	internal FromClause SQLFromClause => sqlFromClauseField;

	internal WhereClause SQLWhereClause
	{
		get
		{
			SQLParserCodeBugException.Assert(sqlWhereClauseField != null);
			return sqlWhereClauseField;
		}
	}

	internal OrderbyClause SQLOrderbyClause
	{
		get
		{
			SQLParserCodeBugException.Assert(sqlOrderByClauseField != null);
			return sqlOrderByClauseField;
		}
	}

	public SQLParser(SPList list, string state, int? maxItems, int? skipCount)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		helperDict = new Dictionary<cmisObjectType, SPListItem>();
		if (list == null)
		{
			ULS.SendTraceTag(373446u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "SQLPArser::SQLParser() - list is null. Throwing.");
			throw new InvalidArgumentException("repositoryId", CMISResourcesHelper.GetResourceString("CmisParameterIsNull"));
		}
		if (string.IsNullOrEmpty(state))
		{
			ULS.SendTraceTag(373447u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "SQLParser::SQLParser() - state is null or empty. Throwing.");
			throw new InvalidArgumentException("statement", CMISResourcesHelper.GetResourceString("CmisParameterIsNull"));
		}
		state = state.Replace('\'', '"');
		state = state.ToLowerInvariant();
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		string text = ClauseBase.TryNormalizeQuotaAndPredicateAndParenthese(state, dictionary);
		string text2 = text.ToLowerInvariant();
		if (text2.ToLowerInvariant().Contains(" group by "))
		{
			ULS.SendTraceTag(373448u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "SQLParser::SQLParser() - normalized statement contains 'group by'. Throwing.");
			throw new ArgumentException(CMISResourcesHelper.GetResourceString("CmisGroupByIsNotSupported"));
		}
		if (text2.ToLowerInvariant().Contains(" join "))
		{
			ULS.SendTraceTag(373449u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "SQLParser::SQLParser() - normalized statement contains 'join'. Throwing.");
			throw new ArgumentException(CMISResourcesHelper.GetResourceString("CmisJoinIsNotSupported"));
		}
		int num = 0;
		int num2 = 0;
		checked
		{
			foreach (string key in dictionary.Keys)
			{
				if (dictionary[key].ToLowerInvariant().Trim() == "score")
				{
					num++;
				}
				else if (dictionary[key].ToLowerInvariant().Trim() == "contains")
				{
					num2++;
				}
			}
			if (num2 > 1)
			{
				ULS.SendTraceTag(373450u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "SQLParser::SQLParser() - multiple contains are not supported. Throwing.");
				throw new InvalidArgumentException("statement", CMISResourcesHelper.GetResourceString("CmisMultipleContainsIsNotSupported"));
			}
			switch (num2)
			{
			case 1:
				isFullTextQuery = true;
				break;
			case 0:
				if (num > 0)
				{
					ULS.SendTraceTag(373451u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "SQLParser::SQLParser() - 'score' is specified when 'contains' is not.  Throwing.");
					throw new InvalidArgumentException("statement", CMISResourcesHelper.GetResourceString("CmisScoreError"));
				}
				break;
			}
			targetList = list;
			this.maxItems = CoreServiceBase.GetInteger(maxItems, CMISParameterInteger.MaxItems);
			if (isFullTextQuery && this.maxItems > 100)
			{
				ULS.SendTraceTag(2220804u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "SQLParser::SQLParser() - 'maxItems' has a value that is too large. Throwing.");
				throw new InvalidArgumentException("maxItems", CMISResourcesHelper.GetResourceString("CmisMaxItemsTooLarge") + 100.ToString(CultureInfo.CurrentCulture));
			}
			if (this.maxItems == -1)
			{
				this.maxItems = (isFullTextQuery ? 100 : 2000);
			}
			this.skipCount = CoreServiceBase.GetInteger(skipCount, CMISParameterInteger.SkipCount);
			sqlSelectClauseField = new SelectClause(state, this);
			sqlFromClauseField = new FromClause(state, this);
			sqlWhereClauseField = new WhereClause(state, this);
			sqlOrderByClauseField = new OrderbyClause(state, this);
			CheckSyntax();
		}
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (SQLSelectClause != null)
		{
			stringBuilder.Append(SQLSelectClause.ToString());
		}
		if (SQLFromClause != null)
		{
			stringBuilder.Append(SQLFromClause.ToString());
		}
		if (SQLWhereClause != null)
		{
			stringBuilder.Append(SQLWhereClause.ToString());
		}
		if (SQLOrderbyClause != null)
		{
			stringBuilder.Append(SQLOrderbyClause.ToString());
		}
		return stringBuilder.ToString();
	}

	internal static string UnescapeDataString(string data)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		string text = null;
		try
		{
			return Uri.UnescapeDataString(data);
		}
		catch (UriFormatException ex)
		{
			ULS.SendTraceTag(373453u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "Caught Exception:'{0}'.", ex.ToString());
			throw new InvalidArgumentException("statement", CMISResourcesHelper.GetResourceString("CmisNotSupportLike"));
		}
	}

	internal static bool IsPredicateKeyword(string word)
	{
		if (string.IsNullOrEmpty(word))
		{
			return false;
		}
		if (string.Equals(word.Trim(), "contains", StringComparison.OrdinalIgnoreCase) || string.Equals(word.Trim(), "in_folder", StringComparison.OrdinalIgnoreCase) || string.Equals(word.Trim(), "in_tree", StringComparison.OrdinalIgnoreCase) || string.Equals(word.Trim(), "score", StringComparison.OrdinalIgnoreCase) || string.Equals(word.Trim(), "any", StringComparison.OrdinalIgnoreCase) || string.Equals(word.Trim(), "in", StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		return false;
	}

	public void CheckSyntax()
	{
		SQLSelectClause.CheckSyntax();
		SQLFromClause.CheckSyntax();
		SQLWhereClause.CheckSyntax();
		SQLOrderbyClause.CheckSyntax();
	}

	public cmisObjectType[] Execute(SPWeb web, bool? searchAllVersions, enumIncludeRelationships? includeRelationship, string renditionFilter, bool? includeAllowableActions, out bool hasMoreItems)
	{
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Expected O, but got Unknown
		hasMoreItems = false;
		CoreServiceHelper.CheckSearchAllVersions(searchAllVersions);
		CoreServiceHelper.CheckIncludeRelationships(includeRelationship);
		CoreServiceHelper.CheckRenditionFilter(renditionFilter);
		bool includeAllowableAction = CoreServiceBase.GetBool(includeAllowableActions, CMISParameterBool.IncludeAllowableActions);
		CheckSyntax();
		List<cmisObjectType> list = new List<cmisObjectType>();
		if (targetList.ItemCount == 0)
		{
			return list.ToArray();
		}
		StringBuilder stringBuilder = new StringBuilder();
		StateUnit stateUnit = SQLSelectClause.RootUnit;
		bool flag = false;
		while (stateUnit != null)
		{
			stringBuilder.Append(stateUnit.Key + ',');
			if (string.Equals(stateUnit.Key, enumPropertiesDocument.objectId.ToString(), StringComparison.OrdinalIgnoreCase))
			{
				flag = true;
			}
			stateUnit = stateUnit.nextSibbling;
		}
		string text = stringBuilder.ToString().TrimEnd(',');
		bool flag2 = false;
		if (SQLSelectClause.HasScorePredicate)
		{
			if (string.IsNullOrEmpty(text))
			{
				flag2 = true;
				text = enumPropertiesDocument.objectId.ToString();
			}
			else if (!flag)
			{
				flag2 = true;
				text = text + ',' + enumPropertiesDocument.objectId.ToString();
			}
		}
		SPListItem[] array = SQLWhereClause.Execute();
		if (array == null)
		{
			ULS.SendTraceTag(373454u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "SQLParser::Execute() - collection is null. Throwing.");
			throw new InvalidArgumentException("statement", (string)null);
		}
		int num = (isFullTextQuery ? skipCount : 0);
		SPListItem[] array2 = array;
		checked
		{
			foreach (SPListItem val in array2)
			{
				if (num < skipCount)
				{
					num++;
					continue;
				}
				bool includeACL = CoreServiceBase.GetBool(null, CMISParameterBool.IncludeACL);
				SPListItemVersion val2 = null;
				SPFolder val3 = null;
				if (val.File != null)
				{
					val2 = val.Versions[0];
				}
				else if (val.Folder != null)
				{
					val3 = val.Folder;
				}
				cmisObjectType val4 = CoreServiceHelper.WrapSPListItemIntoCMISObjectType(web, val2, val2 != null, val3, val3 != null, text, includeAllowableAction, includeACL);
				if (SQLSelectClause.HasScorePredicate)
				{
					cmisProperty cmisPropertyByQueryName = CoreServiceHelper.GetCmisPropertyByQueryName(val4.properties, enumPropertiesDocument.objectId.ToString());
					cmisPropertyId val5 = (cmisPropertyId)(object)((cmisPropertyByQueryName is cmisPropertyId) ? cmisPropertyByQueryName : null);
					InnerLogicErrorException.Assert(val5 != null && val5.value != null && val5.value.Length == 1);
					int key = int.Parse(val5.value[0].Split('-')[0], CultureInfo.InvariantCulture);
					decimal num2 = scoreDictionary[key];
					cmisPropertyDecimal val6 = new cmisPropertyDecimal();
					string text2 = (((cmisProperty)val6).displayName = "SEARCH_SCORE");
					string text4 = (((cmisProperty)val6).queryName = text2);
					string propertyDefinitionId = (((cmisProperty)val6).localName = text4);
					((cmisProperty)val6).propertyDefinitionId = propertyDefinitionId;
					val6.value = new decimal[1] { num2 };
					List<cmisProperty> list2 = new List<cmisProperty>();
					list2.AddRange(val4.properties.Items);
					list2.Add((cmisProperty)(object)val6);
					val4.properties.Items = list2.ToArray();
				}
				if (flag2)
				{
					cmisPropertiesType properties = val4.properties;
					CoreServiceHelper.RemoveCmisPropertyItem(ref properties, enumPropertiesDocument.objectId.ToString());
				}
				list.Add(val4);
				if (list.Count == maxItems + 1)
				{
					list.RemoveAt(list.Count - 1);
					hasMoreItems = true;
					break;
				}
				helperDict.Add(val4, val);
			}
			return list.ToArray();
		}
	}
}
