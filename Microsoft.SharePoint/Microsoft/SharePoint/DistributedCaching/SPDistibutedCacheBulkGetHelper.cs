using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Permissions;
using System.Threading;
using Microsoft.ApplicationServer.Caching;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.DistributedCaching.Utilities;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.DistributedCaching
{
	// Token: 0x02001A1A RID: 6682
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	internal sealed class SPDistibutedCacheBulkGetHelper<T> : IDisposable
	{
		// Token: 0x06010CD0 RID: 68816 RVA: 0x0067FE2C File Offset: 0x0067E02C
		internal SPDistibutedCacheBulkGetHelper(byte[] secretKey, bool encrptyData, DataCache dataCachePointer, string usage)
		{
			this._encryptData = encrptyData;
			this._secretKey = secretKey;
			this._results = new Dictionary<string, T>();
			this._ObjectsByTags = new List<SPDistributedCachedObjectsByTagsInRegion<T>>();
			this._dataCachePointer = dataCachePointer;
			this._usage = usage;
		}

		// Token: 0x06010CD1 RID: 68817 RVA: 0x0067FE84 File Offset: 0x0067E084
		internal Dictionary<string, T> BulkGet(List<string> keys, List<string> augmentedKeys)
		{
			Dictionary<string, T> results;
			using (new SPMonitoredScope("SPDistibutedCacheBulkGetHelper::BulkGet::Total"))
			{
				this._results.Clear();
				int count = keys.Count;
				ManualResetEvent[] array = new ManualResetEvent[count];
				using (new SPMonitoredScope("SPDistibutedCacheBulkGetHelper::BulkGet::ThreadCreation"))
				{
					for (int i = 0; i < count; i++)
					{
						array[i] = new ManualResetEvent(false);
						ThreadProcParamsBulkGet threadProcParamsBulkGet = new ThreadProcParamsBulkGet();
						threadProcParamsBulkGet.key = keys[i];
						threadProcParamsBulkGet.Augmentedkey = augmentedKeys[i];
						threadProcParamsBulkGet.Event = array[i];
						threadProcParamsBulkGet.Usage = this._usage;
						threadProcParamsBulkGet.DiagnosticsState = SPDiagnosticsState.Current;
						ThreadPool.QueueUserWorkItem(new WaitCallback(this.ThreadProcBulkGet), threadProcParamsBulkGet);
					}
				}
				using (new SPMonitoredScope("SPDistibutedCacheBulkGetHelper::BulkGet::ThreadWait"))
				{
					WaitHandle.WaitAll(array);
				}
				results = this._results;
			}
			return results;
		}

		// Token: 0x06010CD2 RID: 68818 RVA: 0x0067FF9C File Offset: 0x0067E19C
		internal IEnumerable<SPDistributedCachedObjectsByTagsInRegion<T>> BulkGetByAnyTag(IEnumerable<SPDistributedCacheTagsRegionPair> tagsInRegion)
		{
			IEnumerable<SPDistributedCachedObjectsByTagsInRegion<T>> objectsByTags;
			using (new SPMonitoredScope("SPDistibutedCacheBulkGetHelper::BulkGetByAnyTag::Total"))
			{
				this._ObjectsByTags.Clear();
				int num = tagsInRegion.Count<SPDistributedCacheTagsRegionPair>();
				ManualResetEvent[] array = new ManualResetEvent[num];
				using (new SPMonitoredScope("SPDistibutedCacheBulkGetHelper::BulkGetByAnyTag::ThreadCreation"))
				{
					int num2 = 0;
					foreach (SPDistributedCacheTagsRegionPair spdistributedCacheTagsRegionPair in tagsInRegion)
					{
						array[num2] = new ManualResetEvent(false);
						ThreadProcParamsBulkGetByAnyTag threadProcParamsBulkGetByAnyTag = new ThreadProcParamsBulkGetByAnyTag();
						threadProcParamsBulkGetByAnyTag.Tags = spdistributedCacheTagsRegionPair.Tags;
						threadProcParamsBulkGetByAnyTag.Region = spdistributedCacheTagsRegionPair.Region;
						threadProcParamsBulkGetByAnyTag.AugmentedRegion = spdistributedCacheTagsRegionPair.AugmentedRegion;
						threadProcParamsBulkGetByAnyTag.Identifier = spdistributedCacheTagsRegionPair.Identifier;
						threadProcParamsBulkGetByAnyTag.Usage = this._usage;
						threadProcParamsBulkGetByAnyTag.Event = array[num2];
						threadProcParamsBulkGetByAnyTag.DiagnosticsState = SPDiagnosticsState.Current;
						threadProcParamsBulkGetByAnyTag.NumberOfObjectsRequestedPerTag = -1;
						ThreadPool.QueueUserWorkItem(new WaitCallback(this.ThreadProcBulkGetByAnyTag), threadProcParamsBulkGetByAnyTag);
						num2++;
					}
				}
				using (new SPMonitoredScope("SPDistibutedCacheBulkGetHelper::BulkGetByAnyTag::ThreadWait"))
				{
					WaitHandle.WaitAll(array);
				}
				objectsByTags = this._ObjectsByTags;
			}
			return objectsByTags;
		}

		// Token: 0x06010CD3 RID: 68819 RVA: 0x00680140 File Offset: 0x0067E340
		internal IEnumerable<SPDistributedCachedObjectsByTagsInRegion<T>> BulkGetByAnyTag(IEnumerable<SPDistributedCacheTagsRegionPair> tagsInRegion, int numberOfObjectsRequestedPerTag, Type valueType)
		{
			IEnumerable<SPDistributedCachedObjectsByTagsInRegion<T>> objectsByTags;
			using (new SPMonitoredScope("SPDistibutedCacheBulkGetHelper::BulkGetByAnyTag::Total"))
			{
				this._ObjectsByTags.Clear();
				int num = tagsInRegion.Count<SPDistributedCacheTagsRegionPair>();
				ManualResetEvent[] array = new ManualResetEvent[num];
				using (new SPMonitoredScope("SPDistibutedCacheBulkGetHelper::BulkGetByAnyTag::ThreadCreation"))
				{
					int num2 = 0;
					foreach (SPDistributedCacheTagsRegionPair spdistributedCacheTagsRegionPair in tagsInRegion)
					{
						array[num2] = new ManualResetEvent(false);
						ThreadProcParamsBulkGetByAnyTag threadProcParamsBulkGetByAnyTag = new ThreadProcParamsBulkGetByAnyTag();
						threadProcParamsBulkGetByAnyTag.Tags = spdistributedCacheTagsRegionPair.Tags;
						threadProcParamsBulkGetByAnyTag.Region = spdistributedCacheTagsRegionPair.Region;
						threadProcParamsBulkGetByAnyTag.AugmentedRegion = spdistributedCacheTagsRegionPair.AugmentedRegion;
						threadProcParamsBulkGetByAnyTag.Identifier = spdistributedCacheTagsRegionPair.Identifier;
						threadProcParamsBulkGetByAnyTag.Usage = this._usage;
						threadProcParamsBulkGetByAnyTag.Event = array[num2];
						threadProcParamsBulkGetByAnyTag.DiagnosticsState = SPDiagnosticsState.Current;
						threadProcParamsBulkGetByAnyTag.NumberOfObjectsRequestedPerTag = numberOfObjectsRequestedPerTag;
						ThreadPool.QueueUserWorkItem(new WaitCallback(this.ThreadProcBulkGetByAnyTagEx), threadProcParamsBulkGetByAnyTag);
						num2++;
					}
				}
				using (new SPMonitoredScope("SPDistibutedCacheBulkGetHelper::BulkGetByAnyTag::ThreadWait"))
				{
					WaitHandle.WaitAll(array);
				}
				objectsByTags = this._ObjectsByTags;
			}
			return objectsByTags;
		}

		// Token: 0x06010CD4 RID: 68820 RVA: 0x006802E4 File Offset: 0x0067E4E4
		private void ThreadProcBulkGet(object threadParams)
		{
			ThreadProcParamsBulkGet threadProcParamsBulkGet = (ThreadProcParamsBulkGet)threadParams;
			using (new SPAsyncThreadDiagnosticsContext(threadProcParamsBulkGet.DiagnosticsState))
			{
				using (SPDistributedCacheTelemetryData spdistributedCacheTelemetryData = new SPDistributedCacheTelemetryData(SPDistributedCachePerfCounterHelper.IsDevdashEnabled()))
				{
					try
					{
						object obj = this._dataCachePointer.Get(threadProcParamsBulkGet.Augmentedkey);
						if (obj == null)
						{
							SPDistributedCachePerfCounterHelper.SetTelemetryData(threadProcParamsBulkGet.Usage, threadProcParamsBulkGet.Augmentedkey, 0, CacheOperation.Miss, "ThreadProcBulkGet", spdistributedCacheTelemetryData);
							if (!this._results.ContainsKey(threadProcParamsBulkGet.key))
							{
								this._results.Add(threadProcParamsBulkGet.key, default(T));
							}
						}
						else
						{
							if (!this._results.ContainsKey(threadProcParamsBulkGet.key))
							{
								this._results.Add(threadProcParamsBulkGet.key, SPDistributedCacheUtils.PostProcessData<T>(this._secretKey, obj, this._encryptData));
							}
							SPDistributedCachePerfCounterHelper.SetTelemetryData(threadProcParamsBulkGet.Usage, threadProcParamsBulkGet.Augmentedkey, ((byte[])obj).Length, CacheOperation.Read, "ThreadProcBulkGet", spdistributedCacheTelemetryData);
						}
					}
					catch (Exception ex)
					{
						SPDistributedCachePerfCounterHelper.SetTelemetryData(threadProcParamsBulkGet.Usage, threadProcParamsBulkGet.Augmentedkey, 0, CacheOperation.ReadFailure, "ThreadProcBulkGet", 1, 0, spdistributedCacheTelemetryData, ex.ToString());
						ULS.SendTraceTag(2171477U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error occurred in ThreadProcBulkGet , usage '{0}' - Exception '{1}'.", new object[]
						{
							threadProcParamsBulkGet.Usage,
							ex.ToString()
						});
					}
					finally
					{
						threadProcParamsBulkGet.Event.Set();
					}
				}
			}
		}

		// Token: 0x06010CD5 RID: 68821 RVA: 0x006804AC File Offset: 0x0067E6AC
		private void ThreadProcBulkGetByAnyTag(object threadParams)
		{
			ThreadProcParamsBulkGetByAnyTag threadProcParamsBulkGetByAnyTag = (ThreadProcParamsBulkGetByAnyTag)threadParams;
			SPDistributedCachedObjectsByTagsInRegion<T> spdistributedCachedObjectsByTagsInRegion = new SPDistributedCachedObjectsByTagsInRegion<T>();
			spdistributedCachedObjectsByTagsInRegion.Region = threadProcParamsBulkGetByAnyTag.Region;
			spdistributedCachedObjectsByTagsInRegion.Identifier = threadProcParamsBulkGetByAnyTag.Identifier;
			using (new SPAsyncThreadDiagnosticsContext(threadProcParamsBulkGetByAnyTag.DiagnosticsState))
			{
				using (SPDistributedCacheTelemetryData spdistributedCacheTelemetryData = new SPDistributedCacheTelemetryData(SPDistributedCachePerfCounterHelper.IsDevdashEnabled()))
				{
					int num = 0;
					int num2 = 0;
					int num3 = 0;
					try
					{
						Dictionary<string, T> dictionary = new Dictionary<string, T>();
						IEnumerable<KeyValuePair<string, object>> objectsByAnyTag = this._dataCachePointer.GetObjectsByAnyTag(this.GetDataCacheTags(threadProcParamsBulkGetByAnyTag.Tags), threadProcParamsBulkGetByAnyTag.AugmentedRegion);
						if (objectsByAnyTag == null)
						{
							SPDistributedCachePerfCounterHelper.SetTelemetryData(threadProcParamsBulkGetByAnyTag.Usage, string.Empty, 0, CacheOperation.Miss, "ThreadProcBulkGetByAnyTag", 1, 0, spdistributedCacheTelemetryData);
						}
						else
						{
							foreach (KeyValuePair<string, object> keyValuePair in objectsByAnyTag)
							{
								num3++;
								byte[] array = keyValuePair.Value as byte[];
								if (array != null)
								{
									num2++;
									num += array.Length;
									if (!dictionary.ContainsKey(keyValuePair.Key))
									{
										dictionary.Add(keyValuePair.Key, SPDistributedCacheUtils.PostProcessData<T>(this._secretKey, keyValuePair.Value, this._encryptData));
									}
								}
							}
							SPDistributedCachePerfCounterHelper.SetTelemetryData(threadProcParamsBulkGetByAnyTag.Usage, string.Empty, num, CacheOperation.Read, "ThreadProcBulkGetByAnyTag", num3, num2, spdistributedCacheTelemetryData);
						}
						spdistributedCachedObjectsByTagsInRegion.Results = dictionary;
					}
					catch (Exception ex)
					{
						SPDistributedCachePerfCounterHelper.SetTelemetryData(threadProcParamsBulkGetByAnyTag.Usage, string.Empty, 0, CacheOperation.ReadFailure, "ThreadProcBulkGetByAnyTag", 1, 0, spdistributedCacheTelemetryData, ex.ToString());
						SPDistributedCacheException ex2 = ex as SPDistributedCacheException;
						if (ex2 != null)
						{
							spdistributedCachedObjectsByTagsInRegion.Exception = ex2;
						}
					}
					finally
					{
						using (this._ObjectsByTagsLock.AcquireWriterLock())
						{
							this._ObjectsByTags.Add(spdistributedCachedObjectsByTagsInRegion);
						}
						threadProcParamsBulkGetByAnyTag.Event.Set();
					}
				}
			}
		}

		// Token: 0x06010CD6 RID: 68822 RVA: 0x00680714 File Offset: 0x0067E914
		private void ThreadProcBulkGetByAnyTagEx(object threadParams)
		{
			ThreadProcParamsBulkGetByAnyTag threadProcParamsBulkGetByAnyTag = (ThreadProcParamsBulkGetByAnyTag)threadParams;
			SPDistributedCachedObjectsByTagsInRegion<T> spdistributedCachedObjectsByTagsInRegion = new SPDistributedCachedObjectsByTagsInRegion<T>();
			spdistributedCachedObjectsByTagsInRegion.Region = threadProcParamsBulkGetByAnyTag.Region;
			spdistributedCachedObjectsByTagsInRegion.Identifier = threadProcParamsBulkGetByAnyTag.Identifier;
			using (new SPAsyncThreadDiagnosticsContext(threadProcParamsBulkGetByAnyTag.DiagnosticsState))
			{
				using (SPDistributedCacheTelemetryData spdistributedCacheTelemetryData = new SPDistributedCacheTelemetryData(SPDistributedCachePerfCounterHelper.IsDevdashEnabled()))
				{
					int num = 0;
					int num2 = 0;
					int numberOfObjectsRequestedPerTag = threadProcParamsBulkGetByAnyTag.NumberOfObjectsRequestedPerTag;
					Dictionary<string, T> dictionary = new Dictionary<string, T>();
					int num3 = 0;
					try
					{
						IEnumerable<KeyValuePair<string, object>> objectsByAnyTag = this._dataCachePointer.GetObjectsByAnyTag(this.GetDataCacheTags(threadProcParamsBulkGetByAnyTag.Tags), threadProcParamsBulkGetByAnyTag.AugmentedRegion);
						if (objectsByAnyTag == null)
						{
							SPDistributedCachePerfCounterHelper.SetTelemetryData(threadProcParamsBulkGetByAnyTag.Usage, string.Empty, 0, CacheOperation.Miss, "ThreadProcBulkGetByAnyTag", 1, 0, spdistributedCacheTelemetryData);
						}
						else
						{
							foreach (KeyValuePair<string, object> keyValuePair in objectsByAnyTag)
							{
								if (num3 >= numberOfObjectsRequestedPerTag)
								{
									break;
								}
								num3++;
								byte[] array = keyValuePair.Value as byte[];
								if (array != null)
								{
									num2++;
									num += array.Length;
									if (!dictionary.ContainsKey(keyValuePair.Key))
									{
										dictionary.Add(keyValuePair.Key, SPDistributedCacheUtils.PostProcessData<T>(this._secretKey, keyValuePair.Value, this._encryptData));
									}
								}
							}
							SPDistributedCachePerfCounterHelper.SetTelemetryData(threadProcParamsBulkGetByAnyTag.Usage, string.Empty, num, CacheOperation.Read, "ThreadProcBulkGetByAnyTag", numberOfObjectsRequestedPerTag, num2, spdistributedCacheTelemetryData);
						}
						spdistributedCachedObjectsByTagsInRegion.Results = dictionary;
					}
					catch (Exception ex)
					{
						SPDistributedCachePerfCounterHelper.SetTelemetryData(threadProcParamsBulkGetByAnyTag.Usage, string.Empty, 0, CacheOperation.ReadFailure, "ThreadProcBulkGetByAnyTag", 1, 0, spdistributedCacheTelemetryData, ex.ToString());
						SPDistributedCacheException ex2 = ex as SPDistributedCacheException;
						if (ex2 != null)
						{
							spdistributedCachedObjectsByTagsInRegion.Exception = ex2;
						}
					}
					finally
					{
						using (this._ObjectsByTagsLock.AcquireWriterLock())
						{
							this._ObjectsByTags.Add(spdistributedCachedObjectsByTagsInRegion);
						}
						threadProcParamsBulkGetByAnyTag.Event.Set();
					}
				}
			}
		}

		// Token: 0x06010CD7 RID: 68823 RVA: 0x00680988 File Offset: 0x0067EB88
		private IEnumerable<DataCacheTag> GetDataCacheTags(IEnumerable<string> tags)
		{
			List<DataCacheTag> list = new List<DataCacheTag>();
			foreach (string text in tags)
			{
				list.Add(new DataCacheTag(text));
			}
			return list;
		}

		// Token: 0x06010CD8 RID: 68824 RVA: 0x006809DC File Offset: 0x0067EBDC
		public void Dispose()
		{
			if (this._ObjectsByTagsLock != null)
			{
				this._ObjectsByTagsLock.Dispose();
				this._ObjectsByTagsLock = null;
				GC.SuppressFinalize(this);
			}
		}

		// Token: 0x0400AC49 RID: 44105
		private Dictionary<string, T> _results;

		// Token: 0x0400AC4A RID: 44106
		private byte[] _secretKey;

		// Token: 0x0400AC4B RID: 44107
		private bool _encryptData;

		// Token: 0x0400AC4C RID: 44108
		private List<SPDistributedCachedObjectsByTagsInRegion<T>> _ObjectsByTags;

		// Token: 0x0400AC4D RID: 44109
		private SPReaderWriterLock _ObjectsByTagsLock = new SPReaderWriterLock("SPDistributedCacheBulkGetHelper", LockRecursionPolicy.SupportsRecursion, 5);

		// Token: 0x0400AC4E RID: 44110
		private DataCache _dataCachePointer;

		// Token: 0x0400AC4F RID: 44111
		private string _usage;
	}
}
