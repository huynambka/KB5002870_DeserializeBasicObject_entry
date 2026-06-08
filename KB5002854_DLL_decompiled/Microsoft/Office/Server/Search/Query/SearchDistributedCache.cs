using System;
using System.Runtime.Remoting.Messaging;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.DistributedCaching;
using Microsoft.SharePoint.DistributedCaching.Utilities;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.Query;

internal class SearchDistributedCache : SPDistributedCache
{
	internal class ObjectStateForAsync
	{
		public string Key;

		public long Ticks;

		public ObjectStateForAsync(string key, long ticks)
		{
			Key = key;
			Ticks = ticks;
		}
	}

	internal delegate void PutDelegate(string key, object value);

	private const string SearchDistributedCacheName = "SearchDistributedCache";

	internal override Type ClassType => GetType();

	public SearchDistributedCache(TimeSpan timeToLive)
		: base("SearchDistributedCache", timeToLive, (SPDistributedCacheContainerType)6, encryptData: false)
	{
	}

	internal override SPDataCacheItemVersion Put(string key, object value)
	{
		return base.Put(key, value);
	}

	public IAsyncResult PutAsynchronous(string key, object value)
	{
		AsyncCallback callback = PutAsyncCallBack;
		PutDelegate putDelegate = PutAction;
		long ticks = DateTime.UtcNow.Ticks;
		ULS.SendTraceTag(1401378u, ULSCat.msoulscat_SEARCH_QueryCache, ULSTraceLevel.Verbose, "SearchDistributedCache::Put () - Starting async put for key = '{0}', Timestamp ticks = '{1}", key, ticks);
		return putDelegate.BeginInvoke(key, value, callback, new ObjectStateForAsync(key, ticks));
	}

	private void PutAction(string key, object value)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		try
		{
			SPMonitoredScope val = new SPMonitoredScope("SearchDistributedCache::PutAction", 1000u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
			try
			{
				Put(key, value);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1401379u, ULSCat.msoulscat_SEARCH_QueryCache, ULSTraceLevel.Unexpected, "SearchDistributedCache::PutAction() - Failed due to exception = '{0}'", ex.ToString());
		}
	}

	private void PutAsyncCallBack(IAsyncResult result)
	{
		string text = string.Empty;
		long ticks = DateTime.MinValue.Ticks;
		if (!(result is AsyncResult asyncResult))
		{
			return;
		}
		if (asyncResult.AsyncState is ObjectStateForAsync objectStateForAsync)
		{
			text = objectStateForAsync.Key;
			ticks = objectStateForAsync.Ticks;
		}
		else
		{
			ULS.SendTraceTag(1401408u, ULSCat.msoulscat_SEARCH_QueryCache, ULSTraceLevel.Verbose, "SearchDistributedCache::PutAsyncCallBack () - Unable to obtain the  ObjectStateForAsync sent to Async");
		}
		if (asyncResult.AsyncDelegate is PutDelegate putDelegate)
		{
			try
			{
				putDelegate.EndInvoke(result);
				ULS.SendTraceTag(1401409u, ULSCat.msoulscat_SEARCH_QueryCache, ULSTraceLevel.Verbose, "SearchDistributedCache::PutAsyncCallBack () - Completing async put for key = '{0}', Timestamp ticks = '{1}'", text, ticks);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1401410u, ULSCat.msoulscat_SEARCH_QueryCache, ULSTraceLevel.Unexpected, "DistributedSearchResultsCache::PutAsyncCallBack() - Async put for key = '{0}', Timestamp ticks = '{1}'. Failed due to exception = '{2}'", text, ticks, ex.ToString());
			}
		}
	}
}
