using System;
using System.Globalization;
using System.Linq;
using System.Xml.Linq;
using Microsoft.SharePoint.ApplicationPages.Calendar;
using Microsoft.SharePoint.JSGrid;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages.HierarchyTasks
{
	// Token: 0x02000F90 RID: 3984
	internal static class HierarchyTasksService
	{
		// Token: 0x0600A256 RID: 41558 RVA: 0x0041AC28 File Offset: 0x00418E28
		public static string GetServiceUrlFromWeb(SPWeb web)
		{
			string text = web.ServerRelativeUrl;
			if (!text.EndsWith("/", StringComparison.Ordinal))
			{
				text += "/";
			}
			return SPHttpUtility.UrlPathEncode(text, false) + SPUtility.GetLayoutsFolder(web) + "/HierarchyTasksService.ashx";
		}

		// Token: 0x0600A257 RID: 41559 RVA: 0x0041AC70 File Offset: 0x00418E70
		public static GridSerializer GetGridSerializerForList(SPWeb web, SPList list, SPView view, JsGridSerializerArgs gridSerializerArgs)
		{
			SPListItemCollection listCollectionForView = HierarchyTasksService.GetListCollectionForView(list, view);
			GridSerializer gridSerializer;
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "Creating grid serializer for HierarchyTasksService.GetGridSerializerForList for web: {0} and list: {1}", new object[]
			{
				web.ID.ToString(),
				list.ID.ToString()
			})))
			{
				SPGridSerializerGenerator spgridSerializerGenerator = new SPGridSerializerGenerator(list, view, web)
				{
					SerializeMode = (SerializeMode)gridSerializerArgs.RequestType,
					DataSourceItemCollection = listCollectionForView,
					DataSource = listCollectionForView.GetDataTableCore(DataTableFetchOptions.ForGridSerializer),
					PagingFilter = new SliceInfo(gridSerializerArgs.RequestType, gridSerializerArgs.PagingInfo).PagingFilter
				};
				spgridSerializerGenerator.EnableGanttPane(GanttIntrinsicFields.GetIntrinsicFieldsFromView(view));
				spgridSerializerGenerator.EnableHierarchy(HierarchyIntrinsicFields.GetIntrinsicFieldsFromView(view));
				gridSerializer = spgridSerializerGenerator.CreateGridSerializer();
			}
			return gridSerializer;
		}

		// Token: 0x0600A258 RID: 41560 RVA: 0x0041AD64 File Offset: 0x00418F64
		public static SPListItemCollection GetListCollectionForView(SPList list, SPView view)
		{
			SPListItemCollection items;
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "Querying data for HierarchyTasksService.GetGridSerializerForList for list: {0}", new object[] { list.ID.ToString() })))
			{
				SPQuery spquery = new SPQuery(view);
				QueryViewFieldsHandler queryViewFieldsHandler = new QueryViewFieldsHandler(spquery.ViewFields);
				if (!string.IsNullOrEmpty(spquery.Query))
				{
					XDocument xdocument = XDocument.Parse("<Query>" + spquery.Query + "</Query>");
					queryViewFieldsHandler.ViewFieldNames.AddRange(from xattr in xdocument.Descendants("OrderBy").Descendants<XElement>("FieldRef").Attributes("Name")
						select xattr.Value);
					xdocument.Descendants("Where").Remove<XElement>();
					spquery.Query = xdocument.ToString();
				}
				HierarchyIntrinsicFields intrinsicFieldsFromView = HierarchyIntrinsicFields.GetIntrinsicFieldsFromView(view);
				queryViewFieldsHandler.ViewFieldNames.AddRange(new string[] { "ID", intrinsicFieldsFromView.ParentID, intrinsicFieldsFromView.Order });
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
				spquery.ViewFields = queryViewFieldsHandler.ComplementViewFields();
				spquery.RowLimit = uint.MaxValue;
				spquery.DatesInUtc = true;
				items = list.GetItems(spquery);
			}
			return items;
		}

		// Token: 0x04005D3C RID: 23868
		private const string SERVICE_URL = "HierarchyTasksService.ashx";
	}
}
