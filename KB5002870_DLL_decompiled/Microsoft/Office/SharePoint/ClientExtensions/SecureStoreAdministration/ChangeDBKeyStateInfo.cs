using System;
using System.Globalization;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Internal.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.SharePoint.ClientExtensions.SecureStoreAdministration;

public class ChangeDBKeyStateInfo : GlobalAdminPageBase
{
	protected EncodedLiteral topLegend1;

	protected EncodedLiteral KeyManagementPageTitle;

	protected Button OkButton;

	public override string PageToRedirectOnCancel => string.Empty;

	protected string ServiceAppId
	{
		get
		{
			return (string)((Control)(object)this).ViewState["AppId"];
		}
		set
		{
			((Control)(object)this).ViewState["AppId"] = value;
		}
	}

	protected bool IsPopupDialogUI
	{
		get
		{
			return (bool)((Control)(object)this).ViewState["IsPopUI"];
		}
		set
		{
			((Control)(object)this).ViewState["IsPopUI"] = value;
		}
	}

	protected override void OnInit(EventArgs e)
	{
		((Page)this).OnInit(e);
	}

	protected override void OnLoad(EventArgs e)
	{
		((GlobalAdminPageBase)this).OnLoad(e);
		SPScenarioContext context = SPScenarioContext.GetContext((Page)(object)this, CultureInfo.CurrentUICulture);
		if (context != null)
		{
			ServiceAppId = context.RetrieveDataFromSessionState("AppId") as string;
			KeyManagementMode keyManagementMode = (KeyManagementMode)context.RetrieveDataFromSessionState("Mode");
			if (keyManagementMode == KeyManagementMode.RefreshKey)
			{
				((Literal)(object)topLegend1).Text = SPHttpUtility.NoEncode(Resources.ResourceManager.GetString("SSSAdmin_RefreshKeyErrorMessage", CultureInfo.CurrentUICulture));
				((Literal)(object)KeyManagementPageTitle).Text = SPHttpUtility.NoEncode(Resources.ResourceManager.GetString("SSSAdmin_RefreshKeyPageTitle", CultureInfo.CurrentUICulture));
			}
			IsPopupDialogUI = (bool)context.RetrieveDataFromSessionState("IsPopUI");
		}
		else
		{
			SSSAdminHelper.ScenarioIdErrorHandler(this, "OnLoad");
		}
	}

	protected void OkButton_Click(object sender, EventArgs e)
	{
		if (IsPopupDialogUI)
		{
			SSSAdminHelper.RegisterScriptToCloseDialog(((Control)(object)this).Page);
		}
		else
		{
			SPUtility.Redirect("ManageSSSvcApplication.aspx?AppId=" + ServiceAppId, (SPRedirectFlags)1, HttpContext.Current);
		}
	}
}
