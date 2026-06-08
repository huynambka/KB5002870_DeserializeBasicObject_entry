using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.ServiceModel;
using System.ServiceModel.Security;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.Office.SecureStoreService.Server;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.SharePoint.ClientExtensions.SecureStoreAdministration;
using Microsoft.Office.SharePoint.ClientExtensions.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.SharePoint.ClientExtensions.TenantSecureStoreAdministration;

public class ManageTargetApplication : SSSAdminBasePage, IPostBackEventHandler
{
	protected EncodedLiteral TargetAppPageTitle;

	protected EncodedLiteral TargetAppPageTitleInTitleArea;

	protected EncodedLiteral TargetAppPageDescription;

	protected EncodedLiteral CredentialFieldSectionDescription;

	protected EncodedLiteral CredentialFieldSectionDescriptionForEdit;

	protected PageLevelError pageLevelError;

	protected Label pageLevelErrorLabel;

	protected Button BtnOK;

	protected TargetAppGeneralSettingsSection GeneralSettingsSection;

	protected CredentialFieldSettingsSection CredentialFieldSettingsSection;

	protected AdministratorSettingsSection AdministratorSettingsSection;

	public override string PageToRedirectOnCancel => "TA_ManageSSSvcApplication.aspx";

	private AdminMode PageMode
	{
		get
		{
			if (string.IsNullOrEmpty(TargetAppId))
			{
				return AdminMode.Create;
			}
			return AdminMode.Edit;
		}
	}

	private string TargetAppId => ((Control)(object)this).Page.Request["TargetAppId"];

	protected override void OnLoad(EventArgs e)
	{
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			base.DefaultControlName = BtnOK.UniqueID;
			base.OnLoad(e);
			if (!((Control)(object)this).Page.IsPostBack)
			{
				if (SSSAdminHelper.EnsurePrerequisite(base.CurrentProxy, out var errorMessage) != PrerequisiteStatus.fine)
				{
					if (SPUtility.ContextCompatibilityLevel == 14)
					{
						pageLevelError.ErrorText = errorMessage;
					}
					else
					{
						pageLevelErrorLabel.Text = errorMessage;
					}
					BtnOK.Enabled = false;
					return;
				}
				AdministratorSettingsSection.IsSettingPermission = false;
				AdministratorSettingsSection.IsPartitioned = true;
				if (PageMode == AdminMode.Edit)
				{
					InitializeForEditMode();
				}
				else
				{
					InitializeForCreateMode();
				}
			}
			else
			{
				AdministratorSettingsSection.CurrentApplicationType = GeneralSettingsSection.CurrentApplicationType;
			}
			GeneralSettingsSection.CurrentProxy = base.CurrentProxy;
		}
		catch (CommunicationException ex)
		{
			ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "Error occured in Secure Store. Error message: {0}.", ex.ToString());
			if (SPUtility.ContextCompatibilityLevel == 14)
			{
				pageLevelError.ErrorText = Resources.ResourceManager.GetString("SSSAdmin_ServiceInstanceNotResponding");
			}
			else
			{
				pageLevelErrorLabel.Text = Resources.ResourceManager.GetString("SSSAdmin_ServiceInstanceNotResponding");
			}
			BtnOK.Enabled = false;
		}
	}

	protected void BtnOK_Click(object sender, EventArgs e)
	{
		//IL_014e: Expected O, but got Unknown
		try
		{
			if (!((Control)(object)this).Page.IsValid || !SPUtility.ValidateFormDigest())
			{
				return;
			}
			string errorMessage;
			TargetApplication targetApplication = GeneralSettingsSection.GetTargetApplication(out errorMessage);
			if (targetApplication == null)
			{
				if (SPUtility.ContextCompatibilityLevel == 14)
				{
					pageLevelError.ErrorText = errorMessage;
				}
				else
				{
					pageLevelErrorLabel.Text = SPHttpUtility.HtmlEncode(errorMessage);
				}
				return;
			}
			DataTable fieldsInDataTable = CredentialFieldSettingsSection.GetFieldsInDataTable(out errorMessage);
			if (fieldsInDataTable == null)
			{
				if (SPUtility.ContextCompatibilityLevel == 14)
				{
					pageLevelError.ErrorText = errorMessage;
				}
				else
				{
					pageLevelErrorLabel.Text = errorMessage;
				}
				return;
			}
			List<TargetApplicationField> list = SSSAdminHelper.ConstructCredentialFields(fieldsInDataTable);
			if (list == null)
			{
				if (SPUtility.ContextCompatibilityLevel == 14)
				{
					pageLevelError.ErrorText = Resources.ResourceManager.GetString("SSSAdmin_SpecifyOneOrMoreFields");
				}
				else
				{
					pageLevelErrorLabel.Text = Resources.ResourceManager.GetString("SSSAdmin_SpecifyOneOrMoreFields");
				}
				return;
			}
			TargetApplicationClaims applicationClaims = AdministratorSettingsSection.GetApplicationClaims();
			if (PageMode == AdminMode.Create)
			{
				base.CurrentProxy.CreateApplication(targetApplication, (IList<TargetApplicationField>)list, applicationClaims);
			}
			else
			{
				base.CurrentProxy.UpdateApplication(targetApplication, (IList<TargetApplicationField>)list, applicationClaims);
			}
			SPUtility.Redirect("sssvc/TA_ManageSSSvcApplication.aspx", (SPRedirectFlags)5, HttpContext.Current);
		}
		catch (SecurityNegotiationException)
		{
			ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "The current user does not have the corresponding access right for secure store service application.");
			SPUtility.HandleAccessDenied((Exception)new UnauthorizedAccessException());
		}
		catch (SecureStoreException ex2)
		{
			SecureStoreException ex3 = ex2;
			ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Cannot create/update Secure Store Target Application with errors: {0}", ((Exception)(object)ex3).Message);
			if (SPUtility.ContextCompatibilityLevel == 14)
			{
				pageLevelError.ErrorText = ((Exception)(object)ex3).Message;
			}
			else
			{
				pageLevelErrorLabel.Text = ((Exception)(object)ex3).Message;
			}
			BtnOK.Enabled = false;
		}
		catch (InvalidOperationException ex4)
		{
			ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Cannot create/update Secure Store Target Application with errors: {0}", ex4.Message);
			if (SPUtility.ContextCompatibilityLevel == 14)
			{
				pageLevelError.ErrorText = ex4.Message;
			}
			else
			{
				pageLevelErrorLabel.Text = ex4.Message;
			}
			BtnOK.Enabled = false;
		}
		catch (FormatException ex5)
		{
			if (SPUtility.ContextCompatibilityLevel == 14)
			{
				pageLevelError.ErrorText = ex5.Message;
			}
			else
			{
				pageLevelErrorLabel.Text = ex5.Message;
			}
		}
		catch (CommunicationException ex6)
		{
			ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "Error occured while create / update Secure store target application in Secure Store. Error message: {0}.", ex6.ToString());
			if (SPUtility.ContextCompatibilityLevel == 14)
			{
				pageLevelError.ErrorText = Resources.ResourceManager.GetString("SSSAdmin_ServiceInstanceNotResponding");
			}
			else
			{
				pageLevelErrorLabel.Text = Resources.ResourceManager.GetString("SSSAdmin_ServiceInstanceNotResponding");
			}
			BtnOK.Enabled = false;
		}
	}

	private void InitializeForCreateMode()
	{
		((Control)(object)CredentialFieldSectionDescriptionForEdit).Visible = false;
		((Control)(object)CredentialFieldSectionDescription).Visible = true;
		GeneralSettingsSection.ControlMode = AdminMode.Create;
		AdministratorSettingsSection.ControlMode = AdminMode.Create;
		bool? flag = ((SPPersistedObject)SPFarm.Local).Properties["DisableMultiTargetAppTypeInSSS"] as bool?;
		if (!flag.HasValue)
		{
			flag = false;
		}
		if (flag == true)
		{
			AdministratorSettingsSection.CurrentApplicationType = (TargetApplicationType)5;
		}
		else
		{
			AdministratorSettingsSection.CurrentApplicationType = (TargetApplicationType)0;
		}
		CredentialFieldSettingsSection.ControlMode = AdminMode.Create;
	}

	private void InitializeForEditMode()
	{
		//IL_01ae: Expected O, but got Unknown
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			TargetApplication application = base.CurrentProxy.GetApplication(TargetAppId);
			if (application == null)
			{
				if (SPUtility.ContextCompatibilityLevel == 14)
				{
					pageLevelError.ErrorText = string.Format(CultureInfo.CurrentUICulture, Resources.ResourceManager.GetString("SSSAdmin_TargetAppNotFound", CultureInfo.CurrentUICulture), new object[1] { TargetAppId });
				}
				else
				{
					pageLevelErrorLabel.Text = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.CurrentUICulture, Resources.ResourceManager.GetString("SSSAdmin_TargetAppNotFound", CultureInfo.CurrentUICulture), new object[1] { TargetAppId }));
				}
				return;
			}
			GeneralSettingsSection.CurrentTargetApplication = application;
			GeneralSettingsSection.ControlMode = AdminMode.Edit;
			AdministratorSettingsSection.CurrentApplicationType = application.Type;
			AdministratorSettingsSection.ControlMode = AdminMode.Edit;
			CredentialFieldSettingsSection.ControlMode = AdminMode.Edit;
			((Literal)(object)TargetAppPageTitle).Text = SPHttpUtility.HtmlEncode(Resources.ResourceManager.GetString("SSSAdmin_EditTargetAppPageTitle", CultureInfo.CurrentUICulture));
			((Literal)(object)TargetAppPageTitleInTitleArea).Text = SPHttpUtility.HtmlEncode(Resources.ResourceManager.GetString("SSSAdmin_EditTargetAppPageTitle", CultureInfo.CurrentUICulture));
			((Literal)(object)TargetAppPageDescription).Text = SPHttpUtility.HtmlEncode(Resources.ResourceManager.GetString("SSSAdmin_EditTargetAppPageTopLegend", CultureInfo.CurrentUICulture));
			((Control)(object)CredentialFieldSectionDescriptionForEdit).Visible = true;
			((Control)(object)CredentialFieldSectionDescription).Visible = false;
			TargetApplicationClaims applicationClaims = base.CurrentProxy.GetApplicationClaims(TargetAppId);
			AdministratorSettingsSection.CurrentApplicationClaims = applicationClaims;
			IList<TargetApplicationField> applicationFields = base.CurrentProxy.GetApplicationFields(TargetAppId);
			CredentialFieldSettingsSection.TargetApplicationFields = applicationFields;
		}
		catch (SecureStoreException ex)
		{
			SecureStoreException ex2 = ex;
			ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Cannot retrieve Secure Store Target Application - {0}. Errors: {1}", TargetAppId, ((Exception)(object)ex2).Message);
			if (SPUtility.ContextCompatibilityLevel == 14)
			{
				pageLevelError.ErrorText = string.Format(CultureInfo.CurrentUICulture, Resources.ResourceManager.GetString("SSSAdmin_TargetAppNotFound", CultureInfo.CurrentUICulture), new object[1] { TargetAppId });
			}
			else
			{
				pageLevelErrorLabel.Text = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.CurrentUICulture, Resources.ResourceManager.GetString("SSSAdmin_TargetAppNotFound", CultureInfo.CurrentUICulture), new object[1] { TargetAppId }));
			}
		}
		catch (FaultException)
		{
			ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Failed to retrieve Target Application " + TargetAppId);
			if (SPUtility.ContextCompatibilityLevel == 14)
			{
				pageLevelError.ErrorText = string.Format(CultureInfo.CurrentUICulture, Resources.ResourceManager.GetString("SSSAdmin_TargetAppNotFound", CultureInfo.CurrentUICulture), new object[1] { TargetAppId });
			}
			else
			{
				pageLevelErrorLabel.Text = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.CurrentUICulture, Resources.ResourceManager.GetString("SSSAdmin_TargetAppNotFound", CultureInfo.CurrentUICulture), new object[1] { TargetAppId }));
			}
		}
		catch (SecurityNegotiationException)
		{
			ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "The current user does not have rights to access secure store target application " + TargetAppId);
			SPUtility.HandleAccessDenied((Exception)new UnauthorizedAccessException());
		}
		catch (CommunicationException ex5)
		{
			ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "Error occured in Secure Store. Error message: {0}.", ex5.ToString());
			if (SPUtility.ContextCompatibilityLevel == 14)
			{
				pageLevelError.ErrorText = Resources.ResourceManager.GetString("SSSAdmin_ServiceInstanceNotResponding");
			}
			else
			{
				pageLevelErrorLabel.Text = Resources.ResourceManager.GetString("SSSAdmin_ServiceInstanceNotResponding");
			}
			BtnOK.Enabled = false;
		}
	}

	public void RaisePostBackEvent(string eventArgument)
	{
		if (string.IsNullOrEmpty(eventArgument))
		{
			throw new ArgumentNullException("eventArgument");
		}
		try
		{
			CredentialFieldSettingsSection.RaisePostBackEvent(eventArgument);
		}
		catch (FormatException)
		{
			ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Monitorable, "Field Id is in an invalid format.");
		}
	}
}
