using System;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x0200272D RID: 10029
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public static class DiagnosticsDataNamespaceFactory
	{
		// Token: 0x060182F1 RID: 99057 RVA: 0x00920770 File Offset: 0x0091E970
		public static string GetCacheUsageName(string methodName)
		{
			return DiagnosticsDataNamespaceFactory.BuildName("SPDistributedCache", new string[] { methodName, "CacheUsageName" });
		}

		// Token: 0x060182F2 RID: 99058 RVA: 0x0092079C File Offset: 0x0091E99C
		public static string GetMethodName(string methodName)
		{
			return DiagnosticsDataNamespaceFactory.BuildName("SPDistributedCache", new string[] { methodName, "CacheMethod" });
		}

		// Token: 0x060182F3 RID: 99059 RVA: 0x009207C8 File Offset: 0x0091E9C8
		public static string GetCacheOperationDuration(string methodName)
		{
			return DiagnosticsDataNamespaceFactory.BuildName("SPDistributedCache", new string[] { methodName, "CacheOperationDuration" });
		}

		// Token: 0x060182F4 RID: 99060 RVA: 0x009207F4 File Offset: 0x0091E9F4
		public static string GetCachedKey(string methodName)
		{
			return DiagnosticsDataNamespaceFactory.BuildName("SPDistributedCache", new string[] { methodName, "CachedKey" });
		}

		// Token: 0x060182F5 RID: 99061 RVA: 0x00920820 File Offset: 0x0091EA20
		public static string GetCachedObjectMissCount(string methodName)
		{
			return DiagnosticsDataNamespaceFactory.BuildName("SPDistributedCache", new string[] { methodName, "CachedObjectMissCount" });
		}

		// Token: 0x060182F6 RID: 99062 RVA: 0x0092084C File Offset: 0x0091EA4C
		public static string GetCachedObjectHitCount(string methodName)
		{
			return DiagnosticsDataNamespaceFactory.BuildName("SPDistributedCache", new string[] { methodName, "CachedObjectHitCount" });
		}

		// Token: 0x060182F7 RID: 99063 RVA: 0x00920878 File Offset: 0x0091EA78
		public static string GetCachedObjectReadSize(string methodName)
		{
			return DiagnosticsDataNamespaceFactory.BuildName("SPDistributedCache", new string[] { methodName, "CachedObjectReadSize" });
		}

		// Token: 0x060182F8 RID: 99064 RVA: 0x009208A4 File Offset: 0x0091EAA4
		public static string GetCachedObjectWriteSize(string methodName)
		{
			return DiagnosticsDataNamespaceFactory.BuildName("SPDistributedCache", new string[] { methodName, "CachedObjectWriteSize" });
		}

		// Token: 0x060182F9 RID: 99065 RVA: 0x009208D0 File Offset: 0x0091EAD0
		public static string GetCachedObjectFailure(string methodName)
		{
			return DiagnosticsDataNamespaceFactory.BuildName("SPDistributedCache", new string[] { methodName, "CachedObjectFailure" });
		}

		// Token: 0x060182FA RID: 99066 RVA: 0x009208FC File Offset: 0x0091EAFC
		public static string GetCachedObjectsRequested(string methodName)
		{
			return DiagnosticsDataNamespaceFactory.BuildName("SPDistributedCache", new string[] { methodName, "CachedObjectsRequested" });
		}

		// Token: 0x060182FB RID: 99067 RVA: 0x00920928 File Offset: 0x0091EB28
		public static string GetCacheCallStack(string methodName)
		{
			return DiagnosticsDataNamespaceFactory.BuildName("SPDistributedCache", new string[] { methodName, "CallStack" });
		}

		// Token: 0x060182FC RID: 99068 RVA: 0x00920954 File Offset: 0x0091EB54
		public static string GetServiceCallName(string serviceEndPoint)
		{
			return DiagnosticsDataNamespaceFactory.BuildName("ServiceCall", new string[] { serviceEndPoint });
		}

		// Token: 0x060182FD RID: 99069 RVA: 0x00920978 File Offset: 0x0091EB78
		public static string GetSqlQueryDuration(string procedureName)
		{
			return DiagnosticsDataNamespaceFactory.BuildName("SqlQuery", new string[] { procedureName, "Duration" });
		}

		// Token: 0x060182FE RID: 99070 RVA: 0x009209A4 File Offset: 0x0091EBA4
		public static string GetSqlQueryText(string procedureName)
		{
			return DiagnosticsDataNamespaceFactory.BuildName("SqlQuery", new string[] { procedureName, "Text" });
		}

		// Token: 0x060182FF RID: 99071 RVA: 0x009209D0 File Offset: 0x0091EBD0
		public static string GetSqlLQueryLogicalReads(string procedureName)
		{
			return DiagnosticsDataNamespaceFactory.BuildName("SqlQuery", new string[] { procedureName, "NumLogicalReads" });
		}

		// Token: 0x06018300 RID: 99072 RVA: 0x009209FC File Offset: 0x0091EBFC
		public static string GetSqlLQueryCallStack(string procedureName)
		{
			return DiagnosticsDataNamespaceFactory.BuildName("SqlQuery", new string[] { procedureName, "CallStack" });
		}

		// Token: 0x06018301 RID: 99073 RVA: 0x00920A28 File Offset: 0x0091EC28
		public static string GetSqlLQueryPhysicalWrites(string procedureName)
		{
			return DiagnosticsDataNamespaceFactory.BuildName("SqlQuery", new string[] { procedureName, "NumPhysicalWrites" });
		}

		// Token: 0x06018302 RID: 99074 RVA: 0x00920A54 File Offset: 0x0091EC54
		public static string GetSqlLQuerySqlDuration(string procedureName)
		{
			return DiagnosticsDataNamespaceFactory.BuildName("SqlQuery", new string[] { procedureName, "SqlDuration" });
		}

		// Token: 0x06018303 RID: 99075 RVA: 0x00920A80 File Offset: 0x0091EC80
		public static string GetSqlLQuerySqlCPU(string procedureName)
		{
			return DiagnosticsDataNamespaceFactory.BuildName("SqlQuery", new string[] { procedureName, "SqlCPU" });
		}

		// Token: 0x06018304 RID: 99076 RVA: 0x00920AAC File Offset: 0x0091ECAC
		public static string GetSqlLQueryExecutionPlan(string procedureName)
		{
			return DiagnosticsDataNamespaceFactory.BuildName("SqlQuery", new string[] { procedureName, "ExecutionPlan" });
		}

		// Token: 0x06018305 RID: 99077 RVA: 0x00920AD8 File Offset: 0x0091ECD8
		public static string GetSqlLQueryIOStatistics(string procedureName)
		{
			return DiagnosticsDataNamespaceFactory.BuildName("SqlQuery", new string[] { procedureName, "IOStatistics" });
		}

		// Token: 0x06018306 RID: 99078 RVA: 0x00920B04 File Offset: 0x0091ED04
		internal static string BuildName(string namespaceName, params string[] names)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(namespaceName);
			stringBuilder.Append(".");
			foreach (string text in names)
			{
				stringBuilder.Append(text);
				stringBuilder.Append(".");
			}
			return stringBuilder.ToString(0, stringBuilder.Length - 1);
		}

		// Token: 0x0400F5DC RID: 62940
		public const string CurrentUser = "CurrentUser";

		// Token: 0x0400F5DD RID: 62941
		public const string ClientAddress = "ClientUserAddress";

		// Token: 0x0400F5DE RID: 62942
		public const string ExecutionTime = "ExecutionTime";

		// Token: 0x0400F5DF RID: 62943
		public const string FileLevel = "FileLevel";

		// Token: 0x0400F5E0 RID: 62944
		public const string CPUCycles = "CPUCycles";

		// Token: 0x0400F5E1 RID: 62945
		public const string CPUDuration = "CPUDuration";

		// Token: 0x0400F5E2 RID: 62946
		public const string CPU = "CPU";

		// Token: 0x0400F5E3 RID: 62947
		public const string Memory = "Memory";

		// Token: 0x0400F5E4 RID: 62948
		public const string ClaimsNamespace = "Claims";

		// Token: 0x0400F5E5 RID: 62949
		public const string ClaimsAuthenticationTime = "ClaimsAuthenticationTime";

		// Token: 0x0400F5E6 RID: 62950
		public const string ClaimsAuthenticationTimeType = "ClaimsAuthenticationTimeType";

		// Token: 0x0400F5E7 RID: 62951
		public const string SqlQueryPrefix = "SqlQuery";

		// Token: 0x0400F5E8 RID: 62952
		public const string ServiceCallPrefix = "ServiceCall";

		// Token: 0x0400F5E9 RID: 62953
		public const string LockWaitPrefix = "LockWait";

		// Token: 0x0400F5EA RID: 62954
		public const string SPRequestPrefix = "SPRequest";

		// Token: 0x0400F5EB RID: 62955
		public const string CriticalTracePrefix = "CriticalTrace";

		// Token: 0x0400F5EC RID: 62956
		public const string OutboundCallPrefix = "OutboundCall";

		// Token: 0x0400F5ED RID: 62957
		public const string SPDistributedCacheCounterPreFix = "SPDistributedCache";

		// Token: 0x0400F5EE RID: 62958
		public const string TotalDuration = "TotalDuration";

		// Token: 0x0400F5EF RID: 62959
		public const string TotalCount = "TotalCount";

		// Token: 0x0400F5F0 RID: 62960
		public const string Duration = "Duration";

		// Token: 0x0400F5F1 RID: 62961
		public const string CallStack = "CallStack";

		// Token: 0x0400F5F2 RID: 62962
		public const string NumOfLogicalReads = "NumLogicalReads";

		// Token: 0x0400F5F3 RID: 62963
		public const string PhysicalWrites = "NumPhysicalWrites";

		// Token: 0x0400F5F4 RID: 62964
		public const string SqlCPU = "SqlCPU";

		// Token: 0x0400F5F5 RID: 62965
		public const string SqlDuration = "SqlDuration";

		// Token: 0x0400F5F6 RID: 62966
		public const string SqlExecutionPlan = "ExecutionPlan";

		// Token: 0x0400F5F7 RID: 62967
		public const string TraceMessages = "TraceMessages";

		// Token: 0x0400F5F8 RID: 62968
		public const string Text = "Text";

		// Token: 0x0400F5F9 RID: 62969
		public const string Table = "Table";

		// Token: 0x0400F5FA RID: 62970
		public const string IOStatistics = "IOStatistics";

		// Token: 0x0400F5FB RID: 62971
		public const string CachedKey = "CachedKey";

		// Token: 0x0400F5FC RID: 62972
		public const string CachedObjectReadSize = "CachedObjectReadSize";

		// Token: 0x0400F5FD RID: 62973
		public const string CachedObjectWriteSize = "CachedObjectWriteSize";

		// Token: 0x0400F5FE RID: 62974
		public const string CachedObjectMissCount = "CachedObjectMissCount";

		// Token: 0x0400F5FF RID: 62975
		public const string CachedObjectHitCount = "CachedObjectHitCount";

		// Token: 0x0400F600 RID: 62976
		public const string CachedObjectFailure = "CachedObjectFailure";

		// Token: 0x0400F601 RID: 62977
		public const string CachedObjectsRequested = "CachedObjectsRequested";

		// Token: 0x0400F602 RID: 62978
		public const string CacheUsage = "CacheUsageName";

		// Token: 0x0400F603 RID: 62979
		public const string CacheMethod = "CacheMethod";

		// Token: 0x0400F604 RID: 62980
		public const string CacheOperationDuration = "CacheOperationDuration";

		// Token: 0x0400F605 RID: 62981
		public const string TotalCacheReads = "TotalCacheReads";

		// Token: 0x0400F606 RID: 62982
		public const string TotalCacheWrites = "TotalCacheWrites";

		// Token: 0x0400F607 RID: 62983
		public const string TotalCacheReadsDuration = "TotalCacheReadsDuration";

		// Token: 0x0400F608 RID: 62984
		public const string TotalCacheWritesDuration = "TotalCacheWritesDuration";

		// Token: 0x0400F609 RID: 62985
		public const string TotalCachesDuration = "TotalCacheWritesDuration";

		// Token: 0x0400F60A RID: 62986
		public const string TotalCacheReadsSize = "TotalCacheReadsSize";

		// Token: 0x0400F60B RID: 62987
		public const string TotalCacheWritesSize = "TotalCacheWritesSize";

		// Token: 0x0400F60C RID: 62988
		public const string TotalCacheMisses = "TotalCacheMisses";

		// Token: 0x0400F60D RID: 62989
		public const string TotalCacheHits = "TotalCacheHits";

		// Token: 0x0400F60E RID: 62990
		public const string TotalCacheFailures = "TotalCacheFailures";

		// Token: 0x0400F60F RID: 62991
		public const string TotalCachedObjectsRequested = "TotalCachedObjectsRequested";

		// Token: 0x0400F610 RID: 62992
		public const string HostBlobPrefix = "HostBlobStore";

		// Token: 0x0400F611 RID: 62993
		public const string ChangeQueriedBlobs = "ChangeQueriedBlobs";

		// Token: 0x0400F612 RID: 62994
		public const string ChangeQueriedBlobBytes = "ChangeQueriedBlobBytes";

		// Token: 0x0400F613 RID: 62995
		public const string ReadBlobs = "ReadBlobs";

		// Token: 0x0400F614 RID: 62996
		public const string ReadBlobBytes = "ReadBlobBytes";

		// Token: 0x0400F615 RID: 62997
		public const string EffectiveReadBlobBytes = "EffectiveReadBlobs";

		// Token: 0x0400F616 RID: 62998
		public const string WrittenBlobs = "WrittenBlobs";

		// Token: 0x0400F617 RID: 62999
		public const string WrittenBlobBytes = "WrittenBlobBytes";

		// Token: 0x0400F618 RID: 63000
		public const string EffectiveWrittenBlobBytes = "EffectiveWrittenBlobBytes";

		// Token: 0x0400F619 RID: 63001
		public const string DeletedBlobs = "DeletedBlobs";

		// Token: 0x0400F61A RID: 63002
		public static readonly string OutboundCallTotalCount = "OutboundCallTotalCount";

		// Token: 0x0400F61B RID: 63003
		public static readonly string OutboundCallTotalDuration = "OutboundCallTotalDuration";

		// Token: 0x0400F61C RID: 63004
		public static readonly string OutboundCallSlowestName = "OutboundCallSlowestName";

		// Token: 0x0400F61D RID: 63005
		public static readonly string OutboundCallSlowestDuration = "OutboundCallSlowestDuration";

		// Token: 0x0400F61E RID: 63006
		public static readonly string SqlQueryTotalDuration = DiagnosticsDataNamespaceFactory.BuildName("SqlQuery", new string[] { "TotalDuration" });

		// Token: 0x0400F61F RID: 63007
		public static readonly string SqlQueryCount = DiagnosticsDataNamespaceFactory.BuildName("SqlQuery", new string[] { "TotalCount" });

		// Token: 0x0400F620 RID: 63008
		public static readonly string ServiceCallTotalDuration = DiagnosticsDataNamespaceFactory.BuildName("ServiceCall", new string[] { "TotalDuration" });

		// Token: 0x0400F621 RID: 63009
		public static readonly string ServiceCallCount = DiagnosticsDataNamespaceFactory.BuildName("ServiceCall", new string[] { "TotalCount" });

		// Token: 0x0400F622 RID: 63010
		public static readonly string LockWaitTotalDuration = DiagnosticsDataNamespaceFactory.BuildName("LockWait", new string[] { "TotalDuration" });

		// Token: 0x0400F623 RID: 63011
		public static readonly string LockWaitCount = DiagnosticsDataNamespaceFactory.BuildName("LockWait", new string[] { "TotalCount" });

		// Token: 0x0400F624 RID: 63012
		public static readonly string SPRequestCount = DiagnosticsDataNamespaceFactory.BuildName("SPRequest", new string[] { "TotalCount" });

		// Token: 0x0400F625 RID: 63013
		public static readonly string CriticalTraceCount = DiagnosticsDataNamespaceFactory.BuildName("CriticalTrace", new string[] { "TotalCount" });

		// Token: 0x0400F626 RID: 63014
		public static readonly string CriticalTraceMessages = DiagnosticsDataNamespaceFactory.BuildName("CriticalTrace", new string[] { "TraceMessages" });

		// Token: 0x0400F627 RID: 63015
		public static readonly string NumOfLogicalReadsCount = DiagnosticsDataNamespaceFactory.BuildName("NumLogicalReads", new string[] { "TotalCount" });

		// Token: 0x0400F628 RID: 63016
		public static readonly string SqlQueryTotalLogicalReads = DiagnosticsDataNamespaceFactory.BuildName("SqlQuery", new string[] { "NumLogicalReads" });

		// Token: 0x0400F629 RID: 63017
		public static readonly string SPDistributedCacheTotalReads = DiagnosticsDataNamespaceFactory.BuildName("SPDistributedCache", new string[] { "TotalCacheReads" });

		// Token: 0x0400F62A RID: 63018
		public static readonly string SPDistributedCacheTotalWrites = DiagnosticsDataNamespaceFactory.BuildName("SPDistributedCache", new string[] { "TotalCacheWrites" });

		// Token: 0x0400F62B RID: 63019
		public static readonly string SPDistributedCacheReadsDuration = DiagnosticsDataNamespaceFactory.BuildName("SPDistributedCache", new string[] { "TotalCacheReadsDuration" });

		// Token: 0x0400F62C RID: 63020
		public static readonly string SPDistributedCacheWritesDuration = DiagnosticsDataNamespaceFactory.BuildName("SPDistributedCache", new string[] { "TotalCacheWritesDuration" });

		// Token: 0x0400F62D RID: 63021
		public static readonly string SPDistributedCacheWritesSize = DiagnosticsDataNamespaceFactory.BuildName("SPDistributedCache", new string[] { "TotalCacheWritesSize" });

		// Token: 0x0400F62E RID: 63022
		public static readonly string SPDistributedCacheReadsSize = DiagnosticsDataNamespaceFactory.BuildName("SPDistributedCache", new string[] { "TotalCacheReadsSize" });

		// Token: 0x0400F62F RID: 63023
		public static readonly string SPDistributedCacheMisses = DiagnosticsDataNamespaceFactory.BuildName("SPDistributedCache", new string[] { "TotalCacheMisses" });

		// Token: 0x0400F630 RID: 63024
		public static readonly string SPDistributedCacheHits = DiagnosticsDataNamespaceFactory.BuildName("SPDistributedCache", new string[] { "TotalCacheHits" });

		// Token: 0x0400F631 RID: 63025
		public static readonly string SPDistributedCacheFailures = DiagnosticsDataNamespaceFactory.BuildName("SPDistributedCache", new string[] { "TotalCacheFailures" });

		// Token: 0x0400F632 RID: 63026
		public static readonly string SPDistributedCachedObjectsRequested = DiagnosticsDataNamespaceFactory.BuildName("SPDistributedCache", new string[] { "TotalCachedObjectsRequested" });

		// Token: 0x0400F633 RID: 63027
		public static readonly string HBChangeQueriedBlobs = DiagnosticsDataNamespaceFactory.BuildName("HostBlobStore", new string[] { "ChangeQueriedBlobs" });

		// Token: 0x0400F634 RID: 63028
		public static readonly string HBChangeQueriedBlobBytes = DiagnosticsDataNamespaceFactory.BuildName("HostBlobStore", new string[] { "ChangeQueriedBlobBytes" });

		// Token: 0x0400F635 RID: 63029
		public static readonly string HBReadBlobs = DiagnosticsDataNamespaceFactory.BuildName("HostBlobStore", new string[] { "ReadBlobs" });

		// Token: 0x0400F636 RID: 63030
		public static readonly string HBReadBlobBytes = DiagnosticsDataNamespaceFactory.BuildName("HostBlobStore", new string[] { "ReadBlobBytes" });

		// Token: 0x0400F637 RID: 63031
		public static readonly string HBEffectiveReadBlobBytes = DiagnosticsDataNamespaceFactory.BuildName("HostBlobStore", new string[] { "EffectiveReadBlobs" });

		// Token: 0x0400F638 RID: 63032
		public static readonly string HBWrittenBlobs = DiagnosticsDataNamespaceFactory.BuildName("HostBlobStore", new string[] { "WrittenBlobs" });

		// Token: 0x0400F639 RID: 63033
		public static readonly string HBWrittenBlobBytes = DiagnosticsDataNamespaceFactory.BuildName("HostBlobStore", new string[] { "WrittenBlobBytes" });

		// Token: 0x0400F63A RID: 63034
		public static readonly string HBEffectiveWrittenBlobBytes = DiagnosticsDataNamespaceFactory.BuildName("HostBlobStore", new string[] { "EffectiveWrittenBlobBytes" });

		// Token: 0x0400F63B RID: 63035
		public static readonly string HBDeletedBlobs = DiagnosticsDataNamespaceFactory.BuildName("HostBlobStore", new string[] { "DeletedBlobs" });
	}
}
