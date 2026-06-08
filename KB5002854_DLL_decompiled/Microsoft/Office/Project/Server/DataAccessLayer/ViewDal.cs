using Microsoft.Office.Project.Server.DataAccessLayer.Generated;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.DataAccessLayer;

internal class ViewDal : ViewDalBase
{
	private static TableInfo tiMSP_WEB_VIEW_REPORTS = new TableInfo("MSP_WEB_VIEW_REPORTS", new string[16]
	{
		"WVIEW_UID", "WVIEW_NAME", "WVIEW_DESCRIPTION", "WVIEW_TYPE", "WVIEW_DISPLAY_TYPE", "WGANTT_SCHEME_UID", "WTABLE_UID", "WVIEW_FILTER", "WVIEW_PATH", "WGROUP_SCHEME_UID",
		"WVIEW_TIMESTAMP", "WVIEW_GROUPING_SORTING_PARAMS", "WVIEW_FILTER_BY_RBS", "WVIEW_OUTLINE_LEVEL", "WVIEW_SPLITTER_POS", "WVIEW_DEFAULT_LAYOUT"
	}, new string[1] { "WVIEW_UID" }, hasShadowTable: false, hasTimestamps: true);

	private static TableInfo tiMSP_WEB_VIEW_REPORTS_FIELDS = new TableInfo("MSP_WEB_VIEW_REPORTS_FIELDS", new string[8] { "WFIELD_UID", "WVIEW_UID", "WVIEW_FIELD_ORDER", "WVIEW_FIELD_WIDTH", "WVIEW_FIELD_AUTOSIZE", "WVIEW_FIELD_CUSTOM_LABEL", "WVIEW_FIELD_IS_READ_ONLY", "WVIEW_FIELD_IS_HIDDEN" }, new string[2] { "WFIELD_UID", "WVIEW_UID" }, hasShadowTable: false, hasTimestamps: true);

	private static TableInfo tiMSP_WEB_SECURITY_CATEGORY_OBJECTS = new TableInfo("MSP_WEB_SECURITY_CATEGORY_OBJECTS", new string[3] { "WSEC_CAT_UID", "WSEC_OBJ_TYPE_UID", "WSEC_OBJ_UID" }, new string[3] { "WSEC_CAT_UID", "WSEC_OBJ_TYPE_UID", "WSEC_OBJ_UID" }, hasShadowTable: false, hasTimestamps: true);

	internal ViewDal(DAL dal, DataStoreEnum store)
		: base(dal, store)
	{
	}

	public void UpdateViewReportsDataSetToDatabase(PWAViewReportsDataSet ds)
	{
		if (ds.ViewReports.Rows.Count > 0)
		{
			UpdateDataTable(tiMSP_WEB_VIEW_REPORTS, ds.ViewReports);
		}
		if (ds.ViewReportFields.Rows.Count > 0)
		{
			UpdateDataTable(tiMSP_WEB_VIEW_REPORTS_FIELDS, ds.ViewReportFields);
		}
		if (ds.SecurityCategoryObjects.Rows.Count > 0)
		{
			UpdateDataTable(tiMSP_WEB_SECURITY_CATEGORY_OBJECTS, ds.SecurityCategoryObjects);
		}
	}
}
