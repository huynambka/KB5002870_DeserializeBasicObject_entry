using System;
using System.Collections.Generic;
using System.Threading;
using System.Web.Hosting;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;

namespace Microsoft.Office.SecureStoreService.Server;

public class SecureStoreServicePreload : IProcessHostPreloadClient
{
	internal enum PreloadSecureStoreOperationType
	{
		PreloadPartitioned,
		PreloadUnpartitioned
	}

	internal const int MaxRetryCount = 3;

	internal const int WaitBetweenRetriesInMilliseconds = 3000;

	public void Preload(string[] parameters)
	{
		ULS.SendTraceTag(7637071u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "SecureStoreServicePreload.Preload: Start.");
		VariantConfigurationSnapshot globalSnapshot = VariantConfiguration.GetGlobalSnapshot();
		IExpFeatureToggle expFeature = globalSnapshot.GetExpFeature<IExpFeatureToggle>(ExpFeatureId.AccessPingSecureStore, new KeyValuePair<string, string>[0]);
		if (expFeature != null && expFeature.Enabled)
		{
			ThreadPool.QueueUserWorkItem(PreloadPartitionedSecureStore);
			ThreadPool.QueueUserWorkItem(PreloadUnpartitionedSecureStore);
		}
		else
		{
			ULS.SendTraceTag(7637072u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "SecureStoreServicePreload.Preload: Not running preload as AccessPingSecureStore flight is disabled.");
		}
		ULS.SendTraceTag(7637073u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "SecureStoreServicePreload.Preload: End.");
	}

	private static void PreloadPartitionedSecureStore(object stateInfo)
	{
		ExecutePreloadSecureStoreOperation(delegate
		{
			SecureStoreServiceProxy value = ((SPPersistedObjectCollection<SPServiceProxy>)(object)SPFarm.Local.ServiceProxies).GetValue<SecureStoreServiceProxy>();
			SecureStoreServiceApplicationProxy value2 = ((SPPersistedObjectCollection<SPServiceApplicationProxy>)(object)((SPServiceProxy)value).ApplicationProxies).GetValue<SecureStoreServiceApplicationProxy>("SecureStore-Partitioned");
			value2.GetApplication(Guid.NewGuid(), "FakeWarmUpTargetApplication");
		}, PreloadSecureStoreOperationType.PreloadPartitioned, 3000);
	}

	private static void PreloadUnpartitionedSecureStore(object stateInfo)
	{
		ExecutePreloadSecureStoreOperation(delegate
		{
			SecureStoreServiceProxy value = ((SPPersistedObjectCollection<SPServiceProxy>)(object)SPFarm.Local.ServiceProxies).GetValue<SecureStoreServiceProxy>();
			SecureStoreServiceApplicationProxy value2 = ((SPPersistedObjectCollection<SPServiceApplicationProxy>)(object)((SPServiceProxy)value).ApplicationProxies).GetValue<SecureStoreServiceApplicationProxy>("SecureStore");
			value2.GetApplication(SPServiceApplicationUtilities.DefaultPartitionId, "FakeWarmUpTargetApplication");
		}, PreloadSecureStoreOperationType.PreloadUnpartitioned, 3000);
	}

	internal static void ExecutePreloadSecureStoreOperation(Action operation, PreloadSecureStoreOperationType operationType, int waitTimeBetweenRetriesInMilliseconds)
	{
		ULS.SendTraceTag(7637074u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "SecureStoreServicePreload.{0}SecureStore: Start.", operationType);
		int num = 0;
		while (true)
		{
			try
			{
				operation();
				ULS.SendTraceTag(7637075u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "SecureStoreServicePreload.{0}SecureStore: Successful. Retry count: {1}", operationType, num);
				break;
			}
			catch (SecureStoreServiceTargetApplicationNotFoundException)
			{
				ULS.SendTraceTag(7637076u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "SecureStoreServicePreload.{0}SecureStore: Successful.", operationType);
				break;
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(7637077u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "SecureStoreServicePreload.{0}SecureStore: Failed with Exception: {1}. Retry count: {2}", operationType, ex2, num);
				if (++num >= 3)
				{
					ULS.SendTraceTag(7637078u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "SecureStoreServicePreload.{0}SecureStore: Max retry count exceeded, aborting.", operationType);
					break;
				}
			}
			Thread.Sleep(waitTimeBetweenRetriesInMilliseconds);
		}
	}
}
