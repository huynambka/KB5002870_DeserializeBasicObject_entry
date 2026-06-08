using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Deployment;

namespace Microsoft.SharePoint.Administration;

internal class SPMigrationJobDefinition : SPWorkItemJobDefinition
{
	internal const string DefaultName = "job-migration";

	internal const uint DefaultCheckpointUpdateIntervalInSec = 60u;

	internal const string smp_maxConnection = "smp_maxConnection";

	internal const string smp_debugQueue = "smp_debugQueue";

	internal const string smp_debugQueueOff = "smp_debugQueueOff";

	internal const string smp_useAbsDebugQueue = "smp_useAbsDebugQueue";

	internal const string smp_useDbUtilization = "smp_useDbUtilization";

	internal const string smp_maxDbUtilization = "smp_maxDbUtilization";

	internal const string smp_peakTimeUtilizationRatio = "smp_peakTimeUtilizationRatio";

	internal const double DefaultPeakTimeUtilizationRatio = 1.0;

	internal const double DefaultMaxDbUtilization = 60.0;

	internal const string smp_sqlVsDirectAzureResourceUtializationRatio = "smp_sqlVsDa";

	internal const string smp_multiThreading = "smp_multiThreading";

	internal const string smp_maxParallelismPerJob = "smp_maxParallelismPerJob";

	internal const string smp_maxOrphansPerJob = "smp_maxOrphansPerJob";

	internal const int DefaultMaxOrphansPerJob = 3;

	internal const string smp_maxJobsPerDb = "smp_maxJobsPerDb";

	internal const int DefaultMaxJobsPerDb = 64;

	internal const string smp_maxJobsPerDbWithDBUtilization = "smp_maxJobsPerDbWithDBUtilization";

	internal const int DefaultMaxJobsPerDbWithDBUtilization = 200;

	internal const string smp_maxJobsPerDedicatedDb = "smp_maxJobsPerDedicatedDb";

	internal const int DefaultMaxJobsPerDedicatedDb = 64;

	internal const string smp_jobRetryInterval = "smp_jobRetryInterval";

	internal const int DefaultRetryInterval = 60;

	internal const string smp_jobFastRetryInterval = "smp_jobFastRetryInterval";

	internal const int DefaultFastRetryInterval = 30;

	internal const string smp_defaultMaxAliveSecondsForLargeFileImport = "smp_defaultMaxAliveSecondsForLargeFileImport";

	internal const int DefaultMaxAliveSecondsForLargeFileImport = 14400;

	internal const string smp_subscriptionIdsBlockedForMigration = "smp_subscriptionIdsBlockedForMigration";

	internal const string smp_defaultPostponeIntervalForBlockedSubscriptionIds = "smp_defaultPostponeIntervalForBlockedSubscriptionIds";

	internal const int DefaultPostponeIntervalForBlockedSubscriptionIds = 43200;

	internal const string smp_healthScoreThresholdForBOTs = "smp_healthScoreThresholdForBOTs";

	internal const int DefaultHealthScoreThresholdForBOTs = 9;

	internal const string smp_healthScoreThresholdForUSRs = "smp_healthScoreThresholdForUSRs";

	internal const int DefaultHealthScoreThresholdForUSRs = 5;

	internal const string smp_waitTimeProcessWorkItemMillisecond = "smp_waitTimeProcessWorkItemMillisecond";

	internal const int DefaultWaitTimeProcessWorkItemMillisecond = 5000;

	internal const string smp_checkSqlHealthIntervalMillisecond = "smp_checkSqlHealthIntervalMillisecond";

	internal const int DefaultCheckSqlHealthIntervalMillisecond = 100;

	internal const string smp_delayUponBadSqlHealthMillisecond = "smp_delayUponBadSqlHealthMillisecond";

	internal const int DefaultDelayUponBadSqlHealthMillisecond = 60000;

	internal static readonly Guid MigrationWorkItemType = new Guid("AC6B3990-9840-479C-983F-F6FDC3969D5B");

	internal static string CheckpointUpdateIntervalProperty = "checkpointupdateinterval";

	internal static DeploymentRealtimeLogger FarmRealTimeDebugLogger = new DeploymentRealtimeLogger();

	internal static Dictionary<string, DateTime> LastTimeWhenDBIsFull = new Dictionary<string, DateTime>();

	public override string DisplayName => SPResource.GetString("SPMigrationJobDefinationTimerJobTitle");

	public override string Description => SPResource.GetString("SPMigrationJobDefinationTimerJobDescription");

	public SPMigrationJobDefinition()
	{
	}

	public SPMigrationJobDefinition(string name, SPWebApplication webApplication)
		: base(name, webApplication, SPJobLockType.None)
	{
	}

	public SPMigrationJobDefinition(string name, SPService service)
		: base(name, service)
	{
	}

	public override Guid WorkItemType()
	{
		return MigrationWorkItemType;
	}
}
