using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;
using System.Globalization;
using System.Text;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Search.Extended.Query.Result;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.Query.Gateway;

internal class FastResultExtractor
{
	internal const string TITLE_FIELD = "title";

	internal const string DATATABLE_ITEMS = "Items";

	internal const string URL_FIELD = "url";

	internal const string ENCODEDURL_FIELD = "urlEncoded";

	internal const string BODY_FIELD = "body";

	internal const string HITHIGHLIGHTED_PROPERTIES_FIELD = "hithighlightedproperties";

	internal const string HITHIGHLIGHTED_SUMMARY_FIELD = "hithighlightedsummary";

	internal const string HHTITLE_ELEMENT = "<HHTitle>{0}</HHTitle>";

	internal const string HHURL_ELEMENT = "<HHUrl>{0}</HHUrl>";

	internal const string IS_DOCUMENT = "isdocument";

	internal const string CONTENTCLASS = "contentclass";

	internal const string SEARCH_SUGGESTION_TABLE = "SearchSuggestionsData";

	internal const string REFINER_NAME = "RefinerName";

	internal const string REFINEMENT_NAME = "RefinementName";

	internal const string REFINEMENT_VALUE = "RefinementValue";

	internal const string REFINEMENT_TOKEN = "RefinementToken";

	internal const string REFINEMENT_COUNT = "RefinementCount";

	internal const string SUGGESTION_ACTION = "Action";

	internal const string SUGGESTION_CUSTOM = "Custom";

	internal const string SUGGESTION_MESSAGE = "Message";

	internal const string SUGGESTION_MESSAGE_ID = "MessageId";

	internal const string SUGGESTION_NAME = "Name";

	internal const string SUGGESTION_QUERY = "Query";

	internal const string DESCRIPTION = "Description";

	internal const string KEYWORD = "Keyword";

	internal const string NAME = "Name";

	internal const string TEASER = "Teaser";

	internal const string TEASER_CONTENT_TYPE = "TeaserContentType";

	internal const string URI = "Uri";

	internal const string POSITION = "Position";

	internal const string KEYWORD_DEFINITION = "Definition";

	internal const string KEYWORD_TERM = "Term";

	internal const string KEYWORD_SYNONYMS = "Synonym";

	internal const string DID_YOU_MEAN_SUGGESTIONS = "SUGGESTIONS";

	internal const string DID_YOU_MEAN_MODIFICATIONS = "MODIFICATIONS";

	internal Hashtable FSToMSSMapping;

	internal FastResultExtractor(Hashtable mappings)
	{
		FSToMSSMapping = mappings;
	}

	internal SearchResult ExtractResults(IQueryResult queryResult, SearchRequest searchRequest, bool excludeBodyProperty)
	{
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		if (queryResult == null)
		{
			throw new ArgumentNullException("queryResult");
		}
		if (searchRequest == null)
		{
			throw new ArgumentNullException("searchRequest");
		}
		int num = searchRequest.Offset + 1;
		int val = searchRequest.Offset + searchRequest.Hits;
		val = Math.Min(val, queryResult.DocCount);
		SearchResult searchResult = new SearchResult();
		searchResult.DocCount = queryResult.DocCount;
		searchResult.Hits = queryResult.Hits;
		searchResult.MaxRank = queryResult.MaxRank;
		searchResult.TimeUsed = queryResult.TimeUsed;
		searchResult.TimeToSearch = queryResult.TimeUsedAsString;
		searchResult.ItemsAsDataTable = ExtractItemsAsDataTable(queryResult, num, val, searchRequest.UrlZone, searchRequest.AlternateAccessMapProperties, searchRequest.SelectProperties, excludeBodyProperty);
		searchResult.RefinersAsDataTable = ExtractRefinementInformationAsDataTable(queryResult, searchRequest, out var maxHitsUsed, searchRequest.UrlZone, searchRequest.AlternateAccessMapProperties);
		searchResult.BestBetsAsDataTable = ExtractBestBetsAsDataTable(queryResult.BestBets);
		searchResult.VisualBestBetsAsDataTable = ExtractVisualBestBetsAsDataTable(queryResult.FeaturedContent);
		searchResult.DocCountIncludingDuplicates = Math.Max(searchResult.DocCount, maxHitsUsed);
		searchResult.SuggestionsAsDataTable = ExtractDidYouMeanData(queryResult, "SUGGESTIONS", queryResult.HasBeenResubmitted());
		searchResult.ModificationsAsDataTable = ExtractDidYouMeanData(queryResult, "MODIFICATIONS", queryResult.HasBeenResubmitted());
		searchResult.KeywordDefinitionAsDataTable = ExtractKeywordDefinition(queryResult);
		return searchResult;
	}

	internal DataTable ExtractItemsAsDataTable(IQueryResult result, int from, int to, SPUrlZone urlZone, StringCollection alternateAccessMapProperties, StringCollection selectProperties, bool excludeBodyProperty)
	{
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		DataTable dataTable = new DataTable("Items");
		dataTable.Locale = CultureInfo.InvariantCulture;
		if (NoDocumentSummariesAvailable(result.DocCount, from, to))
		{
			if (selectProperties != null && selectProperties.Count > 0)
			{
				StringEnumerator enumerator = selectProperties.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						string current = enumerator.Current;
						DataColumn dataColumn = new DataColumn();
						dataColumn.DataType = Type.GetType("System.String");
						dataColumn.ColumnName = current;
						dataColumn.ReadOnly = true;
						dataColumn.Unique = false;
						DataColumn dataColumn2 = dataColumn;
						if (!excludeBodyProperty || !"body".ToUpperInvariant().Equals(dataColumn2.ColumnName.ToUpperInvariant()))
						{
							dataTable.Columns.Add(dataColumn2);
						}
					}
				}
				finally
				{
					if (enumerator is IDisposable disposable)
					{
						disposable.Dispose();
					}
				}
			}
			else
			{
				DataColumn dataColumn3 = new DataColumn();
				dataColumn3.DataType = Type.GetType("System.String");
				dataColumn3.ColumnName = "Title";
				dataColumn3.ReadOnly = true;
				dataColumn3.Unique = false;
				DataColumn column = dataColumn3;
				dataTable.Columns.Add(column);
			}
			return dataTable;
		}
		InitializeItemsDataTable(result.GetDocument(to), dataTable, selectProperties, excludeBodyProperty);
		for (int i = from; i <= to; i++)
		{
			IDocumentSummary document = result.GetDocument(i);
			DataRow dataRow = dataTable.NewRow();
			string hhUrl = string.Empty;
			string hhTitle = string.Empty;
			string hhSummary = string.Empty;
			for (int j = 0; j < document.FieldCount(); j++)
			{
				IDocumentSummaryField summaryField = document.GetSummaryField(j);
				if (!dataTable.Columns.Contains(summaryField.Name))
				{
					bool flag = true;
					if ("body".ToUpperInvariant().Equals(summaryField.Name.ToUpperInvariant()))
					{
						hhSummary = summaryField.StringValue;
						if (excludeBodyProperty)
						{
							flag = false;
						}
					}
					if (flag)
					{
						ULS.SendTraceTag(1684814186u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "FastResultExtractor::ExtractItemsAsDataTable--SummaryField {0} not found in initialized DataTable", summaryField.Name);
					}
					continue;
				}
				string text = summaryField.StringValue;
				if (alternateAccessMapProperties != null && (int)urlZone != 0 && AAMUtil.InAlternateAccessMapProperties(summaryField.Name, alternateAccessMapProperties))
				{
					text = AAMUtil.GetAlternateMappedValue(text, urlZone);
					ULS.SendTraceTag(1701329206u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "FastResultExtractor::ExtractItemsAsDataTable: AAM updated property {0} from '{1}' to '{2}'", "<PII summaryField.Name>", "<PII summaryField.StringValue>", "<PII str>");
				}
				if (FSToMSSMapping != null && InFSToMSSMapping(summaryField.Name))
				{
					string value = text;
					string fSToMSSMappingValue = GetFSToMSSMappingValue(summaryField.Name);
					if (InSelectProperties(fSToMSSMappingValue, selectProperties))
					{
						if (dataTable.Columns.Contains(fSToMSSMappingValue))
						{
							dataRow[fSToMSSMappingValue] = value;
						}
						else
						{
							ULS.SendTraceTag(1684814187u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "FastResultExtractor::ExtractItemsAsDataTable--Mapped field {0} not found in initialized DataTable", fSToMSSMappingValue);
						}
					}
					if (InSelectProperties(summaryField.Name, selectProperties))
					{
						if (dataTable.Columns.Contains(summaryField.Name))
						{
							AddPropertyToDataTable(summaryField, text, dataRow, ref hhTitle, ref hhUrl, ref hhSummary);
						}
						else
						{
							ULS.SendTraceTag(1718380080u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "FastResultExtractor::ExtractItemsAsDataTable--Field {0} not found in initialized DataTable", fSToMSSMappingValue);
						}
					}
				}
				if (FSToMSSMapping == null || !InFSToMSSMapping(summaryField.Name))
				{
					AddPropertyToDataTable(summaryField, text, dataRow, ref hhTitle, ref hhUrl, ref hhSummary);
				}
			}
			AddHighlightedProperties(dataTable, dataRow, hhTitle, hhUrl);
			AddHighlightedSummary(dataTable, dataRow, hhSummary);
			dataTable.Rows.Add(dataRow);
		}
		return dataTable;
	}

	private static bool NoDocumentSummariesAvailable(int docCount, int from, int to)
	{
		if (docCount != 0)
		{
			return from > to;
		}
		return true;
	}

	private static void AddPropertyToDataTable(IDocumentSummaryField summaryField, string str, DataRow row, ref string hhTitle, ref string hhUrl, ref string hhSummary)
	{
		if ("isdocument".ToUpperInvariant().Equals(summaryField.Name.ToUpperInvariant()))
		{
			row[summaryField.Name] = !bool.TryParse(str, out var result) || result;
		}
		else if ("body".ToUpperInvariant().Equals(summaryField.Name.ToUpperInvariant()))
		{
			hhSummary = str;
			row[summaryField.Name] = StripHighlightingTags(str);
		}
		else if ("title".ToUpperInvariant().Equals(summaryField.Name.ToUpperInvariant()))
		{
			hhTitle = str;
			row[summaryField.Name] = StripHighlightingTags(str);
		}
		else if ("url".ToUpperInvariant().Equals(summaryField.Name.ToUpperInvariant()))
		{
			hhUrl = SPHttpUtility.HtmlEncode(str);
			row[summaryField.Name] = StripHighlightingTags(str);
		}
		else
		{
			row[summaryField.Name] = str;
		}
	}

	internal static void AddHighlightedProperties(DataTable table, DataRow row, string hhTitle, string hhUrl)
	{
		if (table.Columns.Contains("hithighlightedproperties"))
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "<HHTitle>{0}</HHTitle>", new object[1] { hhTitle }));
			stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "<HHUrl>{0}</HHUrl>", new object[1] { hhUrl }));
			row["hithighlightedproperties"] = stringBuilder.ToString();
		}
	}

	private static void AddHighlightedSummary(DataTable table, DataRow row, string hhSummary)
	{
		if (table.Columns.Contains("hithighlightedsummary"))
		{
			row["hithighlightedsummary"] = hhSummary;
		}
	}

	internal static bool InSelectProperties(string property, StringCollection selectProperties)
	{
		if (property == null)
		{
			return false;
		}
		bool flag = false;
		if (selectProperties == null || selectProperties.Count == 0)
		{
			flag = true;
		}
		else
		{
			StringEnumerator enumerator = selectProperties.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					string current = enumerator.Current;
					if (current.ToUpperInvariant().Equals(property.ToUpperInvariant()))
					{
						flag = true;
					}
				}
			}
			finally
			{
				if (enumerator is IDisposable disposable)
				{
					disposable.Dispose();
				}
			}
		}
		ULS.SendTraceTag(1702130740u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "FastResultExtractor::InSelectProperties--Property {0} is in selectproperties: {1}", property, flag);
		return flag;
	}

	internal static DataTable ExtractVisualBestBetsAsDataTable(IEnumerable<IFeaturedContent> featuredContent)
	{
		DataTable dataTable = InitializeBestBetDataTable("VisualBestBetsContentData");
		if (featuredContent != null)
		{
			foreach (IFeaturedContent item in featuredContent)
			{
				DataRow dataRow = dataTable.NewRow();
				dataRow["Name"] = item.Name;
				dataRow["Description"] = item.Description;
				dataRow["Keyword"] = item.Keyword;
				dataRow["Teaser"] = item.Teaser;
				dataRow["TeaserContentType"] = item.TeaserContentType;
				dataRow["Uri"] = item.Uri;
				dataRow["Position"] = item.Position;
				dataTable.Rows.Add(dataRow);
			}
		}
		return dataTable;
	}

	internal static DataTable ExtractBestBetsAsDataTable(IEnumerable<IBestBet> bestBets)
	{
		DataTable dataTable = InitializeBestBetDataTable("BestBetsContentData");
		if (bestBets != null)
		{
			foreach (IBestBet bestBet in bestBets)
			{
				DataRow dataRow = dataTable.NewRow();
				dataRow["Name"] = bestBet.Name;
				dataRow["Description"] = bestBet.Description;
				dataRow["Keyword"] = bestBet.Keyword;
				dataRow["Teaser"] = bestBet.Teaser;
				dataRow["TeaserContentType"] = bestBet.TeaserContentType;
				dataRow["Uri"] = HttpUtility.UrlDecode(bestBet.Uri);
				dataRow["Position"] = bestBet.Position;
				dataTable.Rows.Add(dataRow);
			}
		}
		return dataTable;
	}

	internal static DataTable ExtractRefinementInformationAsDataTable(IQueryResult result, SearchRequest searchRequest, out int maxHitsUsed, SPUrlZone urlZone, StringCollection alternateAccessMapProperties)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Expected O, but got Unknown
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		maxHitsUsed = 0;
		DataTable dataTable = InitializeRefinementDataTable();
		IDictionary<string, IList<RefinementInterval>> customRefinementIntervals = searchRequest.CustomRefinementIntervals;
		foreach (INavigator item in result.Navigators())
		{
			INavigator val = item;
			if (maxHitsUsed < val.HitsUsed)
			{
				maxHitsUsed = val.HitsUsed;
			}
			if (customRefinementIntervals.ContainsKey(val.Name))
			{
				AddMappedRefinementsToDataTable(dataTable, val, customRefinementIntervals, urlZone, alternateAccessMapProperties);
				continue;
			}
			foreach (IModifier item2 in val.Modifiers())
			{
				IModifier val2 = item2;
				IRefinement refinement = val2.Refinement;
				AddRefinementToDataTable(dataTable, val.DisplayName, refinement.Name, refinement.Value, refinement.Token, val2.Count, urlZone, alternateAccessMapProperties);
			}
		}
		return dataTable;
	}

	private static void AddMappedRefinementsToDataTable(DataTable dataTable, INavigator nav, IDictionary<string, IList<RefinementInterval>> refinementIntervals, SPUrlZone urlZone, StringCollection alternateAccessMapProperties)
	{
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		IList<RefinementInterval> list = refinementIntervals[nav.Name];
		if (list == null || list.Count == 0)
		{
			return;
		}
		IModifier[] array = (IModifier[])(object)new IModifier[nav.Modifiers().Count];
		nav.Modifiers().CopyTo(array, 0);
		IList<RefinementInterval> backendRefinements = RefinementUtil.ExtractRefinementIntervals(array);
		foreach (RefinementInterval item in list)
		{
			IList<int> list2 = RefinementUtil.FindSubRefinements(backendRefinements, item);
			if (list2.Count > 1)
			{
				IModifier val = array[list2[0]];
				IModifier[] array2 = (IModifier[])(object)new IModifier[list2.Count - 1];
				int num = val.Count;
				for (int i = 1; i < list2.Count; i++)
				{
					array2[i - 1] = array[list2[i]];
					num += array2[i - 1].Count;
				}
				if (num > 0)
				{
					IRefinement combinedRefinement = val.GetCombinedRefinement(item.CustomValue, array2);
					AddRefinementToDataTable(dataTable, nav.DisplayName, item.CustomValue, combinedRefinement.Value, combinedRefinement.Token, num, urlZone, alternateAccessMapProperties);
				}
			}
			else if (list2.Count == 1)
			{
				IModifier val2 = array[list2[0]];
				if (val2.Count > 0)
				{
					IRefinement combinedRefinement2 = val2.GetCombinedRefinement(item.CustomValue, (IModifier[])(object)new IModifier[1] { val2 });
					AddRefinementToDataTable(dataTable, nav.DisplayName, item.CustomValue, combinedRefinement2.Value, combinedRefinement2.Token, val2.Count, urlZone, alternateAccessMapProperties);
				}
			}
		}
	}

	private static void AddRefinementToDataTable(DataTable dataTable, string refiner, string name, string value, string token, int count, SPUrlZone urlZone, StringCollection alternateAccessMapProperties)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		string text = name;
		string value2 = token;
		if (alternateAccessMapProperties != null && (int)urlZone != 0 && AAMUtil.InAlternateAccessMapProperties(refiner, alternateAccessMapProperties))
		{
			text = AAMUtil.GetAlternateMappedValue(name, urlZone);
			value2 = RefinementUtil.GetRefinementToken(text, refiner, value);
			ULS.SendTraceTag(1718841656u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "FastResultExtractor::AddRefinementToDataTable: Refiner {0} has mapped value from '{1}' to '{2}'", refiner, name, text);
		}
		DataRow dataRow = dataTable.NewRow();
		dataRow["RefinerName"] = refiner;
		dataRow["RefinementName"] = text;
		dataRow["RefinementValue"] = value;
		dataRow["RefinementToken"] = value2;
		dataRow["RefinementCount"] = count;
		dataTable.Rows.Add(dataRow);
	}

	internal static DataTable ExtractQuerySuggestion(IQueryTransformations transforms)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		DataTable dataTable = InitializeSuggestionsDataTable();
		ICollection suggestions = transforms.GetSuggestions("FastQT_DidYouMean");
		IEnumerator enumerator = suggestions.GetEnumerator();
		while (enumerator.MoveNext())
		{
			AddTransformationToDataTable(dataTable, (IQueryTransformation)enumerator.Current);
		}
		return dataTable;
	}

	internal static DataTable ExtractQueryModification(IQueryTransformations transforms)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		DataTable dataTable = InitializeSuggestionsDataTable();
		ICollection modifications = transforms.GetModifications("FastQT_DidYouMean");
		IEnumerator enumerator = modifications.GetEnumerator();
		while (enumerator.MoveNext())
		{
			AddTransformationToDataTable(dataTable, (IQueryTransformation)enumerator.Current);
		}
		return dataTable;
	}

	internal static void AddTransformationToDataTable(DataTable dataTable, IQueryTransformation suggestion)
	{
		DataRow dataRow = dataTable.NewRow();
		dataRow["Action"] = suggestion.Action;
		dataRow["Custom"] = suggestion.Custom;
		dataRow["Message"] = suggestion.Message;
		dataRow["MessageId"] = suggestion.MessageID;
		dataRow["Name"] = suggestion.Name;
		dataRow["Query"] = suggestion.Query;
		dataTable.Rows.Add(dataRow);
	}

	private static DataTable ExtractDidYouMeanData(IQueryResult result, string didYouMeanType, bool resubmitted)
	{
		IQueryTransformations queryTransformations = result.GetQueryTransformations(resubmitted);
		if ("SUGGESTIONS".Equals(didYouMeanType))
		{
			return ExtractQuerySuggestion(queryTransformations);
		}
		if ("MODIFICATIONS".Equals(didYouMeanType))
		{
			return ExtractQueryModification(queryTransformations);
		}
		throw new ArgumentException("Unexpected value for parameter DidYouMeanType");
	}

	internal static DataTable ExtractKeywordDefinition(IQueryResult result)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		DataTable dataTable = InitializeKeywordDefinitionDataTable();
		foreach (KeywordDefinition keywordDefinition in result.KeywordDefinitions)
		{
			KeywordDefinition val = keywordDefinition;
			DataRow dataRow = dataTable.NewRow();
			dataRow["Definition"] = val.Definition;
			dataRow["Term"] = val.Term;
			string text = string.Empty;
			foreach (string synonym in val.Synonyms)
			{
				text = ((!string.IsNullOrEmpty(text)) ? (text + ";" + synonym) : synonym);
			}
			dataRow["Synonym"] = text;
			dataTable.Rows.Add(dataRow);
		}
		return dataTable;
	}

	internal static string StripHighlightingTags(string str)
	{
		return str?.Replace("<ddd/>", "").Replace("<c0>", "").Replace("</c0>", "");
	}

	private void InitializeItemsDataTable(IDocumentSummary summary, DataTable dataTable, StringCollection selectProperties, bool excludeBodyProperty)
	{
		for (int i = 0; i < summary.FieldCount(); i++)
		{
			IDocumentSummaryField summaryField = summary.GetSummaryField(i);
			if (summaryField == null || (excludeBodyProperty && "body".ToUpperInvariant().Equals(summaryField.Name.ToUpperInvariant())))
			{
				continue;
			}
			DataColumn column;
			if ("isdocument".ToUpperInvariant().Equals(summaryField.Name.ToUpperInvariant()))
			{
				DataColumn dataColumn = new DataColumn();
				dataColumn.DataType = Type.GetType("System.Boolean");
				dataColumn.ColumnName = summaryField.Name;
				dataColumn.ReadOnly = true;
				dataColumn.Unique = false;
				column = dataColumn;
			}
			else
			{
				DataColumn dataColumn2 = new DataColumn();
				dataColumn2.DataType = Type.GetType("System.String");
				dataColumn2.ColumnName = summaryField.Name;
				dataColumn2.ReadOnly = true;
				dataColumn2.Unique = false;
				column = dataColumn2;
			}
			if (!dataTable.Columns.Contains(summaryField.Name))
			{
				dataTable.Columns.Add(column);
			}
			if (FSToMSSMapping != null && InFSToMSSMapping(summaryField.Name))
			{
				string fSToMSSMappingValue = GetFSToMSSMappingValue(summaryField.Name);
				if ((fSToMSSMappingValue == null || !dataTable.Columns.Contains(fSToMSSMappingValue)) && InSelectProperties(fSToMSSMappingValue, selectProperties))
				{
					DataColumn dataColumn3 = new DataColumn();
					dataColumn3.DataType = Type.GetType("System.String");
					dataColumn3.ColumnName = fSToMSSMappingValue;
					dataColumn3.ReadOnly = true;
					dataColumn3.Unique = false;
					column = dataColumn3;
					dataTable.Columns.Add(column);
				}
			}
		}
	}

	private string GetFSToMSSMappingValue(string lookupKey)
	{
		foreach (DictionaryEntry item in FSToMSSMapping)
		{
			if (((string)item.Key).ToUpperInvariant().Equals(lookupKey.ToUpperInvariant()))
			{
				return (string)item.Value;
			}
		}
		return null;
	}

	private bool InFSToMSSMapping(string lookupKey)
	{
		return GetFSToMSSMappingValue(lookupKey) != null;
	}

	internal static DataTable InitializeRefinementDataTable()
	{
		DataTable dataTable = new DataTable("RefinementData");
		dataTable.Locale = CultureInfo.InvariantCulture;
		DataColumn dataColumn = new DataColumn();
		dataColumn.DataType = Type.GetType("System.String");
		dataColumn.ColumnName = "RefinerName";
		dataColumn.ReadOnly = true;
		dataColumn.Unique = false;
		DataColumn column = dataColumn;
		dataTable.Columns.Add(column);
		DataColumn dataColumn2 = new DataColumn();
		dataColumn2.DataType = Type.GetType("System.String");
		dataColumn2.ColumnName = "RefinementName";
		dataColumn2.ReadOnly = true;
		dataColumn2.Unique = false;
		column = dataColumn2;
		dataTable.Columns.Add(column);
		DataColumn dataColumn3 = new DataColumn();
		dataColumn3.DataType = Type.GetType("System.String");
		dataColumn3.ColumnName = "RefinementValue";
		dataColumn3.ReadOnly = true;
		dataColumn3.Unique = false;
		column = dataColumn3;
		dataTable.Columns.Add(column);
		DataColumn dataColumn4 = new DataColumn();
		dataColumn4.DataType = Type.GetType("System.String");
		dataColumn4.ColumnName = "RefinementToken";
		dataColumn4.ReadOnly = true;
		dataColumn4.Unique = false;
		column = dataColumn4;
		dataTable.Columns.Add(column);
		DataColumn dataColumn5 = new DataColumn();
		dataColumn5.DataType = Type.GetType("System.Int32");
		dataColumn5.ColumnName = "RefinementCount";
		dataColumn5.ReadOnly = true;
		dataColumn5.Unique = false;
		column = dataColumn5;
		dataTable.Columns.Add(column);
		return dataTable;
	}

	internal static DataTable InitializeBestBetDataTable(string dataTableName)
	{
		DataTable dataTable = new DataTable(dataTableName);
		dataTable.Locale = CultureInfo.InvariantCulture;
		DataColumn dataColumn = new DataColumn();
		dataColumn.DataType = Type.GetType("System.String");
		dataColumn.ColumnName = "Name";
		dataColumn.ReadOnly = true;
		dataColumn.Unique = false;
		DataColumn column = dataColumn;
		dataTable.Columns.Add(column);
		DataColumn dataColumn2 = new DataColumn();
		dataColumn2.DataType = Type.GetType("System.String");
		dataColumn2.ColumnName = "Description";
		dataColumn2.ReadOnly = true;
		dataColumn2.Unique = false;
		column = dataColumn2;
		dataTable.Columns.Add(column);
		DataColumn dataColumn3 = new DataColumn();
		dataColumn3.DataType = Type.GetType("System.String");
		dataColumn3.ColumnName = "Keyword";
		dataColumn3.ReadOnly = true;
		dataColumn3.Unique = false;
		column = dataColumn3;
		dataTable.Columns.Add(column);
		DataColumn dataColumn4 = new DataColumn();
		dataColumn4.DataType = Type.GetType("System.String");
		dataColumn4.ColumnName = "Teaser";
		dataColumn4.ReadOnly = true;
		dataColumn4.Unique = false;
		column = dataColumn4;
		dataTable.Columns.Add(column);
		DataColumn dataColumn5 = new DataColumn();
		dataColumn5.DataType = Type.GetType("System.String");
		dataColumn5.ColumnName = "TeaserContentType";
		dataColumn5.ReadOnly = true;
		dataColumn5.Unique = false;
		column = dataColumn5;
		dataTable.Columns.Add(column);
		DataColumn dataColumn6 = new DataColumn();
		dataColumn6.DataType = Type.GetType("System.String");
		dataColumn6.ColumnName = "Uri";
		dataColumn6.ReadOnly = true;
		dataColumn6.Unique = false;
		column = dataColumn6;
		dataTable.Columns.Add(column);
		DataColumn dataColumn7 = new DataColumn();
		dataColumn7.DataType = Type.GetType("System.Int32");
		dataColumn7.ColumnName = "Position";
		dataColumn7.ReadOnly = true;
		dataColumn7.Unique = false;
		column = dataColumn7;
		dataTable.Columns.Add(column);
		return dataTable;
	}

	internal static DataTable InitializeSuggestionsDataTable()
	{
		DataTable dataTable = new DataTable("SearchSuggestionsData");
		dataTable.Locale = CultureInfo.InvariantCulture;
		DataColumn dataColumn = new DataColumn();
		dataColumn.DataType = Type.GetType("System.String");
		dataColumn.ColumnName = "Action";
		dataColumn.ReadOnly = true;
		dataColumn.Unique = false;
		DataColumn column = dataColumn;
		dataTable.Columns.Add(column);
		DataColumn dataColumn2 = new DataColumn();
		dataColumn2.DataType = Type.GetType("System.String");
		dataColumn2.ColumnName = "Custom";
		dataColumn2.ReadOnly = true;
		dataColumn2.Unique = false;
		column = dataColumn2;
		dataTable.Columns.Add(column);
		DataColumn dataColumn3 = new DataColumn();
		dataColumn3.DataType = Type.GetType("System.String");
		dataColumn3.ColumnName = "Message";
		dataColumn3.ReadOnly = true;
		dataColumn3.Unique = false;
		column = dataColumn3;
		dataTable.Columns.Add(column);
		DataColumn dataColumn4 = new DataColumn();
		dataColumn4.DataType = Type.GetType("System.Int32");
		dataColumn4.ColumnName = "MessageId";
		dataColumn4.ReadOnly = true;
		dataColumn4.Unique = false;
		column = dataColumn4;
		dataTable.Columns.Add(column);
		DataColumn dataColumn5 = new DataColumn();
		dataColumn5.DataType = Type.GetType("System.String");
		dataColumn5.ColumnName = "Name";
		dataColumn5.ReadOnly = true;
		dataColumn5.Unique = false;
		column = dataColumn5;
		dataTable.Columns.Add(column);
		DataColumn dataColumn6 = new DataColumn();
		dataColumn6.DataType = Type.GetType("System.String");
		dataColumn6.ColumnName = "Query";
		dataColumn6.ReadOnly = true;
		dataColumn6.Unique = false;
		column = dataColumn6;
		dataTable.Columns.Add(column);
		return dataTable;
	}

	internal static DataTable InitializeKeywordDefinitionDataTable()
	{
		DataTable dataTable = new DataTable("SearchSuggestionsData");
		dataTable.Locale = CultureInfo.InvariantCulture;
		DataColumn dataColumn = new DataColumn();
		dataColumn.DataType = Type.GetType("System.String");
		dataColumn.ColumnName = "Definition";
		dataColumn.ReadOnly = true;
		dataColumn.Unique = false;
		DataColumn column = dataColumn;
		dataTable.Columns.Add(column);
		DataColumn dataColumn2 = new DataColumn();
		dataColumn2.DataType = Type.GetType("System.String");
		dataColumn2.ColumnName = "Term";
		dataColumn2.ReadOnly = true;
		dataColumn2.Unique = false;
		column = dataColumn2;
		dataTable.Columns.Add(column);
		DataColumn dataColumn3 = new DataColumn();
		dataColumn3.DataType = Type.GetType("System.String");
		dataColumn3.ColumnName = "Synonym";
		dataColumn3.ReadOnly = true;
		dataColumn3.Unique = false;
		column = dataColumn3;
		dataTable.Columns.Add(column);
		return dataTable;
	}

	internal static List<Refinement> ParseRefinementResultTable(ResultTable refinementDataTable)
	{
		string text = "FastResultExtractor::ParseRefinementResultTable";
		DateTime now = DateTime.Now;
		List<Refinement> result = null;
		if (refinementDataTable == null)
		{
			return result;
		}
		result = new List<Refinement>();
		Dictionary<string, long> dictionary = new Dictionary<string, long>();
		while (refinementDataTable.Read())
		{
			Refinement refinement = new Refinement();
			for (int i = 0; i < refinementDataTable.FieldCount; i++)
			{
				if (refinementDataTable.GetName(i).Equals("RefinerName"))
				{
					refinement.RefinerName = refinementDataTable.GetString(i);
				}
				else if (refinementDataTable.GetName(i).Equals("RefinementName"))
				{
					refinement.RefinementName = refinementDataTable.GetString(i);
				}
				else if (refinementDataTable.GetName(i).Equals("RefinementValue"))
				{
					refinement.RefinementValue = refinementDataTable.GetString(i);
				}
				else if (refinementDataTable.GetName(i).Equals("RefinementToken"))
				{
					refinement.RefinementToken = refinementDataTable.GetString(i);
				}
				else if (refinementDataTable.GetName(i).Equals("RefinementCount"))
				{
					ULS.SendTraceTag(1702179682u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "REFINEMENT_COUNT data drop: type={0}, value={1}", refinementDataTable.GetDataTypeName(i), refinementDataTable[i]);
					if (refinementDataTable.GetFieldType(i) == typeof(long))
					{
						refinement.RefinementCount = refinementDataTable.GetInt64(i);
					}
					else
					{
						refinement.RefinementCount = refinementDataTable.GetInt32(i);
					}
				}
			}
			if (dictionary.ContainsKey(refinement.RefinerName))
			{
				long num = dictionary[refinement.RefinerName];
				num += refinement.RefinementCount;
				dictionary.Remove(refinement.RefinerName);
				dictionary.Add(refinement.RefinerName, num);
			}
			else
			{
				dictionary.Add(refinement.RefinerName, refinement.RefinementCount);
			}
			result.Add(refinement);
		}
		foreach (Refinement item in result)
		{
			long num2 = dictionary[item.RefinerName];
			if (num2 == 0)
			{
				item.RefinementPct = 0f;
			}
			else
			{
				item.RefinementPct = (float)item.RefinementCount / (float)num2;
			}
		}
		TimeSpan timeSpan = DateTime.Now.Subtract(now);
		ULS.SendTraceTag(538715u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "{0}--Time to parse: {1}", text, timeSpan.TotalMilliseconds);
		return result;
	}

	internal static void ParseSuggestionsDataTable(ResultTable resultDataTable, out string action, out string custom, out string message, out int messageId, out string name, out string query)
	{
		action = "";
		custom = "";
		message = "";
		messageId = -1;
		name = "";
		query = "";
		for (int i = 0; i < resultDataTable.FieldCount; i++)
		{
			if (resultDataTable.GetName(i).Equals("Action"))
			{
				action = resultDataTable.GetString(i);
			}
			if (resultDataTable.GetName(i).Equals("Custom"))
			{
				custom = resultDataTable.GetString(i);
			}
			if (resultDataTable.GetName(i).Equals("Message"))
			{
				message = resultDataTable.GetString(i);
			}
			if (resultDataTable.GetName(i).Equals("MessageId"))
			{
				messageId = resultDataTable.GetInt32(i);
			}
			if (resultDataTable.GetName(i).Equals("Name"))
			{
				name = resultDataTable.GetString(i);
			}
			if (resultDataTable.GetName(i).Equals("Query"))
			{
				query = resultDataTable.GetString(i);
			}
		}
	}
}
