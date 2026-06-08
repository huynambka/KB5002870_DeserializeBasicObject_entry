using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class ApplicationCreatedPage : DialogAdminPageBase
{
	protected FormattedString WebServiceNotRunningWarning;

	protected Label ResetLabel;

	protected HyperLink LinkCreateSite;

	protected override string[] RequiredPageParameters => new string[1] { "WebApplicationId" };

	protected override string PageToRedirectOnMissingPageParameter => "/_admin/extendvsoption.aspx";

	protected override void OnLoad(EventArgs e)
	{
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		base.OnLoad(e);
		if (base.IsPostBack)
		{
			return;
		}
		string text = "/_admin/CreateSite.aspx";
		((Control)(object)WebServiceNotRunningWarning).Visible = !SPWebService.IsContentWebServiceRunning;
		LinkCreateSite.NavigateUrl = SPHttpUtility.NoEncode(SPUtilityInternal.AppendQueryStringParameterToUrl(text, "WebApplicationId", (string)ViewState["WebApplicationId"]));
		if (Environment.OSVersion.Version.Major < 6)
		{
			if (SPRequestParameterUtility.GetValue<string>(base.Request, "IisReset") == null)
			{
				ResetLabel.Text = SPHttpUtility.HtmlEncode(GetResource("applicationcreated_resetall"));
			}
			else if ((int)((SPPersistedObject)SPWebServiceInstance.LocalContent).Status == 0)
			{
				ResetLabel.Text = SPHttpUtility.HtmlEncode(GetResource("applicationcreated_resetlocal"));
			}
		}
	}
}
