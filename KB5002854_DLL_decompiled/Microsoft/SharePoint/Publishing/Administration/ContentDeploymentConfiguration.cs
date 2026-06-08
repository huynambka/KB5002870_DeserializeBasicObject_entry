using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.Administration;

[Guid("DEA1378B-1B52-4a63-A7B9-07FDC5273A41")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ContentDeploymentConfiguration : SPPersistedObject
{
	private const bool DefaultAcceptIncomingJobsSetting = false;

	private const bool DefaultRequireSecureConnectionSetting = true;

	private const uint DefaultReportsPerJobSetting = 20u;

	private const string DefaultTempSubFolderName = "ContentDeployment";

	private const bool BlockMultipleJobsPerPathDefault = true;

	private const bool DefaultEnableSourceStatusCheck = true;

	[Persisted]
	private bool requiresSecureConnection;

	[Persisted]
	private bool acceptIncomingJobs;

	[Persisted]
	private string temporaryFolder;

	private bool temporaryFolderIsValid;

	[Persisted]
	private string importWebServer;

	private bool importWebServerChanged;

	[Persisted]
	private string exportWebServer;

	private bool exportWebServerChanged;

	[Persisted]
	private uint defaultReportsPerJob;

	[Persisted]
	private int remotePollingInterval = 10;

	[Persisted]
	private int remoteTimeout = 600;

	[Persisted]
	private int fileMaxSize = 10;

	[Persisted]
	private bool blockUntilNoJobs;

	[Persisted]
	private bool enableSourceStatusCheck;

	internal static string SettingsPageUrl
	{
		get
		{
			Uri responseUri = ((SPWebApplication)SPAdministrationWebApplication.Local).GetResponseUri((SPUrlZone)0);
			Uri uri = new Uri(responseUri, "_admin/DeploymentSettings.aspx");
			return uri.ToString();
		}
	}

	private static string DefaultTemporaryFolderSetting => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "ContentDeployment");

	public bool AcceptIncomingJobs
	{
		get
		{
			CmsSecurityUtilities.EnsureFarmAdministrator();
			return acceptIncomingJobs;
		}
		set
		{
			CmsSecurityUtilities.EnsureFarmAdministrator();
			acceptIncomingJobs = value;
		}
	}

	public bool RequiresSecureConnection
	{
		get
		{
			CmsSecurityUtilities.EnsureFarmAdministrator();
			return requiresSecureConnection;
		}
		set
		{
			CmsSecurityUtilities.EnsureFarmAdministrator();
			requiresSecureConnection = value;
		}
	}

	public string TemporaryFolder
	{
		get
		{
			CmsSecurityUtilities.EnsureFarmAdministrator();
			if (temporaryFolderIsValid || SPUtility.IsValidContentDeploymentTempFolderPath(temporaryFolder))
			{
				temporaryFolderIsValid = true;
				return temporaryFolder;
			}
			throw new ContentDeploymentException(Resources.GetFormattedString("CDConfigErrorTempFolderInVirtualDirectory", temporaryFolder));
		}
		set
		{
			CmsSecurityUtilities.EnsureFarmAdministrator();
			CommonUtilities.ConfirmNotNullOrEmpty(value, "TemporaryFolder");
			if (!SPUtility.IsValidContentDeploymentTempFolderPath(value))
			{
				throw new ContentDeploymentException(Resources.GetFormattedString("CDConfigErrorTempFolderInVirtualDirectory", value));
			}
			temporaryFolder = value;
		}
	}

	internal string TemporaryFolderOrDefault
	{
		get
		{
			try
			{
				return TemporaryFolder;
			}
			catch (ContentDeploymentException)
			{
				return DefaultTemporaryFolderSetting;
			}
		}
	}

	public string ImportWebServer
	{
		get
		{
			CmsSecurityUtilities.EnsureFarmAdministrator();
			return importWebServer;
		}
		set
		{
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Expected O, but got Unknown
			Uri responseUri = ((SPWebApplication)SPAdministrationWebApplication.Local).GetResponseUri((SPUrlZone)0);
			CmsSecurityUtilities.EnsureFarmAdministrator();
			CommonUtilities.ConfirmNotNullOrEmpty(value, "ImportWebServer");
			if ((SPPersistedObject)null == (SPPersistedObject)new SPServer(value))
			{
				throw new ArgumentException(Resources.GetFormattedString("CDErrorConfigImportServerDoesNotExist", SPHttpUtility.HtmlEncode(value), SPHttpUtility.HtmlEncode(responseUri.ToString()), CommonUtilities.GetUrlDisplayLink(SettingsPageUrl, Resources.GetString("CDSettingsPageTitle"))));
			}
			if (string.Compare(importWebServer, value, StringComparison.OrdinalIgnoreCase) != 0)
			{
				importWebServerChanged = true;
			}
			importWebServer = value;
		}
	}

	public string ExportWebServer
	{
		get
		{
			CmsSecurityUtilities.EnsureFarmAdministrator();
			return exportWebServer;
		}
		set
		{
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Expected O, but got Unknown
			CmsSecurityUtilities.EnsureFarmAdministrator();
			CommonUtilities.ConfirmNotNullOrEmpty(value, "ExportWebServer");
			if ((SPPersistedObject)null == (SPPersistedObject)new SPServer(value))
			{
				throw new ArgumentException(Resources.GetFormattedString("CDErrorConfigExportServerDoesNotExist", value));
			}
			if (string.Compare(exportWebServer, value, StringComparison.OrdinalIgnoreCase) != 0)
			{
				exportWebServerChanged = true;
			}
			exportWebServer = value;
		}
	}

	public uint DefaultReportsPerJob
	{
		get
		{
			CmsSecurityUtilities.EnsureFarmAdministrator();
			return defaultReportsPerJob;
		}
		set
		{
			CmsSecurityUtilities.EnsureFarmAdministrator();
			if (value == 0 || value > 999)
			{
				throw new ArgumentOutOfRangeException("DefaultReportsPerJob", Resources.GetString("CDErrorOutOfRangeNumberOfJobsReports"));
			}
			defaultReportsPerJob = value;
		}
	}

	public int RemotePollingInterval
	{
		get
		{
			CmsSecurityUtilities.EnsureFarmAdministrator();
			return remotePollingInterval;
		}
		set
		{
			CmsSecurityUtilities.EnsureFarmAdministrator();
			remotePollingInterval = value;
		}
	}

	public int RemoteTimeout
	{
		get
		{
			CmsSecurityUtilities.EnsureFarmAdministrator();
			return remoteTimeout;
		}
		set
		{
			CmsSecurityUtilities.EnsureFarmAdministrator();
			remoteTimeout = value;
		}
	}

	public int FileMaxSize
	{
		get
		{
			CmsSecurityUtilities.EnsureFarmAdministrator();
			return fileMaxSize;
		}
		set
		{
			CmsSecurityUtilities.EnsureFarmAdministrator();
			fileMaxSize = value;
		}
	}

	public bool BlockMultipleJobsPerPath
	{
		get
		{
			return blockUntilNoJobs;
		}
		set
		{
			blockUntilNoJobs = value;
		}
	}

	public bool EnableSourceStatusCheck
	{
		get
		{
			CmsSecurityUtilities.EnsureFarmAdministrator();
			return enableSourceStatusCheck;
		}
		set
		{
			CmsSecurityUtilities.EnsureFarmAdministrator();
			enableSourceStatusCheck = value;
		}
	}

	internal SPServer ImportSPServer
	{
		get
		{
			SPFarm local = SPFarm.Local;
			SPServerCollection servers = local.Servers;
			return ((SPPersistedObjectCollection<SPServer>)(object)servers).GetValue<SPServer>(ImportWebServer);
		}
	}

	internal SPServer ExportSPServer
	{
		get
		{
			SPFarm local = SPFarm.Local;
			SPServerCollection servers = local.Servers;
			return ((SPPersistedObjectCollection<SPServer>)(object)servers).GetValue<SPServer>(ExportWebServer);
		}
	}

	internal string AdminServerUrl
	{
		get
		{
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Expected O, but got Unknown
			Uri responseUri = ((SPWebApplication)SPAdministrationWebApplication.Local).GetResponseUri((SPUrlZone)0);
			if ((SPPersistedObject)null == (SPPersistedObject)new SPServer(ImportWebServer))
			{
				throw new ContentDeploymentException(Resources.GetFormattedString("CDErrorConfigImportServerDoesNotExist", SPHttpUtility.HtmlEncode(ImportWebServer), SPHttpUtility.HtmlEncode(responseUri.ToString()), CommonUtilities.GetUrlDisplayLink(SettingsPageUrl, Resources.GetString("CDSettingsPageTitle"))));
			}
			IPHostEntry iPHostEntry = null;
			try
			{
				iPHostEntry = Dns.GetHostEntry(ImportWebServer);
			}
			catch (SocketException ex)
			{
				ULS.SendTraceTag(959736433u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Verbose, "Unable to resolve host-name for RemoteImportServer: {0}, Exception: {1}", ImportWebServer, ex.ToString());
				iPHostEntry = null;
			}
			string text = null;
			UriBuilder uriBuilder = new UriBuilder(host: (iPHostEntry != null && !string.IsNullOrEmpty(iPHostEntry.HostName)) ? iPHostEntry.HostName : ImportWebServer, scheme: responseUri.Scheme, port: responseUri.Port, pathValue: responseUri.PathAndQuery);
			string text2 = uriBuilder.Uri.ToString();
			ULS.SendTraceTag(959736434u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Verbose, "get_AdminServerUrl() returned RemoteImportServerUrl: {0}, RemoteImportServer: {1}", text2, ImportWebServer);
			return text2;
		}
	}

	public ContentDeploymentConfiguration()
	{
		CmsSecurityUtilities.EnsureFarmAdministrator();
	}

	private ContentDeploymentConfiguration(string name, SPPersistedObject parent)
		: base(name, parent)
	{
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		acceptIncomingJobs = false;
		requiresSecureConnection = true;
		defaultReportsPerJob = 20u;
		temporaryFolder = DefaultTemporaryFolderSetting;
		blockUntilNoJobs = true;
		enableSourceStatusCheck = true;
		SPTimerService timerService = SPFarm.Local.TimerService;
		if ((SPPersistedObject)(object)timerService != (SPPersistedObject)null)
		{
			bool flag = false;
			foreach (SPServiceInstance item in (SPPersistedObjectCollection<SPServiceInstance>)(object)((SPService)timerService).Instances)
			{
				if ((SPPersistedObject)(object)item != (SPPersistedObject)null && (SPPersistedObject)(object)item.Server != (SPPersistedObject)null && (int)((SPPersistedObject)item).Status == 0 && !string.IsNullOrEmpty(((SPPersistedObject)item.Server).Name))
				{
					importWebServer = ((SPPersistedObject)item.Server).Name;
					exportWebServer = ((SPPersistedObject)item.Server).Name;
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				ULS.SendTraceTag(963326265u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Unexpected, "Failed to find a web server for content deployment settings");
			}
		}
		else
		{
			ULS.SendTraceTag(963326305u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Unexpected, "Failed to find the Timer Service for content deployment settings");
		}
	}

	public static ContentDeploymentConfiguration GetInstance()
	{
		CmsSecurityUtilities.EnsureFarmAdministrator();
		ContentDeploymentConfigurationCollection contentDeploymentConfigurationCollection = new ContentDeploymentConfigurationCollection();
		ContentDeploymentConfiguration contentDeploymentConfiguration = ((SPPersistedObjectCollection<ContentDeploymentConfiguration>)(object)contentDeploymentConfigurationCollection).GetValue<ContentDeploymentConfiguration>("ContentDeploymentConfiguration");
		if ((SPPersistedObject)null == (SPPersistedObject)(object)contentDeploymentConfiguration)
		{
			contentDeploymentConfiguration = new ContentDeploymentConfiguration("ContentDeploymentConfiguration", (SPPersistedObject)(object)Store.GetAdminWssService());
		}
		return contentDeploymentConfiguration;
	}

	public override void Update()
	{
		CmsSecurityUtilities.EnsureFarmAdministrator();
		try
		{
			ContentDeploymentJob.EnsureFolder(TemporaryFolder);
		}
		catch (Exception ex)
		{
			throw new ContentDeploymentException(Resources.GetFormattedString("CDConfigErrorTempFolderDoesNotExist", TemporaryFolder) + Environment.NewLine + ex.Message, ex);
		}
		((SPPersistedObject)this).Update();
		if (!exportWebServerChanged && !importWebServerChanged)
		{
			return;
		}
		foreach (ContentDeploymentJob allJob in ContentDeploymentJob.GetAllJobs())
		{
			if (exportWebServerChanged && allJob.JobType == ContentDeploymentJobType.ServerToServer)
			{
				allJob.RecreateTimerJob(ExportSPServer);
			}
			else if (importWebServerChanged && allJob.JobType == ContentDeploymentJobType.RemoteImport)
			{
				allJob.RecreateTimerJob(ImportSPServer);
			}
		}
		exportWebServerChanged = false;
		importWebServerChanged = false;
	}

	public static ContentDeploymentSourceError[] CheckSourceStatus(Uri siteUrl, int maxErrors)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		if (siteUrl == null)
		{
			throw new ArgumentNullException("siteUrl");
		}
		CmsSecurityUtilities.EnsureFarmAdministrator();
		SPSite val = new SPSite(siteUrl.AbsoluteUri);
		try
		{
			return ContentDeploymentSourceStatus.CheckSourceStatus(val, maxErrors);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}
}
