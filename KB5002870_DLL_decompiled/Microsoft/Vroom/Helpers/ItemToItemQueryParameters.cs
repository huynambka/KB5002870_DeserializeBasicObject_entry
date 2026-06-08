using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Web;
using System.Web.OData.Query;
using Microsoft.OneDrive.Utilities;
using Microsoft.SharePoint;
using Microsoft.Vroom.Wrappers;

namespace Microsoft.Vroom.Helpers;

internal class ItemToItemQueryParameters
{
	private const string DefaultSelect = "$select=FileName,Id,SharePointItem,Visualization,FileCreatedTime,FileModifiedTime,AllTimeAnalyticsStats,LastSevenDaysAnalyticsStats";

	private const string DefaultFilter = "$filter=LastSevenDaysAnalyticsStats/LastActivityDateTime gt {0} and ({1})";

	private const string DefaultOrderBy = "$orderBy={0}{1}{2}FileModifiedTime desc,LastSevenDaysAnalyticsStats/ViewerCount desc";

	private const string DefaultTop = "$top=10";

	private const int PromotedStatePromoted = 2;

	private const int PromotedStateRepost = 4;

	private const string ClassicAspxListTemplate = "850";

	private const string IsNewsFilterOrderByParam = "(SharePointItem/PromotedState eq 2 or SharePointItem/PromotedState eq 4)";

	private const string IsDocLibFilterOrderByParam = "(SharePointItem/ContentClass eq 'STS_ListItem_MySiteDocumentLibrary' or SharePointItem/ContentClass eq 'STS_ListItem_DocumentLibrary')";

	private const string IsWebPageLibFilterOrderByParam = "(SharePointItem/ContentClass eq 'STS_ListItem_WebPageLibrary')";

	private const string IsClassicAspxFilterOrderByParam = "(SharePointItem/ContentClass eq 'STS_ListItem_850')";

	private const string IsOfficeDocFilterOrderByParam = "(Visualization/Type eq 'Word' or Visualization/Type eq 'Excel' or Visualization/Type eq 'PowerPoint')";

	private const string ExoFanoutQueryParametersHeaderName = "ExoFanoutQueryParameters";

	private static readonly HashSet<string> WordExtensions = new HashSet<string> { "doc", "docx", "docm", "dot", "dotx", "odt" };

	private static readonly HashSet<string> ExcelExtensions = new HashSet<string> { "xls", "xlsx", "xlb", "xlsb", "xlsm", "xlt", "odc", "ods" };

	private static readonly HashSet<string> PowerPointExtensions = new HashSet<string> { "ppt", "pptx", "pot", "ppam", "pps", "pptm", "odp" };

	protected ItemToItemBase ItemToItem { get; private set; }

	private TaskManagerErrorData ErrorData { get; set; }

	internal List<OrderByCondition> StandardOrderByConditions { get; private set; }

	internal List<OrderByCondition> FilterOrderByConditions { get; private set; }

	internal List<RequestQueryTemplate> RequestQueryTemplateList { get; private set; }

	internal List<List<OrderByCondition>> IncludedFiltersList { get; private set; }

	internal string ExoFanoutQueryParameters { get; private set; }

	internal ItemToItemQueryParameters(ItemToItemBase itemToItem, TaskManagerErrorData errorData)
	{
		ObjectExtensions.ThrowIfArgumentNull((object)itemToItem, "itemToItem");
		ObjectExtensions.ThrowIfArgumentNull((object)errorData, "errorData");
		ItemToItem = itemToItem;
		ErrorData = errorData;
		InitializeQueryParameters();
	}

	private void InitializeQueryParameters()
	{
		if (((ODataQueryOptions)ItemToItem.QueryOptions).Request.Headers.TryGetValues("ExoFanoutQueryParameters", out var values))
		{
			ExoFanoutQueryParameters = values.FirstOrDefault();
		}
		if (ExoFanoutQueryParameters == null)
		{
			ExoFanoutQueryParameters = GetDefaultFanoutQueryParameters();
		}
		NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(ExoFanoutQueryParameters);
		string text = nameValueCollection["$select"];
		string inputFilterClause = nameValueCollection["$filter"];
		string text2 = nameValueCollection["$orderBy"];
		string inputTopClause = nameValueCollection["$top"];
		ObjectExtensions.ThrowIfArgumentNull((object)text, "inputSelectClause");
		ObjectExtensions.ThrowIfArgumentNull((object)text2, "inputOrderByClause");
		ParseOrderByFields(text2);
		GenerateFanoutQueries(text, inputFilterClause, inputTopClause);
		SPContext.Current.HttpRequestContext.Response.AddHeader("ExoFanoutQueryParameters", ExoFanoutQueryParameters);
	}

	private string GetDefaultFanoutQueryParameters()
	{
		string text = string.Empty;
		string item = string.Empty;
		int num = 0;
		try
		{
			ISPWeb web = ItemToItem.ResourceHandle.GetWeb();
			ISPList list = ItemToItem.ResourceHandle.GetList();
			ISPFile iSPFile = null;
			if (ItemToItem.ResourceHandle.ItemKey != null)
			{
				iSPFile = web.GetFile(ItemToItem.ResourceHandle.ItemKey.ItemId);
			}
			ISPListItem listItem = null;
			if (ItemToItem.ResourceHandle.ListItemKey != null)
			{
				listItem = web.GetListItem(ItemToItem.ResourceHandle.ListItemKey.UniqueId);
			}
			text = ((list != null) ? (list.BaseTemplate ?? string.Empty) : string.Empty);
			string fileName = ((iSPFile != null) ? iSPFile.Name : string.Empty);
			item = ItemToItemHelper.GetFileExtension(fileName);
			num = ItemToItemHelper.GetPromotedState(listItem);
		}
		catch (Exception ex)
		{
			ErrorData.AppendToErrorInfo($"ItemToItemQueryParameters.GetDefaultFanoutQueryParameters(): Error while retrieving parameters. Exception: {ex.ToString()}");
		}
		bool flag = num == 2 || num == 4;
		bool flag2 = WordExtensions.Contains(item) || ExcelExtensions.Contains(item) || PowerPointExtensions.Contains(item);
		bool flag3 = text.Equals(((object)(SPListTemplateType)700).ToString()) || text.Equals(((object)(SPListTemplateType)101).ToString());
		bool flag4 = text.Equals(((object)(SPListTemplateType)119).ToString());
		bool flag5 = text.Equals("850");
		DateTime dateTime = DateTime.UtcNow.Date.AddDays(-6.0);
		string arg = new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, 0, 0, 0, DateTimeKind.Utc).ToString("yyyy-MM-ddTHH:mm:ss.fffZ");
		return string.Format("{0}&{1}&{2}&{3}", "$select=FileName,Id,SharePointItem,Visualization,FileCreatedTime,FileModifiedTime,AllTimeAnalyticsStats,LastSevenDaysAnalyticsStats", string.Format("$filter=LastSevenDaysAnalyticsStats/LastActivityDateTime gt {0} and ({1})", arg, string.Format("{0} or {1} or {2}", "(SharePointItem/ContentClass eq 'STS_ListItem_MySiteDocumentLibrary' or SharePointItem/ContentClass eq 'STS_ListItem_DocumentLibrary')", "(SharePointItem/ContentClass eq 'STS_ListItem_WebPageLibrary')", "(SharePointItem/ContentClass eq 'STS_ListItem_850')")), string.Format("$orderBy={0}{1}{2}FileModifiedTime desc,LastSevenDaysAnalyticsStats/ViewerCount desc", flag ? "(SharePointItem/PromotedState eq 2 or SharePointItem/PromotedState eq 4)," : string.Empty, flag3 ? "(SharePointItem/ContentClass eq 'STS_ListItem_MySiteDocumentLibrary' or SharePointItem/ContentClass eq 'STS_ListItem_DocumentLibrary')," : (flag4 ? "(SharePointItem/ContentClass eq 'STS_ListItem_WebPageLibrary')," : (flag5 ? "(SharePointItem/ContentClass eq 'STS_ListItem_850')," : string.Empty)), flag2 ? "(Visualization/Type eq 'Word' or Visualization/Type eq 'Excel' or Visualization/Type eq 'PowerPoint')," : string.Empty), "$top=10");
	}

	private void ParseOrderByFields(string inputOrderByClause)
	{
		string[] array = inputOrderByClause.Split(',');
		StandardOrderByConditions = new List<OrderByCondition>();
		FilterOrderByConditions = new List<OrderByCondition>();
		for (int i = 0; i < array.Length; i++)
		{
			string inputCondition = array[i];
			OrderByCondition orderByCondition = new OrderByCondition(inputCondition, i, ErrorData);
			if (orderByCondition.IsFilter)
			{
				FilterOrderByConditions.Add(orderByCondition);
			}
			else
			{
				StandardOrderByConditions.Add(orderByCondition);
			}
		}
	}

	private void GenerateFanoutQueries(string inputSelectClause, string inputFilterClause, string inputTopClause)
	{
		string text = $"$select={inputSelectClause}";
		string text2 = string.Format("&$top={0}", inputTopClause ?? "10");
		string arg = string.Join(",", StandardOrderByConditions.Select((OrderByCondition x) => x.InputCondition));
		string text3 = ((StandardOrderByConditions.Count > 0) ? $"&orderBy={arg}" : string.Empty);
		RequestQueryTemplateList = new List<RequestQueryTemplate>();
		IncludedFiltersList = new List<List<OrderByCondition>>();
		if (FilterOrderByConditions.Count > 0)
		{
			List<List<OrderByCondition>> filterOrderByCombinations = GetFilterOrderByCombinations(FilterOrderByConditions);
			for (int num = 0; num < filterOrderByCombinations.Count; num++)
			{
				List<OrderByCondition> list = filterOrderByCombinations.ElementAt(num);
				List<OrderByCondition> source = FilterOrderByConditions.Except(list).ToList();
				string clause = string.Join(" and ", list.Select((OrderByCondition x) => x.InputCondition));
				string clause2 = string.Join(" and ", source.Select((OrderByCondition x) => $"not({x.InputCondition})"));
				string clause3 = JoinStringsWithAnd(clause, clause2);
				string text4 = JoinStringsWithAnd(inputFilterClause, clause3);
				string text5 = ((!string.IsNullOrEmpty(text4)) ? $"&$filter={text4}" : string.Empty);
				string queryParameters = text + text5 + text3 + text2;
				RequestQueryTemplate item = QueryTemplates.CreateQueryTemplateFromParameters($"GetRecommendedItems_{num}", queryParameters);
				RequestQueryTemplateList.Add(item);
				IncludedFiltersList.Add(list);
			}
		}
		else
		{
			string text6 = ((inputFilterClause != null) ? ("&$filter=" + inputFilterClause) : string.Empty);
			string queryParameters2 = text + text6 + text3 + text2;
			RequestQueryTemplate item2 = QueryTemplates.CreateQueryTemplateFromParameters("GetRecommendedItems", queryParameters2);
			RequestQueryTemplateList.Add(item2);
			IncludedFiltersList.Add(new List<OrderByCondition>());
		}
	}

	private static List<List<OrderByCondition>> GetFilterOrderByCombinations(List<OrderByCondition> filterOrderByConditions)
	{
		List<List<OrderByCondition>> list = new List<List<OrderByCondition>>();
		double num = Math.Pow(2.0, filterOrderByConditions.Count);
		for (int i = 0; (double)i <= num - 1.0; i++)
		{
			List<OrderByCondition> list2 = new List<OrderByCondition>();
			string text = Convert.ToString(i, 2).PadLeft(filterOrderByConditions.Count, '0');
			for (int j = 0; j < text.Length; j++)
			{
				if (text[j] == '1')
				{
					list2.Add(filterOrderByConditions.ElementAt(j));
				}
			}
			list.Add(list2);
		}
		return list;
	}

	private static string JoinStringsWithAnd(string clause1, string clause2)
	{
		if (string.IsNullOrEmpty(clause1) && string.IsNullOrEmpty(clause2))
		{
			return string.Empty;
		}
		if (string.IsNullOrEmpty(clause1) && !string.IsNullOrEmpty(clause2))
		{
			return clause2;
		}
		if (!string.IsNullOrEmpty(clause1) && string.IsNullOrEmpty(clause2))
		{
			return clause1;
		}
		return clause1 + " and " + clause2;
	}
}
