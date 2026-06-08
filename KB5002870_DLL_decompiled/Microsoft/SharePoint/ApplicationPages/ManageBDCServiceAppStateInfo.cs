using System;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class ManageBDCServiceAppStateInfo : GlobalAdminPageBase
{
	protected EncodedLiteral PageTitle;

	protected EncodedLiteral stateInfoLiteral;

	protected Button CancelButton;

	protected Label LabelErrorMessage;

	protected override bool AccessibleByDelegatedAdminGroup => false;

	public override string PageToRedirectOnCancel => null;

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (!Page.IsPostBack)
		{
			SPScenarioContext context = SPScenarioContext.GetContext((Page)this, CultureInfo.CurrentUICulture);
			if (context == null)
			{
				ULS.SendTraceTag(962998585u, (ULSCatBase)(object)ULSCat.msoulscat_SPS_BusinessData, (ULSTraceLevel)20, "Invalid scenarioid");
				throw new InvalidOperationException(SPResource.GetString("BDC_NoValidScenarioIdFound", new object[0]));
			}
			BDCPageMode bDCPageMode = (BDCPageMode)context.RetrieveDataFromSessionState("mode");
			if (bDCPageMode == BDCPageMode.Edit)
			{
				((Literal)(object)PageTitle).Text = SPHttpUtility.HtmlEncode(SPResource.GetString("BDC_EditServiceAppPageTitle", new object[0]));
			}
			((Literal)(object)stateInfoLiteral).Text = SPHttpUtility.NoEncode(context.RetrieveDataFromSessionState("state") as string);
		}
	}

	protected void OkButton_Click(object sender, EventArgs e)
	{
		Page.Response.Clear();
		Page.Response.Write("<script type=\"text/javascript\">window.frameElement.commitPopup();</script>");
		Page.Response.End();
	}
}
