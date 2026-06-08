using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.DataLossPrevention.Common;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Office.CompliancePolicy;
using Microsoft.Office.CompliancePolicy.Classification;
using Microsoft.Office.Server.Search.DataLossPrevention.Common;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.DataLossPrevention.CTS;

internal abstract class DLPClassificationProducerBase : TransformationBasedProducer<DLPClassificationOperator>
{
	private ClassificationConfiguration classificationConfiguration;

	private static ClassificationService classificationService;

	private static object lockObj = new object();

	private static bool lastUnifiedCustomClassificationStatus;

	private static DateTime? lastClassificationServiceCreationTime;

	private static readonly TimeSpan ClassificationServiceCreationThrottleTimeSpan = TimeSpan.FromMinutes(5.0);

	private static readonly Dictionary<Guid, ClassificationFlightId> KillSwitchToClassificationFlightIdMapping = new Dictionary<Guid, ClassificationFlightId>();

	protected static FASTClassificationStoreBase ruleStore;

	protected ClassificationService ClassificationService
	{
		get
		{
			ULS.SendTraceTag(18466135u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)100, "DLPClassificationProducerBase.ClassificationService");
			if (classificationService == null || ruleStore == null || ruleStore.NeedToRefreshExternalCache(Guid.Empty))
			{
				lock (lockObj)
				{
					if (classificationService == null || ruleStore == null || ruleStore.NeedToRefreshExternalCache(Guid.Empty))
					{
						lastUnifiedCustomClassificationStatus = false;
						lastClassificationServiceCreationTime = DateTime.UtcNow;
						InitializeClassificationService();
					}
				}
			}
			TryUpdateClassificationServiceFlightStatus(classificationService);
			return classificationService;
		}
	}

	internal DLPClassificationProducerBase(ClassificationConfiguration classificationConfiguration)
	{
		this.classificationConfiguration = classificationConfiguration;
	}

	private void InitializeClassificationService()
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected O, but got Unknown
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Expected O, but got Unknown
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("Create Classification Service with Old Rule Store", TaggingUtilities.ReserveTag(18466136u), TaggingUtilities.ReserveTag(18466137u), TaggingUtilities.ReserveTag(18466138u), (SPLogType)1);
		using (SPReliabilityMonitor sPReliabilityMonitor2 = new SPReliabilityMonitor("Create Old Rule Store", TaggingUtilities.ReserveTag(18466139u), TaggingUtilities.ReserveTag(18466140u), TaggingUtilities.ReserveTag(18466141u), (SPLogType)1))
		{
			ruleStore = (FASTClassificationStoreBase)new FASTClassificationStore();
			sPReliabilityMonitor2.Success();
		}
		ExecutionLog executionLog = (ExecutionLog)new FASTExcecutionLog();
		classificationService = new ClassificationService((IClassificationRuleStore)ruleStore, classificationConfiguration, executionLog, Flighting.IsFeatureEnabled("ExposeClassificationPerformance", TimeSpan.FromHours(3.0)));
		sPReliabilityMonitor.Success();
	}

	private static void TryUpdateClassificationServiceFlightStatus(ClassificationService classificationService)
	{
		lock (lockObj)
		{
			foreach (KeyValuePair<Guid, ClassificationFlightId> item in KillSwitchToClassificationFlightIdMapping)
			{
				try
				{
					Guid key = item.Key;
					ClassificationFlightId value = item.Value;
					bool flag = IsKillSwitchActivated(key);
					if (!classificationService.FlightStatus.TryGetValue(value, out var value2))
					{
						ULS.SendTraceTag(19018840u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)15, "Unable to get flight status for {0}, skip.", new object[1] { value });
					}
					else if (value2 == flag)
					{
						bool flag2 = !flag;
						ULS.SendTraceTag(19018841u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)50, "Updating flight status for {0} to new value {1}.", new object[2] { value, flag2 });
						classificationService.FlightStatus.TryUpdate(value, flag2, value2);
					}
					else
					{
						ULS.SendTraceTag(19018842u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)200, "Flight status for {0} keep old value {1}.", new object[2] { value, value2 });
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(19018843u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)10, "TryUpdateClassificationServiceFlightStatus :: got exception: {0}", new object[1] { ex });
				}
			}
		}
	}

	private static bool IsKillSwitchActivated(Guid killSwitchGuid)
	{
		throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Unknown kill switch {0}", new object[1] { killSwitchGuid }));
	}

	protected ClassificationService GetClassificationService(Guid msoTenantId)
	{
		bool flag = CustomClassificationUtils.IsUnifiedCustomClassificationEnabled();
		if (classificationService != null && flag != lastUnifiedCustomClassificationStatus)
		{
			lock (lockObj)
			{
				if (classificationService != null && flag != lastUnifiedCustomClassificationStatus)
				{
					ULS.SendTraceTag(18466142u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)50, "DLPClassificationProducerBase.GetClassificationService :: new session or custom classification flight changed. Old Value:{0}, New Value:{1}. Will dispose the classification service instance to rebuild.", new object[2] { lastUnifiedCustomClassificationStatus, flag });
					classificationService = null;
					ruleStore = null;
				}
			}
		}
		if (!flag)
		{
			return ClassificationService;
		}
		return GetClassificationServiceInternal(msoTenantId);
	}

	private ClassificationService GetClassificationServiceInternal(Guid msoTenantId)
	{
		ULS.SendTraceTag(18466143u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)100, "DLPClassificationProducerBase.GetClassificationServiceInternal(Guid)");
		if (NeedInitialization(msoTenantId))
		{
			lock (lockObj)
			{
				if (NeedInitialization(msoTenantId))
				{
					lastUnifiedCustomClassificationStatus = true;
					lastClassificationServiceCreationTime = DateTime.UtcNow;
					UnsafeInitializeClassificationService(msoTenantId);
				}
			}
		}
		TryUpdateClassificationServiceFlightStatus(classificationService);
		return classificationService;
	}

	private void UnsafeInitializeClassificationService(Guid msoTenantId)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Expected O, but got Unknown
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Expected O, but got Unknown
		uint startTag = TaggingUtilities.ReserveTag(18466144u);
		uint successTag = TaggingUtilities.ReserveTag(18466145u);
		uint unexpectedFailureTag = TaggingUtilities.ReserveTag(18466146u);
		SPLogType logType = (SPLogType)1;
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("Create Classification Service with New Rule Store", startTag, successTag, unexpectedFailureTag, null, msoTenantId, null, null, logType);
		if (ruleStore == null)
		{
			string scenarioName = string.Format(CultureInfo.InvariantCulture, "Create New Rule Store with initial tenant {0}", new object[1] { msoTenantId });
			uint startTag2 = TaggingUtilities.ReserveTag(18466147u);
			uint successTag2 = TaggingUtilities.ReserveTag(18466176u);
			uint unexpectedFailureTag2 = TaggingUtilities.ReserveTag(18466177u);
			SPLogType logType2 = (SPLogType)1;
			using SPReliabilityMonitor sPReliabilityMonitor2 = new SPReliabilityMonitor(scenarioName, startTag2, successTag2, unexpectedFailureTag2, null, msoTenantId, null, null, logType2);
			try
			{
				FASTClassificationRuleDbLoader fASTClassificationRuleDbLoader = new FASTClassificationRuleDbLoader();
				FASTClassificationConfigurationService fASTClassificationConfigurationService = new FASTClassificationConfigurationService();
				ruleStore = (FASTClassificationStoreBase)new FASTClassificationRuleStoreWithLoader((IClassificationRuleLoader)(object)fASTClassificationRuleDbLoader, (IClassificationConfigurationService)(object)fASTClassificationConfigurationService, msoTenantId);
				sPReliabilityMonitor2.Success();
			}
			catch (ClassificationRuleStorePermanentException ex)
			{
				sPReliabilityMonitor2.UnexpectedFailure(TaggingUtilities.ReserveTag(18466178u), ex);
			}
		}
		classificationService = new ClassificationService((IClassificationRuleStore)ruleStore, classificationConfiguration, (ExecutionLog)new FASTExcecutionLog(), Flighting.IsFeatureEnabled("ExposeClassificationPerformance", TimeSpan.FromHours(3.0)));
		sPReliabilityMonitor.Success();
	}

	private static bool NeedInitialization(Guid msoTenantId)
	{
		if (classificationService == null || ruleStore == null)
		{
			return true;
		}
		bool flag = ruleStore.NeedToRefreshExternalCache(msoTenantId);
		if (flag)
		{
			DateTime utcNow = DateTime.UtcNow;
			if (lastClassificationServiceCreationTime.HasValue && lastClassificationServiceCreationTime.Value.Add(ClassificationServiceCreationThrottleTimeSpan) > utcNow)
			{
				ULS.SendTraceTag(19206340u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)15, "The attempt to re-create classification service for tenant {0} was throttled. Last Creation Time:{1}, Current:{2}", new object[3] { msoTenantId, lastClassificationServiceCreationTime.Value, utcNow });
				return false;
			}
		}
		ULS.SendTraceTag(19223775u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)(flag ? 50 : 100), "Need to refresh MCE cache? {0}", new object[1] { flag });
		return flag;
	}
}
