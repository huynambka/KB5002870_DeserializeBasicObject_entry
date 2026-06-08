using System;
using System.Globalization;
using System.Reflection;
using System.Threading;
using Microsoft.SharePoint.Administration.AppDeployment;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Packaging;
using Microsoft.SharePoint.Packaging.RemoteWebHost.Client;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02001D04 RID: 7428
	internal class SPDeploymentCapabilityChecker
	{
		// Token: 0x060125DF RID: 75231 RVA: 0x0070C694 File Offset: 0x0070A894
		internal static SPCapability GetRemoteWebHostCapability(SPWeb hostWeb)
		{
			if (hostWeb == null)
			{
				throw new ArgumentNullException("hostWeb");
			}
			string @string = SPResource.GetString(CultureInfo.CurrentUICulture, "RemoteWebHostCapabilityName", new object[0]);
			string string2 = SPResource.GetString(CultureInfo.CurrentUICulture, "RemoteWebHostCapabilityMessage", new object[0]);
			CultureInfo currentUICulture = CultureInfo.CurrentUICulture;
			SPCapability spcapability;
			try
			{
				Thread.CurrentThread.CurrentUICulture = CultureInfo.InvariantCulture;
				using (new SPMonitoredScope("SPDeploymentCapabilityChecker: GetRemoteWebHostCapability"))
				{
					SPCapabilityStatus remoteWebHostStatus = SPDeploymentCapabilityChecker.GetRemoteWebHostStatus(hostWeb);
					string text = "RemoteWebHost";
					string text2 = @string;
					string text3 = string2;
					spcapability = new SPCapability(text, text2, null, remoteWebHostStatus, SPCapabilityType.AutoProvisioning, text3);
				}
			}
			finally
			{
				Thread.CurrentThread.CurrentUICulture = currentUICulture;
			}
			return spcapability;
		}

		// Token: 0x060125E0 RID: 75232 RVA: 0x0070C750 File Offset: 0x0070A950
		internal static SPCapability GetDatabaseCapability(SPWeb hostWeb)
		{
			if (hostWeb == null)
			{
				throw new ArgumentNullException("hostWeb");
			}
			string @string = SPResource.GetString(CultureInfo.CurrentUICulture, "DatabaseCapabilityName", new object[0]);
			string string2 = SPResource.GetString(CultureInfo.CurrentUICulture, "DatabaseCapabilityMessage", new object[0]);
			CultureInfo currentUICulture = CultureInfo.CurrentUICulture;
			SPCapability spcapability;
			try
			{
				Thread.CurrentThread.CurrentUICulture = CultureInfo.InvariantCulture;
				using (new SPMonitoredScope("SPDeploymentCapabilityChecker: GetDatabaseCapability"))
				{
					SPCapabilityStatus databaseStatus = SPDeploymentCapabilityChecker.GetDatabaseStatus(hostWeb);
					string text = "Database";
					string text2 = @string;
					Version version = null;
					string text3 = string2;
					spcapability = new SPCapability(text, text2, version, databaseStatus, SPCapabilityType.AutoProvisioning, text3);
				}
			}
			finally
			{
				Thread.CurrentThread.CurrentUICulture = currentUICulture;
			}
			return spcapability;
		}

		// Token: 0x060125E1 RID: 75233 RVA: 0x0070C80C File Offset: 0x0070AA0C
		private static SPCapabilityStatus GetRemoteWebHostStatus(SPWeb hostWeb)
		{
			SPCapabilityStatus spcapabilityStatus = SPCapabilityStatus.Enabled;
			using (new SPMonitoredScope("SPDeploymentCapabilityChecker: GetRemoteWebHostStatus: RemoteWebSiteAccountCheck"))
			{
				bool? flag = RemoteWebSiteEnabledStatusCache.Value.IsRemoteWebSiteEnabledForWeb(hostWeb);
				if (flag == null)
				{
					spcapabilityStatus = SPCapabilityStatus.Unavailable;
				}
				else if (flag == false)
				{
					spcapabilityStatus = SPCapabilityStatus.Disabled;
				}
			}
			if (!SPDeploymentCapabilityChecker.IsFarmAutoDeploymentEnabled())
			{
				ULS.SendTraceTag(1979591U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "SPDeploymentCapabilityChecker: GetRemoteWebHostStatus: Check #2 failed - IsFarmAutoDeploymentEnabled returned false, setting status to Unavailable.");
				spcapabilityStatus = SPCapabilityStatus.Unavailable;
			}
			if (!SPAppDeploymentUtility.ArePreviewFeaturesEnabled(hostWeb.Site))
			{
				ULS.SendTraceTag(2429326U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "SPDeploymentCapabilityChecker: GetRemoteWebHostStatus: Check #3 failed - ArePreviewFeaturesEnabled return false. Setting status to disabled.");
				spcapabilityStatus = SPCapabilityStatus.Disabled;
			}
			if (!SPDeploymentCapabilityChecker.IsWebDeployDllAvailable())
			{
				ULS.SendTraceTag(1979592U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "SPDeploymentCapabilityChecker: GetRemoteWebHostStatus: Check #4 failed - IsWebDeployDllAvailable returned false, setting status to Unavailable.");
				spcapabilityStatus = SPCapabilityStatus.Unavailable;
			}
			ULS.SendTraceTag(1979593U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "SPDeploymentCapabilityChecker: GetRemoteWebHostStatus: remoteWebHostStatus is {0}.", new object[] { spcapabilityStatus });
			return spcapabilityStatus;
		}

		// Token: 0x060125E2 RID: 75234 RVA: 0x0070C904 File Offset: 0x0070AB04
		private static SPCapabilityStatus GetDatabaseStatus(SPWeb hostWeb)
		{
			SPCapabilityStatus spcapabilityStatus2;
			using (new SPMonitoredScope("SPDeploymentCapabilityChecker: GetDatabaseStatus"))
			{
				SPCapabilityStatus spcapabilityStatus = SPCapabilityStatus.Enabled;
				using (new SPMonitoredScope("SPDeploymentCapabilityChecker: GetDatabaseStatus: Check IDatabaseProvider"))
				{
					try
					{
						DatabaseProviderFactory.Create(null);
					}
					catch (SPException ex)
					{
						ULS.SendTraceTag(1979595U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "SPDeploymentCapabilityChecker: GetDatabaseStatus: Check #1 failed - exception caught trying to load databaseprovider. Status will be set to unavailable. {0}", new object[] { ex.ToString() });
						spcapabilityStatus = SPCapabilityStatus.Unavailable;
					}
				}
				if (!SPDeploymentCapabilityChecker.IsFarmAutoDeploymentEnabled())
				{
					ULS.SendTraceTag(1979596U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "SPDeploymentCapabilityChecker: GetDatabaseStatus: Check #2 failed - IsFarmAutoDeploymentEnabled returned false, setting status to Unavailable.");
					spcapabilityStatus = SPCapabilityStatus.Unavailable;
				}
				if (!SPAppDeploymentUtility.IsDatabaseProviderEnabled(hostWeb.Site))
				{
					ULS.SendTraceTag(2429328U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "SPDeploymentCapabilityChecker: GetDatabaseStatus: Check #3 failed - ArePreviewFeaturesEnabled return false. Setting status to disabled.");
					spcapabilityStatus = SPCapabilityStatus.Disabled;
				}
				if (!DatabaseProviderSettings.IsNewAppEnabled(hostWeb.Site.SiteSubscription))
				{
					ULS.SendTraceTag(23073608U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "SPDeploymentCapabilityChecker: GetDatabaseStatus: Check #4 failed - DatabaseProviderSettings.IsNewAppEnabled return false. Setting status to disabled.");
					spcapabilityStatus = SPCapabilityStatus.Disabled;
				}
				ULS.SendTraceTag(1979597U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "SPDeploymentCapabilityChecker: GetDatabaseStatus: database status is {0}.", new object[] { spcapabilityStatus });
				spcapabilityStatus2 = spcapabilityStatus;
			}
			return spcapabilityStatus2;
		}

		// Token: 0x060125E3 RID: 75235 RVA: 0x0070CA40 File Offset: 0x0070AC40
		private static bool IsWebDeployDllAvailable()
		{
			bool flag2;
			using (new SPMonitoredScope("SPDeploymentCapabilityChecker: IsWebDeployDllAvailable"))
			{
				if (!SPDeploymentCapabilityChecker.webDeoployDllStatusChecked)
				{
					lock (SPDeploymentCapabilityChecker.webDeployDllStatusCheckLock)
					{
						if (!SPDeploymentCapabilityChecker.webDeoployDllStatusChecked)
						{
							try
							{
								Assembly assembly = Assembly.Load(WebDeploymentWrapper.WebDeployFullAssemblyName);
								ULS.SendTraceTag(1979598U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Verbose, "SPDeploymentCapabilityChecker: IsWebDeployDllAvailable: successfully loaded assembly '{0}'.", new object[] { assembly.FullName });
								SPDeploymentCapabilityChecker.webDeployDllAvailable = true;
							}
							catch (Exception ex)
							{
								ULS.SendTraceTag(1979599U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "SPDeploymentCapabilityChecker: IsWebDeployDllAvailable: exception caught when trying to load webdeploy assembly. webDeployDllAvailable will be set to false. {0}", new object[] { ex.ToString() });
								SPDeploymentCapabilityChecker.webDeployDllAvailable = false;
							}
							SPDeploymentCapabilityChecker.webDeoployDllStatusChecked = true;
						}
					}
				}
				ULS.SendTraceTag(1979600U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Verbose, "SPDeploymentCapabilityChecker: IsWebDeployDllAvailable: returning webDeployDllAvailable='{0}'.", new object[] { SPDeploymentCapabilityChecker.webDeployDllAvailable });
				flag2 = SPDeploymentCapabilityChecker.webDeployDllAvailable;
			}
			return flag2;
		}

		// Token: 0x060125E4 RID: 75236 RVA: 0x0070CB6C File Offset: 0x0070AD6C
		private static bool IsFarmAutoDeploymentEnabled()
		{
			bool flag2;
			using (new SPMonitoredScope("SPDeploymentCapabilityChecker:IsFarmAutoDeploymentEnabled"))
			{
				SPAppScaleProfilePersistedObject spappScaleProfilePersistedObject = SPAppScaleProfilePersistedObject.Get();
				bool flag;
				if (spappScaleProfilePersistedObject != null)
				{
					ULS.SendTraceTag(1979601U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Verbose, "SPDeploymentCapabilityChecker: IsFarmAutoDeploymentEnabled: scaleProfile exists with IsEnabled '{0}'.", new object[] { spappScaleProfilePersistedObject.IsEnabled });
					flag = spappScaleProfilePersistedObject.IsEnabled;
				}
				else
				{
					ULS.SendTraceTag(1979602U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "SPDeploymentCapabilityChecker: IsFarmAutoDeploymentEnabled: no scaleProfile exists. IsFarmAutoDeploymentEnabled will return the default value of true.");
					flag = true;
				}
				flag2 = flag;
			}
			return flag2;
		}

		// Token: 0x0400C1B3 RID: 49587
		private static bool webDeployDllAvailable = false;

		// Token: 0x0400C1B4 RID: 49588
		private static bool webDeoployDllStatusChecked = false;

		// Token: 0x0400C1B5 RID: 49589
		private static object webDeployDllStatusCheckLock = new object();
	}
}
