using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using Microsoft.Office.Server.Diagnostics;
using Newtonsoft.Json;

namespace Microsoft.SharePoint.Portal.UserProfiles;

internal class SharedWithMeDiagnostics
{
	[JsonProperty]
	internal Guid CorrelationId { get; set; }

	[JsonProperty]
	private List<SharedWithMeViewListItem> SearchItems { get; set; }

	[JsonProperty]
	private List<SharedWithMeViewListItem> RecentAddedItems { get; set; }

	[JsonProperty]
	private List<SharedWithMeViewListItem> RecentRemovedItems { get; set; }

	[JsonProperty]
	private List<SharedWithMeViewListItem> TrackedItems { get; set; }

	[JsonProperty]
	private List<SharedWithMeViewListItem> SharedWithMeDocs { get; set; }

	private Dictionary<string, SharedWithMeDiagnosticsItem> SWMDiagnosticsItemsDict { get; set; }

	[JsonProperty]
	private List<SharedWithMeDiagnosticsItem> SWMDiagnosticsItems => SWMDiagnosticsItemsDict.Values.ToList();

	internal string ConductDiagnostics(int offset, int rowLimit = 10, string sortFieldName = "LastModifiedTime", bool isAscendingSort = false, bool isVerbose = true, bool allowExternal = false, bool allowInaccessible = false)
	{
		CorrelationId = ULS.CorrelationGet();
		SPUser currentUser = SPContext.Current.Web.CurrentUser;
		string loginName = ((SPPrincipal)currentUser).LoginName;
		bool excludeFolders = false;
		bool excludeDocuments = false;
		bool isHighlightsView = false;
		bool enableDynamicGroups = false;
		int totalRows = 0;
		int totalRows2 = 0;
		int totalRows3 = 0;
		int totalRows4 = 0;
		int offset2 = 0;
		try
		{
			RecentAddedItems = SharedWithViewWorker.GetRecentlySharedAsListItems(SharedWithViewWorker.GetSearchSortFieldName(sortFieldName), isAscendingSort, 0, 51, out totalRows, loginName, excludeFolders, excludeDocuments);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(21874882u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Unexpected, "SharedWithMeDiagnostics.ConductDiagnostics, getting RecentAddedItems, {0}", ex);
		}
		ULS.SendTraceTag(21874883u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Monitorable, "SharedWithMeDiagnostics.ConductDiagnostics: recentTotalRows is {0}", totalRows);
		try
		{
			RecentRemovedItems = SharedWithViewWorker.GetRecentlyRemovedAsListItems();
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(21874884u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Unexpected, "SharedWithMeDiagnostics.ConductDiagnostics, getting RecentRemovedItems: {0}", ex2);
		}
		ULS.SendTraceTag(21874885u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Monitorable, "SharedWithMeDiagnostics.ConductDiagnostics, recentRemovedItems is {0}", RecentRemovedItems.Count);
		try
		{
			SearchItems = SharedWithViewWorker.GetSearchResultsAsListItems(SharedWithViewWorker.GetSearchSortFieldName(sortFieldName), isAscendingSort, offset2, rowLimit, out totalRows2, loginName, isHighlightsView, excludeFolders, excludeDocuments, enableDynamicGroups);
		}
		catch (Exception ex3)
		{
			SearchItems = new List<SharedWithMeViewListItem>();
			ULS.SendTraceTag(21874886u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Unexpected, "SharedWithMeDiagnostics.ConductDiagnostics, getting SearchItems: {0}", ex3);
		}
		ULS.SendTraceTag(21874887u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Monitorable, "SharedWithMeDiagnostics.ConductDiagnostics, searchTotalRows is {0}", totalRows2);
		try
		{
			TrackedItems = SharedWithViewWorker.GetTrackedAsListItems(SharedWithViewWorker.MapSortFieldToTrackedField(sortFieldName), isAscendingSort, 0, rowLimit, out totalRows3, excludeFolders, excludeDocuments, allowExternal, allowInaccessible);
		}
		catch (Exception ex4)
		{
			ULS.SendTraceTag(21874888u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Unexpected, "SharedWithMeDiagnostics.ConductDiagnostics, getting TrackedItems: {0}", ex4);
		}
		ULS.SendTraceTag(21874889u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Monitorable, "SharedWithMeDiagnostics.ConductDiagnostics, trackedTotalRows is {0}", totalRows3);
		try
		{
			SharedWithMeDocs = SharedWithViewWorker.GetSharedWithResultsAsListItems(sortFieldName, isAscendingSort, offset, rowLimit, out totalRows4, ((SPPrincipal)currentUser).LoginName, isHighlightsView, excludeFolders, excludeDocuments, enableDynamicGroups, allowRSI: true, onlyReadFromIR: false, allowTrackedItem: false, allowExternal);
		}
		catch (Exception ex5)
		{
			ULS.SendTraceTag(21874890u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Unexpected, "SharedWithMeDiagnostics.ConductDiagnostics, getting SharedWithMeDocs: {0}", ex5);
		}
		ULS.SendTraceTag(21874891u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Monitorable, "SharedWithMeDiagnostics.ConductDiagnostics, totalRows is {0}", totalRows4);
		CalcSWMDiagnosticsItemsDict();
		ULS.SendTraceTag(21874892u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Monitorable, "SharedWithMeDiagnostics.ConductDiagnostics, Calculated the counts per category");
		try
		{
			if (!isVerbose)
			{
				FilterOutUnSelectedFields();
			}
		}
		catch (Exception ex6)
		{
			ULS.SendTraceTag(21874893u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Unexpected, "SharedWithMeDiagnostics.ConductDiagnostics, FilterOutUnSelectedFields: {0}", ex6);
		}
		string result = string.Empty;
		try
		{
			result = JsonConvert.SerializeObject((object)this, (Formatting)1);
		}
		catch (Exception ex7)
		{
			ULS.SendTraceTag(21874894u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Unexpected, "SharedWithMeDiagnostics.ConductDiagnostics, SerializeObject: {0}", ex7);
		}
		return result;
	}

	private void PopulateSWMDiagnosticsItemsDict(List<SharedWithMeViewListItem> swmViewList, Expression<Func<int>> memberExpression)
	{
		MemberExpression memberExpression2 = (MemberExpression)memberExpression.Body;
		string name = memberExpression2.Member.Name;
		Type typeFromHandle = typeof(SharedWithMeDiagnosticsItem);
		PropertyInfo property = typeFromHandle.GetProperty(name, BindingFlags.Instance | BindingFlags.NonPublic);
		foreach (SharedWithMeViewListItem swmView in swmViewList)
		{
			string compositeKey = swmView.GetCompositeKey();
			int num = 1;
			SharedWithMeDiagnosticsItem sharedWithMeDiagnosticsItem;
			if (SWMDiagnosticsItemsDict.ContainsKey(compositeKey))
			{
				sharedWithMeDiagnosticsItem = SWMDiagnosticsItemsDict[compositeKey];
				num = checked((int)property.GetValue(sharedWithMeDiagnosticsItem, null) + 1);
			}
			else
			{
				sharedWithMeDiagnosticsItem = new SharedWithMeDiagnosticsItem(swmView);
				SWMDiagnosticsItemsDict[compositeKey] = sharedWithMeDiagnosticsItem;
			}
			property.SetValue(sharedWithMeDiagnosticsItem, num);
		}
	}

	private void FilterOutUnSelectedFields()
	{
		List<SharedWithMeViewListItem>[] array = new List<SharedWithMeViewListItem>[5] { SearchItems, RecentAddedItems, RecentRemovedItems, TrackedItems, SharedWithMeDocs };
		List<string> list = new List<string>();
		list.Add("SiteId");
		list.Add("WebId");
		list.Add("ListId");
		list.Add("UniqueId");
		list.Add("Modified");
		List<string> second = list;
		List<SharedWithMeViewListItem>[] array2 = array;
		foreach (List<SharedWithMeViewListItem> list2 in array2)
		{
			if (list2 == null || list2.Count == 0)
			{
				continue;
			}
			foreach (SharedWithMeViewListItem item in list2)
			{
				if (item == null || item.FieldValuePairs == null || item.FieldValuePairs.Count == 0)
				{
					continue;
				}
				List<string> list3 = item.FieldValuePairs.Keys.Except(second).ToList();
				foreach (string item2 in list3)
				{
					item.FieldValuePairs.Remove(item2);
				}
			}
		}
	}

	private void CalcSWMDiagnosticsItemsDict()
	{
		SWMDiagnosticsItemsDict = new Dictionary<string, SharedWithMeDiagnosticsItem>();
		PopulateSWMDiagnosticsItemsDict(SearchItems, () => new SharedWithMeDiagnosticsItem().CountInSwmSearchItem);
		PopulateSWMDiagnosticsItemsDict(RecentAddedItems, () => new SharedWithMeDiagnosticsItem().CountInSwmRsi);
		PopulateSWMDiagnosticsItemsDict(RecentRemovedItems, () => new SharedWithMeDiagnosticsItem().CountInSwmRemovedItem);
		PopulateSWMDiagnosticsItemsDict(TrackedItems, () => new SharedWithMeDiagnosticsItem().CountInTrackedItem);
		PopulateSWMDiagnosticsItemsDict(SharedWithMeDocs, () => new SharedWithMeDiagnosticsItem().CountInSwmAPI);
	}
}
