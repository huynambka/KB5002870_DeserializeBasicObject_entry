using System;

namespace Microsoft.Office.ConversionServices;

internal static class Constants
{
	internal const string BackupParameterTimerJobFrequency = "TimerJobFrequency";

	internal const string ServiceAppInstallPathSubDir = "..\\WebServices\\WordServer";

	internal const string QueueDatabaseSqlScript = "Template\\sql\\WordServer.sql";

	internal const string WacAppChannelServiceHostAddress_Id = "net.pipe://127.0.0.1/WordServer{0}";

	internal const string ConvServerWorkerExe = "WordServerWorker.exe";

	internal const string ServiceAppVirtualPath = "Service.svc";

	internal const string ServiceEndpointName = "WordServer-";

	internal const string ProxyConfigFilename = "Proxy.config";

	internal const string RootTempDirectoryName = "wdsrv";

	internal const string WacAppServerHostPathSubDir = "WebServices\\ConversionServices";

	internal const string HttpEndpointName = "http";

	internal const string HttpsEndpointName = "https";

	internal const string SqlProcNameGetItemBatch = "dbo.proc_GetConversionBatch";

	internal const string SqlProcNameGetItemBatchInterleaved = "dbo.proc_GetConversionBatchInterleaved";

	internal const string SqlProcNameExpireItems = "dbo.proc_JobsExpire";

	internal const string SqlProcNameUpdateSucceededItem = "dbo.proc_UpdateSucceededItem";

	internal const string SqlProcNameUpdateFailedItem = "dbo.proc_UpdateFailedItem";

	internal const string SqlProcNameCancelJob = "dbo.proc_CancelJob";

	internal const string SqlProcNameAddJob = "dbo.proc_AddJob";

	internal const string SqlProcNameAddGroup = "dbo.proc_AddGroup";

	internal const string SqlProcNameGetJob = "dbo.proc_GetJobStatus";

	internal const string SqlProcNameRestore = "dbo.proc_CancelAllActiveJobs";

	internal const string SqlProcNameGetJobs = "dbo.proc_GetJobs";

	internal const string SqlProcNameGetGroups = "dbo.proc_GetGroups";

	internal const string SqlProcNameGetItems = "dbo.proc_GetItems";

	internal const string SqlProcNameUpdateBatchItems = "dbo.proc_UpdateConversionBatch";

	internal const string SqlProcNameSubmitJob = "dbo.proc_SubmitJob";

	internal const string SqlProcHasActiveJobs = "dbo.proc_HasActiveJobs";

	internal const string XmlnsBase = "http://schemas.microsoft.com/office/server/word/2009/08";

	internal const string XmlnsService = "http://schemas.microsoft.com/office/server/word/2009/08/service";

	internal const string XmlnsDatabaseJobAdd = "http://schemas.microsoft.com/office/server/word/2009/08/databaseJobAdd";

	internal const string XmlnsDatabaseBatchUpdate = "http://schemas.microsoft.com/office/server/word/2009/08/databaseBatchUpdate";

	internal const string XmlnsSettings = "http://schemas.microsoft.com/office/server/word/2009/08/conversionJobSettings";

	internal const string XmlnsPing = "http://schemas.microsoft.com/office/server/word/2009/08/ping";

	internal const string XmlnsPingResponse = "http://schemas.microsoft.com/office/server/word/2009/08/ping/response";

	internal const string XmlnsCancelJob = "http://schemas.microsoft.com/office/server/word/2009/08/cancelJob";

	internal const string XmlnsCancelJobResponse = "http://schemas.microsoft.com/office/server/word/2009/08/cancelJob/response";

	internal const string XmlnsGetJobStatus = "http://schemas.microsoft.com/office/server/word/2009/08/getJobStatus";

	internal const string XmlnsGetJobStatusResponse = "http://schemas.microsoft.com/office/server/word/2009/08/getJobStatus/response";

	internal const string XmlnsBatchGetSyncJobStatus = "http://schemas.microsoft.com/office/server/word/2009/08/getSyncJobStatus";

	internal const string XmlnsBatchGetSyncJobStatusResponse = "http://schemas.microsoft.com/office/server/word/2009/08/getSyncJobStatus/response";

	internal const string XmlnsAddJob = "http://schemas.microsoft.com/office/server/word/2009/08/addJob";

	internal const string XmlnsAddJobResponse = "http://schemas.microsoft.com/office/server/word/2009/08/addJob/response";

	internal const string XmlnsAddGroup = "http://schemas.microsoft.com/office/server/word/2009/08/addGroup";

	internal const string XmlnsAddGroupResponse = "http://schemas.microsoft.com/office/server/word/2009/08/addGroup/response";

	internal const string XmlnsAddItems = "http://schemas.microsoft.com/office/server/word/2009/08/addItems";

	internal const string XmlnsAddItemsResponse = "http://schemas.microsoft.com/office/server/word/2009/08/addGroup/response";

	internal const string XmlnsAddSyncJob = "http://schemas.microsoft.com/office/server/word/2009/08/addSyncJob";

	internal const string XmlnsAddSyncJobResponse = "http://schemas.microsoft.com/office/server/word/2009/08/addSyncJob/response";

	internal const string XmlnsAddSyncStreamJob = "http://schemas.microsoft.com/office/server/word/2009/08/addSyncStreamJob";

	internal const string XmlnsAddSyncStreamJobResponse = "http://schemas.microsoft.com/office/server/word/2009/08/addSyncStreamJob/response";

	internal const string XmlnsGetSyncStreamOutputBytes = "http://schemas.microsoft.com/office/server/word/2009/08/getSyncStreamOutputBytes";

	internal const string XmlnsGetSyncStreamOutputBytesResponse = "http://schemas.microsoft.com/office/server/word/2009/08/getSyncStreamOutputBytes/response";

	internal const string XmlnsSubmitJob = "http://schemas.microsoft.com/office/server/word/2009/08/submitJob";

	internal const string XmlnsSubmitJobResponse = "http://schemas.microsoft.com/office/server/word/2009/08/submitJob/response";

	internal const string XmlnsGetGroups = "http://schemas.microsoft.com/office/server/word/2009/08/getGroups";

	internal const string XmlnsGetGroupsResponse = "http://schemas.microsoft.com/office/server/word/2009/08/getGroups/response";

	internal const string XmlnsGetItems = "http://schemas.microsoft.com/office/server/word/2009/08/getItems";

	internal const string XmlnsGetItemsResponse = "http://schemas.microsoft.com/office/server/word/2009/08/getItems/response";

	internal const string XmlnsGetJobs = "http://schemas.microsoft.com/office/server/word/2009/08/getJobs";

	internal const string XmlnsGetJobsResponse = "http://schemas.microsoft.com/office/server/word/2009/08/getJobs/response";

	internal const string XmlnsConvertBatch = "http://schemas.microsoft.com/office/server/word/2009/08/convertBatch";

	internal const string XmlnsGetId = "http://schemas.microsoft.com/office/server/word/2009/08/getId";

	internal const string XmlnsGetIdResponse = "http://schemas.microsoft.com/office/server/word/2009/08/getId/response";

	internal const string XmlnsUserNotFoundFault = "http://schemas.microsoft.com/office/server/word/2009/08/userNotFoundFault";

	internal const string XmlnsReadOnlyFault = "http://schemas.microsoft.com/office/server/word/2009/08/readOnlyFault";

	internal const string TraceService = "Service";

	internal const string TraceServiceProxy = "Proxy";

	internal const string TraceServiceApp = "App";

	internal const string TraceServiceAppProxy = "Proxy";

	internal const string TraceQueueDatabase = "Database";

	internal const string TraceQueueJob = "Timer";

	internal const string TraceLoadBalancer = "Load Balancer";

	internal const string TraceAdminProvision = "Create";

	internal const string TraceAdminManage = "Manage";

	internal const string TraceAdminProperties = "Properties";

	internal const string TracePowershellJobHistoryRemove = "History Cmdlet";

	internal const string TracePowershellCmdletNew = "New Cmdlet";

	internal const string TracePowershellCmdletSet = "Set Cmdlet";

	internal const string TraceServiceAppHost = "Service";

	internal const string TraceServiceHostFactory = "Service";

	internal const string TraceChannelFactory = "Proxy";

	internal const string TraceLocalController = "Local Controller";

	internal const string TraceImmediateConversionManager = "Immediate Conversion Manager";

	internal const string TraceBatchGetStatusPollingThread = "Batch Get Status Polling Thread";

	internal const string Worker = "Worker";

	internal const int MaximumMemoryUsageDefault = 100;

	internal const int MaximumMemoryUsageMin = 10;

	internal const int MaximumMemoryUsageMax = 100;

	internal const int RecycleThresholdDefault = 100;

	internal const int RecycleThresholdMin = 1;

	internal const int RecycleThresholdMax = 1000;

	internal const int TotalActiveProcessesDefault = 1;

	internal const int TotalActiveProcessesMin = 1;

	internal const int TotalActiveProcessesMax = 1000;

	internal const int MaxJobsPerWorkerDefault = 300;

	internal const int MaxJobsPerWorkerMin = 1;

	internal const int MaxJobsPerWorkerMax = 1000;

	internal const int MaxSyncConversionRequestsDefault = 25;

	internal const int MaxSyncConversionRequestsMin = 0;

	internal const int MaxSyncConversionRequestsMax = 1000;

	internal const int GoldenRatioDefault = 90;

	internal const int MaxConversionAttemptsDefault = 2;

	internal const int MaxConversionAttemptsMin = 1;

	internal const int MaxConversionAttemptsMax = 10;

	internal const int MaxGroupSizeDefault = 2097152;

	internal const int MaxGroupSizeMin = 131072;

	internal const int MaxGroupSizeMax = 10485760;

	internal const int MaxItemCountDefault = 9000;

	internal const int MaxItemCountMin = 1;

	internal const int MaxItemCountMax = 40960;

	internal const int MaxStreamSize = 1677721;

	internal const int JobExpirationDaysDefault = 7;

	internal const int JobExpirationDaysMin = 0;

	internal const int JobExpirationDaysMax = 1000;

	internal const int MaxItemsPerDayDefault = 0;

	internal const int MaxItemsPerDayMin = 100;

	internal const int MaxItemsPerDayMax = 1000000;

	internal const int MaxItemsPerPartitionPerDayDefault = 0;

	internal const int MaxItemsPerPartitionPerDayMin = 100;

	internal const int MaxItemsPerPartitionPerDayMax = 1000000;

	internal const int E_SEC_CONTEXT_EXPIRED = -2146893033;

	internal static readonly TimeSpan TimerJobFrequencyDefault = TimeSpan.FromMinutes(15.0);

	internal static readonly TimeSpan TimerJobFrequencyMin = TimeSpan.FromMinutes(1.0);

	internal static readonly TimeSpan TimerJobFrequencyMax = TimeSpan.FromMinutes(59.0);

	internal static readonly TimeSpan ImmediateJobWaitDefault = TimeSpan.FromSeconds(5.0);

	internal static readonly TimeSpan ImmediateJobGetStatusTimeOut = TimeSpan.FromMinutes(3.0);

	internal static readonly TimeSpan ImmediateJobBatchGetStatusInterval = TimeSpan.FromSeconds(20.0);

	internal static readonly TimeSpan ImmediateConversionManagerDeadJobsRemoveInterval = TimeSpan.FromMinutes(20.0);

	internal static readonly TimeSpan MaxConversionTimeDefault = TimeSpan.FromMinutes(10.0);

	internal static readonly TimeSpan MaxConversionTimeMin = TimeSpan.FromMinutes(1.0);

	internal static readonly TimeSpan MaxConversionTimeMax = TimeSpan.FromMinutes(60.0);

	internal static readonly TimeSpan KeepAliveTimeoutDefault = TimeSpan.FromSeconds(30.0);

	internal static readonly TimeSpan KeepAliveTimeoutMin = TimeSpan.FromSeconds(10.0);

	internal static readonly TimeSpan KeepAliveTimeoutMax = TimeSpan.FromMinutes(10.0);

	internal static readonly TimeSpan JobTimeoutDefault = TimeSpan.FromMinutes(5.0);

	internal static readonly TimeSpan JobTimeoutMin = TimeSpan.FromMinutes(1.0);

	internal static readonly TimeSpan JobTimeoutMax = TimeSpan.FromMinutes(60.0);

	internal static readonly TimeSpan BatchWorkerTimeoutDefault = TimeSpan.FromSeconds(15.0);
}
