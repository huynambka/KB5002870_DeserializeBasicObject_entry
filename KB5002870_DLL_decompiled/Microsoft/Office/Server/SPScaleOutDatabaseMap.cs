using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Threading;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server;

internal class SPScaleOutDatabaseMap : IDisposable
{
	private const int LockTimeOut = 90000;

	public const int DefaultScriptCommandTimeout = 300;

	private static readonly TimeSpan DatabasesConnectionInformationRenewalInterval = TimeSpan.FromHours(1.0);

	private ISPReaderWriterLock cacheLock;

	private SPVolatileCache<Guid, SPScaleOutDatabaseMapEntries> mapCache;

	private bool disposed;

	private static SPScaleOutDatabaseMap localInstance;

	private static object syncObject = new object();

	public static SPScaleOutDatabaseMap Local
	{
		get
		{
			if (localInstance == null)
			{
				lock (syncObject)
				{
					if (localInstance == null)
					{
						localInstance = new SPScaleOutDatabaseMap();
					}
				}
			}
			return localInstance;
		}
	}

	public SPScaleOutDatabaseMap()
	{
		cacheLock = SPReaderWriterLock.Create("SPScaleOutDatabaseMapCacheLock", ULSCat.msoulscat_WSS_Database, 90000, LockRecursionPolicy.NoRecursion, -1);
		mapCache = new SPVolatileCache<Guid, SPScaleOutDatabaseMapEntries>("SPScaleOutDatabaseMapCache");
	}

	public SqlSession CreateSqlSession(ISPScaleOutDatabaseMapProvider mapProvider, byte[] compositeKey, Guid forceRefreshVersion, out Guid version)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		SPScaleOutDatabaseMapEntry mapEntry = GetMapEntry(mapProvider, compositeKey, forceRefreshVersion, out version);
		if (mapEntry == null)
		{
			mapEntry = GetMapEntry(mapProvider, compositeKey, version, out version);
			if (mapEntry == null)
			{
				ULS.SendTraceTag(295365u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "A database range mapping cannot be found for composite key: {0}", new object[1] { BitConverter.ToString(compositeKey) }));
				throw new SPException(StringResourceManager.GetString("ScaleOutDatabaseMappingsInconsistency"));
			}
		}
		return new SqlSession(mapEntry.DatabaseConnectionInformation.ConnectionString, SqlSessionIdentity.Process, 300, bindReqGuid: true, mapEntry.DatabaseConnectionInformation.IsSqlAzure, new SqlPartitionKey(compositeKey, compositeKey));
	}

	public SqlSessionWithRange[] CreateSqlSessionsForRange(ISPScaleOutDatabaseMapProvider mapProvider, byte[] compositeKeyStart, byte[] compositeKeyEnd, out List<SPScaleOutDataRange> gaps, Guid forceRefreshVersion, out Guid version)
	{
		List<SqlSessionWithRange> list = CreateSqlSessionsForRangeInternal(mapProvider, compositeKeyStart, compositeKeyEnd, forceRefreshVersion, out version);
		gaps = CheckSqlSessionRangeGap(compositeKeyStart, compositeKeyEnd, list);
		return list.ToArray();
	}

	public Guid GetCurrentForceRefreshTicket(ISPScaleOutDatabaseMapProvider mapProvider)
	{
		SPScaleOutDatabaseMapEntries mapCacheEntriesForProxy = GetMapCacheEntriesForProxy(mapProvider, Guid.Empty);
		return mapCacheEntriesForProxy.Version;
	}

	public SqlSessionWithRange[] CreateSqlSessionsForRangeNoCache(ISPScaleOutDatabaseMapProvider mapProvider, byte[] compositeKeyStart, byte[] compositeKeyEnd)
	{
		List<SqlSessionWithRange> list = CreateSqlSessionsForRangeInternal(mapProvider, compositeKeyStart, compositeKeyEnd);
		List<SPScaleOutDataRange> list2 = CheckSqlSessionRangeGap(compositeKeyStart, compositeKeyEnd, list);
		if (list2.Count > 0)
		{
			ThrowGapFound(compositeKeyStart, compositeKeyEnd);
		}
		return list.ToArray();
	}

	public void Dispose()
	{
		if (!disposed)
		{
			cacheLock.Dispose();
			disposed = true;
		}
	}

	private SPScaleOutDatabaseMapEntry GetMapEntry(ISPScaleOutDatabaseMapProvider mapProvider, byte[] compositeKey, Guid forceRefreshVersion, out Guid version)
	{
		SPScaleOutDatabaseMapEntry sPScaleOutDatabaseMapEntry = null;
		IEnumerable<SPScaleOutDatabaseMapEntry> enumerable = null;
		SPScaleOutDatabaseMapEntries mapCacheEntriesForProxy = GetMapCacheEntriesForProxy(mapProvider, forceRefreshVersion);
		version = mapCacheEntriesForProxy.Version;
		enumerable = mapCacheEntriesForProxy.Entries;
		sPScaleOutDatabaseMapEntry = null;
		foreach (SPScaleOutDatabaseMapEntry item in enumerable)
		{
			if (item.ServiceApplicationId == mapProvider.Id && CompareCompositeKey(item.CompositeKeyStart, compositeKey) <= 0 && CompareCompositeKey(item.CompositeKeyEnd, compositeKey) > 0)
			{
				sPScaleOutDatabaseMapEntry = item;
				break;
			}
		}
		return sPScaleOutDatabaseMapEntry;
	}

	private List<SqlSessionWithRange> CreateSqlSessionsForRangeInternal(ISPScaleOutDatabaseMapProvider mapProvider, byte[] compositeKeyStart, byte[] compositeKeyEnd, Guid forceRefreshVersion, out Guid version)
	{
		IEnumerable<SPScaleOutDatabaseMapEntry> enumerable = null;
		SPScaleOutDatabaseMapEntries mapCacheEntriesForProxy = GetMapCacheEntriesForProxy(mapProvider, forceRefreshVersion);
		version = mapCacheEntriesForProxy.Version;
		enumerable = mapCacheEntriesForProxy.Entries;
		return CreateSqlSessionsFromDatabaseMapEntries(compositeKeyStart, compositeKeyEnd, enumerable);
	}

	private List<SqlSessionWithRange> CreateSqlSessionsForRangeInternal(ISPScaleOutDatabaseMapProvider mapProvider, byte[] compositeKeyStart, byte[] compositeKeyEnd)
	{
		IEnumerable<SPScaleOutDatabaseMapEntry> scaleOutDatabaseMap = mapProvider.GetScaleOutDatabaseMap();
		return CreateSqlSessionsFromDatabaseMapEntries(compositeKeyStart, compositeKeyEnd, scaleOutDatabaseMap);
	}

	private SPScaleOutDatabaseMapEntries GetMapCacheEntriesForProxy(ISPScaleOutDatabaseMapProvider mapProvider, Guid forceRefreshVersion)
	{
		SPScaleOutDatabaseMapEntries retval = null;
		DateTime utcNow = DateTime.UtcNow;
		mapCache.TryGetValue(mapProvider.Id, out retval);
		if (DoesRequireRefresh(retval, forceRefreshVersion, utcNow))
		{
			using (cacheLock.AcquireWriterLock())
			{
				mapCache.TryGetValue(mapProvider.Id, out retval);
				if (DoesRequireRefresh(retval, forceRefreshVersion, utcNow))
				{
					ULS.SendTraceTag(295367u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "The scale out database mappings cache is getting refreshed for service id {0}.", new object[1] { mapProvider.Id }));
					IList<SPScaleOutDatabaseMapEntry> scaleOutDatabaseMap = mapProvider.GetScaleOutDatabaseMap();
					retval = new SPScaleOutDatabaseMapEntries();
					retval.Entries.AddRange(scaleOutDatabaseMap);
					string text = CreateDatabaseMapStateString(retval);
					mapCache[mapProvider.Id] = retval;
					ULS.SendTraceTag(295368u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "The scale out database mappings cache has been refreshed for service id {0}. The new mappings are as follows: {1}", new object[2] { mapProvider.Id, text }));
				}
			}
		}
		return retval;
	}

	private bool DoesRequireRefresh(SPScaleOutDatabaseMapEntries mapEntries, Guid forceRefreshVersion, DateTime now)
	{
		if (mapEntries != null && !(now - mapEntries.CreationTime > DatabasesConnectionInformationRenewalInterval))
		{
			if (forceRefreshVersion != Guid.Empty)
			{
				return forceRefreshVersion == mapEntries.Version;
			}
			return false;
		}
		return true;
	}

	public static int CompareCompositeKey(byte[] first, byte[] second)
	{
		int num = 0;
		checked
		{
			if (first == null)
			{
				if (second != null)
				{
					num = 1;
				}
			}
			else if (second == null)
			{
				num = -1;
			}
			else
			{
				int num2 = first.Length;
				byte[] array = second;
				if (first.Length > second.Length)
				{
					num2 = second.Length;
					array = first;
				}
				for (int i = 0; i < num2; i++)
				{
					int num3 = first[i].CompareTo(second[i]);
					if (num3 != 0)
					{
						num = num3;
						break;
					}
				}
				if (num == 0)
				{
					for (int j = num2; j < array.Length; j++)
					{
						if (array[j] != 0)
						{
							num = ((num2 != first.Length) ? 1 : (-1));
							break;
						}
					}
				}
			}
			return num;
		}
	}

	private static string CreateDatabaseMapStateString(SPScaleOutDatabaseMapEntries mapEntries)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (SPScaleOutDatabaseMapEntry entry in mapEntries.Entries)
		{
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "For database {0}: range start {1}, range end {2}.", new object[3]
			{
				SqlSession.GetConnectionStringForLogging(entry.DatabaseConnectionInformation.ConnectionString),
				(entry.CompositeKeyStart == null) ? "NULL" : BitConverter.ToString(entry.CompositeKeyStart),
				(entry.CompositeKeyEnd == null) ? "NULL" : BitConverter.ToString(entry.CompositeKeyEnd)
			});
		}
		return stringBuilder.ToString();
	}

	private static void ThrowGapFound(byte[] compositeKeyStart, byte[] compositeKeyEnd)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(295366u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "A set of databases covering the whole range introduced by the composite key interval: from {0} to {1} cannot be found.", new object[2]
		{
			BitConverter.ToString(compositeKeyStart),
			(compositeKeyEnd == null) ? "null" : BitConverter.ToString(compositeKeyEnd)
		}));
		throw new SPException(StringResourceManager.GetString("ScaleOutDatabaseMappingsInconsistency"));
	}

	private static List<SqlSessionWithRange> CreateSqlSessionsFromDatabaseMapEntries(byte[] compositeKeyStart, byte[] compositeKeyEnd, IEnumerable<SPScaleOutDatabaseMapEntry> mapEntries)
	{
		List<SqlSessionWithRange> list = new List<SqlSessionWithRange>();
		foreach (SPScaleOutDatabaseMapEntry mapEntry in mapEntries)
		{
			if (CompareCompositeKey(compositeKeyStart, mapEntry.CompositeKeyEnd) < 0 && CompareCompositeKey(compositeKeyEnd, mapEntry.CompositeKeyStart) > 0)
			{
				SqlSession sqlSession = new SqlSession(mapEntry.DatabaseConnectionInformation.ConnectionString, SqlSessionIdentity.Process, 300, bindReqGuid: true, mapEntry.DatabaseConnectionInformation.IsSqlAzure, new SqlPartitionKey(compositeKeyStart, compositeKeyEnd));
				list.Add(new SqlSessionWithRange(sqlSession, mapEntry.CompositeKeyStart, mapEntry.CompositeKeyEnd));
			}
		}
		return list;
	}

	private static List<SPScaleOutDataRange> CheckSqlSessionRangeGap(byte[] compositeKeyStart, byte[] compositeKeyEnd, List<SqlSessionWithRange> sqlSessions)
	{
		List<SPScaleOutDataRange> list = new List<SPScaleOutDataRange>();
		checked
		{
			if (sqlSessions.Count > 0)
			{
				sqlSessions.Sort((SqlSessionWithRange range1, SqlSessionWithRange range2) => CompareCompositeKey(range1.RangeStart, range2.RangeStart));
				if (CompareCompositeKey(sqlSessions[0].RangeStart, compositeKeyStart) > 0)
				{
					list.Add(new SPScaleOutDataRange(compositeKeyStart, sqlSessions[0].RangeStart, null, SPScaleOutDatabaseSubRangeMode.ReadWrite, null, SPScaleOutDatabaseSubRangeMode.ReadWrite));
				}
				if (CompareCompositeKey(sqlSessions[sqlSessions.Count - 1].RangeEnd, compositeKeyEnd) < 0)
				{
					list.Add(new SPScaleOutDataRange(sqlSessions[sqlSessions.Count - 1].RangeEnd, compositeKeyEnd, null, SPScaleOutDatabaseSubRangeMode.ReadWrite, null, SPScaleOutDatabaseSubRangeMode.ReadWrite));
				}
				SqlSessionWithRange sqlSessionWithRange = null;
				foreach (SqlSessionWithRange sqlSession in sqlSessions)
				{
					if (sqlSessionWithRange != null && CompareCompositeKey(sqlSessionWithRange.RangeEnd, sqlSession.RangeStart) != 0)
					{
						list.Add(new SPScaleOutDataRange(sqlSessionWithRange.RangeEnd, sqlSession.RangeStart, null, SPScaleOutDatabaseSubRangeMode.ReadWrite, null, SPScaleOutDatabaseSubRangeMode.ReadWrite));
					}
					sqlSessionWithRange = sqlSession;
				}
			}
			else
			{
				list.Add(new SPScaleOutDataRange(compositeKeyStart, compositeKeyEnd, null, SPScaleOutDatabaseSubRangeMode.ReadWrite, null, SPScaleOutDatabaseSubRangeMode.ReadWrite));
			}
			return list;
		}
	}
}
