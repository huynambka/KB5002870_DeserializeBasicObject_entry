using System;
using System.Collections;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Globalization;
using System.Text;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal static class SPBackwardCompatibilityPropertyMapper
{
	private static string[] s_ClusterProperties = new string[61]
	{
		"adaccountdomain", "adaccountou", "adminport", "adminportidentity", "adminportusesssl", "avallowdownload", "avcleaningenabled", "avdownloadscanenabled", "avnumberofthreads", "avskipsearchcrawl",
		"avtimeout", "avuploadscanenabled", "avvendorid", "avvendorupdatecount", "createadaccounts", "coauthoringmaxauthors", "coauthoringversionperiod", "developer-dashboard", "disablecoauthoring", "data-retrieval-services-enabled",
		"data-retrieval-services-oledb-providers", "data-retrieval-services-response-size", "data-retrieval-services-timeout", "data-retrieval-services-update", "fulltextsearchenabled", "globaladmingroup", "htmltranslbpath", "htmltransmaxcachesize", "htmltransmaxsize", "htmltranson",
		"htmltranstimeout", "irmrmsenabled", "irmaddinsenabled", "irmrmsusead", "irmrmscertserver", "oldglobaladmingroup", "send-ad-email", "smtp-server", "timer-initial-sweep-interval", "timer-lock-refresh-interval",
		"timer-lock-timeout", "timer-sweep-interval", "large-file-chunk-size", "token-timeout", "database-connection-timeout", "workflow-cpu-throttle", "workflow-timerjob-cpu-throttle", "workflow-eventdelivery-batchsize", "workflow-eventdelivery-throttle", "workflow-eventdelivery-timeout",
		"workitem-eventdelivery-batchsize", "workitem-eventdelivery-throttle", "data-source-controls-enabled", "vhresultenabled", "refcounttrackingenabled", "refcountcallstacktrackingenabled", "refcounttrackingautoreleaseenabled", "refcounttrackingmaxcallstacks", "lockorderenabled", "sqltraceenabled",
		"declarativeworkflowautostartonemailenabled"
	};

	private static string[] s_VirtualServerProperties = new string[56]
	{
		"alerts-enabled", "alerts-limited", "alerts-maximum", "eventhandlersenabled", "data-retrieval-services-enabled", "data-retrieval-services-inherit", "data-retrieval-services-oledb-providers", "data-retrieval-services-response-size", "data-retrieval-services-timeout", "data-retrieval-services-update",
		"days-to-show-new-icon", "dead-site-auto-delete", "dead-site-notify-after", "dead-site-num-notifications", "defaulttimezone", "defaultquotatemplate", "delete-web-send-email", "disablecoauthoring", "forceseekenabled", "job-immediate-alerts",
		"job-usage-analysis", "job-dead-site-delete", "job-diskquota-warning", "job-email-enabled-lists", "max-file-post-size", "peoplepicker-searchadcustomquery", "peoplepicker-searchadcustomfilter", "peoplepicker-onlysearchwithinsitecollection", "peoplepicker-nowindowsaccountsfornonwindowsauthenticationmode", "presenceenabled",
		"recycle-bin-cleanup-enabled", "recycle-bin-enabled", "recycle-bin-retention-period", "second-stage-recycle-bin-quota", "securityvalidation-enabled", "securityvalidation-expire", "securityvalidation-timeout", "send-ad-email", "spallowglobalcatalog", "spallowp2p",
		"ssc", "ssc-contact", "storage-metrics-processing-duration", "defaultzoneoutgoingurl", "customzoneoutgoingurl", "extranetzoneoutgoingurl", "intranetzoneoutgoingurl", "internetzoneoutgoingurl", "data-source-controls-enabled", "query-maximumresult",
		"clientcallablesettings-maxresourceperrequest", "clientcallablesettings-maxobjectpaths", "clientcallablesettings-enablestacktrace", "change-log-expiration-enabled", "change-log-retention-period", "event-log-retention-period"
	};

	public static StringDictionary GetClusterProperties(SPAdministrationWebApplication application)
	{
		StringDictionary stringDictionary = new StringDictionary();
		string[] array = s_ClusterProperties;
		foreach (string key in array)
		{
			string clusterProperty = GetClusterProperty(application, key);
			if (clusterProperty != null)
			{
				stringDictionary[key] = clusterProperty;
			}
		}
		Hashtable properties = application.Farm.Properties;
		foreach (string key2 in properties.Keys)
		{
			object obj = properties[key2];
			if (obj != null && obj is string value)
			{
				stringDictionary[key2] = value;
			}
		}
		return stringDictionary;
	}

	public static StringDictionary GetVirtualServerProperties(SPWebApplication application)
	{
		StringDictionary stringDictionary = new StringDictionary();
		string[] array = s_VirtualServerProperties;
		foreach (string key in array)
		{
			string virtualServerProperty = GetVirtualServerProperty(application, key);
			if (virtualServerProperty != null)
			{
				stringDictionary.Add(key, virtualServerProperty);
			}
		}
		Hashtable properties = application.Properties;
		foreach (string key2 in properties.Keys)
		{
			object obj = properties[key2];
			if (obj != null && obj is string value)
			{
				stringDictionary[key2] = value;
			}
		}
		return stringDictionary;
	}

	public static void UpdateClusterProperties(SPAdministrationWebApplication application, StringDictionary sd)
	{
		foreach (string key in sd.Keys)
		{
			SetClusterProperty(application, key, sd[key]);
		}
	}

	public static void UpdateVirtualServerProperties(SPWebApplication application, StringDictionary sd)
	{
		foreach (string key in sd.Keys)
		{
			SetVirtualServerProperty(application, key, sd[key]);
		}
		application.Update();
	}

	private static string GetClusterProperty(SPAdministrationWebApplication app, string key)
	{
		switch (key.ToLowerInvariant())
		{
		case "adaccountdomain":
			return GetContentService(app).ActiveDirectoryDomain;
		case "adaccountou":
			return GetContentService(app).ActiveDirectoryOrganizationalUnit;
		case "adminport":
			return itoa(app.GetResponseUri(SPUrlZone.Default).Port);
		case "adminportidentity":
			return app.ApplicationPool.Username;
		case "adminportusesssl":
			return btoa(app.GetResponseUri(SPUrlZone.Default).Scheme == "https");
		case "avallowdownload":
			return btoa(GetContentService(app).AntivirusSettings.AllowDownload);
		case "avcleaningenabled":
			return btoa(GetContentService(app).AntivirusSettings.CleaningEnabled);
		case "avdownloadscanenabled":
			return btoa(GetContentService(app).AntivirusSettings.DownloadScanEnabled);
		case "avnumberofthreads":
			return itoa(GetContentService(app).AntivirusSettings.NumberOfThreads);
		case "avtimeout":
			return itoa((int)GetContentService(app).AntivirusSettings.Timeout.TotalSeconds);
		case "avuploadscanenabled":
			return btoa(GetContentService(app).AntivirusSettings.UploadScanEnabled);
		case "avvendorid":
			return itoa(GetContentService(app).AntivirusSettings.GetVendorId());
		case "avvendorupdatecount":
			return itoa(GetContentService(app).AntivirusSettings.VendorUpdateCount);
		case "avskipsearchcrawl":
			return btoa(GetContentService(app).AntivirusSettings.SkipSearchCrawl);
		case "createadaccounts":
			return btoa(GetContentService(app).CreateActiveDirectoryAccounts);
		case "coauthoringmaxauthors":
			return itoa(GetContentService(app).CoauthoringMaxAuthors);
		case "coauthoringversionperiod":
			return itoa(GetContentService(app).CoauthoringVersionPeriod);
		case "data-retrieval-services-enabled":
			return btoa(app.DataRetrievalProvider.Enabled);
		case "data-retrieval-services-oledb-providers":
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (string oleDbProvider in app.DataRetrievalProvider.OleDbProviders)
			{
				if (!SPKillSwitch.IsActivated(new Guid("1F7DBECB-0FF3-47DA-8A9F-B643FE1B1E0B"), "06/23/2017", "SPEED_data-retrieval-services-oledb-providers_TrimEmptyValues"))
				{
					if (stringBuilder.Length > 0)
					{
						stringBuilder.Append(';');
					}
					stringBuilder.Append(oleDbProvider);
				}
				else
				{
					stringBuilder.Append(oleDbProvider);
					stringBuilder.Append(';');
				}
			}
			return stringBuilder.ToString();
		}
		case "data-retrieval-services-response-size":
			return itoa(app.DataRetrievalProvider.MaximumResponseSize);
		case "data-retrieval-services-timeout":
			return itoa(app.DataRetrievalProvider.RequestTimeout);
		case "data-retrieval-services-update":
			return btoa(app.DataRetrievalProvider.UpdateAllowed);
		case "developer-dashboard":
			return GetContentService(app).DeveloperDashboardSettings.DisplayLevel.ToString();
		case "disablecoauthoring":
			return btoa(GetContentService(app).DisableCoauthoring);
		case "fulltextsearchenabled":
			return btoa(value: false);
		case "htmltranslbpath":
			return GetContentService(app).HtmlTransformSettings.ServerLocation;
		case "htmltransmaxcachesize":
			return itoa(GetContentService(app).HtmlTransformSettings.MaximumCacheSize);
		case "htmltransmaxsize":
			return itoa(GetContentService(app).HtmlTransformSettings.MaximumFileSize);
		case "htmltranson":
			return btoa(GetContentService(app).HtmlTransformSettings.Enabled);
		case "htmltranstimeout":
			return itoa((int)GetContentService(app).HtmlTransformSettings.Timeout.TotalSeconds);
		case "irmrmsenabled":
			return btoa(GetContentService(app).IrmSettings.IrmRMSEnabled);
		case "irmaddinsenabled":
			return btoa(GetContentService(app).IrmSettings.IrmAddinsEnabled);
		case "irmrmsusead":
			return btoa(GetContentService(app).IrmSettings.IrmRMSUseAD);
		case "irmrmscertserver":
			return GetContentService(app).IrmSettings.IrmRMSCertServer;
		case "send-ad-email":
			return btoa(app.SendLoginCredentialsByEmail);
		case "smtp-server":
		{
			SPOutboundMailServiceInstance outboundMailServiceInstance = app.OutboundMailServiceInstance;
			if (outboundMailServiceInstance != null)
			{
				return outboundMailServiceInstance.Server.Address;
			}
			return null;
		}
		case "timer-initial-sweep-interval":
			return GetTimerService(app).InitialSweepSchedule.ToString();
		case "timer-lock-refresh-interval":
			return GetTimerService(app).LockRefreshSchedule.ToString();
		case "timer-lock-timeout":
			return itoa(GetTimerService(app).LockTimeout);
		case "timer-sweep-interval":
			return GetTimerService(app).SweepSchedule.ToString();
		case "large-file-chunk-size":
			return itoa(GetContentService(app).LargeFileChunkSize);
		case "max-template-document-size":
			return itoa(GetContentService(app).MaxTemplateDocumentSize);
		case "token-timeout":
			return itoa((int)GetContentService(app).TokenTimeout.TotalMinutes);
		case "database-connection-timeout":
			return itoa(app.Farm.Services.GetValue<SPDatabaseService>().ConnectionTimeout);
		case "workflow-cpu-throttle":
			return itoa(GetContentService(app).WorkflowCPUThrottle);
		case "workflow-timerjob-cpu-throttle":
			return itoa(GetContentService(app).WorkflowTimerJobCPUThrottle);
		case "workflow-eventdelivery-batchsize":
			return itoa(GetContentService(app).WorkflowEventDeliveryBatchSize);
		case "workflow-eventdelivery-throttle":
			return itoa(GetContentService(app).WorkflowEventDeliveryThrottle);
		case "workflow-eventdelivery-timeout":
			return itoa((int)GetContentService(app).WorkflowTimeoutMinutes.TotalMinutes);
		case "workitem-eventdelivery-batchsize":
			return itoa(GetContentService(app).WorkItemEventDeliveryBatchSize);
		case "workitem-eventdelivery-throttle":
			return itoa(GetContentService(app).WorkItemEventDeliveryThrottle);
		case "database-command-timeout":
			return itoa(app.Farm.Services.GetValue<SPDatabaseService>().CommandTimeout);
		case "data-source-controls-enabled":
			return btoa(app.DataRetrievalProvider.DataSourceControlEnabled);
		case "vhresultenabled":
			return btoa(GetContentService(app).VhresultEnabled);
		case "refcounttrackingenabled":
			return btoa(GetContentService(app).RefCountTrackingEnabled);
		case "refcountcallstacktrackingenabled":
			return btoa(GetContentService(app).RefCountCallStackTrackingEnabled);
		case "refcounttrackingautoreleaseenabled":
			return btoa(GetContentService(app).RefCountTrackingAutoReleaseEnabled);
		case "refcounttrackingmaxcallstacks":
			return itoa(GetContentService(app).RefCountTrackingMaxCallStacks);
		case "lockorderenabled":
			return btoa(GetContentService(app).LockOrderEnabled);
		case "sqltraceenabled":
			return btoa(app.Farm.Services.GetValue<SPDatabaseService>().SqlTraceEnabled);
		case "declarativeworkflowautostartonemailenabled":
			return btoa(GetContentService(app).DeclarativeWorkflowAutostartOnEmailEnabled);
		default:
			return (string)app.Farm.Properties[key];
		}
	}

	private static void SetClusterProperty(SPAdministrationWebApplication app, string key, string value)
	{
		string text = key.ToLowerInvariant();
		SPWebService contentService = GetContentService(app);
		SPTimerService timerService = GetTimerService(app);
		SPAlternateUrlCollection alternateUrls = app.AlternateUrls;
		SPFarm farm = app.Farm;
		SPAntivirusSettings sPAntivirusSettings = null;
		SPDataRetrievalProvider sPDataRetrievalProvider = null;
		SPHtmlTransformSettings sPHtmlTransformSettings = null;
		SPIrmSettings sPIrmSettings = null;
		try
		{
			switch (text)
			{
			case "adaccountdomain":
				contentService.ActiveDirectoryDomain = value;
				contentService.Update();
				break;
			case "adaccountou":
				contentService.ActiveDirectoryOrganizationalUnit = value;
				contentService.Update();
				break;
			case "adminport":
			{
				SPAlternateUrl responseUrl = alternateUrls.GetResponseUrl(SPUrlZone.Default);
				SPAlternateUrl responseUrl2 = new SPAlternateUrl(responseUrl.Uri, responseUrl.UrlZone);
				alternateUrls.SetResponseUrl(responseUrl2);
				alternateUrls.Update();
				break;
			}
			case "adminportidentity":
				app.ApplicationPool.Username = value;
				app.ApplicationPool.Update();
				break;
			case "avallowdownload":
				sPAntivirusSettings = contentService.AntivirusSettings;
				sPAntivirusSettings.AllowDownload = atob(value);
				contentService.Update();
				break;
			case "avcleaningenabled":
				sPAntivirusSettings = contentService.AntivirusSettings;
				sPAntivirusSettings.CleaningEnabled = atob(value);
				contentService.Update();
				break;
			case "avdownloadscanenabled":
				sPAntivirusSettings = contentService.AntivirusSettings;
				sPAntivirusSettings.DownloadScanEnabled = atob(value);
				contentService.Update();
				break;
			case "avnumberofthreads":
				sPAntivirusSettings = contentService.AntivirusSettings;
				sPAntivirusSettings.NumberOfThreads = atoi(value);
				contentService.Update();
				break;
			case "avtimeout":
				sPAntivirusSettings = contentService.AntivirusSettings;
				sPAntivirusSettings.Timeout = new TimeSpan(0, 0, atoi(value));
				contentService.Update();
				break;
			case "avuploadscanenabled":
				sPAntivirusSettings = contentService.AntivirusSettings;
				sPAntivirusSettings.UploadScanEnabled = atob(value);
				contentService.Update();
				break;
			case "avvendorid":
				sPAntivirusSettings = contentService.AntivirusSettings;
				sPAntivirusSettings.SetVendorId(atoi(value));
				contentService.Update();
				break;
			case "avvendorupdatecount":
				sPAntivirusSettings = contentService.AntivirusSettings;
				sPAntivirusSettings.VendorUpdateCount = atoi(value);
				contentService.Update();
				break;
			case "avskipsearchcrawl":
				sPAntivirusSettings = contentService.AntivirusSettings;
				sPAntivirusSettings.SkipSearchCrawl = atob(value);
				contentService.Update();
				break;
			case "createadaccounts":
				contentService.CreateActiveDirectoryAccounts = atob(value);
				contentService.Update();
				break;
			case "coauthoringmaxauthors":
				contentService.CoauthoringMaxAuthors = atoi(value);
				contentService.Update();
				break;
			case "coauthoringversionperiod":
				contentService.CoauthoringVersionPeriod = atoi(value);
				contentService.Update();
				break;
			case "data-retrieval-services-enabled":
				sPDataRetrievalProvider = app.DataRetrievalProvider;
				sPDataRetrievalProvider.Enabled = atob(value);
				app.Update();
				break;
			case "data-retrieval-services-oledb-providers":
			{
				string[] array = value.Split(';');
				Collection<string> oleDbProviders = app.DataRetrievalProvider.OleDbProviders;
				oleDbProviders.Clear();
				string[] array2 = array;
				foreach (string item in array2)
				{
					oleDbProviders.Add(item);
				}
				app.Update();
				break;
			}
			case "data-retrieval-services-response-size":
				sPDataRetrievalProvider = app.DataRetrievalProvider;
				sPDataRetrievalProvider.MaximumResponseSize = atoi(value);
				app.Update();
				break;
			case "data-retrieval-services-timeout":
				sPDataRetrievalProvider = app.DataRetrievalProvider;
				sPDataRetrievalProvider.RequestTimeout = atoi(value);
				app.Update();
				break;
			case "data-retrieval-services-update":
				sPDataRetrievalProvider = app.DataRetrievalProvider;
				sPDataRetrievalProvider.UpdateAllowed = atob(value);
				app.Update();
				break;
			case "developer-dashboard":
			{
				SPDeveloperDashboardSettings developerDashboardSettings = GetContentService(app).DeveloperDashboardSettings;
				developerDashboardSettings.DisplayLevel = (SPDeveloperDashboardLevel)Enum.Parse(typeof(SPDeveloperDashboardLevel), value, ignoreCase: true);
				developerDashboardSettings.Update();
				break;
			}
			case "disablecoauthoring":
				contentService.DisableCoauthoring = atob(value);
				contentService.Update();
				break;
			case "globaladmingroup":
				if (!string.IsNullOrEmpty(value))
				{
					app.Farm.PerformCentralAdministratorsGroupOperation(SPFarm.AdminGroupOperation.UpdateUsers, new string[1] { value }, null, out var _);
				}
				break;
			case "htmltranslbpath":
				sPHtmlTransformSettings = contentService.HtmlTransformSettings;
				sPHtmlTransformSettings.ServerLocation = value;
				contentService.Update();
				break;
			case "htmltransmaxcachesize":
				sPHtmlTransformSettings = contentService.HtmlTransformSettings;
				sPHtmlTransformSettings.MaximumCacheSize = atoi(value);
				contentService.Update();
				break;
			case "htmltransmaxsize":
				sPHtmlTransformSettings = contentService.HtmlTransformSettings;
				sPHtmlTransformSettings.MaximumFileSize = atoi(value);
				contentService.Update();
				break;
			case "htmltranson":
				sPHtmlTransformSettings = contentService.HtmlTransformSettings;
				sPHtmlTransformSettings.Enabled = atob(value);
				contentService.Update();
				break;
			case "htmltranstimeout":
				sPHtmlTransformSettings = contentService.HtmlTransformSettings;
				sPHtmlTransformSettings.Timeout = new TimeSpan(0, 0, atoi(value));
				contentService.Update();
				break;
			case "irmrmsenabled":
				sPIrmSettings = contentService.IrmSettings;
				sPIrmSettings.IrmRMSEnabled = atob(value);
				contentService.Update();
				break;
			case "irmaddinsenabled":
				sPIrmSettings = contentService.IrmSettings;
				sPIrmSettings.IrmAddinsEnabled = atob(value);
				contentService.Update();
				break;
			case "irmrmsusead":
				sPIrmSettings = contentService.IrmSettings;
				sPIrmSettings.IrmRMSUseAD = atob(value);
				contentService.Update();
				break;
			case "irmrmscertserver":
			case "irmcertserver":
				sPIrmSettings = contentService.IrmSettings;
				sPIrmSettings.IrmRMSCertServer = value;
				contentService.Update();
				break;
			case "send-ad-email":
				app.SendLoginCredentialsByEmail = atob(value);
				app.Update();
				break;
			case "smtp-server":
			{
				string text2 = value.Trim();
				_ = app.OutboundMailServiceInstance;
				SPServer sPServer = null;
				if (text2.Length == 0)
				{
					app.OutboundMailServiceInstance = null;
				}
				else
				{
					sPServer = new SPServer(text2);
					sPServer = app.Farm.Servers.Ensure(sPServer);
					SPOutboundMailServiceInstance sPOutboundMailServiceInstance = new SPOutboundMailServiceInstance(string.Empty, sPServer);
					sPOutboundMailServiceInstance.Update(ensure: true);
					app.OutboundMailServiceInstance = sPOutboundMailServiceInstance;
				}
				app.Update();
				break;
			}
			case "timer-initial-sweep-interval":
				timerService.InitialSweepSchedule = SPSchedule.FromString(value);
				timerService.Update();
				break;
			case "timer-lock-refresh-interval":
				timerService.LockRefreshSchedule = SPSchedule.FromString(value);
				timerService.Update();
				break;
			case "timer-lock-timeout":
				timerService.LockTimeout = atoi(value);
				timerService.Update();
				break;
			case "timer-sweep-interval":
				timerService.SweepSchedule = SPSchedule.FromString(value);
				timerService.Update();
				break;
			case "large-file-chunk-size":
				contentService.LargeFileChunkSize = atoi(value);
				contentService.Update();
				break;
			case "max-template-document-size":
				contentService.MaxTemplateDocumentSize = atoi(value);
				contentService.Update();
				break;
			case "token-timeout":
				contentService.TokenTimeout = new TimeSpan(0, atoi(value), 0);
				contentService.Update();
				break;
			case "database-connection-timeout":
			{
				SPDatabaseService value4 = app.Farm.Services.GetValue<SPDatabaseService>();
				value4.ConnectionTimeout = atoi(value);
				value4.Update();
				break;
			}
			case "workflow-cpu-throttle":
				contentService.WorkflowCPUThrottle = atoi(value);
				contentService.Update();
				break;
			case "workflow-timerjob-cpu-throttle":
				contentService.WorkflowTimerJobCPUThrottle = atoi(value);
				contentService.Update();
				break;
			case "workflow-eventdelivery-batchsize":
				contentService.WorkflowEventDeliveryBatchSize = atoi(value);
				contentService.Update();
				break;
			case "workflow-eventdelivery-throttle":
				contentService.WorkflowEventDeliveryThrottle = atoi(value);
				contentService.Update();
				break;
			case "workflow-eventdelivery-timeout":
				contentService.WorkflowTimeoutMinutes = TimeSpan.FromMinutes(atoi(value));
				contentService.Update();
				break;
			case "workitem-eventdelivery-batchsize":
				contentService.WorkItemEventDeliveryBatchSize = atoi(value);
				contentService.Update();
				break;
			case "workitem-eventdelivery-throttle":
				contentService.WorkItemEventDeliveryThrottle = atoi(value);
				contentService.Update();
				break;
			case "database-command-timeout":
			{
				SPDatabaseService value3 = app.Farm.Services.GetValue<SPDatabaseService>();
				value3.CommandTimeout = atoi(value);
				value3.Update();
				break;
			}
			case "data-source-controls-enabled":
				sPDataRetrievalProvider = app.DataRetrievalProvider;
				sPDataRetrievalProvider.DataSourceControlEnabled = atob(value);
				app.Update();
				break;
			case "vhresultenabled":
				contentService.VhresultEnabled = atob(value);
				contentService.Update();
				break;
			case "refcounttrackingenabled":
				contentService.RefCountTrackingEnabled = atob(value);
				contentService.Update();
				break;
			case "refcountcallstacktrackingenabled":
				contentService.RefCountCallStackTrackingEnabled = atob(value);
				contentService.Update();
				break;
			case "refcounttrackingautoreleaseenabled":
				contentService.RefCountTrackingAutoReleaseEnabled = atob(value);
				contentService.Update();
				break;
			case "refcounttrackingmaxcallstacks":
				contentService.RefCountTrackingMaxCallStacks = atoi(value);
				contentService.Update();
				break;
			case "lockorderenabled":
				contentService.LockOrderEnabled = atob(value);
				contentService.Update();
				break;
			case "sqltraceenabled":
			{
				SPDatabaseService value2 = app.Farm.Services.GetValue<SPDatabaseService>();
				value2.SqlTraceEnabled = atob(value);
				SPProcessIdentity processIdentity = app.Farm.TimerService.ProcessIdentity;
				{
					foreach (SPDatabaseServiceInstance instance in value2.Instances)
					{
						instance.SetSqlTracePermission(processIdentity);
					}
					break;
				}
			}
			case "declarativeworkflowautostartonemailenabled":
				contentService.DeclarativeWorkflowAutostartOnEmailEnabled = atob(value);
				contentService.Update();
				break;
			default:
				farm.Properties[key] = value;
				farm.Update();
				break;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(946108770u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Setting backwards compatible cluster property failed, key: {0} value: {1}. {2}", key, value, ex.Message);
			throw;
		}
	}

	private static string GetVirtualServerProperty(SPWebApplication app, string key)
	{
		string text = key.ToLowerInvariant();
		string text2 = null;
		SPAlternateUrl sPAlternateUrl = null;
		switch (text)
		{
		case "alerts-enabled":
			return btoa(app.AlertsEnabled);
		case "alerts-limited":
			return btoa(app.AlertsLimited);
		case "alerts-maximum":
			return itoa(app.AlertsMaximum);
		case "alerts-maximum-query-set":
			return itoa(app.AlertsMaximumQuerySet);
		case "alerts-flags":
			return ltoa(app.AlertFlags);
		case "alerts-event-batch-size":
			return itoa(app.AlertsEventBatchSize);
		case "change-log-expiration-enabled":
			return btoa(app.ChangeLogExpirationEnabled);
		case "change-log-retention-period":
			return itoa(app.ChangeLogRetentionPeriod.Days);
		case "event-log-retention-period":
			return itoa(app.EventLogRetentionPeriod.Days);
		case "eventhandlersenabled":
			return btoa(app.EventHandlersEnabled);
		case "data-retrieval-services-enabled":
			return btoa(app.DataRetrievalProvider.Enabled);
		case "data-retrieval-services-inherit":
			return btoa(app.InheritDataRetrievalSettings);
		case "data-retrieval-services-oledb-providers":
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (string oleDbProvider in app.DataRetrievalProvider.OleDbProviders)
			{
				stringBuilder.Append(oleDbProvider);
				stringBuilder.Append(';');
			}
			return stringBuilder.ToString();
		}
		case "data-retrieval-services-response-size":
			return itoa(app.DataRetrievalProvider.MaximumResponseSize);
		case "data-retrieval-services-timeout":
			return itoa(app.DataRetrievalProvider.RequestTimeout);
		case "data-retrieval-services-update":
			return btoa(app.DataRetrievalProvider.UpdateAllowed);
		case "days-to-show-new-icon":
			return itoa(app.DaysToShowNewIndicator);
		case "dead-site-auto-delete":
			return btoa(app.AutomaticallyDeleteUnusedSiteCollections);
		case "dead-site-notify-after":
			return itoa((int)app.UnusedSiteNotificationPeriod.TotalDays);
		case "dead-site-num-notifications":
			return itoa(app.UnusedSiteNotificationsBeforeDeletion);
		case "defaulttimezone":
			return itoa(app.DefaultTimeZone);
		case "defaultquotatemplate":
			return app.DefaultQuotaTemplate;
		case "delete-web-send-email":
			return btoa(app.SendUnusedSiteCollectionNotifications);
		case "disablecoauthoring":
			return btoa(app.DisableCoauthoring);
		case "forceseekenabled":
			return btoa(app.ForceseekEnabled);
		case "job-immediate-alerts":
			return GetTimerJobProperty(app, typeof(SPImmediateAlertsJobDefinition), text);
		case "job-usage-analysis":
			return GetTimerJobProperty(app, typeof(SPUsageAnalysisJobDefinition), text);
		case "job-dead-site-delete":
			return GetTimerJobProperty(app, typeof(SPDeadSiteDeleteJobDefinition), text);
		case "job-diskquota-warning":
			return GetTimerJobProperty(app, typeof(SPDiskQuotaWarningJobDefinition), text);
		case "max-file-post-size":
			return itoa(app.MaximumFileSize);
		case "peoplepicker-searchadcustomfilter":
			return app.PeoplePickerSettings.ActiveDirectoryCustomFilter;
		case "peoplepicker-searchadcustomquery":
			return app.PeoplePickerSettings.ActiveDirectoryCustomQuery;
		case "peoplepicker-onlysearchwithinsitecollection":
			return btoa(app.PeoplePickerSettings.OnlySearchWithinSiteCollection);
		case "peoplepicker-peopleeditoronlyresolvewithinsitecollection":
			return btoa(app.PeoplePickerSettings.PeopleEditorOnlyResolveWithinSiteCollection);
		case "peoplepicker-nowindowsaccountsfornonwindowsauthenticationmode":
			return btoa(app.PeoplePickerSettings.NoWindowsAccountsForNonWindowsAuthenticationMode);
		case "presenceenabled":
			return btoa(app.PresenceEnabled);
		case "recycle-bin-cleanup-enabled":
			return btoa(app.RecycleBinCleanupEnabled);
		case "recycle-bin-enabled":
			return btoa(app.RecycleBinEnabled);
		case "recycle-bin-retention-period":
			return itoa(app.RecycleBinRetentionPeriod);
		case "second-stage-recycle-bin-quota":
			return itoa(app.SecondStageRecycleBinQuota);
		case "securityvalidation-enabled":
			return btoa(app.FormDigestSettings.Enabled);
		case "securityvalidation-expire":
			return btoa(app.FormDigestSettings.Expires);
		case "securityvalidation-timeout":
			return itoa((int)app.FormDigestSettings.Timeout.TotalMinutes);
		case "send-ad-email":
			return btoa(app.SendLoginCredentialsByEmail);
		case "spallowglobalcatalog":
			return btoa(app.AllowAccessToWebPartCatalog);
		case "spallowp2p":
			return btoa(app.AllowPartToPartCommunication);
		case "ssc":
			return btoa(app.SelfServiceSiteCreationEnabled);
		case "ssc-contact":
			return btoa(app.RequireContactForSelfServiceSiteCreation);
		case "storage-metrics-processing-duration":
			return itoa(app.StorageMetricsProcessingDuration);
		case "defaultzoneoutgoingurl":
			return app.AlternateUrls.GetResponseUrl(SPUrlZone.Default, withFallback: false)?.IncomingUrl;
		case "customzoneoutgoingurl":
			return app.AlternateUrls.GetResponseUrl(SPUrlZone.Custom, withFallback: false)?.IncomingUrl;
		case "extranetzoneoutgoingurl":
			return app.AlternateUrls.GetResponseUrl(SPUrlZone.Extranet, withFallback: false)?.IncomingUrl;
		case "intranetzoneoutgoingurl":
			return app.AlternateUrls.GetResponseUrl(SPUrlZone.Intranet, withFallback: false)?.IncomingUrl;
		case "internetzoneoutgoingurl":
			return app.AlternateUrls.GetResponseUrl(SPUrlZone.Internet, withFallback: false)?.IncomingUrl;
		case "query-maximumresult":
			return ltoa(app.MaxItemsPerThrottledOperation);
		case "clientcallablesettings-maxresourceperrequest":
			return itoa(app.ClientCallableSettings.MaxResourcesPerRequest);
		case "clientcallablesettings-maxobjectpaths":
			return itoa(app.ClientCallableSettings.MaxObjectPaths);
		case "clientcallablesettings-enablestacktrace":
			return btoa(app.ClientCallableSettings.EnableStackTrace);
		default:
			return (string)app.Properties[key];
		}
	}

	private static void SetVirtualServerProperty(SPWebApplication app, string key, string value)
	{
		string text = key.ToLowerInvariant();
		SPAlternateUrlCollection alternateUrls = app.AlternateUrls;
		try
		{
			switch (text)
			{
			case "alerts-enabled":
				app.AlertsEnabled = atob(value);
				break;
			case "alerts-limited":
				app.AlertsLimited = atob(value);
				break;
			case "alerts-maximum":
				app.AlertsMaximum = atoi(value);
				break;
			case "alerts-maximum-query-set":
				app.AlertsMaximumQuerySet = atoi(value);
				break;
			case "alerts-flags":
				app.AlertFlags = atol(value);
				break;
			case "alerts-event-batch-size":
				app.AlertsEventBatchSize = atoi(value);
				break;
			case "eventhandlersenabled":
				app.EventHandlersEnabled = atob(value);
				break;
			case "change-log-expiration-enabled":
				app.ChangeLogExpirationEnabled = atob(value);
				break;
			case "change-log-retention-period":
				app.ChangeLogRetentionPeriod = new TimeSpan(atoi(value), 0, 0, 0);
				break;
			case "event-log-retention-period":
				app.EventLogRetentionPeriod = new TimeSpan(atoi(value), 0, 0, 0);
				break;
			case "data-retrieval-services-enabled":
				app.DataRetrievalProvider.Enabled = atob(value);
				break;
			case "data-retrieval-services-inherit":
				app.InheritDataRetrievalSettings = atob(value);
				break;
			case "data-retrieval-services-oledb-providers":
			{
				StringBuilder stringBuilder = new StringBuilder();
				foreach (string oleDbProvider in app.DataRetrievalProvider.OleDbProviders)
				{
					stringBuilder.Append(oleDbProvider);
					stringBuilder.Append(';');
				}
				value = stringBuilder.ToString();
				break;
			}
			case "data-retrieval-services-response-size":
				app.DataRetrievalProvider.MaximumResponseSize = atoi(value);
				break;
			case "data-retrieval-services-timeout":
				app.DataRetrievalProvider.RequestTimeout = atoi(value);
				break;
			case "data-retrieval-services-update":
				app.DataRetrievalProvider.UpdateAllowed = atob(value);
				break;
			case "days-to-show-new-icon":
				app.DaysToShowNewIndicator = atoi(value);
				break;
			case "dead-site-auto-delete":
				app.AutomaticallyDeleteUnusedSiteCollections = atob(value);
				break;
			case "dead-site-notify-after":
				app.UnusedSiteNotificationPeriod = new TimeSpan(atoi(value), 0, 0, 0);
				break;
			case "dead-site-num-notifications":
				app.UnusedSiteNotificationsBeforeDeletion = atoi(value);
				break;
			case "defaulttimezone":
				app.DefaultTimeZone = atoi(value);
				break;
			case "defaultquotatemplate":
				app.DefaultQuotaTemplate = value;
				break;
			case "delete-web-send-email":
				app.SendUnusedSiteCollectionNotifications = atob(value);
				break;
			case "disablecoauthoring":
				app.DisableCoauthoring = atob(value);
				break;
			case "forceseekenabled":
				app.ForceseekEnabled = atob(value);
				break;
			case "job-immediate-alerts":
			{
				SPImmediateAlertsJobDefinition sPImmediateAlertsJobDefinition = app.JobDefinitions.GetValue(typeof(SPImmediateAlertsJobDefinition), text) as SPImmediateAlertsJobDefinition;
				if (sPImmediateAlertsJobDefinition == null)
				{
					sPImmediateAlertsJobDefinition = new SPImmediateAlertsJobDefinition(text, app);
				}
				SetTimerJobProperty(sPImmediateAlertsJobDefinition, value);
				break;
			}
			case "job-dead-site-delete":
			{
				SPDeadSiteDeleteJobDefinition sPDeadSiteDeleteJobDefinition = app.JobDefinitions.GetValue(typeof(SPDeadSiteDeleteJobDefinition), text) as SPDeadSiteDeleteJobDefinition;
				if (sPDeadSiteDeleteJobDefinition == null)
				{
					sPDeadSiteDeleteJobDefinition = new SPDeadSiteDeleteJobDefinition(text, app);
				}
				SetTimerJobProperty(sPDeadSiteDeleteJobDefinition, value);
				break;
			}
			case "job-diskquota-warning":
			{
				SPDiskQuotaWarningJobDefinition sPDiskQuotaWarningJobDefinition = app.JobDefinitions.GetValue(typeof(SPDiskQuotaWarningJobDefinition), text) as SPDiskQuotaWarningJobDefinition;
				if (sPDiskQuotaWarningJobDefinition == null)
				{
					sPDiskQuotaWarningJobDefinition = new SPDiskQuotaWarningJobDefinition(text, app);
				}
				SetTimerJobProperty(sPDiskQuotaWarningJobDefinition, value);
				break;
			}
			case "max-file-post-size":
				app.MaximumFileSize = atoi(value);
				break;
			case "peoplepicker-searchadcustomfilter":
				app.PeoplePickerSettings.ActiveDirectoryCustomFilter = value;
				break;
			case "peoplepicker-searchadcustomquery":
				app.PeoplePickerSettings.ActiveDirectoryCustomQuery = value;
				break;
			case "peoplepicker-onlysearchwithinsitecollection":
				app.PeoplePickerSettings.OnlySearchWithinSiteCollection = atob(value);
				break;
			case "peoplepicker-peopleeditoronlyresolvewithinsitecollection":
				app.PeoplePickerSettings.PeopleEditorOnlyResolveWithinSiteCollection = atob(value);
				break;
			case "peoplepicker-nowindowsaccountsfornonwindowsauthenticationmode":
				app.PeoplePickerSettings.NoWindowsAccountsForNonWindowsAuthenticationMode = atob(value);
				break;
			case "presenceenabled":
				app.PresenceEnabled = atob(value);
				break;
			case "recycle-bin-cleanup-enabled":
				app.RecycleBinCleanupEnabled = atob(value);
				break;
			case "recycle-bin-enabled":
				app.RecycleBinEnabled = atob(value);
				break;
			case "recycle-bin-retention-period":
				app.RecycleBinRetentionPeriod = atoi(value);
				break;
			case "second-stage-recycle-bin-quota":
				app.SecondStageRecycleBinQuota = atoi(value);
				break;
			case "securityvalidation-enabled":
				app.FormDigestSettings.Enabled = atob(value);
				break;
			case "securityvalidation-expire":
				app.FormDigestSettings.Expires = atob(value);
				break;
			case "securityvalidation-timeout":
				app.FormDigestSettings.Timeout = new TimeSpan(0, atoi(value), 0);
				break;
			case "send-ad-email":
				app.SendLoginCredentialsByEmail = atob(value);
				break;
			case "spallowglobalcatalog":
				app.AllowAccessToWebPartCatalog = atob(value);
				break;
			case "spallowp2p":
				app.AllowPartToPartCommunication = atob(value);
				break;
			case "ssc":
				app.SelfServiceSiteCreationEnabled = atob(value);
				break;
			case "ssc-contact":
				app.RequireContactForSelfServiceSiteCreation = atob(value);
				break;
			case "storage-metrics-processing-duration":
				app.StorageMetricsProcessingDuration = atoi(value);
				break;
			case "defaultzoneoutgoingurl":
				if (string.IsNullOrEmpty(value))
				{
					alternateUrls.UnsetResponseUrl(SPUrlZone.Default);
				}
				else
				{
					alternateUrls.SetResponseUrl(new SPAlternateUrl(value, SPUrlZone.Default));
				}
				alternateUrls.Update();
				break;
			case "customzoneoutgoingurl":
				if (string.IsNullOrEmpty(value))
				{
					alternateUrls.UnsetResponseUrl(SPUrlZone.Custom);
				}
				else
				{
					alternateUrls.SetResponseUrl(new SPAlternateUrl(value, SPUrlZone.Custom));
				}
				alternateUrls.Update();
				break;
			case "extranetzoneoutgoingurl":
				if (string.IsNullOrEmpty(value))
				{
					alternateUrls.UnsetResponseUrl(SPUrlZone.Extranet);
				}
				else
				{
					alternateUrls.SetResponseUrl(new SPAlternateUrl(value, SPUrlZone.Extranet));
				}
				alternateUrls.Update();
				break;
			case "intranetzoneoutgoingurl":
				if (string.IsNullOrEmpty(value))
				{
					alternateUrls.UnsetResponseUrl(SPUrlZone.Intranet);
				}
				else
				{
					alternateUrls.SetResponseUrl(new SPAlternateUrl(value, SPUrlZone.Intranet));
				}
				alternateUrls.Update();
				break;
			case "internetzoneoutgoingurl":
				if (string.IsNullOrEmpty(value))
				{
					alternateUrls.UnsetResponseUrl(SPUrlZone.Internet);
				}
				else
				{
					alternateUrls.SetResponseUrl(new SPAlternateUrl(value, SPUrlZone.Internet));
				}
				alternateUrls.Update();
				break;
			case "query-maximumresult":
				app.MaxItemsPerThrottledOperation = atol(value);
				break;
			case "clientcallablesettings-maxresourceperrequest":
				app.ClientCallableSettings.MaxResourcesPerRequest = atoi(value);
				break;
			case "clientcallablesettings-maxobjectpaths":
				app.ClientCallableSettings.MaxObjectPaths = atoi(value);
				break;
			case "clientcallablesettings-enablestacktrace":
				app.ClientCallableSettings.EnableStackTrace = atob(value);
				break;
			default:
				app.Properties[key] = value;
				break;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(946108771u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Setting backwards compatible virtual server property failed, vs: {0} key: {1} value: {2}. {3}", app.ToString(), key, value, ex.Message);
			throw;
		}
	}

	private static string GetTimerJobProperty(SPWebApplication app, Type typ, string name)
	{
		SPJobDefinition sPJobDefinition = (SPJobDefinition)app.JobDefinitions.GetValue(typ, name);
		if (!(sPJobDefinition == null))
		{
			if (!sPJobDefinition.IsDisabled)
			{
				return sPJobDefinition.Schedule.ToString();
			}
			return "off";
		}
		return null;
	}

	private static void SetTimerJobProperty(SPJobDefinition jd, string recur)
	{
		if (recur.Equals("off", StringComparison.InvariantCultureIgnoreCase))
		{
			jd.IsDisabled = true;
		}
		else
		{
			jd.Schedule = SPSchedule.FromString(recur);
		}
		jd.Update();
	}

	private static string btoa(bool value)
	{
		if (!value)
		{
			return "no";
		}
		return "yes";
	}

	private static bool atob(string value)
	{
		if (SPUtilityInternal.StsCompareStrings(value, "yes") || SPUtilityInternal.StsCompareStrings(value, "true") || SPUtilityInternal.StsCompareStrings(value, "1"))
		{
			return true;
		}
		if (SPUtilityInternal.StsCompareStrings(value, "no") || SPUtilityInternal.StsCompareStrings(value, "false") || SPUtilityInternal.StsCompareStrings(value, "0"))
		{
			return false;
		}
		return false;
	}

	private static string itoa(int value)
	{
		return value.ToString(NumberFormatInfo.InvariantInfo);
	}

	private static int atoi(string value)
	{
		return int.Parse(value, NumberFormatInfo.InvariantInfo);
	}

	private static string ltoa(uint value)
	{
		return value.ToString(NumberFormatInfo.InvariantInfo);
	}

	private static uint atol(string value)
	{
		return uint.Parse(value, NumberFormatInfo.InvariantInfo);
	}

	private static SPWebService GetContentService(SPPersistedObject obj)
	{
		return obj.Farm.Services.GetValue<SPWebService>();
	}

	private static SPTimerService GetTimerService(SPPersistedObject obj)
	{
		return obj.Farm.TimerService;
	}
}
