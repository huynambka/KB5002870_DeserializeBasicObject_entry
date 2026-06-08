using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Globalization;
using System.Text;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000784 RID: 1924
	internal static class SPBackwardCompatibilityPropertyMapper
	{
		// Token: 0x06004B00 RID: 19200 RVA: 0x00247804 File Offset: 0x00245A04
		public static StringDictionary GetClusterProperties(SPAdministrationWebApplication application)
		{
			StringDictionary stringDictionary = new StringDictionary();
			foreach (string text in SPBackwardCompatibilityPropertyMapper.s_ClusterProperties)
			{
				string clusterProperty = SPBackwardCompatibilityPropertyMapper.GetClusterProperty(application, text);
				if (clusterProperty != null)
				{
					stringDictionary[text] = clusterProperty;
				}
			}
			Hashtable properties = application.Farm.Properties;
			foreach (object obj in properties.Keys)
			{
				string text2 = (string)obj;
				object obj2 = properties[text2];
				if (obj2 != null)
				{
					string text3 = obj2 as string;
					if (text3 != null)
					{
						stringDictionary[text2] = text3;
					}
				}
			}
			return stringDictionary;
		}

		// Token: 0x06004B01 RID: 19201 RVA: 0x002478CC File Offset: 0x00245ACC
		public static StringDictionary GetVirtualServerProperties(SPWebApplication application)
		{
			StringDictionary stringDictionary = new StringDictionary();
			foreach (string text in SPBackwardCompatibilityPropertyMapper.s_VirtualServerProperties)
			{
				string virtualServerProperty = SPBackwardCompatibilityPropertyMapper.GetVirtualServerProperty(application, text);
				if (virtualServerProperty != null)
				{
					stringDictionary.Add(text, virtualServerProperty);
				}
			}
			Hashtable properties = application.Properties;
			foreach (object obj in properties.Keys)
			{
				string text2 = (string)obj;
				object obj2 = properties[text2];
				if (obj2 != null)
				{
					string text3 = obj2 as string;
					if (text3 != null)
					{
						stringDictionary[text2] = text3;
					}
				}
			}
			return stringDictionary;
		}

		// Token: 0x06004B02 RID: 19202 RVA: 0x0024798C File Offset: 0x00245B8C
		public static void UpdateClusterProperties(SPAdministrationWebApplication application, StringDictionary sd)
		{
			foreach (object obj in sd.Keys)
			{
				string text = (string)obj;
				SPBackwardCompatibilityPropertyMapper.SetClusterProperty(application, text, sd[text]);
			}
		}

		// Token: 0x06004B03 RID: 19203 RVA: 0x002479EC File Offset: 0x00245BEC
		public static void UpdateVirtualServerProperties(SPWebApplication application, StringDictionary sd)
		{
			foreach (object obj in sd.Keys)
			{
				string text = (string)obj;
				SPBackwardCompatibilityPropertyMapper.SetVirtualServerProperty(application, text, sd[text]);
			}
			application.Update();
		}

		// Token: 0x06004B04 RID: 19204 RVA: 0x00247A54 File Offset: 0x00245C54
		private static string GetClusterProperty(SPAdministrationWebApplication app, string key)
		{
			string text = key.ToLowerInvariant();
			string text2;
			switch (text2 = text)
			{
			case "adaccountdomain":
				return SPBackwardCompatibilityPropertyMapper.GetContentService(app).ActiveDirectoryDomain;
			case "adaccountou":
				return SPBackwardCompatibilityPropertyMapper.GetContentService(app).ActiveDirectoryOrganizationalUnit;
			case "adminport":
				return SPBackwardCompatibilityPropertyMapper.itoa(app.GetResponseUri(SPUrlZone.Default).Port);
			case "adminportidentity":
				return app.ApplicationPool.Username;
			case "adminportusesssl":
				return SPBackwardCompatibilityPropertyMapper.btoa(app.GetResponseUri(SPUrlZone.Default).Scheme == "https");
			case "avallowdownload":
				return SPBackwardCompatibilityPropertyMapper.btoa(SPBackwardCompatibilityPropertyMapper.GetContentService(app).AntivirusSettings.AllowDownload);
			case "avcleaningenabled":
				return SPBackwardCompatibilityPropertyMapper.btoa(SPBackwardCompatibilityPropertyMapper.GetContentService(app).AntivirusSettings.CleaningEnabled);
			case "avdownloadscanenabled":
				return SPBackwardCompatibilityPropertyMapper.btoa(SPBackwardCompatibilityPropertyMapper.GetContentService(app).AntivirusSettings.DownloadScanEnabled);
			case "avnumberofthreads":
				return SPBackwardCompatibilityPropertyMapper.itoa(SPBackwardCompatibilityPropertyMapper.GetContentService(app).AntivirusSettings.NumberOfThreads);
			case "avtimeout":
				return SPBackwardCompatibilityPropertyMapper.itoa((int)SPBackwardCompatibilityPropertyMapper.GetContentService(app).AntivirusSettings.Timeout.TotalSeconds);
			case "avuploadscanenabled":
				return SPBackwardCompatibilityPropertyMapper.btoa(SPBackwardCompatibilityPropertyMapper.GetContentService(app).AntivirusSettings.UploadScanEnabled);
			case "avvendorid":
				return SPBackwardCompatibilityPropertyMapper.itoa(SPBackwardCompatibilityPropertyMapper.GetContentService(app).AntivirusSettings.GetVendorId());
			case "avvendorupdatecount":
				return SPBackwardCompatibilityPropertyMapper.itoa(SPBackwardCompatibilityPropertyMapper.GetContentService(app).AntivirusSettings.VendorUpdateCount);
			case "avskipsearchcrawl":
				return SPBackwardCompatibilityPropertyMapper.btoa(SPBackwardCompatibilityPropertyMapper.GetContentService(app).AntivirusSettings.SkipSearchCrawl);
			case "createadaccounts":
				return SPBackwardCompatibilityPropertyMapper.btoa(SPBackwardCompatibilityPropertyMapper.GetContentService(app).CreateActiveDirectoryAccounts);
			case "coauthoringmaxauthors":
				return SPBackwardCompatibilityPropertyMapper.itoa(SPBackwardCompatibilityPropertyMapper.GetContentService(app).CoauthoringMaxAuthors);
			case "coauthoringversionperiod":
				return SPBackwardCompatibilityPropertyMapper.itoa(SPBackwardCompatibilityPropertyMapper.GetContentService(app).CoauthoringVersionPeriod);
			case "data-retrieval-services-enabled":
				return SPBackwardCompatibilityPropertyMapper.btoa(app.DataRetrievalProvider.Enabled);
			case "data-retrieval-services-oledb-providers":
			{
				StringBuilder stringBuilder = new StringBuilder();
				foreach (string text3 in app.DataRetrievalProvider.OleDbProviders)
				{
					if (!SPKillSwitch.IsActivated(new Guid("1F7DBECB-0FF3-47DA-8A9F-B643FE1B1E0B"), "06/23/2017", "SPEED_data-retrieval-services-oledb-providers_TrimEmptyValues"))
					{
						if (stringBuilder.Length > 0)
						{
							stringBuilder.Append(';');
						}
						stringBuilder.Append(text3);
					}
					else
					{
						stringBuilder.Append(text3);
						stringBuilder.Append(';');
					}
				}
				return stringBuilder.ToString();
			}
			case "data-retrieval-services-response-size":
				return SPBackwardCompatibilityPropertyMapper.itoa(app.DataRetrievalProvider.MaximumResponseSize);
			case "data-retrieval-services-timeout":
				return SPBackwardCompatibilityPropertyMapper.itoa(app.DataRetrievalProvider.RequestTimeout);
			case "data-retrieval-services-update":
				return SPBackwardCompatibilityPropertyMapper.btoa(app.DataRetrievalProvider.UpdateAllowed);
			case "developer-dashboard":
				return SPBackwardCompatibilityPropertyMapper.GetContentService(app).DeveloperDashboardSettings.DisplayLevel.ToString();
			case "disablecoauthoring":
				return SPBackwardCompatibilityPropertyMapper.btoa(SPBackwardCompatibilityPropertyMapper.GetContentService(app).DisableCoauthoring);
			case "fulltextsearchenabled":
				return SPBackwardCompatibilityPropertyMapper.btoa(false);
			case "htmltranslbpath":
				return SPBackwardCompatibilityPropertyMapper.GetContentService(app).HtmlTransformSettings.ServerLocation;
			case "htmltransmaxcachesize":
				return SPBackwardCompatibilityPropertyMapper.itoa(SPBackwardCompatibilityPropertyMapper.GetContentService(app).HtmlTransformSettings.MaximumCacheSize);
			case "htmltransmaxsize":
				return SPBackwardCompatibilityPropertyMapper.itoa(SPBackwardCompatibilityPropertyMapper.GetContentService(app).HtmlTransformSettings.MaximumFileSize);
			case "htmltranson":
				return SPBackwardCompatibilityPropertyMapper.btoa(SPBackwardCompatibilityPropertyMapper.GetContentService(app).HtmlTransformSettings.Enabled);
			case "htmltranstimeout":
				return SPBackwardCompatibilityPropertyMapper.itoa((int)SPBackwardCompatibilityPropertyMapper.GetContentService(app).HtmlTransformSettings.Timeout.TotalSeconds);
			case "irmrmsenabled":
				return SPBackwardCompatibilityPropertyMapper.btoa(SPBackwardCompatibilityPropertyMapper.GetContentService(app).IrmSettings.IrmRMSEnabled);
			case "irmaddinsenabled":
				return SPBackwardCompatibilityPropertyMapper.btoa(SPBackwardCompatibilityPropertyMapper.GetContentService(app).IrmSettings.IrmAddinsEnabled);
			case "irmrmsusead":
				return SPBackwardCompatibilityPropertyMapper.btoa(SPBackwardCompatibilityPropertyMapper.GetContentService(app).IrmSettings.IrmRMSUseAD);
			case "irmrmscertserver":
				return SPBackwardCompatibilityPropertyMapper.GetContentService(app).IrmSettings.IrmRMSCertServer;
			case "send-ad-email":
				return SPBackwardCompatibilityPropertyMapper.btoa(app.SendLoginCredentialsByEmail);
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
				return SPBackwardCompatibilityPropertyMapper.GetTimerService(app).InitialSweepSchedule.ToString();
			case "timer-lock-refresh-interval":
				return SPBackwardCompatibilityPropertyMapper.GetTimerService(app).LockRefreshSchedule.ToString();
			case "timer-lock-timeout":
				return SPBackwardCompatibilityPropertyMapper.itoa(SPBackwardCompatibilityPropertyMapper.GetTimerService(app).LockTimeout);
			case "timer-sweep-interval":
				return SPBackwardCompatibilityPropertyMapper.GetTimerService(app).SweepSchedule.ToString();
			case "large-file-chunk-size":
				return SPBackwardCompatibilityPropertyMapper.itoa(SPBackwardCompatibilityPropertyMapper.GetContentService(app).LargeFileChunkSize);
			case "max-template-document-size":
				return SPBackwardCompatibilityPropertyMapper.itoa(SPBackwardCompatibilityPropertyMapper.GetContentService(app).MaxTemplateDocumentSize);
			case "token-timeout":
				return SPBackwardCompatibilityPropertyMapper.itoa((int)SPBackwardCompatibilityPropertyMapper.GetContentService(app).TokenTimeout.TotalMinutes);
			case "database-connection-timeout":
				return SPBackwardCompatibilityPropertyMapper.itoa(app.Farm.Services.GetValue<SPDatabaseService>().ConnectionTimeout);
			case "workflow-cpu-throttle":
				return SPBackwardCompatibilityPropertyMapper.itoa(SPBackwardCompatibilityPropertyMapper.GetContentService(app).WorkflowCPUThrottle);
			case "workflow-timerjob-cpu-throttle":
				return SPBackwardCompatibilityPropertyMapper.itoa(SPBackwardCompatibilityPropertyMapper.GetContentService(app).WorkflowTimerJobCPUThrottle);
			case "workflow-eventdelivery-batchsize":
				return SPBackwardCompatibilityPropertyMapper.itoa(SPBackwardCompatibilityPropertyMapper.GetContentService(app).WorkflowEventDeliveryBatchSize);
			case "workflow-eventdelivery-throttle":
				return SPBackwardCompatibilityPropertyMapper.itoa(SPBackwardCompatibilityPropertyMapper.GetContentService(app).WorkflowEventDeliveryThrottle);
			case "workflow-eventdelivery-timeout":
				return SPBackwardCompatibilityPropertyMapper.itoa((int)SPBackwardCompatibilityPropertyMapper.GetContentService(app).WorkflowTimeoutMinutes.TotalMinutes);
			case "workitem-eventdelivery-batchsize":
				return SPBackwardCompatibilityPropertyMapper.itoa(SPBackwardCompatibilityPropertyMapper.GetContentService(app).WorkItemEventDeliveryBatchSize);
			case "workitem-eventdelivery-throttle":
				return SPBackwardCompatibilityPropertyMapper.itoa(SPBackwardCompatibilityPropertyMapper.GetContentService(app).WorkItemEventDeliveryThrottle);
			case "database-command-timeout":
				return SPBackwardCompatibilityPropertyMapper.itoa(app.Farm.Services.GetValue<SPDatabaseService>().CommandTimeout);
			case "data-source-controls-enabled":
				return SPBackwardCompatibilityPropertyMapper.btoa(app.DataRetrievalProvider.DataSourceControlEnabled);
			case "vhresultenabled":
				return SPBackwardCompatibilityPropertyMapper.btoa(SPBackwardCompatibilityPropertyMapper.GetContentService(app).VhresultEnabled);
			case "refcounttrackingenabled":
				return SPBackwardCompatibilityPropertyMapper.btoa(SPBackwardCompatibilityPropertyMapper.GetContentService(app).RefCountTrackingEnabled);
			case "refcountcallstacktrackingenabled":
				return SPBackwardCompatibilityPropertyMapper.btoa(SPBackwardCompatibilityPropertyMapper.GetContentService(app).RefCountCallStackTrackingEnabled);
			case "refcounttrackingautoreleaseenabled":
				return SPBackwardCompatibilityPropertyMapper.btoa(SPBackwardCompatibilityPropertyMapper.GetContentService(app).RefCountTrackingAutoReleaseEnabled);
			case "refcounttrackingmaxcallstacks":
				return SPBackwardCompatibilityPropertyMapper.itoa(SPBackwardCompatibilityPropertyMapper.GetContentService(app).RefCountTrackingMaxCallStacks);
			case "lockorderenabled":
				return SPBackwardCompatibilityPropertyMapper.btoa(SPBackwardCompatibilityPropertyMapper.GetContentService(app).LockOrderEnabled);
			case "sqltraceenabled":
				return SPBackwardCompatibilityPropertyMapper.btoa(app.Farm.Services.GetValue<SPDatabaseService>().SqlTraceEnabled);
			case "declarativeworkflowautostartonemailenabled":
				return SPBackwardCompatibilityPropertyMapper.btoa(SPBackwardCompatibilityPropertyMapper.GetContentService(app).DeclarativeWorkflowAutostartOnEmailEnabled);
			}
			return (string)app.Farm.Properties[key];
		}

		// Token: 0x06004B05 RID: 19205 RVA: 0x00248524 File Offset: 0x00246724
		private static void SetClusterProperty(SPAdministrationWebApplication app, string key, string value)
		{
			string text = key.ToLowerInvariant();
			SPWebService contentService = SPBackwardCompatibilityPropertyMapper.GetContentService(app);
			SPTimerService timerService = SPBackwardCompatibilityPropertyMapper.GetTimerService(app);
			SPAlternateUrlCollection alternateUrls = app.AlternateUrls;
			SPFarm farm = app.Farm;
			try
			{
				string text2;
				if ((text2 = text) != null)
				{
					if (<PrivateImplementationDetails>{9F70301D-3870-4DC8-9087-EB73B3C71230}.$$method0x6004a51-1 == null)
					{
						<PrivateImplementationDetails>{9F70301D-3870-4DC8-9087-EB73B3C71230}.$$method0x6004a51-1 = new Dictionary<string, int>(61)
						{
							{ "adaccountdomain", 0 },
							{ "adaccountou", 1 },
							{ "adminport", 2 },
							{ "adminportidentity", 3 },
							{ "avallowdownload", 4 },
							{ "avcleaningenabled", 5 },
							{ "avdownloadscanenabled", 6 },
							{ "avnumberofthreads", 7 },
							{ "avtimeout", 8 },
							{ "avuploadscanenabled", 9 },
							{ "avvendorid", 10 },
							{ "avvendorupdatecount", 11 },
							{ "avskipsearchcrawl", 12 },
							{ "createadaccounts", 13 },
							{ "coauthoringmaxauthors", 14 },
							{ "coauthoringversionperiod", 15 },
							{ "data-retrieval-services-enabled", 16 },
							{ "data-retrieval-services-oledb-providers", 17 },
							{ "data-retrieval-services-response-size", 18 },
							{ "data-retrieval-services-timeout", 19 },
							{ "data-retrieval-services-update", 20 },
							{ "developer-dashboard", 21 },
							{ "disablecoauthoring", 22 },
							{ "globaladmingroup", 23 },
							{ "htmltranslbpath", 24 },
							{ "htmltransmaxcachesize", 25 },
							{ "htmltransmaxsize", 26 },
							{ "htmltranson", 27 },
							{ "htmltranstimeout", 28 },
							{ "irmrmsenabled", 29 },
							{ "irmaddinsenabled", 30 },
							{ "irmrmsusead", 31 },
							{ "irmrmscertserver", 32 },
							{ "irmcertserver", 33 },
							{ "send-ad-email", 34 },
							{ "smtp-server", 35 },
							{ "timer-initial-sweep-interval", 36 },
							{ "timer-lock-refresh-interval", 37 },
							{ "timer-lock-timeout", 38 },
							{ "timer-sweep-interval", 39 },
							{ "large-file-chunk-size", 40 },
							{ "max-template-document-size", 41 },
							{ "token-timeout", 42 },
							{ "database-connection-timeout", 43 },
							{ "workflow-cpu-throttle", 44 },
							{ "workflow-timerjob-cpu-throttle", 45 },
							{ "workflow-eventdelivery-batchsize", 46 },
							{ "workflow-eventdelivery-throttle", 47 },
							{ "workflow-eventdelivery-timeout", 48 },
							{ "workitem-eventdelivery-batchsize", 49 },
							{ "workitem-eventdelivery-throttle", 50 },
							{ "database-command-timeout", 51 },
							{ "data-source-controls-enabled", 52 },
							{ "vhresultenabled", 53 },
							{ "refcounttrackingenabled", 54 },
							{ "refcountcallstacktrackingenabled", 55 },
							{ "refcounttrackingautoreleaseenabled", 56 },
							{ "refcounttrackingmaxcallstacks", 57 },
							{ "lockorderenabled", 58 },
							{ "sqltraceenabled", 59 },
							{ "declarativeworkflowautostartonemailenabled", 60 }
						};
					}
					int num;
					if (<PrivateImplementationDetails>{9F70301D-3870-4DC8-9087-EB73B3C71230}.$$method0x6004a51-1.TryGetValue(text2, out num))
					{
						switch (num)
						{
						case 0:
							contentService.ActiveDirectoryDomain = value;
							contentService.Update();
							goto IL_0C35;
						case 1:
							contentService.ActiveDirectoryOrganizationalUnit = value;
							contentService.Update();
							goto IL_0C35;
						case 2:
						{
							SPAlternateUrl responseUrl = alternateUrls.GetResponseUrl(SPUrlZone.Default);
							SPAlternateUrl spalternateUrl = new SPAlternateUrl(responseUrl.Uri, responseUrl.UrlZone);
							alternateUrls.SetResponseUrl(spalternateUrl);
							alternateUrls.Update();
							goto IL_0C35;
						}
						case 3:
							app.ApplicationPool.Username = value;
							app.ApplicationPool.Update();
							goto IL_0C35;
						case 4:
						{
							SPAntivirusSettings spantivirusSettings = contentService.AntivirusSettings;
							spantivirusSettings.AllowDownload = SPBackwardCompatibilityPropertyMapper.atob(value);
							contentService.Update();
							goto IL_0C35;
						}
						case 5:
						{
							SPAntivirusSettings spantivirusSettings = contentService.AntivirusSettings;
							spantivirusSettings.CleaningEnabled = SPBackwardCompatibilityPropertyMapper.atob(value);
							contentService.Update();
							goto IL_0C35;
						}
						case 6:
						{
							SPAntivirusSettings spantivirusSettings = contentService.AntivirusSettings;
							spantivirusSettings.DownloadScanEnabled = SPBackwardCompatibilityPropertyMapper.atob(value);
							contentService.Update();
							goto IL_0C35;
						}
						case 7:
						{
							SPAntivirusSettings spantivirusSettings = contentService.AntivirusSettings;
							spantivirusSettings.NumberOfThreads = SPBackwardCompatibilityPropertyMapper.atoi(value);
							contentService.Update();
							goto IL_0C35;
						}
						case 8:
						{
							SPAntivirusSettings spantivirusSettings = contentService.AntivirusSettings;
							spantivirusSettings.Timeout = new TimeSpan(0, 0, SPBackwardCompatibilityPropertyMapper.atoi(value));
							contentService.Update();
							goto IL_0C35;
						}
						case 9:
						{
							SPAntivirusSettings spantivirusSettings = contentService.AntivirusSettings;
							spantivirusSettings.UploadScanEnabled = SPBackwardCompatibilityPropertyMapper.atob(value);
							contentService.Update();
							goto IL_0C35;
						}
						case 10:
						{
							SPAntivirusSettings spantivirusSettings = contentService.AntivirusSettings;
							spantivirusSettings.SetVendorId(SPBackwardCompatibilityPropertyMapper.atoi(value));
							contentService.Update();
							goto IL_0C35;
						}
						case 11:
						{
							SPAntivirusSettings spantivirusSettings = contentService.AntivirusSettings;
							spantivirusSettings.VendorUpdateCount = SPBackwardCompatibilityPropertyMapper.atoi(value);
							contentService.Update();
							goto IL_0C35;
						}
						case 12:
						{
							SPAntivirusSettings spantivirusSettings = contentService.AntivirusSettings;
							spantivirusSettings.SkipSearchCrawl = SPBackwardCompatibilityPropertyMapper.atob(value);
							contentService.Update();
							goto IL_0C35;
						}
						case 13:
							contentService.CreateActiveDirectoryAccounts = SPBackwardCompatibilityPropertyMapper.atob(value);
							contentService.Update();
							goto IL_0C35;
						case 14:
							contentService.CoauthoringMaxAuthors = SPBackwardCompatibilityPropertyMapper.atoi(value);
							contentService.Update();
							goto IL_0C35;
						case 15:
							contentService.CoauthoringVersionPeriod = SPBackwardCompatibilityPropertyMapper.atoi(value);
							contentService.Update();
							goto IL_0C35;
						case 16:
						{
							SPDataRetrievalProvider spdataRetrievalProvider = app.DataRetrievalProvider;
							spdataRetrievalProvider.Enabled = SPBackwardCompatibilityPropertyMapper.atob(value);
							app.Update();
							goto IL_0C35;
						}
						case 17:
						{
							string[] array = value.Split(new char[] { ';' });
							Collection<string> oleDbProviders = app.DataRetrievalProvider.OleDbProviders;
							oleDbProviders.Clear();
							foreach (string text3 in array)
							{
								oleDbProviders.Add(text3);
							}
							app.Update();
							goto IL_0C35;
						}
						case 18:
						{
							SPDataRetrievalProvider spdataRetrievalProvider = app.DataRetrievalProvider;
							spdataRetrievalProvider.MaximumResponseSize = SPBackwardCompatibilityPropertyMapper.atoi(value);
							app.Update();
							goto IL_0C35;
						}
						case 19:
						{
							SPDataRetrievalProvider spdataRetrievalProvider = app.DataRetrievalProvider;
							spdataRetrievalProvider.RequestTimeout = SPBackwardCompatibilityPropertyMapper.atoi(value);
							app.Update();
							goto IL_0C35;
						}
						case 20:
						{
							SPDataRetrievalProvider spdataRetrievalProvider = app.DataRetrievalProvider;
							spdataRetrievalProvider.UpdateAllowed = SPBackwardCompatibilityPropertyMapper.atob(value);
							app.Update();
							goto IL_0C35;
						}
						case 21:
						{
							SPDeveloperDashboardSettings developerDashboardSettings = SPBackwardCompatibilityPropertyMapper.GetContentService(app).DeveloperDashboardSettings;
							developerDashboardSettings.DisplayLevel = (SPDeveloperDashboardLevel)Enum.Parse(typeof(SPDeveloperDashboardLevel), value, true);
							developerDashboardSettings.Update();
							goto IL_0C35;
						}
						case 22:
							contentService.DisableCoauthoring = SPBackwardCompatibilityPropertyMapper.atob(value);
							contentService.Update();
							goto IL_0C35;
						case 23:
							if (!string.IsNullOrEmpty(value))
							{
								bool flag;
								app.Farm.PerformCentralAdministratorsGroupOperation(SPFarm.AdminGroupOperation.UpdateUsers, new string[] { value }, null, out flag);
								goto IL_0C35;
							}
							goto IL_0C35;
						case 24:
						{
							SPHtmlTransformSettings sphtmlTransformSettings = contentService.HtmlTransformSettings;
							sphtmlTransformSettings.ServerLocation = value;
							contentService.Update();
							goto IL_0C35;
						}
						case 25:
						{
							SPHtmlTransformSettings sphtmlTransformSettings = contentService.HtmlTransformSettings;
							sphtmlTransformSettings.MaximumCacheSize = SPBackwardCompatibilityPropertyMapper.atoi(value);
							contentService.Update();
							goto IL_0C35;
						}
						case 26:
						{
							SPHtmlTransformSettings sphtmlTransformSettings = contentService.HtmlTransformSettings;
							sphtmlTransformSettings.MaximumFileSize = SPBackwardCompatibilityPropertyMapper.atoi(value);
							contentService.Update();
							goto IL_0C35;
						}
						case 27:
						{
							SPHtmlTransformSettings sphtmlTransformSettings = contentService.HtmlTransformSettings;
							sphtmlTransformSettings.Enabled = SPBackwardCompatibilityPropertyMapper.atob(value);
							contentService.Update();
							goto IL_0C35;
						}
						case 28:
						{
							SPHtmlTransformSettings sphtmlTransformSettings = contentService.HtmlTransformSettings;
							sphtmlTransformSettings.Timeout = new TimeSpan(0, 0, SPBackwardCompatibilityPropertyMapper.atoi(value));
							contentService.Update();
							goto IL_0C35;
						}
						case 29:
						{
							SPIrmSettings spirmSettings = contentService.IrmSettings;
							spirmSettings.IrmRMSEnabled = SPBackwardCompatibilityPropertyMapper.atob(value);
							contentService.Update();
							goto IL_0C35;
						}
						case 30:
						{
							SPIrmSettings spirmSettings = contentService.IrmSettings;
							spirmSettings.IrmAddinsEnabled = SPBackwardCompatibilityPropertyMapper.atob(value);
							contentService.Update();
							goto IL_0C35;
						}
						case 31:
						{
							SPIrmSettings spirmSettings = contentService.IrmSettings;
							spirmSettings.IrmRMSUseAD = SPBackwardCompatibilityPropertyMapper.atob(value);
							contentService.Update();
							goto IL_0C35;
						}
						case 32:
						case 33:
						{
							SPIrmSettings spirmSettings = contentService.IrmSettings;
							spirmSettings.IrmRMSCertServer = value;
							contentService.Update();
							goto IL_0C35;
						}
						case 34:
							app.SendLoginCredentialsByEmail = SPBackwardCompatibilityPropertyMapper.atob(value);
							app.Update();
							goto IL_0C35;
						case 35:
						{
							string text4 = value.Trim();
							SPOutboundMailServiceInstance outboundMailServiceInstance = app.OutboundMailServiceInstance;
							if (text4.Length == 0)
							{
								app.OutboundMailServiceInstance = null;
							}
							else
							{
								SPServer spserver = new SPServer(text4);
								spserver = app.Farm.Servers.Ensure(spserver);
								SPOutboundMailServiceInstance spoutboundMailServiceInstance = new SPOutboundMailServiceInstance(string.Empty, spserver);
								spoutboundMailServiceInstance.Update(true);
								app.OutboundMailServiceInstance = spoutboundMailServiceInstance;
							}
							app.Update();
							goto IL_0C35;
						}
						case 36:
							timerService.InitialSweepSchedule = SPSchedule.FromString(value);
							timerService.Update();
							goto IL_0C35;
						case 37:
							timerService.LockRefreshSchedule = SPSchedule.FromString(value);
							timerService.Update();
							goto IL_0C35;
						case 38:
							timerService.LockTimeout = SPBackwardCompatibilityPropertyMapper.atoi(value);
							timerService.Update();
							goto IL_0C35;
						case 39:
							timerService.SweepSchedule = SPSchedule.FromString(value);
							timerService.Update();
							goto IL_0C35;
						case 40:
							contentService.LargeFileChunkSize = SPBackwardCompatibilityPropertyMapper.atoi(value);
							contentService.Update();
							goto IL_0C35;
						case 41:
							contentService.MaxTemplateDocumentSize = SPBackwardCompatibilityPropertyMapper.atoi(value);
							contentService.Update();
							goto IL_0C35;
						case 42:
							contentService.TokenTimeout = new TimeSpan(0, SPBackwardCompatibilityPropertyMapper.atoi(value), 0);
							contentService.Update();
							goto IL_0C35;
						case 43:
						{
							SPDatabaseService value2 = app.Farm.Services.GetValue<SPDatabaseService>();
							value2.ConnectionTimeout = SPBackwardCompatibilityPropertyMapper.atoi(value);
							value2.Update();
							goto IL_0C35;
						}
						case 44:
							contentService.WorkflowCPUThrottle = SPBackwardCompatibilityPropertyMapper.atoi(value);
							contentService.Update();
							goto IL_0C35;
						case 45:
							contentService.WorkflowTimerJobCPUThrottle = SPBackwardCompatibilityPropertyMapper.atoi(value);
							contentService.Update();
							goto IL_0C35;
						case 46:
							contentService.WorkflowEventDeliveryBatchSize = SPBackwardCompatibilityPropertyMapper.atoi(value);
							contentService.Update();
							goto IL_0C35;
						case 47:
							contentService.WorkflowEventDeliveryThrottle = SPBackwardCompatibilityPropertyMapper.atoi(value);
							contentService.Update();
							goto IL_0C35;
						case 48:
							contentService.WorkflowTimeoutMinutes = TimeSpan.FromMinutes((double)SPBackwardCompatibilityPropertyMapper.atoi(value));
							contentService.Update();
							goto IL_0C35;
						case 49:
							contentService.WorkItemEventDeliveryBatchSize = SPBackwardCompatibilityPropertyMapper.atoi(value);
							contentService.Update();
							goto IL_0C35;
						case 50:
							contentService.WorkItemEventDeliveryThrottle = SPBackwardCompatibilityPropertyMapper.atoi(value);
							contentService.Update();
							goto IL_0C35;
						case 51:
						{
							SPDatabaseService value3 = app.Farm.Services.GetValue<SPDatabaseService>();
							value3.CommandTimeout = SPBackwardCompatibilityPropertyMapper.atoi(value);
							value3.Update();
							goto IL_0C35;
						}
						case 52:
						{
							SPDataRetrievalProvider spdataRetrievalProvider = app.DataRetrievalProvider;
							spdataRetrievalProvider.DataSourceControlEnabled = SPBackwardCompatibilityPropertyMapper.atob(value);
							app.Update();
							goto IL_0C35;
						}
						case 53:
							contentService.VhresultEnabled = SPBackwardCompatibilityPropertyMapper.atob(value);
							contentService.Update();
							goto IL_0C35;
						case 54:
							contentService.RefCountTrackingEnabled = SPBackwardCompatibilityPropertyMapper.atob(value);
							contentService.Update();
							goto IL_0C35;
						case 55:
							contentService.RefCountCallStackTrackingEnabled = SPBackwardCompatibilityPropertyMapper.atob(value);
							contentService.Update();
							goto IL_0C35;
						case 56:
							contentService.RefCountTrackingAutoReleaseEnabled = SPBackwardCompatibilityPropertyMapper.atob(value);
							contentService.Update();
							goto IL_0C35;
						case 57:
							contentService.RefCountTrackingMaxCallStacks = SPBackwardCompatibilityPropertyMapper.atoi(value);
							contentService.Update();
							goto IL_0C35;
						case 58:
							contentService.LockOrderEnabled = SPBackwardCompatibilityPropertyMapper.atob(value);
							contentService.Update();
							goto IL_0C35;
						case 59:
						{
							SPDatabaseService value4 = app.Farm.Services.GetValue<SPDatabaseService>();
							value4.SqlTraceEnabled = SPBackwardCompatibilityPropertyMapper.atob(value);
							SPProcessIdentity processIdentity = app.Farm.TimerService.ProcessIdentity;
							using (IEnumerator<SPServiceInstance> enumerator = value4.Instances.GetEnumerator())
							{
								while (enumerator.MoveNext())
								{
									SPServiceInstance spserviceInstance = enumerator.Current;
									SPDatabaseServiceInstance spdatabaseServiceInstance = (SPDatabaseServiceInstance)spserviceInstance;
									spdatabaseServiceInstance.SetSqlTracePermission(processIdentity);
								}
								goto IL_0C35;
							}
							break;
						}
						case 60:
							break;
						default:
							goto IL_0C20;
						}
						contentService.DeclarativeWorkflowAutostartOnEmailEnabled = SPBackwardCompatibilityPropertyMapper.atob(value);
						contentService.Update();
						goto IL_0C35;
					}
				}
				IL_0C20:
				farm.Properties[key] = value;
				farm.Update();
				IL_0C35:;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(946108770U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Setting backwards compatible cluster property failed, key: {0} value: {1}. {2}", new object[] { key, value, ex.Message });
				throw;
			}
		}

		// Token: 0x06004B06 RID: 19206 RVA: 0x002491D8 File Offset: 0x002473D8
		private static string GetVirtualServerProperty(SPWebApplication app, string key)
		{
			string text = key.ToLowerInvariant();
			string text2;
			switch (text2 = text)
			{
			case "alerts-enabled":
				return SPBackwardCompatibilityPropertyMapper.btoa(app.AlertsEnabled);
			case "alerts-limited":
				return SPBackwardCompatibilityPropertyMapper.btoa(app.AlertsLimited);
			case "alerts-maximum":
				return SPBackwardCompatibilityPropertyMapper.itoa(app.AlertsMaximum);
			case "alerts-maximum-query-set":
				return SPBackwardCompatibilityPropertyMapper.itoa(app.AlertsMaximumQuerySet);
			case "alerts-flags":
				return SPBackwardCompatibilityPropertyMapper.ltoa(app.AlertFlags);
			case "alerts-event-batch-size":
				return SPBackwardCompatibilityPropertyMapper.itoa(app.AlertsEventBatchSize);
			case "change-log-expiration-enabled":
				return SPBackwardCompatibilityPropertyMapper.btoa(app.ChangeLogExpirationEnabled);
			case "change-log-retention-period":
				return SPBackwardCompatibilityPropertyMapper.itoa(app.ChangeLogRetentionPeriod.Days);
			case "event-log-retention-period":
				return SPBackwardCompatibilityPropertyMapper.itoa(app.EventLogRetentionPeriod.Days);
			case "eventhandlersenabled":
				return SPBackwardCompatibilityPropertyMapper.btoa(app.EventHandlersEnabled);
			case "data-retrieval-services-enabled":
				return SPBackwardCompatibilityPropertyMapper.btoa(app.DataRetrievalProvider.Enabled);
			case "data-retrieval-services-inherit":
				return SPBackwardCompatibilityPropertyMapper.btoa(app.InheritDataRetrievalSettings);
			case "data-retrieval-services-oledb-providers":
			{
				StringBuilder stringBuilder = new StringBuilder();
				foreach (string text3 in app.DataRetrievalProvider.OleDbProviders)
				{
					stringBuilder.Append(text3);
					stringBuilder.Append(';');
				}
				return stringBuilder.ToString();
			}
			case "data-retrieval-services-response-size":
				return SPBackwardCompatibilityPropertyMapper.itoa(app.DataRetrievalProvider.MaximumResponseSize);
			case "data-retrieval-services-timeout":
				return SPBackwardCompatibilityPropertyMapper.itoa(app.DataRetrievalProvider.RequestTimeout);
			case "data-retrieval-services-update":
				return SPBackwardCompatibilityPropertyMapper.btoa(app.DataRetrievalProvider.UpdateAllowed);
			case "days-to-show-new-icon":
				return SPBackwardCompatibilityPropertyMapper.itoa(app.DaysToShowNewIndicator);
			case "dead-site-auto-delete":
				return SPBackwardCompatibilityPropertyMapper.btoa(app.AutomaticallyDeleteUnusedSiteCollections);
			case "dead-site-notify-after":
				return SPBackwardCompatibilityPropertyMapper.itoa((int)app.UnusedSiteNotificationPeriod.TotalDays);
			case "dead-site-num-notifications":
				return SPBackwardCompatibilityPropertyMapper.itoa(app.UnusedSiteNotificationsBeforeDeletion);
			case "defaulttimezone":
				return SPBackwardCompatibilityPropertyMapper.itoa(app.DefaultTimeZone);
			case "defaultquotatemplate":
				return app.DefaultQuotaTemplate;
			case "delete-web-send-email":
				return SPBackwardCompatibilityPropertyMapper.btoa(app.SendUnusedSiteCollectionNotifications);
			case "disablecoauthoring":
				return SPBackwardCompatibilityPropertyMapper.btoa(app.DisableCoauthoring);
			case "forceseekenabled":
				return SPBackwardCompatibilityPropertyMapper.btoa(app.ForceseekEnabled);
			case "job-immediate-alerts":
				return SPBackwardCompatibilityPropertyMapper.GetTimerJobProperty(app, typeof(SPImmediateAlertsJobDefinition), text);
			case "job-usage-analysis":
				return SPBackwardCompatibilityPropertyMapper.GetTimerJobProperty(app, typeof(SPUsageAnalysisJobDefinition), text);
			case "job-dead-site-delete":
				return SPBackwardCompatibilityPropertyMapper.GetTimerJobProperty(app, typeof(SPDeadSiteDeleteJobDefinition), text);
			case "job-diskquota-warning":
				return SPBackwardCompatibilityPropertyMapper.GetTimerJobProperty(app, typeof(SPDiskQuotaWarningJobDefinition), text);
			case "max-file-post-size":
				return SPBackwardCompatibilityPropertyMapper.itoa(app.MaximumFileSize);
			case "peoplepicker-searchadcustomfilter":
				return app.PeoplePickerSettings.ActiveDirectoryCustomFilter;
			case "peoplepicker-searchadcustomquery":
				return app.PeoplePickerSettings.ActiveDirectoryCustomQuery;
			case "peoplepicker-onlysearchwithinsitecollection":
				return SPBackwardCompatibilityPropertyMapper.btoa(app.PeoplePickerSettings.OnlySearchWithinSiteCollection);
			case "peoplepicker-peopleeditoronlyresolvewithinsitecollection":
				return SPBackwardCompatibilityPropertyMapper.btoa(app.PeoplePickerSettings.PeopleEditorOnlyResolveWithinSiteCollection);
			case "peoplepicker-nowindowsaccountsfornonwindowsauthenticationmode":
				return SPBackwardCompatibilityPropertyMapper.btoa(app.PeoplePickerSettings.NoWindowsAccountsForNonWindowsAuthenticationMode);
			case "presenceenabled":
				return SPBackwardCompatibilityPropertyMapper.btoa(app.PresenceEnabled);
			case "recycle-bin-cleanup-enabled":
				return SPBackwardCompatibilityPropertyMapper.btoa(app.RecycleBinCleanupEnabled);
			case "recycle-bin-enabled":
				return SPBackwardCompatibilityPropertyMapper.btoa(app.RecycleBinEnabled);
			case "recycle-bin-retention-period":
				return SPBackwardCompatibilityPropertyMapper.itoa(app.RecycleBinRetentionPeriod);
			case "second-stage-recycle-bin-quota":
				return SPBackwardCompatibilityPropertyMapper.itoa(app.SecondStageRecycleBinQuota);
			case "securityvalidation-enabled":
				return SPBackwardCompatibilityPropertyMapper.btoa(app.FormDigestSettings.Enabled);
			case "securityvalidation-expire":
				return SPBackwardCompatibilityPropertyMapper.btoa(app.FormDigestSettings.Expires);
			case "securityvalidation-timeout":
				return SPBackwardCompatibilityPropertyMapper.itoa((int)app.FormDigestSettings.Timeout.TotalMinutes);
			case "send-ad-email":
				return SPBackwardCompatibilityPropertyMapper.btoa(app.SendLoginCredentialsByEmail);
			case "spallowglobalcatalog":
				return SPBackwardCompatibilityPropertyMapper.btoa(app.AllowAccessToWebPartCatalog);
			case "spallowp2p":
				return SPBackwardCompatibilityPropertyMapper.btoa(app.AllowPartToPartCommunication);
			case "ssc":
				return SPBackwardCompatibilityPropertyMapper.btoa(app.SelfServiceSiteCreationEnabled);
			case "ssc-contact":
				return SPBackwardCompatibilityPropertyMapper.btoa(app.RequireContactForSelfServiceSiteCreation);
			case "storage-metrics-processing-duration":
				return SPBackwardCompatibilityPropertyMapper.itoa(app.StorageMetricsProcessingDuration);
			case "defaultzoneoutgoingurl":
			{
				SPAlternateUrl spalternateUrl = app.AlternateUrls.GetResponseUrl(SPUrlZone.Default, false);
				return (spalternateUrl != null) ? spalternateUrl.IncomingUrl : null;
			}
			case "customzoneoutgoingurl":
			{
				SPAlternateUrl spalternateUrl = app.AlternateUrls.GetResponseUrl(SPUrlZone.Custom, false);
				return (spalternateUrl != null) ? spalternateUrl.IncomingUrl : null;
			}
			case "extranetzoneoutgoingurl":
			{
				SPAlternateUrl spalternateUrl = app.AlternateUrls.GetResponseUrl(SPUrlZone.Extranet, false);
				return (spalternateUrl != null) ? spalternateUrl.IncomingUrl : null;
			}
			case "intranetzoneoutgoingurl":
			{
				SPAlternateUrl spalternateUrl = app.AlternateUrls.GetResponseUrl(SPUrlZone.Intranet, false);
				return (spalternateUrl != null) ? spalternateUrl.IncomingUrl : null;
			}
			case "internetzoneoutgoingurl":
			{
				SPAlternateUrl spalternateUrl = app.AlternateUrls.GetResponseUrl(SPUrlZone.Internet, false);
				return (spalternateUrl != null) ? spalternateUrl.IncomingUrl : null;
			}
			case "query-maximumresult":
				return SPBackwardCompatibilityPropertyMapper.ltoa(app.MaxItemsPerThrottledOperation);
			case "clientcallablesettings-maxresourceperrequest":
				return SPBackwardCompatibilityPropertyMapper.itoa(app.ClientCallableSettings.MaxResourcesPerRequest);
			case "clientcallablesettings-maxobjectpaths":
				return SPBackwardCompatibilityPropertyMapper.itoa(app.ClientCallableSettings.MaxObjectPaths);
			case "clientcallablesettings-enablestacktrace":
				return SPBackwardCompatibilityPropertyMapper.btoa(app.ClientCallableSettings.EnableStackTrace);
			}
			return (string)app.Properties[key];
		}

		// Token: 0x06004B07 RID: 19207 RVA: 0x00249AE8 File Offset: 0x00247CE8
		private static void SetVirtualServerProperty(SPWebApplication app, string key, string value)
		{
			string text = key.ToLowerInvariant();
			SPAlternateUrlCollection alternateUrls = app.AlternateUrls;
			try
			{
				string text2;
				switch (text2 = text)
				{
				case "alerts-enabled":
					app.AlertsEnabled = SPBackwardCompatibilityPropertyMapper.atob(value);
					goto IL_0973;
				case "alerts-limited":
					app.AlertsLimited = SPBackwardCompatibilityPropertyMapper.atob(value);
					goto IL_0973;
				case "alerts-maximum":
					app.AlertsMaximum = SPBackwardCompatibilityPropertyMapper.atoi(value);
					goto IL_0973;
				case "alerts-maximum-query-set":
					app.AlertsMaximumQuerySet = SPBackwardCompatibilityPropertyMapper.atoi(value);
					goto IL_0973;
				case "alerts-flags":
					app.AlertFlags = SPBackwardCompatibilityPropertyMapper.atol(value);
					goto IL_0973;
				case "alerts-event-batch-size":
					app.AlertsEventBatchSize = SPBackwardCompatibilityPropertyMapper.atoi(value);
					goto IL_0973;
				case "eventhandlersenabled":
					app.EventHandlersEnabled = SPBackwardCompatibilityPropertyMapper.atob(value);
					goto IL_0973;
				case "change-log-expiration-enabled":
					app.ChangeLogExpirationEnabled = SPBackwardCompatibilityPropertyMapper.atob(value);
					goto IL_0973;
				case "change-log-retention-period":
					app.ChangeLogRetentionPeriod = new TimeSpan(SPBackwardCompatibilityPropertyMapper.atoi(value), 0, 0, 0);
					goto IL_0973;
				case "event-log-retention-period":
					app.EventLogRetentionPeriod = new TimeSpan(SPBackwardCompatibilityPropertyMapper.atoi(value), 0, 0, 0);
					goto IL_0973;
				case "data-retrieval-services-enabled":
					app.DataRetrievalProvider.Enabled = SPBackwardCompatibilityPropertyMapper.atob(value);
					goto IL_0973;
				case "data-retrieval-services-inherit":
					app.InheritDataRetrievalSettings = SPBackwardCompatibilityPropertyMapper.atob(value);
					goto IL_0973;
				case "data-retrieval-services-oledb-providers":
				{
					StringBuilder stringBuilder = new StringBuilder();
					foreach (string text3 in app.DataRetrievalProvider.OleDbProviders)
					{
						stringBuilder.Append(text3);
						stringBuilder.Append(';');
					}
					value = stringBuilder.ToString();
					goto IL_0973;
				}
				case "data-retrieval-services-response-size":
					app.DataRetrievalProvider.MaximumResponseSize = SPBackwardCompatibilityPropertyMapper.atoi(value);
					goto IL_0973;
				case "data-retrieval-services-timeout":
					app.DataRetrievalProvider.RequestTimeout = SPBackwardCompatibilityPropertyMapper.atoi(value);
					goto IL_0973;
				case "data-retrieval-services-update":
					app.DataRetrievalProvider.UpdateAllowed = SPBackwardCompatibilityPropertyMapper.atob(value);
					goto IL_0973;
				case "days-to-show-new-icon":
					app.DaysToShowNewIndicator = SPBackwardCompatibilityPropertyMapper.atoi(value);
					goto IL_0973;
				case "dead-site-auto-delete":
					app.AutomaticallyDeleteUnusedSiteCollections = SPBackwardCompatibilityPropertyMapper.atob(value);
					goto IL_0973;
				case "dead-site-notify-after":
					app.UnusedSiteNotificationPeriod = new TimeSpan(SPBackwardCompatibilityPropertyMapper.atoi(value), 0, 0, 0);
					goto IL_0973;
				case "dead-site-num-notifications":
					app.UnusedSiteNotificationsBeforeDeletion = SPBackwardCompatibilityPropertyMapper.atoi(value);
					goto IL_0973;
				case "defaulttimezone":
					app.DefaultTimeZone = SPBackwardCompatibilityPropertyMapper.atoi(value);
					goto IL_0973;
				case "defaultquotatemplate":
					app.DefaultQuotaTemplate = value;
					goto IL_0973;
				case "delete-web-send-email":
					app.SendUnusedSiteCollectionNotifications = SPBackwardCompatibilityPropertyMapper.atob(value);
					goto IL_0973;
				case "disablecoauthoring":
					app.DisableCoauthoring = SPBackwardCompatibilityPropertyMapper.atob(value);
					goto IL_0973;
				case "forceseekenabled":
					app.ForceseekEnabled = SPBackwardCompatibilityPropertyMapper.atob(value);
					goto IL_0973;
				case "job-immediate-alerts":
				{
					SPImmediateAlertsJobDefinition spimmediateAlertsJobDefinition = app.JobDefinitions.GetValue(typeof(SPImmediateAlertsJobDefinition), text) as SPImmediateAlertsJobDefinition;
					if (spimmediateAlertsJobDefinition == null)
					{
						spimmediateAlertsJobDefinition = new SPImmediateAlertsJobDefinition(text, app);
					}
					SPBackwardCompatibilityPropertyMapper.SetTimerJobProperty(spimmediateAlertsJobDefinition, value);
					goto IL_0973;
				}
				case "job-dead-site-delete":
				{
					SPDeadSiteDeleteJobDefinition spdeadSiteDeleteJobDefinition = app.JobDefinitions.GetValue(typeof(SPDeadSiteDeleteJobDefinition), text) as SPDeadSiteDeleteJobDefinition;
					if (spdeadSiteDeleteJobDefinition == null)
					{
						spdeadSiteDeleteJobDefinition = new SPDeadSiteDeleteJobDefinition(text, app);
					}
					SPBackwardCompatibilityPropertyMapper.SetTimerJobProperty(spdeadSiteDeleteJobDefinition, value);
					goto IL_0973;
				}
				case "job-diskquota-warning":
				{
					SPDiskQuotaWarningJobDefinition spdiskQuotaWarningJobDefinition = app.JobDefinitions.GetValue(typeof(SPDiskQuotaWarningJobDefinition), text) as SPDiskQuotaWarningJobDefinition;
					if (spdiskQuotaWarningJobDefinition == null)
					{
						spdiskQuotaWarningJobDefinition = new SPDiskQuotaWarningJobDefinition(text, app);
					}
					SPBackwardCompatibilityPropertyMapper.SetTimerJobProperty(spdiskQuotaWarningJobDefinition, value);
					goto IL_0973;
				}
				case "max-file-post-size":
					app.MaximumFileSize = SPBackwardCompatibilityPropertyMapper.atoi(value);
					goto IL_0973;
				case "peoplepicker-searchadcustomfilter":
					app.PeoplePickerSettings.ActiveDirectoryCustomFilter = value;
					goto IL_0973;
				case "peoplepicker-searchadcustomquery":
					app.PeoplePickerSettings.ActiveDirectoryCustomQuery = value;
					goto IL_0973;
				case "peoplepicker-onlysearchwithinsitecollection":
					app.PeoplePickerSettings.OnlySearchWithinSiteCollection = SPBackwardCompatibilityPropertyMapper.atob(value);
					goto IL_0973;
				case "peoplepicker-peopleeditoronlyresolvewithinsitecollection":
					app.PeoplePickerSettings.PeopleEditorOnlyResolveWithinSiteCollection = SPBackwardCompatibilityPropertyMapper.atob(value);
					goto IL_0973;
				case "peoplepicker-nowindowsaccountsfornonwindowsauthenticationmode":
					app.PeoplePickerSettings.NoWindowsAccountsForNonWindowsAuthenticationMode = SPBackwardCompatibilityPropertyMapper.atob(value);
					goto IL_0973;
				case "presenceenabled":
					app.PresenceEnabled = SPBackwardCompatibilityPropertyMapper.atob(value);
					goto IL_0973;
				case "recycle-bin-cleanup-enabled":
					app.RecycleBinCleanupEnabled = SPBackwardCompatibilityPropertyMapper.atob(value);
					goto IL_0973;
				case "recycle-bin-enabled":
					app.RecycleBinEnabled = SPBackwardCompatibilityPropertyMapper.atob(value);
					goto IL_0973;
				case "recycle-bin-retention-period":
					app.RecycleBinRetentionPeriod = SPBackwardCompatibilityPropertyMapper.atoi(value);
					goto IL_0973;
				case "second-stage-recycle-bin-quota":
					app.SecondStageRecycleBinQuota = SPBackwardCompatibilityPropertyMapper.atoi(value);
					goto IL_0973;
				case "securityvalidation-enabled":
					app.FormDigestSettings.Enabled = SPBackwardCompatibilityPropertyMapper.atob(value);
					goto IL_0973;
				case "securityvalidation-expire":
					app.FormDigestSettings.Expires = SPBackwardCompatibilityPropertyMapper.atob(value);
					goto IL_0973;
				case "securityvalidation-timeout":
					app.FormDigestSettings.Timeout = new TimeSpan(0, SPBackwardCompatibilityPropertyMapper.atoi(value), 0);
					goto IL_0973;
				case "send-ad-email":
					app.SendLoginCredentialsByEmail = SPBackwardCompatibilityPropertyMapper.atob(value);
					goto IL_0973;
				case "spallowglobalcatalog":
					app.AllowAccessToWebPartCatalog = SPBackwardCompatibilityPropertyMapper.atob(value);
					goto IL_0973;
				case "spallowp2p":
					app.AllowPartToPartCommunication = SPBackwardCompatibilityPropertyMapper.atob(value);
					goto IL_0973;
				case "ssc":
					app.SelfServiceSiteCreationEnabled = SPBackwardCompatibilityPropertyMapper.atob(value);
					goto IL_0973;
				case "ssc-contact":
					app.RequireContactForSelfServiceSiteCreation = SPBackwardCompatibilityPropertyMapper.atob(value);
					goto IL_0973;
				case "storage-metrics-processing-duration":
					app.StorageMetricsProcessingDuration = SPBackwardCompatibilityPropertyMapper.atoi(value);
					goto IL_0973;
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
					goto IL_0973;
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
					goto IL_0973;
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
					goto IL_0973;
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
					goto IL_0973;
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
					goto IL_0973;
				case "query-maximumresult":
					app.MaxItemsPerThrottledOperation = SPBackwardCompatibilityPropertyMapper.atol(value);
					goto IL_0973;
				case "clientcallablesettings-maxresourceperrequest":
					app.ClientCallableSettings.MaxResourcesPerRequest = SPBackwardCompatibilityPropertyMapper.atoi(value);
					goto IL_0973;
				case "clientcallablesettings-maxobjectpaths":
					app.ClientCallableSettings.MaxObjectPaths = SPBackwardCompatibilityPropertyMapper.atoi(value);
					goto IL_0973;
				case "clientcallablesettings-enablestacktrace":
					app.ClientCallableSettings.EnableStackTrace = SPBackwardCompatibilityPropertyMapper.atob(value);
					goto IL_0973;
				}
				app.Properties[key] = value;
				IL_0973:;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(946108771U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Setting backwards compatible virtual server property failed, vs: {0} key: {1} value: {2}. {3}", new object[]
				{
					app.ToString(),
					key,
					value,
					ex.Message
				});
				throw;
			}
		}

		// Token: 0x06004B08 RID: 19208 RVA: 0x0024A4E4 File Offset: 0x002486E4
		private static string GetTimerJobProperty(SPWebApplication app, Type typ, string name)
		{
			SPJobDefinition spjobDefinition = (SPJobDefinition)app.JobDefinitions.GetValue(typ, name);
			if (spjobDefinition == null)
			{
				return null;
			}
			if (!spjobDefinition.IsDisabled)
			{
				return spjobDefinition.Schedule.ToString();
			}
			return "off";
		}

		// Token: 0x06004B09 RID: 19209 RVA: 0x0024A528 File Offset: 0x00248728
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

		// Token: 0x06004B0A RID: 19210 RVA: 0x0024A553 File Offset: 0x00248753
		private static string btoa(bool value)
		{
			if (!value)
			{
				return "no";
			}
			return "yes";
		}

		// Token: 0x06004B0B RID: 19211 RVA: 0x0024A564 File Offset: 0x00248764
		private static bool atob(string value)
		{
			return SPUtilityInternal.StsCompareStrings(value, "yes") || SPUtilityInternal.StsCompareStrings(value, "true") || SPUtilityInternal.StsCompareStrings(value, "1") || ((SPUtilityInternal.StsCompareStrings(value, "no") || SPUtilityInternal.StsCompareStrings(value, "false") || SPUtilityInternal.StsCompareStrings(value, "0")) && false);
		}

		// Token: 0x06004B0C RID: 19212 RVA: 0x0024A5C4 File Offset: 0x002487C4
		private static string itoa(int value)
		{
			return value.ToString(NumberFormatInfo.InvariantInfo);
		}

		// Token: 0x06004B0D RID: 19213 RVA: 0x0024A5D2 File Offset: 0x002487D2
		private static int atoi(string value)
		{
			return int.Parse(value, NumberFormatInfo.InvariantInfo);
		}

		// Token: 0x06004B0E RID: 19214 RVA: 0x0024A5DF File Offset: 0x002487DF
		private static string ltoa(uint value)
		{
			return value.ToString(NumberFormatInfo.InvariantInfo);
		}

		// Token: 0x06004B0F RID: 19215 RVA: 0x0024A5ED File Offset: 0x002487ED
		private static uint atol(string value)
		{
			return uint.Parse(value, NumberFormatInfo.InvariantInfo);
		}

		// Token: 0x06004B10 RID: 19216 RVA: 0x0024A5FA File Offset: 0x002487FA
		private static SPWebService GetContentService(SPPersistedObject obj)
		{
			return obj.Farm.Services.GetValue<SPWebService>();
		}

		// Token: 0x06004B11 RID: 19217 RVA: 0x0024A60C File Offset: 0x0024880C
		private static SPTimerService GetTimerService(SPPersistedObject obj)
		{
			return obj.Farm.TimerService;
		}

		// Token: 0x04002E73 RID: 11891
		private static string[] s_ClusterProperties = new string[]
		{
			"adaccountdomain", "adaccountou", "adminport", "adminportidentity", "adminportusesssl", "avallowdownload", "avcleaningenabled", "avdownloadscanenabled", "avnumberofthreads", "avskipsearchcrawl",
			"avtimeout", "avuploadscanenabled", "avvendorid", "avvendorupdatecount", "createadaccounts", "coauthoringmaxauthors", "coauthoringversionperiod", "developer-dashboard", "disablecoauthoring", "data-retrieval-services-enabled",
			"data-retrieval-services-oledb-providers", "data-retrieval-services-response-size", "data-retrieval-services-timeout", "data-retrieval-services-update", "fulltextsearchenabled", "globaladmingroup", "htmltranslbpath", "htmltransmaxcachesize", "htmltransmaxsize", "htmltranson",
			"htmltranstimeout", "irmrmsenabled", "irmaddinsenabled", "irmrmsusead", "irmrmscertserver", "oldglobaladmingroup", "send-ad-email", "smtp-server", "timer-initial-sweep-interval", "timer-lock-refresh-interval",
			"timer-lock-timeout", "timer-sweep-interval", "large-file-chunk-size", "token-timeout", "database-connection-timeout", "workflow-cpu-throttle", "workflow-timerjob-cpu-throttle", "workflow-eventdelivery-batchsize", "workflow-eventdelivery-throttle", "workflow-eventdelivery-timeout",
			"workitem-eventdelivery-batchsize", "workitem-eventdelivery-throttle", "data-source-controls-enabled", "vhresultenabled", "refcounttrackingenabled", "refcountcallstacktrackingenabled", "refcounttrackingautoreleaseenabled", "refcounttrackingmaxcallstacks", "lockorderenabled", "sqltraceenabled",
			"declarativeworkflowautostartonemailenabled"
		};

		// Token: 0x04002E74 RID: 11892
		private static string[] s_VirtualServerProperties = new string[]
		{
			"alerts-enabled", "alerts-limited", "alerts-maximum", "eventhandlersenabled", "data-retrieval-services-enabled", "data-retrieval-services-inherit", "data-retrieval-services-oledb-providers", "data-retrieval-services-response-size", "data-retrieval-services-timeout", "data-retrieval-services-update",
			"days-to-show-new-icon", "dead-site-auto-delete", "dead-site-notify-after", "dead-site-num-notifications", "defaulttimezone", "defaultquotatemplate", "delete-web-send-email", "disablecoauthoring", "forceseekenabled", "job-immediate-alerts",
			"job-usage-analysis", "job-dead-site-delete", "job-diskquota-warning", "job-email-enabled-lists", "max-file-post-size", "peoplepicker-searchadcustomquery", "peoplepicker-searchadcustomfilter", "peoplepicker-onlysearchwithinsitecollection", "peoplepicker-nowindowsaccountsfornonwindowsauthenticationmode", "presenceenabled",
			"recycle-bin-cleanup-enabled", "recycle-bin-enabled", "recycle-bin-retention-period", "second-stage-recycle-bin-quota", "securityvalidation-enabled", "securityvalidation-expire", "securityvalidation-timeout", "send-ad-email", "spallowglobalcatalog", "spallowp2p",
			"ssc", "ssc-contact", "storage-metrics-processing-duration", "defaultzoneoutgoingurl", "customzoneoutgoingurl", "extranetzoneoutgoingurl", "intranetzoneoutgoingurl", "internetzoneoutgoingurl", "data-source-controls-enabled", "query-maximumresult",
			"clientcallablesettings-maxresourceperrequest", "clientcallablesettings-maxobjectpaths", "clientcallablesettings-enablestacktrace", "change-log-expiration-enabled", "change-log-retention-period", "event-log-retention-period"
		};
	}
}
