using System;
using System.Globalization;
using System.Reflection;
using System.Threading;
using Microsoft.SharePoint.Administration.AppDeployment;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Packaging;
using Microsoft.SharePoint.Packaging.RemoteWebHost.Client;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal class SPDeploymentCapabilityChecker
{
	private static bool webDeployDllAvailable = false;

	private static bool webDeoployDllStatusChecked = false;

	private static object webDeployDllStatusCheckLock = new object();

	internal static SPCapability GetRemoteWebHostCapability(SPWeb hostWeb)
	{
		if (hostWeb == null)
		{
			throw new ArgumentNullException("hostWeb");
		}
		string name = SPResource.GetString(CultureInfo.CurrentUICulture, "RemoteWebHostCapabilityName");
		string text = SPResource.GetString(CultureInfo.CurrentUICulture, "RemoteWebHostCapabilityMessage");
		CultureInfo currentUICulture = CultureInfo.CurrentUICulture;
		try
		{
			Thread.CurrentThread.CurrentUICulture = CultureInfo.InvariantCulture;
			using (new SPMonitoredScope("SPDeploymentCapabilityChecker: GetRemoteWebHostCapability"))
			{
				SPCapabilityStatus remoteWebHostStatus = GetRemoteWebHostStatus(hostWeb);
				string message = text;
				return new SPCapability("RemoteWebHost", name, null, remoteWebHostStatus, SPCapabilityType.AutoProvisioning, message);
			}
		}
		finally
		{
			Thread.CurrentThread.CurrentUICulture = currentUICulture;
		}
	}

	internal static SPCapability GetDatabaseCapability(SPWeb hostWeb)
	{
		if (hostWeb == null)
		{
			throw new ArgumentNullException("hostWeb");
		}
		string name = SPResource.GetString(CultureInfo.CurrentUICulture, "DatabaseCapabilityName");
		string text = SPResource.GetString(CultureInfo.CurrentUICulture, "DatabaseCapabilityMessage");
		CultureInfo currentUICulture = CultureInfo.CurrentUICulture;
		try
		{
			Thread.CurrentThread.CurrentUICulture = CultureInfo.InvariantCulture;
			using (new SPMonitoredScope("SPDeploymentCapabilityChecker: GetDatabaseCapability"))
			{
				SPCapabilityStatus databaseStatus = GetDatabaseStatus(hostWeb);
				string message = text;
				return new SPCapability("Database", name, null, databaseStatus, SPCapabilityType.AutoProvisioning, message);
			}
		}
		finally
		{
			Thread.CurrentThread.CurrentUICulture = currentUICulture;
		}
	}

	private static SPCapabilityStatus GetRemoteWebHostStatus(SPWeb hostWeb)
	{
		SPCapabilityStatus sPCapabilityStatus = SPCapabilityStatus.Enabled;
		using (new SPMonitoredScope("SPDeploymentCapabilityChecker: GetRemoteWebHostStatus: RemoteWebSiteAccountCheck"))
		{
			bool? flag = RemoteWebSiteEnabledStatusCache.Value.IsRemoteWebSiteEnabledForWeb(hostWeb);
			if (!flag.HasValue)
			{
				sPCapabilityStatus = SPCapabilityStatus.Unavailable;
			}
			else if (flag == false)
			{
				sPCapabilityStatus = SPCapabilityStatus.Disabled;
			}
		}
		if (!IsFarmAutoDeploymentEnabled())
		{
			ULS.SendTraceTag(1979591u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "SPDeploymentCapabilityChecker: GetRemoteWebHostStatus: Check #2 failed - IsFarmAutoDeploymentEnabled returned false, setting status to Unavailable.");
			sPCapabilityStatus = SPCapabilityStatus.Unavailable;
		}
		if (!SPAppDeploymentUtility.ArePreviewFeaturesEnabled(hostWeb.Site))
		{
			ULS.SendTraceTag(2429326u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "SPDeploymentCapabilityChecker: GetRemoteWebHostStatus: Check #3 failed - ArePreviewFeaturesEnabled return false. Setting status to disabled.");
			sPCapabilityStatus = SPCapabilityStatus.Disabled;
		}
		if (!IsWebDeployDllAvailable())
		{
			ULS.SendTraceTag(1979592u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "SPDeploymentCapabilityChecker: GetRemoteWebHostStatus: Check #4 failed - IsWebDeployDllAvailable returned false, setting status to Unavailable.");
			sPCapabilityStatus = SPCapabilityStatus.Unavailable;
		}
		ULS.SendTraceTag(1979593u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "SPDeploymentCapabilityChecker: GetRemoteWebHostStatus: remoteWebHostStatus is {0}.", sPCapabilityStatus);
		return sPCapabilityStatus;
	}

	private static SPCapabilityStatus GetDatabaseStatus(SPWeb hostWeb)
	{
		using (new SPMonitoredScope("SPDeploymentCapabilityChecker: GetDatabaseStatus"))
		{
			SPCapabilityStatus sPCapabilityStatus = SPCapabilityStatus.Enabled;
			using (new SPMonitoredScope("SPDeploymentCapabilityChecker: GetDatabaseStatus: Check IDatabaseProvider"))
			{
				try
				{
					DatabaseProviderFactory.Create(null);
				}
				catch (SPException ex)
				{
					ULS.SendTraceTag(1979595u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "SPDeploymentCapabilityChecker: GetDatabaseStatus: Check #1 failed - exception caught trying to load databaseprovider. Status will be set to unavailable. {0}", ex.ToString());
					sPCapabilityStatus = SPCapabilityStatus.Unavailable;
				}
			}
			if (!IsFarmAutoDeploymentEnabled())
			{
				ULS.SendTraceTag(1979596u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "SPDeploymentCapabilityChecker: GetDatabaseStatus: Check #2 failed - IsFarmAutoDeploymentEnabled returned false, setting status to Unavailable.");
				sPCapabilityStatus = SPCapabilityStatus.Unavailable;
			}
			if (!SPAppDeploymentUtility.IsDatabaseProviderEnabled(hostWeb.Site))
			{
				ULS.SendTraceTag(2429328u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "SPDeploymentCapabilityChecker: GetDatabaseStatus: Check #3 failed - ArePreviewFeaturesEnabled return false. Setting status to disabled.");
				sPCapabilityStatus = SPCapabilityStatus.Disabled;
			}
			if (!DatabaseProviderSettings.IsNewAppEnabled(hostWeb.Site.SiteSubscription))
			{
				ULS.SendTraceTag(23073608u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "SPDeploymentCapabilityChecker: GetDatabaseStatus: Check #4 failed - DatabaseProviderSettings.IsNewAppEnabled return false. Setting status to disabled.");
				sPCapabilityStatus = SPCapabilityStatus.Disabled;
			}
			ULS.SendTraceTag(1979597u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "SPDeploymentCapabilityChecker: GetDatabaseStatus: database status is {0}.", sPCapabilityStatus);
			return sPCapabilityStatus;
		}
	}

	private static bool IsWebDeployDllAvailable()
	{
		using (new SPMonitoredScope("SPDeploymentCapabilityChecker: IsWebDeployDllAvailable"))
		{
			if (!webDeoployDllStatusChecked)
			{
				lock (webDeployDllStatusCheckLock)
				{
					if (!webDeoployDllStatusChecked)
					{
						try
						{
							Assembly assembly = Assembly.Load(WebDeploymentWrapper.WebDeployFullAssemblyName);
							ULS.SendTraceTag(1979598u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Verbose, "SPDeploymentCapabilityChecker: IsWebDeployDllAvailable: successfully loaded assembly '{0}'.", assembly.FullName);
							webDeployDllAvailable = true;
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(1979599u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "SPDeploymentCapabilityChecker: IsWebDeployDllAvailable: exception caught when trying to load webdeploy assembly. webDeployDllAvailable will be set to false. {0}", ex.ToString());
							webDeployDllAvailable = false;
						}
						webDeoployDllStatusChecked = true;
					}
				}
			}
			ULS.SendTraceTag(1979600u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Verbose, "SPDeploymentCapabilityChecker: IsWebDeployDllAvailable: returning webDeployDllAvailable='{0}'.", webDeployDllAvailable);
			return webDeployDllAvailable;
		}
	}

	private static bool IsFarmAutoDeploymentEnabled()
	{
		using (new SPMonitoredScope("SPDeploymentCapabilityChecker:IsFarmAutoDeploymentEnabled"))
		{
			bool flag = false;
			SPAppScaleProfilePersistedObject sPAppScaleProfilePersistedObject = SPAppScaleProfilePersistedObject.Get();
			if (sPAppScaleProfilePersistedObject != null)
			{
				ULS.SendTraceTag(1979601u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Verbose, "SPDeploymentCapabilityChecker: IsFarmAutoDeploymentEnabled: scaleProfile exists with IsEnabled '{0}'.", sPAppScaleProfilePersistedObject.IsEnabled);
				return sPAppScaleProfilePersistedObject.IsEnabled;
			}
			ULS.SendTraceTag(1979602u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "SPDeploymentCapabilityChecker: IsFarmAutoDeploymentEnabled: no scaleProfile exists. IsFarmAutoDeploymentEnabled will return the default value of true.");
			return true;
		}
	}
}
