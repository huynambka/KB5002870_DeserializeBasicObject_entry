using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Access.Services.Administration;
using Microsoft.Office.Access.Services.Database;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Internal.UI;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Access.Services.MossHost;

[CLSCompliant(false)]
public class AccessServicesSettingsPage : GlobalAdminPageBase
{
	internal const string ApplicationIdToken = "Id";

	internal const string BrElement = "<br />";

	internal const string AspxPageName = "AccessServicesSettingsPage.aspx";

	internal const string RedirectPageUrl = "/_admin/ServiceApplications.aspx";

	protected Literal m_pathPageDescription;

	protected InputDatabase m_applicationDatabaseSection;

	protected InputFormAccessServerSetting m_maxColumns;

	protected InputFormAccessServerSetting m_maxRows;

	protected InputFormAccessServerSetting m_maxSources;

	protected InputFormAccessServerSetting m_maxOutputCalculatedColumns;

	protected InputFormAccessServerSetting m_maxOrderBy;

	protected InputFormAccessServerSetting m_allowOuterJoins;

	protected InputFormAccessServerSetting m_allowNonRemotableQueries;

	protected InputFormAccessServerSetting m_maxRecordsInTable;

	protected InputFormAccessServerSetting m_queryTimeout;

	protected InputFormAccessServerSetting m_applicationLogMaxSize;

	protected InputFormAccessServerSetting m_maxRequestDuration;

	protected InputFormAccessServerSetting m_maxSessionsPerUser;

	protected InputFormAccessServerSetting m_maxSessionsPerAnonymousUser;

	protected InputFormAccessServerSetting m_cacheTimeout;

	protected InputFormAccessServerSetting m_maxPrivateBytes;

	private KeyValuePair<InputFormAccessServerSetting, ValueSetting>[] m_registeredControls;

	private AccessServicesWebServiceApplication m_application;

	private SettingsInformation m_settingsInformation;

	public override string PageToRedirectOnCancel => "/_admin/ServiceApplications.aspx";

	internal static Guid QueryStringApplicationId
	{
		get
		{
			string text = HttpContext.Current.Request.QueryString.Get("Id");
			try
			{
				return new Guid(text);
			}
			catch (Exception ex)
			{
				if (ex is ArgumentException || ex is FormatException)
				{
					ULS.SendTraceTag(566088u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "AccessServicesSettingsPage.QueryStringApplicationId: invalid or missing application id. id={0}", text);
					throw new ManagementUIException(AccessServerMessageId.ManagementUIInternalError);
				}
				throw;
			}
		}
	}

	internal static AccessServicesWebServiceApplication AccessApplication
	{
		get
		{
			AccessServicesWebServiceApplication applicationById = AccessServicesWebServiceApplication.GetApplicationById(QueryStringApplicationId);
			if ((SPPersistedObject)(object)applicationById == (SPPersistedObject)null)
			{
				ULS.SendTraceTag(566089u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "AccessServicesSettingsPage.AccessApplication: invalid application id, the application wasn't found. id={0}", QueryStringApplicationId);
				throw new ManagementUIException(AccessServerMessageId.ManagementUIInternalError);
			}
			return applicationById;
		}
	}

	internal static string UserName => ((SPPrincipal)SPControl.GetContextWeb(HttpContext.Current).CurrentUser).LoginName;

	internal static ServerSettings Settings => AccessServicesHost.AdsSettings;

	internal SettingsInformation SettingsInformation => m_settingsInformation;

	protected override bool AccessibleByDelegatedAdminGroup => true;

	private AccessServicesWebServiceApplication LocalApplication
	{
		get
		{
			if ((SPPersistedObject)(object)m_application == (SPPersistedObject)null)
			{
				try
				{
					m_application = AccessApplication;
				}
				catch (ManagementUIException ex)
				{
					ULS.SendTraceTag(566090u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "AccessServicesSettingsPage.LocalApplication: failed to obtain application.");
					SPUtility.TransferToErrorPage(ex.Message);
				}
			}
			return m_application;
		}
	}

	public AccessServicesSettingsPage()
	{
		m_settingsInformation = new SettingsInformation(LocalApplication);
	}

	public static string GetHtmlEncodedResourceString(string resourceId)
	{
		return GetHtmlEncodedResourceString(resourceId, 0);
	}

	public static string GetHtmlEncodedResourceString(string resourceId, int brandNameIndex)
	{
		object obj;
		try
		{
			obj = Enum.Parse(typeof(StringManager.StringId), resourceId, ignoreCase: false);
		}
		catch (ArgumentException)
		{
			return string.Empty;
		}
		return GetHtmlEncodedResourceStringId((StringManager.StringId)obj, brandNameIndex);
	}

	public void OnDatabaseServerSubmitted(object source, ServerValidateEventArgs args)
	{
		if (string.IsNullOrWhiteSpace(m_applicationDatabaseSection.DatabaseServer))
		{
			return;
		}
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
			ULS.SendTraceTag(1853445u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "Failed to validate database server. Reason for failure: {0:G}.", databaseValidationCheckError);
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

	public void UpdateButton_Click(object sender, EventArgs e)
	{
		try
		{
			ValidateCanary();
			if (!((Page)this).IsValid)
			{
				ULS.SendTraceTag(566092u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Verbose, "AccessServicesSettingsPage.UpdateButton_Click: Settings failed to pass validation");
				return;
			}
			KeyValuePair<InputFormAccessServerSetting, ValueSetting>[] registeredControls = m_registeredControls;
			foreach (KeyValuePair<InputFormAccessServerSetting, ValueSetting> keyValuePair in registeredControls)
			{
				keyValuePair.Key.Update();
			}
			ULS.SendTraceTag(566093u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Verbose, "AccessServicesSettingsPage.UpdateButton_Click: All settings were updated successfully in memory");
			if (!string.IsNullOrWhiteSpace(m_applicationDatabaseSection.DatabaseServer))
			{
				AccessServicesDatabaseServerGroup byGroupName = AccessServicesWebServiceApplication.Local.DatabaseServerGroups.GetByGroupName("DEFAULT", autoCreate: true);
				AccessServicesDatabaseServer accessServicesDatabaseServer = byGroupName.DatabaseServers.GetServerByPrimaryName(m_applicationDatabaseSection.DatabaseServer);
				if ((SPPersistedObject)(object)accessServicesDatabaseServer != (SPPersistedObject)null)
				{
					accessServicesDatabaseServer.AvailableForCreate = true;
					accessServicesDatabaseServer.Credentials = m_applicationDatabaseSection.DatabaseCredentials;
				}
				else
				{
					accessServicesDatabaseServer = byGroupName.DatabaseServers.Ensure(Guid.NewGuid(), m_applicationDatabaseSection.DatabaseServer, m_applicationDatabaseSection.DatabaseCredentials, availableForCreate: true, encrypt: false, trustServerCertificate: false, null, null);
				}
				((SPPersistedObject)accessServicesDatabaseServer).Update();
				byGroupName.DatabaseServers.SetExclusive(accessServicesDatabaseServer);
			}
			Update();
			ULS.SendTraceTag(566094u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Verbose, "AccessServicesSettingsPage.UpdateButton_Click: Settings changes were successfully commited to DB");
			SettingsInformation.LogChanges(UserName);
			SPUtility.Redirect("/_admin/ServiceApplications.aspx", (SPRedirectFlags)17, ((Control)(object)this).Context);
		}
		catch (Exception ex)
		{
			if (ex is SPUpdatedConcurrencyException)
			{
				ULS.SendTraceTag(566095u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "AccessServicesSettingsPage.UpdateButton_Click: Failed to update settings due to a concurrency exception. Exception: {0}", ex);
			}
			else if (ex is SPDatabaseException)
			{
				ULS.SendTraceTag(566096u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.High, "AccessServicesSettingsPage.UpdateButton_Click: Failed to update settings due to a database exception. Exception: {0}", ex);
			}
			else if (!(ex is ThreadAbortException))
			{
				ULS.SendTraceTag(566097u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Unexpected, "AccessServicesSettingsPage.UpdateButton_Click: Unexpected exception was caught while processing update request. Exception: {0}.", ex);
			}
			throw;
		}
	}

	internal static string GetHtmlEncodedResourceStringId(StringManager.StringId resourceId, int brandNameIndex)
	{
		return (brandNameIndex switch
		{
			1 => StringManager.GetString(resourceId, StringManager.EncodingType.HtmlEncoding, BrandStrings.Wss), 
			2 => StringManager.GetString(resourceId, StringManager.EncodingType.HtmlEncoding, BrandStrings.AccessServices), 
			_ => StringManager.GetString(resourceId, StringManager.EncodingType.HtmlEncoding), 
		}).Replace("\n", "<br />");
	}

	internal static string UrlWithApplicationId(string page)
	{
		return UrlWithApplicationId(page, ((SPPersistedObject)AccessApplication).Id);
	}

	internal static string UrlWithApplicationId(string page, Guid applicationId)
	{
		return UrlWithApplicationId(page, applicationId, appendAdminSitePrefix: false);
	}

	internal static string UrlWithApplicationId(string page, Guid applicationId, bool appendAdminSitePrefix)
	{
		string text = string.Format(CultureInfo.InvariantCulture, "{0}?{1}={2}", new object[3]
		{
			page,
			"Id",
			applicationId.ToString("N")
		});
		if (appendAdminSitePrefix)
		{
			text = string.Format(CultureInfo.InvariantCulture, "/_admin/{0}", new object[1] { text });
		}
		return text;
	}

	internal void ValidateCanary()
	{
		if (!SPUtility.ValidateFormDigest() || !((Page)this).IsPostBack)
		{
			throw new SecurityException();
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		AccessApplication.DemandAdministrationReadAccess();
		((GlobalAdminPageBase)this).OnLoad(e);
		m_pathPageDescription.Text = StringManager.GetString(StringManager.StringId.ManagementUI_ServiceAdmin_Page_Description, StringManager.EncodingType.HtmlEncoding, BrandStrings.AccessServices);
		m_registeredControls = new KeyValuePair<InputFormAccessServerSetting, ValueSetting>[6]
		{
			new KeyValuePair<InputFormAccessServerSetting, ValueSetting>(m_maxRequestDuration, SettingsInformation.MaxRequestDurationSetting),
			new KeyValuePair<InputFormAccessServerSetting, ValueSetting>(m_maxSessionsPerUser, SettingsInformation.MaxSessionsPerUserSetting),
			new KeyValuePair<InputFormAccessServerSetting, ValueSetting>(m_maxSessionsPerAnonymousUser, SettingsInformation.MaxSessionsPerAnonymousUserSetting),
			new KeyValuePair<InputFormAccessServerSetting, ValueSetting>(m_cacheTimeout, SettingsInformation.CacheTimeoutSetting),
			new KeyValuePair<InputFormAccessServerSetting, ValueSetting>(m_queryTimeout, SettingsInformation.QueryTimeoutSetting),
			new KeyValuePair<InputFormAccessServerSetting, ValueSetting>(m_maxPrivateBytes, SettingsInformation.MaxPrivateBytesSetting)
		};
		KeyValuePair<InputFormAccessServerSetting, ValueSetting>[] registeredControls = m_registeredControls;
		for (int i = 0; i < registeredControls.Length; i++)
		{
			KeyValuePair<InputFormAccessServerSetting, ValueSetting> keyValuePair = registeredControls[i];
			keyValuePair.Key.Setting = keyValuePair.Value;
		}
	}

	private void Update()
	{
		SettingsInformation.Update();
		((SPPersistedObject)LocalApplication).Update();
	}
}
