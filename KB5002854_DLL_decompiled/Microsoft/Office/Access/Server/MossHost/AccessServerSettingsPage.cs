using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Access.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Internal.UI;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Access.Server.MossHost;

[CLSCompliant(false)]
public class AccessServerSettingsPage : GlobalAdminPageBase
{
	internal const string ApplicationIdToken = "Id";

	internal const string BrElement = "<br />";

	internal const string AspxPageName = "AccessServerSettingsPage.aspx";

	internal const string RedirectPageUrl = "/_admin/ServiceApplications.aspx";

	protected Literal m_pathPageDescription;

	protected InputFormAccessServerSetting m_maxColumns;

	protected InputFormAccessServerSetting m_maxRows;

	protected InputFormAccessServerSetting m_maxSources;

	protected InputFormAccessServerSetting m_maxOutputCalculatedColumns;

	protected InputFormAccessServerSetting m_maxOrderBy;

	protected InputFormAccessServerSetting m_allowOuterJoins;

	protected InputFormAccessServerSetting m_allowNonRemotableQueries;

	protected InputFormAccessServerSetting m_maxRecordsInTable;

	protected InputFormAccessServerSetting m_applicationLogMaxSize;

	protected InputFormAccessServerSetting m_maxRequestDuration;

	protected InputFormAccessServerSetting m_maxSessionsPerUser;

	protected InputFormAccessServerSetting m_maxSessionsPerAnonymousUser;

	protected InputFormAccessServerSetting m_cacheTimeout;

	protected InputFormAccessServerSetting m_maxSessionMemory;

	protected InputFormAccessServerSetting m_maxPrivateBytes;

	protected InputFormAccessServerSetting m_maxTemplateSize;

	private KeyValuePair<InputFormAccessServerSetting, ValueSetting>[] m_registeredControls;

	private AccessServerWebServiceApplication m_application;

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
					ULS.SendTraceTag(963410553u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.Medium, "AccessServerSettingsPage.QueryStringApplicationId: invalid or missing application id. id={0}", text);
					throw new ManagementUIException(AccessServerMessageId.ManagementUIInternalError);
				}
				throw;
			}
		}
	}

	internal static AccessServerWebServiceApplication AccessApplication
	{
		get
		{
			AccessServerWebServiceApplication applicationById = AccessServerWebServiceApplication.GetApplicationById(QueryStringApplicationId);
			if ((SPPersistedObject)(object)applicationById == (SPPersistedObject)null)
			{
				ULS.SendTraceTag(963410554u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.Medium, "AccessServerSettingsPage.AccessApplication: invalid application id, the application wasn't found. id={0}", QueryStringApplicationId);
				throw new ManagementUIException(AccessServerMessageId.ManagementUIInternalError);
			}
			return applicationById;
		}
	}

	internal static string UserName => ((SPPrincipal)SPControl.GetContextWeb(HttpContext.Current).CurrentUser).LoginName;

	internal static ServerSettings Settings => AccessServicesHost.AdsSettings;

	internal SettingsInformation SettingsInformation => m_settingsInformation;

	protected override bool AccessibleByDelegatedAdminGroup => true;

	private AccessServerWebServiceApplication LocalApplication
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
					ULS.SendTraceTag(963457072u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.Medium, "AccessServerSettingsPage.LocalApplication: failed to obtain application.");
					SPUtility.TransferToErrorPage(ex.Message);
				}
			}
			return m_application;
		}
	}

	public AccessServerSettingsPage()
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

	public void UpdateButton_Click(object sender, EventArgs e)
	{
		try
		{
			ValidateCanary();
			if (!((Page)this).IsValid)
			{
				ULS.SendTraceTag(963457074u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.Verbose, "AccessServerSettingsPage.UpdateButton_Click: Settings failed to pass validation");
				return;
			}
			KeyValuePair<InputFormAccessServerSetting, ValueSetting>[] registeredControls = m_registeredControls;
			foreach (KeyValuePair<InputFormAccessServerSetting, ValueSetting> keyValuePair in registeredControls)
			{
				keyValuePair.Key.Update();
			}
			ULS.SendTraceTag(963457075u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.Verbose, "AccessServerSettingsPage.UpdateButton_Click: All settings were updated successfully in memory");
			Update();
			ULS.SendTraceTag(963457076u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.Verbose, "AccessServerSettingsPage.UpdateButton_Click: Settings changes were successfully commited to DB");
			SettingsInformation.LogChanges(UserName);
			SPUtility.Redirect("/_admin/ServiceApplications.aspx", (SPRedirectFlags)17, ((Control)(object)this).Context);
		}
		catch (Exception ex)
		{
			if (ex is SPUpdatedConcurrencyException)
			{
				ULS.SendTraceTag(963457077u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.Medium, "AccessServerSettingsPage.UpdateButton_Click: Failed to update settings due to a concurrency exception. Exception: {0}", ex);
			}
			else if (ex is SPDatabaseException)
			{
				ULS.SendTraceTag(963457078u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.High, "AccessServerSettingsPage.UpdateButton_Click: Failed to update settings due to a database exception. Exception: {0}", ex);
			}
			else if (!(ex is ThreadAbortException))
			{
				ULS.SendTraceTag(963457079u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.Unexpected, "AccessServerSettingsPage.UpdateButton_Click: Unexpected exception was caught while processing update request. Exception: {0}.", ex);
			}
			throw;
		}
	}

	internal static string GetHtmlEncodedResourceStringId(StringManager.StringId resourceId, int brandNameIndex)
	{
		return (brandNameIndex switch
		{
			1 => StringManager.GetString(resourceId, false, StringManager.EncodingType.HtmlEncoding, BrandStrings.Wss), 
			2 => StringManager.GetString(resourceId, false, StringManager.EncodingType.HtmlEncoding, BrandStrings.AccessServices), 
			3 => StringManager.GetString(resourceId, false, StringManager.EncodingType.HtmlEncoding, BrandStrings.AccessDataServer), 
			_ => StringManager.GetString(resourceId, false, StringManager.EncodingType.HtmlEncoding), 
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
		m_pathPageDescription.Text = StringManager.GetString(StringManager.StringId.ManagementUI_ServiceAdmin_Page_Description, false, StringManager.EncodingType.HtmlEncoding, BrandStrings.AccessServices);
		m_registeredControls = new KeyValuePair<InputFormAccessServerSetting, ValueSetting>[16]
		{
			new KeyValuePair<InputFormAccessServerSetting, ValueSetting>(m_maxColumns, SettingsInformation.MaxColumnsSetting),
			new KeyValuePair<InputFormAccessServerSetting, ValueSetting>(m_maxRows, SettingsInformation.MaxRowsSetting),
			new KeyValuePair<InputFormAccessServerSetting, ValueSetting>(m_maxSources, SettingsInformation.MaxSourcesSetting),
			new KeyValuePair<InputFormAccessServerSetting, ValueSetting>(m_maxOutputCalculatedColumns, SettingsInformation.MaxOutputCalculatedColumnsSetting),
			new KeyValuePair<InputFormAccessServerSetting, ValueSetting>(m_maxOrderBy, SettingsInformation.MaxOrderBySetting),
			new KeyValuePair<InputFormAccessServerSetting, ValueSetting>(m_allowOuterJoins, SettingsInformation.AllowOuterJoinsSetting),
			new KeyValuePair<InputFormAccessServerSetting, ValueSetting>(m_allowNonRemotableQueries, SettingsInformation.AllowNonRemotableQueriesSetting),
			new KeyValuePair<InputFormAccessServerSetting, ValueSetting>(m_maxRecordsInTable, SettingsInformation.MaxRecordsInTableSetting),
			new KeyValuePair<InputFormAccessServerSetting, ValueSetting>(m_applicationLogMaxSize, SettingsInformation.ApplicationLogMaxSizeSetting),
			new KeyValuePair<InputFormAccessServerSetting, ValueSetting>(m_maxRequestDuration, SettingsInformation.MaxRequestDurationSetting),
			new KeyValuePair<InputFormAccessServerSetting, ValueSetting>(m_maxSessionsPerUser, SettingsInformation.MaxSessionsPerUserSetting),
			new KeyValuePair<InputFormAccessServerSetting, ValueSetting>(m_maxSessionsPerAnonymousUser, SettingsInformation.MaxSessionsPerAnonymousUserSetting),
			new KeyValuePair<InputFormAccessServerSetting, ValueSetting>(m_cacheTimeout, SettingsInformation.CacheTimeoutSetting),
			new KeyValuePair<InputFormAccessServerSetting, ValueSetting>(m_maxSessionMemory, SettingsInformation.MaxSessionMemorySetting),
			new KeyValuePair<InputFormAccessServerSetting, ValueSetting>(m_maxPrivateBytes, SettingsInformation.MaxPrivateBytesSetting),
			new KeyValuePair<InputFormAccessServerSetting, ValueSetting>(m_maxTemplateSize, SettingsInformation.MaxTemplateSizeSetting)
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
