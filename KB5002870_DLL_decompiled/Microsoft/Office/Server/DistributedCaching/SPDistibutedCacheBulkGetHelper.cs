using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Permissions;
using System.Threading;
using Microsoft.ApplicationServer.Caching;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.DistributedCaching.Utilities;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.DistributedCaching;

[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
internal sealed class SPDistibutedCacheBulkGetHelper<T> : IDisposable
{
	private Dictionary<string, T> _results;

	private byte[] _secretKey;

	private bool _encryptData;

	private List<SPDistributedCachedObjectsByTagsInRegion<T>> _ObjectsByTags;

	private SPReaderWriterLock _ObjectsByTagsLock = new SPReaderWriterLock("SPDistributedCacheBulkGetHelper", LockRecursionPolicy.SupportsRecursion, 5);

	private DataCache _dataCachePointer;

	private string _usage;

	internal SPDistibutedCacheBulkGetHelper(byte[] secretKey, bool encrptyData, DataCache dataCachePointer, string usage)
	{
		_encryptData = encrptyData;
		_secretKey = secretKey;
		_results = new Dictionary<string, T>();
		_ObjectsByTags = new List<SPDistributedCachedObjectsByTagsInRegion<T>>();
		_dataCachePointer = dataCachePointer;
		_usage = usage;
	}

	internal Dictionary<string, T> BulkGet(List<string> keys, List<string> augmentedKeys)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("SPDistibutedCacheBulkGetHelper::BulkGet::Total");
		try
		{
			_results.Clear();
			int count = keys.Count;
			ManualResetEvent[] array = new ManualResetEvent[count];
			SPMonitoredScope val2 = new SPMonitoredScope("SPDistibutedCacheBulkGetHelper::BulkGet::ThreadCreation");
			try
			{
				for (int i = 0; i < count; i = checked(i + 1))
				{
					array[i] = new ManualResetEvent(initialState: false);
					ThreadProcParamsBulkGet threadProcParamsBulkGet = new ThreadProcParamsBulkGet();
					threadProcParamsBulkGet.key = keys[i];
					threadProcParamsBulkGet.Augmentedkey = augmentedKeys[i];
					threadProcParamsBulkGet.Event = array[i];
					threadProcParamsBulkGet.Usage = _usage;
					threadProcParamsBulkGet.DiagnosticsState = SPDiagnosticsState.Current;
					ThreadPool.QueueUserWorkItem(ThreadProcBulkGet, threadProcParamsBulkGet);
				}
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
			SPMonitoredScope val3 = new SPMonitoredScope("SPDistibutedCacheBulkGetHelper::BulkGet::ThreadWait");
			try
			{
				WaitHandle.WaitAll(array);
			}
			finally
			{
				((IDisposable)val3)?.Dispose();
			}
			return _results;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal IEnumerable<SPDistributedCachedObjectsByTagsInRegion<T>> BulkGetByAnyTag(IEnumerable<SPDistributedCacheTagsRegionPair> tagsInRegion)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("SPDistibutedCacheBulkGetHelper::BulkGetByAnyTag::Total");
		try
		{
			_ObjectsByTags.Clear();
			int num = tagsInRegion.Count();
			ManualResetEvent[] array = new ManualResetEvent[num];
			SPMonitoredScope val2 = new SPMonitoredScope("SPDistibutedCacheBulkGetHelper::BulkGetByAnyTag::ThreadCreation");
			try
			{
				int num2 = 0;
				foreach (SPDistributedCacheTagsRegionPair item in tagsInRegion)
				{
					array[num2] = new ManualResetEvent(initialState: false);
					ThreadProcParamsBulkGetByAnyTag threadProcParamsBulkGetByAnyTag = new ThreadProcParamsBulkGetByAnyTag();
					threadProcParamsBulkGetByAnyTag.Tags = item.Tags;
					threadProcParamsBulkGetByAnyTag.Region = item.Region;
					threadProcParamsBulkGetByAnyTag.AugmentedRegion = item.AugmentedRegion;
					threadProcParamsBulkGetByAnyTag.Identifier = item.Identifier;
					threadProcParamsBulkGetByAnyTag.Usage = _usage;
					threadProcParamsBulkGetByAnyTag.Event = array[num2];
					threadProcParamsBulkGetByAnyTag.DiagnosticsState = SPDiagnosticsState.Current;
					threadProcParamsBulkGetByAnyTag.NumberOfObjectsRequestedPerTag = -1;
					ThreadPool.QueueUserWorkItem(ThreadProcBulkGetByAnyTag, threadProcParamsBulkGetByAnyTag);
					num2 = checked(num2 + 1);
				}
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
			SPMonitoredScope val3 = new SPMonitoredScope("SPDistibutedCacheBulkGetHelper::BulkGetByAnyTag::ThreadWait");
			try
			{
				WaitHandle.WaitAll(array);
			}
			finally
			{
				((IDisposable)val3)?.Dispose();
			}
			return _ObjectsByTags;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal IEnumerable<SPDistributedCachedObjectsByTagsInRegion<T>> BulkGetByAnyTag(IEnumerable<SPDistributedCacheTagsRegionPair> tagsInRegion, int numberOfObjectsRequestedPerTag, Type valueType)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("SPDistibutedCacheBulkGetHelper::BulkGetByAnyTag::Total");
		try
		{
			_ObjectsByTags.Clear();
			int num = tagsInRegion.Count();
			ManualResetEvent[] array = new ManualResetEvent[num];
			SPMonitoredScope val2 = new SPMonitoredScope("SPDistibutedCacheBulkGetHelper::BulkGetByAnyTag::ThreadCreation");
			try
			{
				int num2 = 0;
				foreach (SPDistributedCacheTagsRegionPair item in tagsInRegion)
				{
					array[num2] = new ManualResetEvent(initialState: false);
					ThreadProcParamsBulkGetByAnyTag threadProcParamsBulkGetByAnyTag = new ThreadProcParamsBulkGetByAnyTag();
					threadProcParamsBulkGetByAnyTag.Tags = item.Tags;
					threadProcParamsBulkGetByAnyTag.Region = item.Region;
					threadProcParamsBulkGetByAnyTag.AugmentedRegion = item.AugmentedRegion;
					threadProcParamsBulkGetByAnyTag.Identifier = item.Identifier;
					threadProcParamsBulkGetByAnyTag.Usage = _usage;
					threadProcParamsBulkGetByAnyTag.Event = array[num2];
					threadProcParamsBulkGetByAnyTag.DiagnosticsState = SPDiagnosticsState.Current;
					threadProcParamsBulkGetByAnyTag.NumberOfObjectsRequestedPerTag = numberOfObjectsRequestedPerTag;
					ThreadPool.QueueUserWorkItem(ThreadProcBulkGetByAnyTagEx, threadProcParamsBulkGetByAnyTag);
					num2 = checked(num2 + 1);
				}
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
			SPMonitoredScope val3 = new SPMonitoredScope("SPDistibutedCacheBulkGetHelper::BulkGetByAnyTag::ThreadWait");
			try
			{
				WaitHandle.WaitAll(array);
			}
			finally
			{
				((IDisposable)val3)?.Dispose();
			}
			return _ObjectsByTags;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void ThreadProcBulkGet(object threadParams)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected O, but got Unknown
		ThreadProcParamsBulkGet threadProcParamsBulkGet = (ThreadProcParamsBulkGet)threadParams;
		SPAsyncThreadDiagnosticsContext val = new SPAsyncThreadDiagnosticsContext(threadProcParamsBulkGet.DiagnosticsState);
		try
		{
			SPDistributedCacheTelemetryData val2 = new SPDistributedCacheTelemetryData(SPDistributedCachePerfCounterHelper.IsDevdashEnabled());
			try
			{
				try
				{
					object obj = _dataCachePointer.Get(threadProcParamsBulkGet.Augmentedkey);
					if (obj == null)
					{
						SPDistributedCachePerfCounterHelper.SetTelemetryData(threadProcParamsBulkGet.Usage, threadProcParamsBulkGet.Augmentedkey, 0, (CacheOperation)2, "ThreadProcBulkGet", val2);
						if (!_results.ContainsKey(threadProcParamsBulkGet.key))
						{
							_results.Add(threadProcParamsBulkGet.key, default(T));
						}
					}
					else
					{
						if (!_results.ContainsKey(threadProcParamsBulkGet.key))
						{
							_results.Add(threadProcParamsBulkGet.key, SPDistributedCacheUtils.PostProcessData<T>(_secretKey, obj, _encryptData));
						}
						SPDistributedCachePerfCounterHelper.SetTelemetryData(threadProcParamsBulkGet.Usage, threadProcParamsBulkGet.Augmentedkey, ((byte[])obj).Length, (CacheOperation)0, "ThreadProcBulkGet", val2);
					}
				}
				catch (Exception ex)
				{
					SPDistributedCachePerfCounterHelper.SetTelemetryData(threadProcParamsBulkGet.Usage, threadProcParamsBulkGet.Augmentedkey, 0, (CacheOperation)3, "ThreadProcBulkGet", 1, 0, val2, ex.ToString());
					ULS.SendTraceTag(2171477u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error occurred in ThreadProcBulkGet , usage '{0}' - Exception '{1}'.", threadProcParamsBulkGet.Usage, ex.ToString());
				}
				finally
				{
					threadProcParamsBulkGet.Event.Set();
				}
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void ThreadProcBulkGetByAnyTag(object threadParams)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
		ThreadProcParamsBulkGetByAnyTag threadProcParamsBulkGetByAnyTag = (ThreadProcParamsBulkGetByAnyTag)threadParams;
		SPDistributedCachedObjectsByTagsInRegion<T> sPDistributedCachedObjectsByTagsInRegion = new SPDistributedCachedObjectsByTagsInRegion<T>();
		sPDistributedCachedObjectsByTagsInRegion.Region = threadProcParamsBulkGetByAnyTag.Region;
		sPDistributedCachedObjectsByTagsInRegion.Identifier = threadProcParamsBulkGetByAnyTag.Identifier;
		SPAsyncThreadDiagnosticsContext val = new SPAsyncThreadDiagnosticsContext(threadProcParamsBulkGetByAnyTag.DiagnosticsState);
		checked
		{
			try
			{
				SPDistributedCacheTelemetryData val2 = new SPDistributedCacheTelemetryData(SPDistributedCachePerfCounterHelper.IsDevdashEnabled());
				try
				{
					int num = 0;
					int num2 = 0;
					int num3 = 0;
					try
					{
						Dictionary<string, T> dictionary = new Dictionary<string, T>();
						IEnumerable<KeyValuePair<string, object>> objectsByAnyTag = _dataCachePointer.GetObjectsByAnyTag(GetDataCacheTags(threadProcParamsBulkGetByAnyTag.Tags), threadProcParamsBulkGetByAnyTag.AugmentedRegion);
						if (objectsByAnyTag == null)
						{
							SPDistributedCachePerfCounterHelper.SetTelemetryData(threadProcParamsBulkGetByAnyTag.Usage, string.Empty, 0, (CacheOperation)2, "ThreadProcBulkGetByAnyTag", 1, 0, val2);
						}
						else
						{
							foreach (KeyValuePair<string, object> item in objectsByAnyTag)
							{
								num3++;
								if (item.Value is byte[] array)
								{
									num2++;
									num += array.Length;
									if (!dictionary.ContainsKey(item.Key))
									{
										dictionary.Add(item.Key, SPDistributedCacheUtils.PostProcessData<T>(_secretKey, item.Value, _encryptData));
									}
								}
							}
							SPDistributedCachePerfCounterHelper.SetTelemetryData(threadProcParamsBulkGetByAnyTag.Usage, string.Empty, num, (CacheOperation)0, "ThreadProcBulkGetByAnyTag", num3, num2, val2);
						}
						sPDistributedCachedObjectsByTagsInRegion.Results = dictionary;
					}
					catch (Exception ex)
					{
						SPDistributedCachePerfCounterHelper.SetTelemetryData(threadProcParamsBulkGetByAnyTag.Usage, string.Empty, 0, (CacheOperation)3, "ThreadProcBulkGetByAnyTag", 1, 0, val2, ex.ToString());
						if (ex is SPDistributedCacheException exception)
						{
							sPDistributedCachedObjectsByTagsInRegion.Exception = exception;
						}
					}
					finally
					{
						using (_ObjectsByTagsLock.AcquireWriterLock())
						{
							_ObjectsByTags.Add(sPDistributedCachedObjectsByTagsInRegion);
						}
						threadProcParamsBulkGetByAnyTag.Event.Set();
					}
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
	}

	private void ThreadProcBulkGetByAnyTagEx(object threadParams)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
		ThreadProcParamsBulkGetByAnyTag threadProcParamsBulkGetByAnyTag = (ThreadProcParamsBulkGetByAnyTag)threadParams;
		SPDistributedCachedObjectsByTagsInRegion<T> sPDistributedCachedObjectsByTagsInRegion = new SPDistributedCachedObjectsByTagsInRegion<T>();
		sPDistributedCachedObjectsByTagsInRegion.Region = threadProcParamsBulkGetByAnyTag.Region;
		sPDistributedCachedObjectsByTagsInRegion.Identifier = threadProcParamsBulkGetByAnyTag.Identifier;
		SPAsyncThreadDiagnosticsContext val = new SPAsyncThreadDiagnosticsContext(threadProcParamsBulkGetByAnyTag.DiagnosticsState);
		checked
		{
			try
			{
				SPDistributedCacheTelemetryData val2 = new SPDistributedCacheTelemetryData(SPDistributedCachePerfCounterHelper.IsDevdashEnabled());
				try
				{
					int num = 0;
					int num2 = 0;
					int numberOfObjectsRequestedPerTag = threadProcParamsBulkGetByAnyTag.NumberOfObjectsRequestedPerTag;
					Dictionary<string, T> dictionary = new Dictionary<string, T>();
					int num3 = 0;
					try
					{
						IEnumerable<KeyValuePair<string, object>> objectsByAnyTag = _dataCachePointer.GetObjectsByAnyTag(GetDataCacheTags(threadProcParamsBulkGetByAnyTag.Tags), threadProcParamsBulkGetByAnyTag.AugmentedRegion);
						if (objectsByAnyTag == null)
						{
							SPDistributedCachePerfCounterHelper.SetTelemetryData(threadProcParamsBulkGetByAnyTag.Usage, string.Empty, 0, (CacheOperation)2, "ThreadProcBulkGetByAnyTag", 1, 0, val2);
						}
						else
						{
							foreach (KeyValuePair<string, object> item in objectsByAnyTag)
							{
								if (num3 >= numberOfObjectsRequestedPerTag)
								{
									break;
								}
								num3++;
								if (item.Value is byte[] array)
								{
									num2++;
									num += array.Length;
									if (!dictionary.ContainsKey(item.Key))
									{
										dictionary.Add(item.Key, SPDistributedCacheUtils.PostProcessData<T>(_secretKey, item.Value, _encryptData));
									}
								}
							}
							SPDistributedCachePerfCounterHelper.SetTelemetryData(threadProcParamsBulkGetByAnyTag.Usage, string.Empty, num, (CacheOperation)0, "ThreadProcBulkGetByAnyTag", numberOfObjectsRequestedPerTag, num2, val2);
						}
						sPDistributedCachedObjectsByTagsInRegion.Results = dictionary;
					}
					catch (Exception ex)
					{
						SPDistributedCachePerfCounterHelper.SetTelemetryData(threadProcParamsBulkGetByAnyTag.Usage, string.Empty, 0, (CacheOperation)3, "ThreadProcBulkGetByAnyTag", 1, 0, val2, ex.ToString());
						if (ex is SPDistributedCacheException exception)
						{
							sPDistributedCachedObjectsByTagsInRegion.Exception = exception;
						}
					}
					finally
					{
						using (_ObjectsByTagsLock.AcquireWriterLock())
						{
							_ObjectsByTags.Add(sPDistributedCachedObjectsByTagsInRegion);
						}
						threadProcParamsBulkGetByAnyTag.Event.Set();
					}
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
	}

	private IEnumerable<DataCacheTag> GetDataCacheTags(IEnumerable<string> tags)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected O, but got Unknown
		List<DataCacheTag> list = new List<DataCacheTag>();
		foreach (string tag in tags)
		{
			list.Add(new DataCacheTag(tag));
		}
		return list;
	}

	public void Dispose()
	{
		if (_ObjectsByTagsLock != null)
		{
			_ObjectsByTagsLock.Dispose();
			_ObjectsByTagsLock = null;
			GC.SuppressFinalize(this);
		}
	}
}
