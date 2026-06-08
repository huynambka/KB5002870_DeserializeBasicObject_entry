using System;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Internal.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.SharePoint.ClientExtensions.SecureStoreAdministration;

public class CreateSSSApplicationStateInfo : GlobalAdminPageBase
{
	protected EncodedLiteral stateInfoLiteral;

	protected PageLevelError pageLevelError;

	protected EncodedLiteral pageTitle;

	protected EncodedLiteral pageTitleInTitleArea;

	public override string PageToRedirectOnCancel => "/Applications.aspx";

	protected override void OnInit(EventArgs e)
	{
		((Page)this).OnInit(e);
	}

	protected override void OnLoad(EventArgs e)
	{
		((GlobalAdminPageBase)this).OnLoad(e);
		if (((Control)(object)this).Page.IsPostBack)
		{
			return;
		}
		SPScenarioContext context = SPScenarioContext.GetContext((Page)(object)this, CultureInfo.CurrentUICulture);
		if (context != null)
		{
			((Literal)(object)stateInfoLiteral).Text = context.RetrieveDataFromSessionState("StateInfo") as string;
			AdminMode adminMode = (AdminMode)context.RetrieveDataFromSessionState("Mode");
			if (adminMode == AdminMode.Edit)
			{
				((Literal)(object)pageTitle).Text = Resources.ResourceManager.GetString("SSSAdmin_EditSSSvcAppPageTitle");
			}
		}
		else
		{
			SSSAdminHelper.ScenarioIdErrorHandler(this, "OnLoad");
		}
	}

	protected void OkButton_Click(object sender, EventArgs e)
	{
		((Control)(object)this).Page.Response.Clear();
		((Control)(object)this).Page.Response.Write("<script type=\"text/javascript\">window.frameElement.commitPopup();</script>");
		((Control)(object)this).Page.Response.End();
	}
}
