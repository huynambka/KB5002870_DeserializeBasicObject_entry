using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.ApplicationPages;

namespace Microsoft.SharePoint.WebControls;

internal class SPActiveUsersView : HealthReportView
{
	private static string[] s_Columns = new string[4] { "User", "Hits", "LastAccessTime", "SuccessRate" };

	public override string ReportName => SPHealthReportStore.TOPACTIVEUSER;

	public override void SetGridViewDisplayFields(GridView view)
	{
		if (view != null)
		{
			BoundField boundField = new BoundField();
			boundField.HtmlEncode = true;
			boundField.DataField = s_Columns[0];
			boundField.SortExpression = s_Columns[0];
			boundField.HeaderText = AdminUtil.GetResource("farmHealthReport_TopActiveUser_UserColumn");
			boundField.HeaderStyle.CssClass = "ms-vh2-nofilter ms-vh2-gridview";
			boundField.ItemStyle.HorizontalAlign = HorizontalAlign.Left;
			view.Columns.Add(boundField);
			BoundField boundField2 = new BoundField();
			boundField2.DataField = s_Columns[1];
			boundField2.SortExpression = s_Columns[1];
			boundField2.HeaderText = AdminUtil.GetResource("farmHealthReport_TopActiveUser_HitsColumn");
			boundField2.HeaderStyle.CssClass = "ms-vh2-nofilter-notextalign ms-vh2-gridview";
			view.Columns.Add(boundField2);
			BoundField boundField3 = new BoundField();
			boundField3.DataField = s_Columns[2];
			boundField3.SortExpression = s_Columns[2];
			boundField3.HeaderText = AdminUtil.GetResource("farmHealthReport_TopActiveUser_LastAccessColumn");
			boundField3.DataFormatString = "{0:" + base.DateTimeFormatString + "}";
			boundField3.HeaderStyle.CssClass = "ms-vh2-nofilter-notextalign ms-vh2-gridview";
			view.Columns.Add(boundField3);
			BoundField boundField4 = new BoundField();
			boundField4.DataField = s_Columns[3];
			boundField4.SortExpression = s_Columns[3];
			boundField4.HeaderText = AdminUtil.GetResource("farmHealthReport_TopActiveUser_SuccessRequestColumn");
			boundField4.DataFormatString = "{0:P2}";
			boundField4.HeaderStyle.CssClass = "ms-vh2-nofilter-notextalign ms-vh2-gridview";
			view.Columns.Add(boundField4);
		}
	}
}
