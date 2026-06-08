using System;
using System.Globalization;
using System.ServiceModel.Security;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.SecureStoreService.Server;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.SharePoint.ClientExtensions.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.SharePoint.ClientExtensions.SecureStoreAdministration;

public class ManageTargetApplicationInstance : SSSAdminBasePage
{
	protected EncodedLiteral TargetAppPageTitle;

	protected EncodedLiteral TargetAppPageTitleInTitleArea;

	protected EncodedLiteral TargetAppPageTopLegend;

	protected EncodedLiteral TicketTimeoutDescription;

	protected PageLevelError pageLevelError;

	protected Button BtnOK;

	protected TargetAppGeneralSettingsSection GeneralSettingsSection;

	public override string PageToRedirectOnCancel => "ManageSSSvcApplication.aspx?AppId=" + SPHttpUtility.UrlKeyValueEncode(base.ServiceAppId);

	private AdminMode PageMode
	{
		get
		{
			if (string.IsNullOrEmpty(base.TargetAppId))
			{
				return AdminMode.Create;
			}
			return AdminMode.Edit;
		}
	}

	protected override bool AccessibleByDelegatedAdminGroup => true;

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		SPScenarioContext context = SPScenarioContext.GetContext((Page)(object)this, CultureInfo.CurrentUICulture);
		if (context != null)
		{
			BtnOK.Text = Resources.ResourceManager.GetString("SSSAdmin_WizardPage_NextButtonNext_Text", CultureInfo.CurrentUICulture);
			if ((SPPersistedObject)null == (SPPersistedObject)(object)base.CurrentProxy)
			{
				BtnOK.Enabled = false;
				return;
			}
			GeneralSettingsSection.CurrentProxy = base.CurrentProxy;
			if (((Control)(object)this).Page.IsPostBack)
			{
				return;
			}
			if (SSSAdminHelper.EnsurePrerequisite(base.CurrentProxy, out var errorText) != PrerequisiteStatus.fine)
			{
				BtnOK.Enabled = false;
				pageLevelError.ErrorText = errorText;
				return;
			}
			context.PersistDataToSessionState("AppId", (object)base.ServiceAppId);
			if (PageMode == AdminMode.Edit)
			{
				if (string.IsNullOrEmpty(base.TargetAppId))
				{
					pageLevelError.ErrorText = Resources.ResourceManager.GetString("SSSAdmin_NoTargetAppId", CultureInfo.CurrentUICulture);
					BtnOK.Enabled = false;
					return;
				}
				TargetApplication application = base.CurrentProxy.GetApplication(base.TargetAppId);
				if (application == null)
				{
					ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "Cannot find Secure Store Target Application: {0}", base.TargetAppId);
					pageLevelError.ErrorText = string.Format(CultureInfo.CurrentUICulture, Resources.ResourceManager.GetString("SSSAdmin_TargetAppNotFound", CultureInfo.CurrentUICulture), new object[1] { base.TargetAppId });
					return;
				}
				((Literal)(object)TargetAppPageTitle).Text = Resources.ResourceManager.GetString("SSSAdmin_EditTargetAppPageTitle", CultureInfo.CurrentUICulture);
				((Literal)(object)TargetAppPageTitleInTitleArea).Text = Resources.ResourceManager.GetString("SSSAdmin_EditTargetAppPageTitle", CultureInfo.CurrentUICulture);
				((Literal)(object)TargetAppPageTopLegend).Text = Resources.ResourceManager.GetString("SSSAdmin_EditTargetAppPageTopLegend", CultureInfo.CurrentUICulture);
				GeneralSettingsSection.CurrentTargetApplication = application;
				GeneralSettingsSection.ControlMode = AdminMode.Edit;
				context.PersistDataToSessionState("TargetApplicationFields", (object)base.CurrentProxy.GetApplicationFields(base.TargetAppId));
				context.PersistDataToSessionState("Claims", (object)base.CurrentProxy.GetApplicationClaims(base.TargetAppId));
				context.PersistDataToSessionState("TargetAppId", (object)base.TargetAppId);
			}
			else
			{
				GeneralSettingsSection.ControlMode = AdminMode.Create;
			}
			context.PersistDataToSessionState("Mode", (object)PageMode);
		}
		else
		{
			SSSAdminHelper.ScenarioIdErrorHandler(this, "OnLoad");
		}
	}

	protected void BtnOK_Click(object sender, EventArgs e)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (!((Control)(object)this).Page.IsValid || !SPUtility.ValidateFormDigest())
			{
				return;
			}
			SPScenarioContext context = SPScenarioContext.GetContext((Page)(object)this, CultureInfo.CurrentUICulture);
			if (context != null)
			{
				string errorText;
				TargetApplication targetApplication = GeneralSettingsSection.GetTargetApplication(out errorText);
				if (targetApplication != null)
				{
					context.PersistDataToSessionState("ApplicationType", (object)targetApplication.Type);
					context.PersistDataToSessionState("TargetApplication", (object)targetApplication);
					string text = context.TransitionToNextPage(false);
					SPUtility.Redirect(text + "&appid=" + base.ServiceAppId, (SPRedirectFlags)1, HttpContext.Current);
				}
				else
				{
					pageLevelError.ErrorText = errorText;
				}
			}
			else
			{
				SSSAdminHelper.ScenarioIdErrorHandler(this, "BtnOK_Click");
			}
		}
		catch (SecurityNegotiationException)
		{
			ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "The current user does not have the corresponding access right for secure store service application {0}.", new object[1] { base.ServiceAppId }));
			SPUtility.HandleAccessDenied((Exception)new UnauthorizedAccessException());
		}
	}
}
