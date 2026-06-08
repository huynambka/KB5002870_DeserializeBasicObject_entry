using System;
using System.Globalization;
using System.Linq;
using System.Xml.Linq;
using Microsoft.SharePoint.ApplicationPages.Calendar;
using Microsoft.SharePoint.JSGrid;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages.HierarchyTasks;

internal static class HierarchyTasksService
{
	private const string SERVICE_URL = "HierarchyTasksService.ashx";

	public static string GetServiceUrlFromWeb(SPWeb web)
	{
		string text = web.ServerRelativeUrl;
		if (!text.EndsWith("/", StringComparison.Ordinal))
		{
			text += "/";
		}
		return SPHttpUtility.UrlPathEncode(text, allowHashParameter: false) + SPUtility.GetLayoutsFolder(web) + "/HierarchyTasksService.ashx";
	}

	public static GridSerializer GetGridSerializerForList(SPWeb web, SPList list, SPView view, JsGridSerializerArgs gridSerializerArgs)
	{
		SPListItemCollection listCollectionForView = GetListCollectionForView(list, view);
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "Creating grid serializer for HierarchyTasksService.GetGridSerializerForList for web: {0} and list: {1}", new object[2]
		{
			web.ID.ToString(),
			list.ID.ToString()
		})))
		{
			SPGridSerializerGenerator sPGridSerializerGenerator = new SPGridSerializerGenerator(list, view, web);
			sPGridSerializerGenerator.SerializeMode = (SerializeMode)gridSerializerArgs.RequestType;
			sPGridSerializerGenerator.DataSourceItemCollection = listCollectionForView;
			sPGridSerializerGenerator.DataSource = listCollectionForView.GetDataTableCore(DataTableFetchOptions.ForGridSerializer);
			sPGridSerializerGenerator.PagingFilter = new SliceInfo(gridSerializerArgs.RequestType, gridSerializerArgs.PagingInfo).PagingFilter;
			SPGridSerializerGenerator sPGridSerializerGenerator2 = sPGridSerializerGenerator;
			sPGridSerializerGenerator2.EnableGanttPane(GanttIntrinsicFields.GetIntrinsicFieldsFromView(view));
			sPGridSerializerGenerator2.EnableHierarchy(HierarchyIntrinsicFields.GetIntrinsicFieldsFromView(view));
			return sPGridSerializerGenerator2.CreateGridSerializer();
		}
	}

	public static SPListItemCollection GetListCollectionForView(SPList list, SPView view)
	{
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "Querying data for HierarchyTasksService.GetGridSerializerForList for list: {0}", new object[1] { list.ID.ToString() })))
		{
			SPQuery sPQuery = new SPQuery(view);
			QueryViewFieldsHandler queryViewFieldsHandler = new QueryViewFieldsHandler(sPQuery.ViewFields);
			if (!string.IsNullOrEmpty(sPQuery.Query))
			{
				XDocument xDocument = XDocument.Parse("<Query>" + sPQuery.Query + "</Query>");
				queryViewFieldsHandler.ViewFieldNames.AddRange(from xattr in xDocument.Descendants("OrderBy").Descendants("FieldRef").Attributes("Name")
					select xattr.Value);
				xDocument.Descendants("Where").Remove();
				sPQuery.Query = xDocument.ToString();
			}
			HierarchyIntrinsicFields intrinsicFieldsFromView = HierarchyIntrinsicFields.GetIntrinsicFieldsFromView(view);
			queryViewFieldsHandler.ViewFieldNames.AddRange(new string[3] { "ID", intrinsicFieldsFromView.ParentID, intrinsicFieldsFromView.Order });
			GanttIntrinsicFields intrinsicFieldsFromView2 = GanttIntrinsicFields.GetIntrinsicFieldsFromView(view);
			if (!string.IsNullOrEmpty(intrinsicFieldsFromView2.Title))
			{
				queryViewFieldsHandler.ViewFieldNames.Add(intrinsicFieldsFromView2.Title);
			}
			if (!string.IsNullOrEmpty(intrinsicFieldsFromView2.StartDate))
			{
				queryViewFieldsHandler.ViewFieldNames.Add(intrinsicFieldsFromView2.StartDate);
			}
			if (!string.IsNullOrEmpty(intrinsicFieldsFromView2.EndDate))
			{
				queryViewFieldsHandler.ViewFieldNames.Add(intrinsicFieldsFromView2.EndDate);
			}
			if (!string.IsNullOrEmpty(intrinsicFieldsFromView2.PercentComplete))
			{
				queryViewFieldsHandler.ViewFieldNames.Add(intrinsicFieldsFromView2.PercentComplete);
			}
			if (!string.IsNullOrEmpty(intrinsicFieldsFromView2.Predecessors))
			{
				queryViewFieldsHandler.ViewFieldNames.Add(intrinsicFieldsFromView2.Predecessors);
			}
			sPQuery.ViewFields = queryViewFieldsHandler.ComplementViewFields();
			sPQuery.RowLimit = uint.MaxValue;
			sPQuery.DatesInUtc = true;
			return list.GetItems(sPQuery);
		}
	}
}
