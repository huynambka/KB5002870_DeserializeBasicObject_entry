using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Discovery.CodeBehind;

public class DiscoverySearchErrorsDialog : LayoutsPageBase
{
	private const string exSuccessCountKey = "exSuccessCount";

	private const string exFailureCountKey = "exFailureCount";

	protected Literal exSuccessCount;

	protected Literal exFailureCount;

	protected override void OnLoad(EventArgs e)
	{
		if (!((Control)(object)this).Page.IsPostBack)
		{
			if (!string.IsNullOrEmpty(((Page)this).Request.QueryString["exSuccessCount"]))
			{
				exSuccessCount.Text = SPHttpUtility.HtmlEncode(((Page)this).Request.QueryString["exSuccessCount"]);
			}
			if (!string.IsNullOrEmpty(((Page)this).Request.QueryString["exFailureCount"]))
			{
				exFailureCount.Text = SPHttpUtility.HtmlEncode(((Page)this).Request.QueryString["exFailureCount"]);
			}
		}
		((LayoutsPageBase)this).OnLoad(e);
	}
}
