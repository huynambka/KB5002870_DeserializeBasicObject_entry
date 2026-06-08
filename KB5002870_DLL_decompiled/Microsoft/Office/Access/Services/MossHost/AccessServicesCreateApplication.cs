using System;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Access.Services.Administration;
using Microsoft.Office.Access.Services.Database;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Internal.UI;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Access.Services.MossHost;

[CLSCompliant(false)]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class AccessServicesCreateApplication : GlobalAdminPageBase
{
	protected TextBox m_asAppName;

	protected IisWebServiceApplicationPoolSection m_applicationPoolSection;

	protected InputDatabase m_applicationDatabaseSection;

	protected CheckBox m_default;

	protected RequiredFieldValidator m_asAppNameValidator;

	protected CustomValidator m_uniqueNameValidator;

	private Guid ApplicationId
	{
		get
		{
			Guid result = Guid.Empty;
			if (((Page)this).Request.QueryString != null)
			{
				string text = ((Page)this).Request.QueryString["appid"];
				if (!string.IsNullOrEmpty(text))
				{
					try
					{
						result = new Guid(text);
					}
					catch (FormatException)
					{
						ULS.SendTraceTag(566081u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "AccessServicesCreateApplication.ApplicationId: invalid application id. id={0}", text);
						throw new ManagementUIException(AccessServerMessageId.ManagementUIInternalError);
					}
				}
			}
			return result;
		}
	}

	protected void CancelButtonClick(object sender, EventArgs e)
	{
		SendResponseForPopUI();
	}

	protected override void OnInit(EventArgs e)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		((Page)this).OnInit(e);
		((DialogMaster)((Control)(object)this).Page.Master).OkButton.Click += OkButton_Click;
	}

	protected override void OnLoad(EventArgs e)
	{
		((GlobalAdminPageBase)this).OnLoad(e);
		if (((Control)(object)this).Page.IsPostBack)
		{
			return;
		}
		Guid applicationId = ApplicationId;
		if (applicationId != Guid.Empty)
		{
			if ((SPPersistedObject)(object)SPFarm.Local == (SPPersistedObject)null)
			{
				ULS.SendTraceTag(566082u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "AccessServicesCreateApplication.OnLoad: Farm not found");
				throw new ManagementUIException(AccessServerMessageId.ManagementUIInternalError);
			}
			AccessServicesWebServiceApplication accessServicesWebServiceApplication = SPFarm.Local.GetObject(applicationId) as AccessServicesWebServiceApplication;
			if (!((SPPersistedObject)(object)accessServicesWebServiceApplication != (SPPersistedObject)null))
			{
				ULS.SendTraceTag(566083u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "AccessServicesCreateApplication.OnLoad: application (id: {0}) not found", applicationId);
				throw new ManagementUIException(AccessServerMessageId.ManagementUIInternalError);
			}
			m_asAppName.Text = ((SPPersistedObject)accessServicesWebServiceApplication).Name;
		}
		else
		{
			m_applicationDatabaseSection.DatabaseName = ServiceDatabase.CreateApplicationDatabaseName();
		}
	}

	public void OnDatabaseServerSubmitted(object source, ServerValidateEventArgs args)
	{
		Guid guid = Guid.NewGuid();
		LoginConfiguration loginCredential = null;
		if (m_applicationDatabaseSection.DatabaseCredentials != null)
		{
			loginCredential = LoginConfiguration.CreateDatabaseServerLogin(m_applicationDatabaseSection.DatabaseServer, guid, m_applicationDatabaseSection.DatabaseCredentials.UserName, m_applicationDatabaseSection.DatabaseCredentials.SecurePassword);
		}
		DatabaseServerConfiguration serverConfiguration = new DatabaseServerConfiguration(guid, m_applicationDatabaseSection.DatabaseServer, loginCredential, encrypt: false, trustServerCertificate: false, null, readOnly: false);
		DatabaseValidationCheckError databaseValidationCheckError = ServiceDatabase.ValidateDatabaseServer(serverConfiguration);
		if (databaseValidationCheckError != DatabaseValidationCheckError.NoError)
		{
			args.IsValid = false;
			switch (databaseValidationCheckError)
			{
			case DatabaseValidationCheckError.UnsupportedVersion:
				m_applicationDatabaseSection.DatabaseServerErrorMessage = StringManager.GetString(StringManager.StringId.ManagementUI_ApplicationDatabase_UnsupportedVersion);
				break;
			case DatabaseValidationCheckError.InsufficientAccess:
				m_applicationDatabaseSection.DatabaseServerErrorMessage = StringManager.GetString(StringManager.StringId.ManagementUI_ApplicationDatabase_InsufficientAccess);
				break;
			case DatabaseValidationCheckError.ServerNotFound:
				m_applicationDatabaseSection.DatabaseServerErrorMessage = StringManager.GetString(StringManager.StringId.ManagementUI_ApplicationDatabase_ServerNotFound);
				break;
			case DatabaseValidationCheckError.SqlAuthDisabled:
				m_applicationDatabaseSection.DatabaseServerErrorMessage = StringManager.GetString(StringManager.StringId.ManagementUI_ApplicationDatabase_SqlAuthDisabled);
				break;
			case DatabaseValidationCheckError.FtsNotInstalled:
				m_applicationDatabaseSection.DatabaseServerErrorMessage = StringManager.GetString(StringManager.StringId.ManagementUI_ApplicationDatabase_FtsNotInstalled);
				break;
			case DatabaseValidationCheckError.AlreadyExists:
			case DatabaseValidationCheckError.NotEmpty:
			case DatabaseValidationCheckError.NotFound:
			case DatabaseValidationCheckError.InvalidSchema:
				break;
			}
		}
	}

	protected void OkButton_Click(object sender, EventArgs e)
	{
		if (((Control)(object)this).Page.IsValid)
		{
			Guid applicationId = ApplicationId;
			if (applicationId == Guid.Empty)
			{
				CreateNewAccessServiceApp();
			}
			SendResponseForPopUI();
		}
	}

	protected void ValidateUniqueName(object sender, ServerValidateEventArgs e)
	{
		if (e == null)
		{
			throw new ArgumentNullException("e");
		}
		if ((SPPersistedObject)(object)SPFarm.Local == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(566084u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "AccessServicesCreateApplication.ValidateUniqueName: Farm not found");
			throw new ManagementUIException(AccessServerMessageId.ManagementUIInternalError);
		}
		string text = m_asAppName.Text.Trim();
		AccessServicesWebServiceApplication applicationByName = AccessServicesWebServiceApplication.GetApplicationByName(text);
		bool isValid = true;
		if ((SPPersistedObject)(object)applicationByName != (SPPersistedObject)null)
		{
			isValid = false;
		}
		e.IsValid = isValid;
		m_uniqueNameValidator.ErrorMessage = StringManager.GetString(StringManager.StringId.Administration_CreateApplication_ApplicationName_AlreadyUsed, StringManager.EncodingType.HtmlEncoding, text);
	}

	private void CreateNewAccessServiceApp()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		AccessServicesWebServiceApplication serviceApplication = null;
		SPLongOperation.Begin((BeginOperation)delegate(SPLongOperation createOperation)
		{
			//IL_02a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0243: Unknown result type (might be due to invalid IL or missing references)
			//IL_0249: Invalid comparison between Unknown and I4
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Expected O, but got Unknown
			try
			{
				string name = m_asAppName.Text.Trim();
				if ((SPPersistedObject)(object)SPFarm.Local == (SPPersistedObject)null)
				{
					ULS.SendTraceTag(566085u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "AccessServicesCreateApplication.CreateNewAccessServiceApp: Farm not found");
					throw new ManagementUIException(AccessServerMessageId.ManagementUIInternalError);
				}
				serviceApplication = AccessServicesWebService.Local.CreateApplication(name, checkIfExist: false, (m_applicationPoolSection == null) ? null : m_applicationPoolSection.GetOrCreateApplicationPool(), hosted: false);
				if ((SPPersistedObject)(object)serviceApplication == (SPPersistedObject)null)
				{
					ULS.SendTraceTag(566086u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "AccessServicesCreateApplication.CreateNewAccessServiceApp: Failed to create Access Service Application");
					throw new ManagementUIException(AccessServerMessageId.ManagementUIInternalError);
				}
				IAsyncResult asyncResult = ((SPServiceApplication)serviceApplication).BeginProvision((AsyncCallback)null, (object)null);
				((SPServiceApplication)serviceApplication).EndProvision(asyncResult);
				serviceApplication = AccessServicesWebServiceApplication.GetApplicationById(((SPPersistedObject)serviceApplication).Id);
				AccessServicesWebServiceApplicationProxy accessServicesWebServiceApplicationProxy = (AccessServicesWebServiceApplicationProxy)(object)AccessServicesWebService.Local.CreateProxy(name, checkIfExist: false, (SPServiceApplication)(object)serviceApplication, null);
				((SPPersistedObject)accessServicesWebServiceApplicationProxy).Update();
				((SPPersistedObject)accessServicesWebServiceApplicationProxy).Provision();
				if (m_default.Checked)
				{
					serviceApplication.RegisterAsDefaultApplication(accessServicesWebServiceApplicationProxy);
				}
				((SPPersistedObject)serviceApplication).Uncache();
				SPServiceContextScope val = new SPServiceContextScope(SPServiceContext.GetContext(((SPServiceApplication)serviceApplication).ServiceApplicationProxyGroup, SPSiteSubscriptionIdentifier.Default));
				try
				{
					AccessServicesDatabaseServerGroup byGroupName = serviceApplication.DatabaseServerGroups.GetByGroupName("DEFAULT", autoCreate: true);
					byGroupName.DatabaseServers.Ensure(Guid.NewGuid(), m_applicationDatabaseSection.DatabaseServer, m_applicationDatabaseSection.DatabaseCredentials, availableForCreate: true, encrypt: false, trustServerCertificate: false, null, null);
					foreach (PackageSource value in Enum.GetValues(typeof(PackageSource)))
					{
						if (value != PackageSource.InvalidSource)
						{
							serviceApplication.SetSourceDatabaseGroupMapping(value, byGroupName);
						}
					}
					((SPPersistedObject)serviceApplication).Update();
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(566087u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.High, "AccessServicesCreateApplication.CreateNewAccessServiceApp failed to create a new Access Service Application. Exception: {{{0}}}", ex);
				try
				{
					if ((SPPersistedObject)(object)serviceApplication != (SPPersistedObject)null && (int)((SPPersistedObject)serviceApplication).Status != 2)
					{
						IAsyncResult asyncResult2 = ((SPServiceApplication)serviceApplication).BeginUnprovision((AsyncCallback)null, (object)null);
						((SPServiceApplication)serviceApplication).EndUnprovision(asyncResult2);
					}
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(1431558u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.High, "AccessServicesCreateApplication.CreateNewAccessServiceApp unprovisioning failed Access Service Application failed. Exception: {{{0}}}", ex2);
				}
				throw new SPException(StringManager.GetString(StringManager.StringId.Administration_CreateApplication_Failed));
			}
			createOperation.EndScript("window.frameElement.commonModalDialogClose(1, null);");
		});
	}

	private void SendResponseForPopUI()
	{
		((Page)this).Response.Clear();
		((Page)this).Response.Write("<script type=\"text/javascript\">window.frameElement.commitPopup();</script>");
		((Page)this).Response.End();
	}
}
