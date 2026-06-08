using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Diagnostics;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public static class DiagnosticsDataNamespaceFactory
{
	public const string CurrentUser = "CurrentUser";

	public const string ClientAddress = "ClientUserAddress";

	public const string ExecutionTime = "ExecutionTime";

	public const string FileLevel = "FileLevel";

	public const string CPUCycles = "CPUCycles";

	public const string CPUDuration = "CPUDuration";

	public const string CPU = "CPU";

	public const string Memory = "Memory";

	public const string ClaimsNamespace = "Claims";

	public const string ClaimsAuthenticationTime = "ClaimsAuthenticationTime";

	public const string ClaimsAuthenticationTimeType = "ClaimsAuthenticationTimeType";

	public const string SqlQueryPrefix = "SqlQuery";

	public const string ServiceCallPrefix = "ServiceCall";

	public const string LockWaitPrefix = "LockWait";

	public const string SPRequestPrefix = "SPRequest";

	public const string CriticalTracePrefix = "CriticalTrace";

	public const string OutboundCallPrefix = "OutboundCall";

	public const string SPDistributedCacheCounterPreFix = "SPDistributedCache";

	public const string TotalDuration = "TotalDuration";

	public const string TotalCount = "TotalCount";

	public const string Duration = "Duration";

	public const string CallStack = "CallStack";

	public const string NumOfLogicalReads = "NumLogicalReads";

	public const string PhysicalWrites = "NumPhysicalWrites";

	public const string SqlCPU = "SqlCPU";

	public const string SqlDuration = "SqlDuration";

	public const string SqlExecutionPlan = "ExecutionPlan";

	public const string TraceMessages = "TraceMessages";

	public const string Text = "Text";

	public const string Table = "Table";

	public const string IOStatistics = "IOStatistics";

	public const string CachedKey = "CachedKey";

	public const string CachedObjectReadSize = "CachedObjectReadSize";

	public const string CachedObjectWriteSize = "CachedObjectWriteSize";

	public const string CachedObjectMissCount = "CachedObjectMissCount";

	public const string CachedObjectHitCount = "CachedObjectHitCount";

	public const string CachedObjectFailure = "CachedObjectFailure";

	public const string CachedObjectsRequested = "CachedObjectsRequested";

	public const string CacheUsage = "CacheUsageName";

	public const string CacheMethod = "CacheMethod";

	public const string CacheOperationDuration = "CacheOperationDuration";

	public const string TotalCacheReads = "TotalCacheReads";

	public const string TotalCacheWrites = "TotalCacheWrites";

	public const string TotalCacheReadsDuration = "TotalCacheReadsDuration";

	public const string TotalCacheWritesDuration = "TotalCacheWritesDuration";

	public const string TotalCachesDuration = "TotalCacheWritesDuration";

	public const string TotalCacheReadsSize = "TotalCacheReadsSize";

	public const string TotalCacheWritesSize = "TotalCacheWritesSize";

	public const string TotalCacheMisses = "TotalCacheMisses";

	public const string TotalCacheHits = "TotalCacheHits";

	public const string TotalCacheFailures = "TotalCacheFailures";

	public const string TotalCachedObjectsRequested = "TotalCachedObjectsRequested";

	public const string HostBlobPrefix = "HostBlobStore";

	public const string ChangeQueriedBlobs = "ChangeQueriedBlobs";

	public const string ChangeQueriedBlobBytes = "ChangeQueriedBlobBytes";

	public const string ReadBlobs = "ReadBlobs";

	public const string ReadBlobBytes = "ReadBlobBytes";

	public const string EffectiveReadBlobBytes = "EffectiveReadBlobs";

	public const string WrittenBlobs = "WrittenBlobs";

	public const string WrittenBlobBytes = "WrittenBlobBytes";

	public const string EffectiveWrittenBlobBytes = "EffectiveWrittenBlobBytes";

	public const string DeletedBlobs = "DeletedBlobs";

	public static readonly string OutboundCallTotalCount = "OutboundCallTotalCount";

	public static readonly string OutboundCallTotalDuration = "OutboundCallTotalDuration";

	public static readonly string OutboundCallSlowestName = "OutboundCallSlowestName";

	public static readonly string OutboundCallSlowestDuration = "OutboundCallSlowestDuration";

	public static readonly string SqlQueryTotalDuration = BuildName("SqlQuery", "TotalDuration");

	public static readonly string SqlQueryCount = BuildName("SqlQuery", "TotalCount");

	public static readonly string ServiceCallTotalDuration = BuildName("ServiceCall", "TotalDuration");

	public static readonly string ServiceCallCount = BuildName("ServiceCall", "TotalCount");

	public static readonly string LockWaitTotalDuration = BuildName("LockWait", "TotalDuration");

	public static readonly string LockWaitCount = BuildName("LockWait", "TotalCount");

	public static readonly string SPRequestCount = BuildName("SPRequest", "TotalCount");

	public static readonly string CriticalTraceCount = BuildName("CriticalTrace", "TotalCount");

	public static readonly string CriticalTraceMessages = BuildName("CriticalTrace", "TraceMessages");

	public static readonly string NumOfLogicalReadsCount = BuildName("NumLogicalReads", "TotalCount");

	public static readonly string SqlQueryTotalLogicalReads = BuildName("SqlQuery", "NumLogicalReads");

	public static readonly string SPDistributedCacheTotalReads = BuildName("SPDistributedCache", "TotalCacheReads");

	public static readonly string SPDistributedCacheTotalWrites = BuildName("SPDistributedCache", "TotalCacheWrites");

	public static readonly string SPDistributedCacheReadsDuration = BuildName("SPDistributedCache", "TotalCacheReadsDuration");

	public static readonly string SPDistributedCacheWritesDuration = BuildName("SPDistributedCache", "TotalCacheWritesDuration");

	public static readonly string SPDistributedCacheWritesSize = BuildName("SPDistributedCache", "TotalCacheWritesSize");

	public static readonly string SPDistributedCacheReadsSize = BuildName("SPDistributedCache", "TotalCacheReadsSize");

	public static readonly string SPDistributedCacheMisses = BuildName("SPDistributedCache", "TotalCacheMisses");

	public static readonly string SPDistributedCacheHits = BuildName("SPDistributedCache", "TotalCacheHits");

	public static readonly string SPDistributedCacheFailures = BuildName("SPDistributedCache", "TotalCacheFailures");

	public static readonly string SPDistributedCachedObjectsRequested = BuildName("SPDistributedCache", "TotalCachedObjectsRequested");

	public static readonly string HBChangeQueriedBlobs = BuildName("HostBlobStore", "ChangeQueriedBlobs");

	public static readonly string HBChangeQueriedBlobBytes = BuildName("HostBlobStore", "ChangeQueriedBlobBytes");

	public static readonly string HBReadBlobs = BuildName("HostBlobStore", "ReadBlobs");

	public static readonly string HBReadBlobBytes = BuildName("HostBlobStore", "ReadBlobBytes");

	public static readonly string HBEffectiveReadBlobBytes = BuildName("HostBlobStore", "EffectiveReadBlobs");

	public static readonly string HBWrittenBlobs = BuildName("HostBlobStore", "WrittenBlobs");

	public static readonly string HBWrittenBlobBytes = BuildName("HostBlobStore", "WrittenBlobBytes");

	public static readonly string HBEffectiveWrittenBlobBytes = BuildName("HostBlobStore", "EffectiveWrittenBlobBytes");

	public static readonly string HBDeletedBlobs = BuildName("HostBlobStore", "DeletedBlobs");

	public static string GetCacheUsageName(string methodName)
	{
		return BuildName("SPDistributedCache", methodName, "CacheUsageName");
	}

	public static string GetMethodName(string methodName)
	{
		return BuildName("SPDistributedCache", methodName, "CacheMethod");
	}

	public static string GetCacheOperationDuration(string methodName)
	{
		return BuildName("SPDistributedCache", methodName, "CacheOperationDuration");
	}

	public static string GetCachedKey(string methodName)
	{
		return BuildName("SPDistributedCache", methodName, "CachedKey");
	}

	public static string GetCachedObjectMissCount(string methodName)
	{
		return BuildName("SPDistributedCache", methodName, "CachedObjectMissCount");
	}

	public static string GetCachedObjectHitCount(string methodName)
	{
		return BuildName("SPDistributedCache", methodName, "CachedObjectHitCount");
	}

	public static string GetCachedObjectReadSize(string methodName)
	{
		return BuildName("SPDistributedCache", methodName, "CachedObjectReadSize");
	}

	public static string GetCachedObjectWriteSize(string methodName)
	{
		return BuildName("SPDistributedCache", methodName, "CachedObjectWriteSize");
	}

	public static string GetCachedObjectFailure(string methodName)
	{
		return BuildName("SPDistributedCache", methodName, "CachedObjectFailure");
	}

	public static string GetCachedObjectsRequested(string methodName)
	{
		return BuildName("SPDistributedCache", methodName, "CachedObjectsRequested");
	}

	public static string GetCacheCallStack(string methodName)
	{
		return BuildName("SPDistributedCache", methodName, "CallStack");
	}

	public static string GetServiceCallName(string serviceEndPoint)
	{
		return BuildName("ServiceCall", serviceEndPoint);
	}

	public static string GetSqlQueryDuration(string procedureName)
	{
		return BuildName("SqlQuery", procedureName, "Duration");
	}

	public static string GetSqlQueryText(string procedureName)
	{
		return BuildName("SqlQuery", procedureName, "Text");
	}

	public static string GetSqlLQueryLogicalReads(string procedureName)
	{
		return BuildName("SqlQuery", procedureName, "NumLogicalReads");
	}

	public static string GetSqlLQueryCallStack(string procedureName)
	{
		return BuildName("SqlQuery", procedureName, "CallStack");
	}

	public static string GetSqlLQueryPhysicalWrites(string procedureName)
	{
		return BuildName("SqlQuery", procedureName, "NumPhysicalWrites");
	}

	public static string GetSqlLQuerySqlDuration(string procedureName)
	{
		return BuildName("SqlQuery", procedureName, "SqlDuration");
	}

	public static string GetSqlLQuerySqlCPU(string procedureName)
	{
		return BuildName("SqlQuery", procedureName, "SqlCPU");
	}

	public static string GetSqlLQueryExecutionPlan(string procedureName)
	{
		return BuildName("SqlQuery", procedureName, "ExecutionPlan");
	}

	public static string GetSqlLQueryIOStatistics(string procedureName)
	{
		return BuildName("SqlQuery", procedureName, "IOStatistics");
	}

	internal static string BuildName(string namespaceName, params string[] names)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(namespaceName);
		stringBuilder.Append(".");
		foreach (string value in names)
		{
			stringBuilder.Append(value);
			stringBuilder.Append(".");
		}
		return stringBuilder.ToString(0, stringBuilder.Length - 1);
	}
}
