using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Deployment;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000943 RID: 2371
	internal class SPMigrationJobDefinition : SPWorkItemJobDefinition
	{
		// Token: 0x06006294 RID: 25236 RVA: 0x002E58CE File Offset: 0x002E3ACE
		public SPMigrationJobDefinition()
		{
		}

		// Token: 0x06006295 RID: 25237 RVA: 0x002E58D6 File Offset: 0x002E3AD6
		public SPMigrationJobDefinition(string name, SPWebApplication webApplication)
			: base(name, webApplication, SPJobLockType.None)
		{
		}

		// Token: 0x06006296 RID: 25238 RVA: 0x002E58E1 File Offset: 0x002E3AE1
		public SPMigrationJobDefinition(string name, SPService service)
			: base(name, service)
		{
		}

		// Token: 0x17001BDE RID: 7134
		// (get) Token: 0x06006297 RID: 25239 RVA: 0x002E58EB File Offset: 0x002E3AEB
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("SPMigrationJobDefinationTimerJobTitle", new object[0]);
			}
		}

		// Token: 0x17001BDF RID: 7135
		// (get) Token: 0x06006298 RID: 25240 RVA: 0x002E58FD File Offset: 0x002E3AFD
		public override string Description
		{
			get
			{
				return SPResource.GetString("SPMigrationJobDefinationTimerJobDescription", new object[0]);
			}
		}

		// Token: 0x06006299 RID: 25241 RVA: 0x002E590F File Offset: 0x002E3B0F
		public override Guid WorkItemType()
		{
			return SPMigrationJobDefinition.MigrationWorkItemType;
		}

		// Token: 0x04003AB0 RID: 15024
		internal const string DefaultName = "job-migration";

		// Token: 0x04003AB1 RID: 15025
		internal const uint DefaultCheckpointUpdateIntervalInSec = 60U;

		// Token: 0x04003AB2 RID: 15026
		internal const string smp_maxConnection = "smp_maxConnection";

		// Token: 0x04003AB3 RID: 15027
		internal const string smp_debugQueue = "smp_debugQueue";

		// Token: 0x04003AB4 RID: 15028
		internal const string smp_debugQueueOff = "smp_debugQueueOff";

		// Token: 0x04003AB5 RID: 15029
		internal const string smp_useAbsDebugQueue = "smp_useAbsDebugQueue";

		// Token: 0x04003AB6 RID: 15030
		internal const string smp_useDbUtilization = "smp_useDbUtilization";

		// Token: 0x04003AB7 RID: 15031
		internal const string smp_maxDbUtilization = "smp_maxDbUtilization";

		// Token: 0x04003AB8 RID: 15032
		internal const string smp_peakTimeUtilizationRatio = "smp_peakTimeUtilizationRatio";

		// Token: 0x04003AB9 RID: 15033
		internal const double DefaultPeakTimeUtilizationRatio = 1.0;

		// Token: 0x04003ABA RID: 15034
		internal const double DefaultMaxDbUtilization = 60.0;

		// Token: 0x04003ABB RID: 15035
		internal const string smp_sqlVsDirectAzureResourceUtializationRatio = "smp_sqlVsDa";

		// Token: 0x04003ABC RID: 15036
		internal const string smp_multiThreading = "smp_multiThreading";

		// Token: 0x04003ABD RID: 15037
		internal const string smp_maxParallelismPerJob = "smp_maxParallelismPerJob";

		// Token: 0x04003ABE RID: 15038
		internal const string smp_maxOrphansPerJob = "smp_maxOrphansPerJob";

		// Token: 0x04003ABF RID: 15039
		internal const int DefaultMaxOrphansPerJob = 3;

		// Token: 0x04003AC0 RID: 15040
		internal const string smp_maxJobsPerDb = "smp_maxJobsPerDb";

		// Token: 0x04003AC1 RID: 15041
		internal const int DefaultMaxJobsPerDb = 64;

		// Token: 0x04003AC2 RID: 15042
		internal const string smp_maxJobsPerDbWithDBUtilization = "smp_maxJobsPerDbWithDBUtilization";

		// Token: 0x04003AC3 RID: 15043
		internal const int DefaultMaxJobsPerDbWithDBUtilization = 200;

		// Token: 0x04003AC4 RID: 15044
		internal const string smp_maxJobsPerDedicatedDb = "smp_maxJobsPerDedicatedDb";

		// Token: 0x04003AC5 RID: 15045
		internal const int DefaultMaxJobsPerDedicatedDb = 64;

		// Token: 0x04003AC6 RID: 15046
		internal const string smp_jobRetryInterval = "smp_jobRetryInterval";

		// Token: 0x04003AC7 RID: 15047
		internal const int DefaultRetryInterval = 60;

		// Token: 0x04003AC8 RID: 15048
		internal const string smp_jobFastRetryInterval = "smp_jobFastRetryInterval";

		// Token: 0x04003AC9 RID: 15049
		internal const int DefaultFastRetryInterval = 30;

		// Token: 0x04003ACA RID: 15050
		internal const string smp_defaultMaxAliveSecondsForLargeFileImport = "smp_defaultMaxAliveSecondsForLargeFileImport";

		// Token: 0x04003ACB RID: 15051
		internal const int DefaultMaxAliveSecondsForLargeFileImport = 14400;

		// Token: 0x04003ACC RID: 15052
		internal const string smp_subscriptionIdsBlockedForMigration = "smp_subscriptionIdsBlockedForMigration";

		// Token: 0x04003ACD RID: 15053
		internal const string smp_defaultPostponeIntervalForBlockedSubscriptionIds = "smp_defaultPostponeIntervalForBlockedSubscriptionIds";

		// Token: 0x04003ACE RID: 15054
		internal const int DefaultPostponeIntervalForBlockedSubscriptionIds = 43200;

		// Token: 0x04003ACF RID: 15055
		internal const string smp_healthScoreThresholdForBOTs = "smp_healthScoreThresholdForBOTs";

		// Token: 0x04003AD0 RID: 15056
		internal const int DefaultHealthScoreThresholdForBOTs = 9;

		// Token: 0x04003AD1 RID: 15057
		internal const string smp_healthScoreThresholdForUSRs = "smp_healthScoreThresholdForUSRs";

		// Token: 0x04003AD2 RID: 15058
		internal const int DefaultHealthScoreThresholdForUSRs = 5;

		// Token: 0x04003AD3 RID: 15059
		internal const string smp_waitTimeProcessWorkItemMillisecond = "smp_waitTimeProcessWorkItemMillisecond";

		// Token: 0x04003AD4 RID: 15060
		internal const int DefaultWaitTimeProcessWorkItemMillisecond = 5000;

		// Token: 0x04003AD5 RID: 15061
		internal const string smp_checkSqlHealthIntervalMillisecond = "smp_checkSqlHealthIntervalMillisecond";

		// Token: 0x04003AD6 RID: 15062
		internal const int DefaultCheckSqlHealthIntervalMillisecond = 100;

		// Token: 0x04003AD7 RID: 15063
		internal const string smp_delayUponBadSqlHealthMillisecond = "smp_delayUponBadSqlHealthMillisecond";

		// Token: 0x04003AD8 RID: 15064
		internal const int DefaultDelayUponBadSqlHealthMillisecond = 60000;

		// Token: 0x04003AD9 RID: 15065
		internal static readonly Guid MigrationWorkItemType = new Guid("AC6B3990-9840-479C-983F-F6FDC3969D5B");

		// Token: 0x04003ADA RID: 15066
		internal static string CheckpointUpdateIntervalProperty = "checkpointupdateinterval";

		// Token: 0x04003ADB RID: 15067
		internal static DeploymentRealtimeLogger FarmRealTimeDebugLogger = new DeploymentRealtimeLogger();

		// Token: 0x04003ADC RID: 15068
		internal static Dictionary<string, DateTime> LastTimeWhenDBIsFull = new Dictionary<string, DateTime>();
	}
}
