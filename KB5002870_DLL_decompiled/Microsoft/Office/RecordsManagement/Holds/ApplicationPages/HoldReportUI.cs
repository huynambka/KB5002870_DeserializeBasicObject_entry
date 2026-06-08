using System;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.RecordsManagement.Holds.ApplicationPages;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class HoldReportUI : LayoutsPageBase
{
	private const string s_strOperationParameter = "operation";

	private const string s_strGotoHoldsList = "gotoholdslist";

	protected Label lbDescription;

	protected override void OnInit(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnInit(e);
		SPWeb contextWeb = SPControl.GetContextWeb(((Control)(object)this).Context);
		string text = ((Page)this).Request.QueryString["operation"];
		if (!string.IsNullOrEmpty(text) && string.Compare(text, "gotoholdslist", StringComparison.OrdinalIgnoreCase) == 0)
		{
			SPList holdsList = Hold.GetHoldsList(contextWeb);
			SPUtility.Redirect(holdsList.DefaultViewUrl, (SPRedirectFlags)16, ((Control)(object)this).Context);
		}
		SPList holdReportsList = Hold.GetHoldReportsList(contextWeb);
		SPUtility.Redirect(holdReportsList.DefaultViewUrl, (SPRedirectFlags)16, ((Control)(object)this).Context);
	}
}
