using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.ApplicationPages;

namespace Microsoft.SharePoint.WebControls;

internal class SPSlowestPageView : HealthReportView
{
	private static string[] s_Columns = new string[8] { "Url", "AverageDuration", "MinimumDuration", "MaximumDuration", "AverageQueryCount", "MinimumQueryCount", "MaximumQueryCount", "TotalPageHits" };

	public override string ReportName => SPHealthReportStore.SLOWESTPAGE;

	public override void SetGridViewDisplayFields(GridView view)
	{
		if (view != null)
		{
			HyperLinkField hyperLinkField = new HyperLinkField();
			hyperLinkField.DataTextField = s_Columns[0] + "_TrimmedUrl";
			hyperLinkField.SortExpression = s_Columns[0];
			hyperLinkField.DataNavigateUrlFields = new string[1] { s_Columns[0] };
			hyperLinkField.HeaderText = AdminUtil.GetResource("farmHealthReport_SlowestPage_UrlColumn");
			hyperLinkField.HeaderStyle.CssClass = "ms-vh2-nofilter ms-vh2-gridview";
			hyperLinkField.ItemStyle.HorizontalAlign = HorizontalAlign.Left;
			view.Columns.Add(hyperLinkField);
			BoundField boundField = new BoundField();
			boundField.DataField = s_Columns[1];
			boundField.SortExpression = s_Columns[1];
			boundField.DataFormatString = "{0:F3}";
			boundField.HeaderText = AdminUtil.GetResource("farmHealthReport_SlowestPage_AvgDurationColumn");
			boundField.HeaderStyle.CssClass = "ms-vh2-nofilter-notextalign ms-vh2-gridview";
			view.Columns.Add(boundField);
			BoundField boundField2 = new BoundField();
			boundField2.DataField = s_Columns[2];
			boundField2.SortExpression = s_Columns[2];
			boundField2.DataFormatString = "{0:F3}";
			boundField2.HeaderText = AdminUtil.GetResource("farmHealthReport_SlowestPage_MinDurationColumn");
			boundField2.HeaderStyle.CssClass = "ms-vh2-nofilter-notextalign ms-vh2-gridview";
			view.Columns.Add(boundField2);
			BoundField boundField3 = new BoundField();
			boundField3.DataField = s_Columns[3];
			boundField3.SortExpression = s_Columns[3];
			boundField3.DataFormatString = "{0:F3}";
			boundField3.HeaderText = AdminUtil.GetResource("farmHealthReport_SlowestPage_MaxDurationColumn");
			boundField3.HeaderStyle.CssClass = "ms-vh2-nofilter-notextalign ms-vh2-gridview";
			view.Columns.Add(boundField3);
			BoundField boundField4 = new BoundField();
			boundField4.DataField = s_Columns[4];
			boundField4.SortExpression = s_Columns[4];
			boundField4.HeaderText = AdminUtil.GetResource("farmHealthReport_SlowestPage_AvgSQLColumn");
			boundField4.HeaderStyle.CssClass = "ms-vh2-nofilter-notextalign ms-vh2-gridview";
			view.Columns.Add(boundField4);
			BoundField boundField5 = new BoundField();
			boundField5.DataField = s_Columns[5];
			boundField5.SortExpression = s_Columns[5];
			boundField5.HeaderText = AdminUtil.GetResource("farmHealthReport_SlowestPage_MinSQLColumn");
			boundField5.HeaderStyle.CssClass = "ms-vh2-nofilter-notextalign ms-vh2-gridview";
			view.Columns.Add(boundField5);
			BoundField boundField6 = new BoundField();
			boundField6.DataField = s_Columns[6];
			boundField6.SortExpression = s_Columns[6];
			boundField6.HeaderText = AdminUtil.GetResource("farmHealthReport_SlowestPage_MaxSQLColumn");
			boundField6.HeaderStyle.CssClass = "ms-vh2-nofilter-notextalign ms-vh2-gridview";
			view.Columns.Add(boundField6);
			BoundField boundField7 = new BoundField();
			boundField7.DataField = s_Columns[7];
			boundField7.SortExpression = s_Columns[7];
			boundField7.HeaderText = AdminUtil.GetResource("farmHealthReport_SlowestPage_TotalPageHitsColumn");
			boundField7.HeaderStyle.CssClass = "ms-vh2-nofilter-notextalign ms-vh2-gridview";
			view.Columns.Add(boundField7);
		}
	}
}
