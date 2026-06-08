using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Security.Principal;
using System.ServiceModel;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.Office.SecureStoreService.Server;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Internal.UI;
using Microsoft.Office.SharePoint.ClientExtensions.WebControls;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.SharePoint.ClientExtensions.SecureStoreAdministration;

public class ManageTargetApplicationClaims : GlobalAdminPageBase
{
	protected EncodedLiteral TargetAppPageTitle;

	protected EncodedLiteral TargetAppPageTitleInTitleArea;

	protected EncodedLiteral TargetAppPageNote1;

	protected PageLevelError pageLevelError;

	protected Button BtnOK;

	protected AdministratorSettingsSection AdministratorSettingsSection;

	private string pageToRedirectOnCancel;

	public override string PageToRedirectOnCancel
	{
		get
		{
			if (string.IsNullOrEmpty(pageToRedirectOnCancel))
			{
				pageToRedirectOnCancel = "ManageSSSvcApplication.aspx?AppId=";
			}
			return pageToRedirectOnCancel;
		}
	}

	private AdminMode PageMode
	{
		get
		{
			return (AdminMode)((Control)(object)this).ViewState["Mode"];
		}
		set
		{
			((Control)(object)this).ViewState["Mode"] = value;
		}
	}

	private string ServiceAppId => ((Control)(object)this).Page.Request["AppId"];

	private string TargetAppId => ((Control)(object)this).Page.Request["TargetAppId"];

	private bool IsSettingPermission
	{
		get
		{
			if (string.IsNullOrEmpty(ServiceAppId) || string.IsNullOrEmpty(TargetAppId))
			{
				return false;
			}
			return true;
		}
	}

	protected override bool AccessibleByDelegatedAdminGroup => true;

	protected override void OnLoad(EventArgs e)
	{
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			((GlobalAdminPageBase)this).OnLoad(e);
			pageToRedirectOnCancel = "ManageSSSvcApplication.aspx?AppId=";
			SPScenarioContext val = null;
			if (IsSettingPermission)
			{
				AdministratorSettingsSection.IsSettingPermission = true;
				pageToRedirectOnCancel += ServiceAppId;
			}
			else
			{
				val = SPScenarioContext.GetContext((Page)(object)this, CultureInfo.CurrentUICulture);
				AdministratorSettingsSection.IsSettingPermission = false;
				pageToRedirectOnCancel += val.RetrieveDataFromSessionState("AppId") as string;
				if (val == null)
				{
					SSSAdminHelper.ScenarioIdErrorHandler(this, "OnLoad");
				}
			}
			if (((Control)(object)this).Page.IsPostBack)
			{
				return;
			}
			if (IsSettingPermission)
			{
				SetPageTitleAndNoteForEditMode();
				string errorMessage = string.Empty;
				SecureStoreServiceApplicationProxy applicationProxy = SSSAdminHelper.GetApplicationProxy(ServiceAppId, out errorMessage);
				if ((SPPersistedObject)(object)applicationProxy == (SPPersistedObject)null)
				{
					pageLevelError.ErrorText = errorMessage;
					BtnOK.Enabled = false;
					return;
				}
				IList<SecureStoreServiceClaim> applicationAdministratorClaims = applicationProxy.GetApplicationAdministratorClaims(TargetAppId);
				if (applicationAdministratorClaims == null)
				{
					pageLevelError.ErrorText = Resources.ResourceManager.GetString("SSSAdmin_NoClaimInContext", CultureInfo.CurrentUICulture);
					BtnOK.Enabled = false;
				}
				else
				{
					AdministratorSettingsSection.AdminClaims = applicationAdministratorClaims;
				}
				return;
			}
			TargetApplicationType currentApplicationType = (TargetApplicationType)val.RetrieveDataFromSessionState("ApplicationType");
			AdministratorSettingsSection.CurrentApplicationType = currentApplicationType;
			PageMode = (AdminMode)val.RetrieveDataFromSessionState("Mode");
			AdministratorSettingsSection.ControlMode = PageMode;
			if (PageMode == AdminMode.Edit)
			{
				SetPageTitleAndNoteForEditMode();
				object obj = val.RetrieveDataFromSessionState("Claims");
				TargetApplicationClaims val2 = (TargetApplicationClaims)((obj is TargetApplicationClaims) ? obj : null);
				if (val2 == null)
				{
					pageLevelError.ErrorText = Resources.ResourceManager.GetString("SSSAdmin_NoClaimInContext", CultureInfo.CurrentUICulture);
					BtnOK.Enabled = false;
				}
				else
				{
					AdministratorSettingsSection.CurrentApplicationClaims = val2;
				}
			}
		}
		catch (CommunicationException ex)
		{
			ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "Error occured while managing Secure Store Application {0}. Error message: {1}.", ServiceAppId, ex.ToString());
			pageLevelError.ErrorText = Resources.ResourceManager.GetString("SSSAdmin_ServiceInstanceNotResponding");
			((DialogMaster)((Control)(object)this).Page.Master).OkButton.Enabled = false;
		}
	}

	private void SetPageTitleAndNoteForEditMode()
	{
		((Control)(object)TargetAppPageNote1).Visible = false;
		((Literal)(object)TargetAppPageTitle).Text = SPHttpUtility.NoEncode(Resources.ResourceManager.GetString("SSSAdmin_EditTargetAppPageTitle", CultureInfo.CurrentUICulture));
		((Literal)(object)TargetAppPageTitleInTitleArea).Text = SPHttpUtility.NoEncode(Resources.ResourceManager.GetString("SSSAdmin_EditTargetAppPageTitle", CultureInfo.CurrentUICulture));
	}

	protected void BtnOK_Click(object sender, EventArgs e)
	{
		//IL_01b6: Expected O, but got Unknown
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Expected O, but got Unknown
		try
		{
			if (!((Control)(object)this).Page.IsValid)
			{
				return;
			}
			SPLongOperation val = new SPLongOperation((Page)(object)this);
			try
			{
				val.Begin();
				if (IsSettingPermission)
				{
					string errorMessage = string.Empty;
					SecureStoreServiceApplicationProxy applicationProxy = SSSAdminHelper.GetApplicationProxy(ServiceAppId, out errorMessage);
					if ((SPPersistedObject)null == (SPPersistedObject)(object)applicationProxy)
					{
						ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "Cannot find Secure Store Service Application Proxy");
						pageLevelError.ErrorText = errorMessage;
						BtnOK.Enabled = false;
						return;
					}
					TargetApplication application = applicationProxy.GetApplication(TargetAppId);
					if (application == null)
					{
						ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "Cannot find Secure Store Target Application: {0}", TargetAppId);
						pageLevelError.ErrorText = string.Format(CultureInfo.CurrentUICulture, Resources.ResourceManager.GetString("SSSAdmin_TargetAppNotFound", CultureInfo.CurrentUICulture), new object[1] { TargetAppId });
						BtnOK.Enabled = false;
						return;
					}
					try
					{
						TargetApplicationClaims applicationClaims = applicationProxy.GetApplicationClaims(TargetAppId);
						List<SecureStoreServiceClaim> list = ConvertToList(applicationClaims.GroupClaims);
						List<SecureStoreServiceClaim> list2 = ConvertToList(applicationClaims.TicketRedeemerClaims);
						List<SecureStoreServiceClaim> list3 = ConvertToList(AdministratorSettingsSection.GetApplicationClaims().AdministratorClaims);
						TargetApplicationClaims val2 = new TargetApplicationClaims((IList<SecureStoreServiceClaim>)list3, (IList<SecureStoreServiceClaim>)list, (IList<SecureStoreServiceClaim>)list2);
						List<TargetApplicationField> list4 = new List<TargetApplicationField>(applicationProxy.GetApplicationFields(TargetAppId));
						applicationProxy.UpdateApplication(application, (IList<TargetApplicationField>)list4, val2);
					}
					catch (CommunicationException ex)
					{
						ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "Error occured in Secure Store Application {0}. Error message: {1}.", ServiceAppId, ex.ToString());
						SPUtility.TransferToErrorPage(Resources.ResourceManager.GetString("SSSAdmin_ServiceInstanceNotResponding", CultureInfo.CurrentUICulture));
					}
					catch (SecureStoreException ex2)
					{
						SecureStoreException ex3 = ex2;
						SPUtility.TransferToErrorPage(((Exception)(object)ex3).Message);
					}
					val.End("ManageSSSvcApplication.aspx?AppId=" + ServiceAppId);
					return;
				}
				SPScenarioContext context = SPScenarioContext.GetContext((Page)(object)this, CultureInfo.CurrentUICulture);
				if (context != null)
				{
					string text = context.RetrieveDataFromSessionState("AppId") as string;
					if (ManageTargetApplication(context))
					{
						val.End("ManageSSSvcApplication.aspx?AppId=" + text);
						return;
					}
					string text2 = context.TransitionToNextPage(false);
					val.End(text2 + "&appid=" + text);
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (CommunicationException ex4)
		{
			ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "Error occured while managing Secure Store Application {0}. Error message: {1}.", ServiceAppId, ex4.ToString());
			SPUtility.TransferToErrorPage(Resources.ResourceManager.GetString("SSSAdmin_ServiceInstanceNotResponding", CultureInfo.CurrentUICulture));
		}
	}

	private static List<SecureStoreServiceClaim> ConvertToList(IList<SecureStoreServiceClaim> claimList)
	{
		return new List<SecureStoreServiceClaim>(claimList);
	}

	private bool ManageTargetApplication(SPScenarioContext context)
	{
		//IL_01ae: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		bool result = true;
		if (!(context.RetrieveDataFromSessionState("FieldDataTable") is DataTable fieldTable))
		{
			context.PersistDataToSessionState("StateInfo", (object)Resources.ResourceManager.GetString("SSSAdmin_NoFieldRetrieved", CultureInfo.CurrentUICulture));
			ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "No Field is retrieved from the context.");
			return false;
		}
		List<TargetApplicationField> list = SSSAdminHelper.ConstructCredentialFields(fieldTable);
		if (list == null)
		{
			context.PersistDataToSessionState("StateInfo", (object)Resources.ResourceManager.GetString("SSSAdmin_NoFieldRetrieved", CultureInfo.CurrentUICulture));
			ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "No Target Application field is created.");
			return false;
		}
		string text = string.Empty;
		try
		{
			TargetApplicationClaims applicationClaims = AdministratorSettingsSection.GetApplicationClaims();
			string errorMessage = string.Empty;
			SecureStoreServiceApplicationProxy applicationProxy = SSSAdminHelper.GetApplicationProxy(context.RetrieveDataFromSessionState("AppId") as string, out errorMessage);
			if ((SPPersistedObject)null == (SPPersistedObject)(object)applicationProxy)
			{
				context.PersistDataToSessionState("StateInfo", (object)Resources.ResourceManager.GetString("SSSAdmin_NoServiceAppProxyFound", CultureInfo.CurrentUICulture));
				ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "Cannot retrieve Secure Store Service Application proxy.");
				return false;
			}
			object obj = context.RetrieveDataFromSessionState("TargetApplication");
			TargetApplication val = (TargetApplication)((obj is TargetApplication) ? obj : null);
			if (val == null)
			{
				context.PersistDataToSessionState("StateInfo", (object)Resources.ResourceManager.GetString("SSSAdmin_NoTargetApplicationRetrieved", CultureInfo.CurrentUICulture));
				ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "Cannot retrieve target application instance from the scenario context");
				return false;
			}
			if (PageMode == AdminMode.Edit)
			{
				applicationProxy.UpdateApplication(val, (IList<TargetApplicationField>)list, applicationClaims);
			}
			else
			{
				applicationProxy.CreateApplication(val, (IList<TargetApplicationField>)list, applicationClaims);
			}
		}
		catch (IdentityNotMappedException ex)
		{
			text = WrapUpFailureMessage(ex.Message, PageMode);
		}
		catch (ArgumentException ex2)
		{
			text = WrapUpFailureMessage(ex2.Message, PageMode);
		}
		catch (SecureStoreException ex3)
		{
			SecureStoreException ex4 = ex3;
			text = WrapUpFailureMessage(((Exception)(object)ex4).Message, PageMode);
		}
		catch (InvalidOperationException ex5)
		{
			text = WrapUpFailureMessage(ex5.Message, PageMode);
		}
		catch (CommunicationException)
		{
			text = WrapUpFailureMessage(Resources.ResourceManager.GetString("SSSAdmin_ServiceInstanceNotResponding"), PageMode);
		}
		finally
		{
			if (!string.IsNullOrEmpty(text))
			{
				context.PersistDataToSessionState("StateInfo", (object)text);
				result = false;
			}
		}
		return result;
	}

	private static string WrapUpFailureMessage(string message, AdminMode pageMode)
	{
		if (pageMode == AdminMode.Create)
		{
			return string.Format(CultureInfo.CurrentUICulture, Resources.ResourceManager.GetString("SSSAdmin_FailedToCreateTargetApplication", CultureInfo.CurrentUICulture), new object[1] { message });
		}
		return string.Format(CultureInfo.CurrentUICulture, Resources.ResourceManager.GetString("SSSAdmin_FailedToUpdateTargetApplication", CultureInfo.CurrentUICulture), new object[1] { message });
	}
}
