using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Threading;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02002722 RID: 10018
	internal class SPScaleOutDatabaseMap : IDisposable
	{
		// Token: 0x0601826A RID: 98922 RVA: 0x0091EABF File Offset: 0x0091CCBF
		public SPScaleOutDatabaseMap()
		{
			this.cacheLock = SPReaderWriterLock.Create("SPScaleOutDatabaseMapCacheLock", ULSCat.msoulscat_WSS_Database, 90000, LockRecursionPolicy.NoRecursion, -1);
			this.mapCache = new SPVolatileCache<Guid, SPScaleOutDatabaseMapEntries>("SPScaleOutDatabaseMapCache");
		}

		// Token: 0x1700746A RID: 29802
		// (get) Token: 0x0601826B RID: 98923 RVA: 0x0091EAF4 File Offset: 0x0091CCF4
		public static SPScaleOutDatabaseMap Local
		{
			get
			{
				if (SPScaleOutDatabaseMap.localInstance == null)
				{
					lock (SPScaleOutDatabaseMap.syncObject)
					{
						if (SPScaleOutDatabaseMap.localInstance == null)
						{
							SPScaleOutDatabaseMap.localInstance = new SPScaleOutDatabaseMap();
						}
					}
				}
				return SPScaleOutDatabaseMap.localInstance;
			}
		}

		// Token: 0x0601826C RID: 98924 RVA: 0x0091EB4C File Offset: 0x0091CD4C
		public SqlSession CreateSqlSession(ISPScaleOutDatabaseMapProvider mapProvider, byte[] compositeKey, Guid forceRefreshVersion, out Guid version)
		{
			SPScaleOutDatabaseMapEntry spscaleOutDatabaseMapEntry = this.GetMapEntry(mapProvider, compositeKey, forceRefreshVersion, out version);
			if (spscaleOutDatabaseMapEntry == null)
			{
				spscaleOutDatabaseMapEntry = this.GetMapEntry(mapProvider, compositeKey, version, out version);
				if (spscaleOutDatabaseMapEntry == null)
				{
					ULS.SendTraceTag(295365U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "A database range mapping cannot be found for composite key: {0}", new object[] { BitConverter.ToString(compositeKey) }));
					throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "ScaleOutDatabaseMappingsInconsistency", new object[0]));
				}
			}
			return new SqlSession(spscaleOutDatabaseMapEntry.DatabaseConnectionInformation.ConnectionString, SqlSessionIdentity.Process, 300, true, new bool?(spscaleOutDatabaseMapEntry.DatabaseConnectionInformation.IsSqlAzure), new SqlPartitionKey(compositeKey, compositeKey));
		}

		// Token: 0x0601826D RID: 98925 RVA: 0x0091EBFC File Offset: 0x0091CDFC
		public SqlSessionWithRange[] CreateSqlSessionsForRange(ISPScaleOutDatabaseMapProvider mapProvider, byte[] compositeKeyStart, byte[] compositeKeyEnd, out List<SPScaleOutDataRange> gaps, Guid forceRefreshVersion, out Guid version)
		{
			List<SqlSessionWithRange> list = this.CreateSqlSessionsForRangeInternal(mapProvider, compositeKeyStart, compositeKeyEnd, forceRefreshVersion, out version);
			gaps = SPScaleOutDatabaseMap.CheckSqlSessionRangeGap(compositeKeyStart, compositeKeyEnd, list);
			return list.ToArray();
		}

		// Token: 0x0601826E RID: 98926 RVA: 0x0091EC28 File Offset: 0x0091CE28
		public Guid GetCurrentForceRefreshTicket(ISPScaleOutDatabaseMapProvider mapProvider)
		{
			SPScaleOutDatabaseMapEntries mapCacheEntriesForProxy = this.GetMapCacheEntriesForProxy(mapProvider, Guid.Empty);
			return mapCacheEntriesForProxy.Version;
		}

		// Token: 0x0601826F RID: 98927 RVA: 0x0091EC48 File Offset: 0x0091CE48
		public SqlSessionWithRange[] CreateSqlSessionsForRangeNoCache(ISPScaleOutDatabaseMapProvider mapProvider, byte[] compositeKeyStart, byte[] compositeKeyEnd)
		{
			List<SqlSessionWithRange> list = this.CreateSqlSessionsForRangeInternal(mapProvider, compositeKeyStart, compositeKeyEnd);
			List<SPScaleOutDataRange> list2 = SPScaleOutDatabaseMap.CheckSqlSessionRangeGap(compositeKeyStart, compositeKeyEnd, list);
			if (list2.Count > 0)
			{
				SPScaleOutDatabaseMap.ThrowGapFound(compositeKeyStart, compositeKeyEnd);
			}
			return list.ToArray();
		}

		// Token: 0x06018270 RID: 98928 RVA: 0x0091EC7E File Offset: 0x0091CE7E
		public void Dispose()
		{
			if (!this.disposed)
			{
				this.cacheLock.Dispose();
				this.disposed = true;
			}
		}

		// Token: 0x06018271 RID: 98929 RVA: 0x0091EC9C File Offset: 0x0091CE9C
		private SPScaleOutDatabaseMapEntry GetMapEntry(ISPScaleOutDatabaseMapProvider mapProvider, byte[] compositeKey, Guid forceRefreshVersion, out Guid version)
		{
			SPScaleOutDatabaseMapEntry spscaleOutDatabaseMapEntry = null;
			SPScaleOutDatabaseMapEntries mapCacheEntriesForProxy = this.GetMapCacheEntriesForProxy(mapProvider, forceRefreshVersion);
			version = mapCacheEntriesForProxy.Version;
			IEnumerable<SPScaleOutDatabaseMapEntry> entries = mapCacheEntriesForProxy.Entries;
			spscaleOutDatabaseMapEntry = null;
			foreach (SPScaleOutDatabaseMapEntry spscaleOutDatabaseMapEntry2 in entries)
			{
				if (spscaleOutDatabaseMapEntry2.ServiceApplicationId == mapProvider.Id && SPScaleOutDatabaseMap.CompareCompositeKey(spscaleOutDatabaseMapEntry2.CompositeKeyStart, compositeKey) <= 0 && SPScaleOutDatabaseMap.CompareCompositeKey(spscaleOutDatabaseMapEntry2.CompositeKeyEnd, compositeKey) > 0)
				{
					spscaleOutDatabaseMapEntry = spscaleOutDatabaseMapEntry2;
					break;
				}
			}
			return spscaleOutDatabaseMapEntry;
		}

		// Token: 0x06018272 RID: 98930 RVA: 0x0091ED3C File Offset: 0x0091CF3C
		private List<SqlSessionWithRange> CreateSqlSessionsForRangeInternal(ISPScaleOutDatabaseMapProvider mapProvider, byte[] compositeKeyStart, byte[] compositeKeyEnd, Guid forceRefreshVersion, out Guid version)
		{
			SPScaleOutDatabaseMapEntries mapCacheEntriesForProxy = this.GetMapCacheEntriesForProxy(mapProvider, forceRefreshVersion);
			version = mapCacheEntriesForProxy.Version;
			IEnumerable<SPScaleOutDatabaseMapEntry> entries = mapCacheEntriesForProxy.Entries;
			return SPScaleOutDatabaseMap.CreateSqlSessionsFromDatabaseMapEntries(compositeKeyStart, compositeKeyEnd, entries);
		}

		// Token: 0x06018273 RID: 98931 RVA: 0x0091ED74 File Offset: 0x0091CF74
		private List<SqlSessionWithRange> CreateSqlSessionsForRangeInternal(ISPScaleOutDatabaseMapProvider mapProvider, byte[] compositeKeyStart, byte[] compositeKeyEnd)
		{
			IEnumerable<SPScaleOutDatabaseMapEntry> scaleOutDatabaseMap = mapProvider.GetScaleOutDatabaseMap();
			return SPScaleOutDatabaseMap.CreateSqlSessionsFromDatabaseMapEntries(compositeKeyStart, compositeKeyEnd, scaleOutDatabaseMap);
		}

		// Token: 0x06018274 RID: 98932 RVA: 0x0091ED90 File Offset: 0x0091CF90
		private SPScaleOutDatabaseMapEntries GetMapCacheEntriesForProxy(ISPScaleOutDatabaseMapProvider mapProvider, Guid forceRefreshVersion)
		{
			SPScaleOutDatabaseMapEntries spscaleOutDatabaseMapEntries = null;
			DateTime utcNow = DateTime.UtcNow;
			this.mapCache.TryGetValue(mapProvider.Id, out spscaleOutDatabaseMapEntries);
			if (this.DoesRequireRefresh(spscaleOutDatabaseMapEntries, forceRefreshVersion, utcNow))
			{
				using (this.cacheLock.AcquireWriterLock())
				{
					this.mapCache.TryGetValue(mapProvider.Id, out spscaleOutDatabaseMapEntries);
					if (this.DoesRequireRefresh(spscaleOutDatabaseMapEntries, forceRefreshVersion, utcNow))
					{
						ULS.SendTraceTag(295367U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "The scale out database mappings cache is getting refreshed for service id {0}.", new object[] { mapProvider.Id }));
						IList<SPScaleOutDatabaseMapEntry> scaleOutDatabaseMap = mapProvider.GetScaleOutDatabaseMap();
						spscaleOutDatabaseMapEntries = new SPScaleOutDatabaseMapEntries();
						spscaleOutDatabaseMapEntries.Entries.AddRange(scaleOutDatabaseMap);
						string text = SPScaleOutDatabaseMap.CreateDatabaseMapStateString(spscaleOutDatabaseMapEntries);
						this.mapCache[mapProvider.Id] = spscaleOutDatabaseMapEntries;
						ULS.SendTraceTag(295368U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "The scale out database mappings cache has been refreshed for service id {0}. The new mappings are as follows: {1}", new object[] { mapProvider.Id, text }));
					}
				}
			}
			return spscaleOutDatabaseMapEntries;
		}

		// Token: 0x06018275 RID: 98933 RVA: 0x0091EEC0 File Offset: 0x0091D0C0
		private bool DoesRequireRefresh(SPScaleOutDatabaseMapEntries mapEntries, Guid forceRefreshVersion, DateTime now)
		{
			return mapEntries == null || now - mapEntries.CreationTime > SPScaleOutDatabaseMap.DatabasesConnectionInformationRenewalInterval || (forceRefreshVersion != Guid.Empty && forceRefreshVersion == mapEntries.Version);
		}

		// Token: 0x06018276 RID: 98934 RVA: 0x0091EEFC File Offset: 0x0091D0FC
		public static int CompareCompositeKey(byte[] first, byte[] second)
		{
			int num = 0;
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
							num = ((num2 == first.Length) ? (-1) : 1);
							break;
						}
					}
				}
			}
			return num;
		}

		// Token: 0x06018277 RID: 98935 RVA: 0x0091EF80 File Offset: 0x0091D180
		private static string CreateDatabaseMapStateString(SPScaleOutDatabaseMapEntries mapEntries)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (SPScaleOutDatabaseMapEntry spscaleOutDatabaseMapEntry in mapEntries.Entries)
			{
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "For database {0}: range start {1}, range end {2}.", new object[]
				{
					SqlSession.GetConnectionStringForLogging(spscaleOutDatabaseMapEntry.DatabaseConnectionInformation.ConnectionString),
					(spscaleOutDatabaseMapEntry.CompositeKeyStart == null) ? "NULL" : BitConverter.ToString(spscaleOutDatabaseMapEntry.CompositeKeyStart),
					(spscaleOutDatabaseMapEntry.CompositeKeyEnd == null) ? "NULL" : BitConverter.ToString(spscaleOutDatabaseMapEntry.CompositeKeyEnd)
				});
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06018278 RID: 98936 RVA: 0x0091F040 File Offset: 0x0091D240
		private static void ThrowGapFound(byte[] compositeKeyStart, byte[] compositeKeyEnd)
		{
			ULS.SendTraceTag(295366U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "A set of databases covering the whole range introduced by the composite key interval: from {0} to {1} cannot be found.", new object[]
			{
				BitConverter.ToString(compositeKeyStart),
				(compositeKeyEnd == null) ? "null" : BitConverter.ToString(compositeKeyEnd)
			}));
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "ScaleOutDatabaseMappingsInconsistency", new object[0]));
		}

		// Token: 0x06018279 RID: 98937 RVA: 0x0091F0AC File Offset: 0x0091D2AC
		private static List<SqlSessionWithRange> CreateSqlSessionsFromDatabaseMapEntries(byte[] compositeKeyStart, byte[] compositeKeyEnd, IEnumerable<SPScaleOutDatabaseMapEntry> mapEntries)
		{
			List<SqlSessionWithRange> list = new List<SqlSessionWithRange>();
			foreach (SPScaleOutDatabaseMapEntry spscaleOutDatabaseMapEntry in mapEntries)
			{
				if (SPScaleOutDatabaseMap.CompareCompositeKey(compositeKeyStart, spscaleOutDatabaseMapEntry.CompositeKeyEnd) < 0 && SPScaleOutDatabaseMap.CompareCompositeKey(compositeKeyEnd, spscaleOutDatabaseMapEntry.CompositeKeyStart) > 0)
				{
					SqlSession sqlSession = new SqlSession(spscaleOutDatabaseMapEntry.DatabaseConnectionInformation.ConnectionString, SqlSessionIdentity.Process, 300, true, new bool?(spscaleOutDatabaseMapEntry.DatabaseConnectionInformation.IsSqlAzure), new SqlPartitionKey(compositeKeyStart, compositeKeyEnd));
					list.Add(new SqlSessionWithRange(sqlSession, spscaleOutDatabaseMapEntry.CompositeKeyStart, spscaleOutDatabaseMapEntry.CompositeKeyEnd));
				}
			}
			return list;
		}

		// Token: 0x0601827A RID: 98938 RVA: 0x0091F170 File Offset: 0x0091D370
		private static List<SPScaleOutDataRange> CheckSqlSessionRangeGap(byte[] compositeKeyStart, byte[] compositeKeyEnd, List<SqlSessionWithRange> sqlSessions)
		{
			List<SPScaleOutDataRange> list = new List<SPScaleOutDataRange>();
			if (sqlSessions.Count > 0)
			{
				sqlSessions.Sort((SqlSessionWithRange range1, SqlSessionWithRange range2) => SPScaleOutDatabaseMap.CompareCompositeKey(range1.RangeStart, range2.RangeStart));
				if (SPScaleOutDatabaseMap.CompareCompositeKey(sqlSessions[0].RangeStart, compositeKeyStart) > 0)
				{
					list.Add(new SPScaleOutDataRange(compositeKeyStart, sqlSessions[0].RangeStart, null, SPScaleOutDatabaseSubRangeMode.ReadWrite, null, SPScaleOutDatabaseSubRangeMode.ReadWrite));
				}
				if (SPScaleOutDatabaseMap.CompareCompositeKey(sqlSessions[sqlSessions.Count - 1].RangeEnd, compositeKeyEnd) < 0)
				{
					list.Add(new SPScaleOutDataRange(sqlSessions[sqlSessions.Count - 1].RangeEnd, compositeKeyEnd, null, SPScaleOutDatabaseSubRangeMode.ReadWrite, null, SPScaleOutDatabaseSubRangeMode.ReadWrite));
				}
				SqlSessionWithRange sqlSessionWithRange = null;
				using (List<SqlSessionWithRange>.Enumerator enumerator = sqlSessions.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						SqlSessionWithRange sqlSessionWithRange2 = enumerator.Current;
						if (sqlSessionWithRange != null && SPScaleOutDatabaseMap.CompareCompositeKey(sqlSessionWithRange.RangeEnd, sqlSessionWithRange2.RangeStart) != 0)
						{
							list.Add(new SPScaleOutDataRange(sqlSessionWithRange.RangeEnd, sqlSessionWithRange2.RangeStart, null, SPScaleOutDatabaseSubRangeMode.ReadWrite, null, SPScaleOutDatabaseSubRangeMode.ReadWrite));
						}
						sqlSessionWithRange = sqlSessionWithRange2;
					}
					return list;
				}
			}
			list.Add(new SPScaleOutDataRange(compositeKeyStart, compositeKeyEnd, null, SPScaleOutDatabaseSubRangeMode.ReadWrite, null, SPScaleOutDatabaseSubRangeMode.ReadWrite));
			return list;
		}

		// Token: 0x0400F59D RID: 62877
		private const int LockTimeOut = 90000;

		// Token: 0x0400F59E RID: 62878
		public const int DefaultScriptCommandTimeout = 300;

		// Token: 0x0400F59F RID: 62879
		private static readonly TimeSpan DatabasesConnectionInformationRenewalInterval = TimeSpan.FromHours(1.0);

		// Token: 0x0400F5A0 RID: 62880
		private ISPReaderWriterLock cacheLock;

		// Token: 0x0400F5A1 RID: 62881
		private SPVolatileCache<Guid, SPScaleOutDatabaseMapEntries> mapCache;

		// Token: 0x0400F5A2 RID: 62882
		private bool disposed;

		// Token: 0x0400F5A3 RID: 62883
		private static SPScaleOutDatabaseMap localInstance;

		// Token: 0x0400F5A4 RID: 62884
		private static object syncObject = new object();
	}
}
