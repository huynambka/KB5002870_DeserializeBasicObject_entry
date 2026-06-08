using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.SecureStoreService.Server;
using Microsoft.Office.Server.Internal.UI;
using Microsoft.Office.SharePoint.ClientExtensions.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.SharePoint.ClientExtensions.SecureStoreAdministration;

public class ManageTargetApplicationFields : GlobalAdminPageBase, IPostBackEventHandler
{
	protected EncodedLiteral TargetAppPageTitle;

	protected EncodedLiteral TargetAppPageTitleInTitleArea;

	protected EncodedLiteral TargetAppPageTopLegend;

	protected EncodedLiteral TargetAppPageTopLegendForEdit;

	protected EncodedLiteral TargetAppFieldNote;

	protected PageLevelError pageLevelError;

	protected Button BtnOK;

	protected CredentialFieldSettingsSection CredentialFieldSettingsSection;

	private string pageToRedirectOnCancel;

	public override string PageToRedirectOnCancel => pageToRedirectOnCancel;

	protected override bool AccessibleByDelegatedAdminGroup => true;

	protected override void OnLoad(EventArgs e)
	{
		((GlobalAdminPageBase)this).OnLoad(e);
		SPScenarioContext context = SPScenarioContext.GetContext((Page)(object)this, CultureInfo.CurrentUICulture);
		if (context == null)
		{
			SSSAdminHelper.ScenarioIdErrorHandler(this, "OnLoad");
		}
		if (!((Control)(object)this).Page.IsPostBack)
		{
			AdminMode adminMode = (AdminMode)context.RetrieveDataFromSessionState("Mode");
			CredentialFieldSettingsSection.ControlMode = adminMode;
			if (adminMode == AdminMode.Create)
			{
				((Control)(object)TargetAppPageTopLegendForEdit).Visible = false;
			}
			else
			{
				((Control)(object)TargetAppPageTopLegend).Visible = false;
				((Control)(object)TargetAppFieldNote).Visible = false;
				CredentialFieldSettingsSection.TargetApplicationFields = context.RetrieveDataFromSessionState("TargetApplicationFields") as IList<TargetApplicationField>;
				((Literal)(object)TargetAppPageTitle).Text = Resources.ResourceManager.GetString("SSSAdmin_EditTargetAppPageTitle");
				((Literal)(object)TargetAppPageTitleInTitleArea).Text = Resources.ResourceManager.GetString("SSSAdmin_EditTargetAppPageTitle");
			}
			BtnOK.Text = Resources.ResourceManager.GetString("SSSAdmin_WizardPage_NextButtonNext_Text");
		}
		pageToRedirectOnCancel = "ManageSSSvcApplication.aspx?AppId=" + context.RetrieveDataFromSessionState("AppId");
	}

	protected void BtnOK_Click(object sender, EventArgs e)
	{
		if (((Control)(object)this).Page.IsValid)
		{
			SPScenarioContext context = SPScenarioContext.GetContext((Page)(object)this, CultureInfo.CurrentUICulture);
			if (context == null)
			{
				SSSAdminHelper.ScenarioIdErrorHandler(this, "OnLoad");
			}
			string errorMessage;
			DataTable fieldsInDataTable = CredentialFieldSettingsSection.GetFieldsInDataTable(out errorMessage);
			if (fieldsInDataTable == null)
			{
				pageLevelError.ErrorText = errorMessage;
				return;
			}
			context.PersistDataToSessionState("FieldDataTable", (object)fieldsInDataTable);
			string value = context.TransitionToNextPage(false);
			StringBuilder stringBuilder = new StringBuilder(200);
			stringBuilder.Append(value);
			stringBuilder.Append("&appid=");
			stringBuilder.Append(context.RetrieveDataFromSessionState("AppId") as string);
			SPUtility.Redirect(stringBuilder.ToString(), (SPRedirectFlags)1, HttpContext.Current);
		}
	}

	public void RaisePostBackEvent(string eventArgument)
	{
		if (string.IsNullOrEmpty(eventArgument))
		{
			throw new ArgumentNullException("eventArgument");
		}
		CredentialFieldSettingsSection.RaisePostBackEvent(eventArgument);
	}
}
