namespace Microsoft.Office.Web.Common.Util;

public delegate void InitThreadPoolLimitsAndCreateLoggingTimerDelegate(int minWorkerThreadsPerProcessor, string featureName, LogCategory logCategory);
