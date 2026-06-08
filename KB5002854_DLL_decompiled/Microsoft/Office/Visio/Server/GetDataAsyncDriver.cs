using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Globalization;
using System.Reflection;
using System.Threading;
using System.Web;
using System.Web.Caching;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Visio.Server.GraphicsServer;
using Microsoft.Office.Visio.Server.Internal.Resources;

namespace Microsoft.Office.Visio.Server;

internal sealed class GetDataAsyncDriver : IAsyncResult
{
	private const string DataModuleKey = "DataModule";

	private HttpContext context;

	private string requestId;

	private AsyncCallback callback;

	private object asyncState;

	private bool completed;

	private string timeoutGuardCacheKey;

	private IDictionary<long, AddonDataHandler> handlers;

	private int pendingRequestCount;

	private List<AddonDataSource> data;

	private Exception error;

	WaitHandle IAsyncResult.AsyncWaitHandle => null;

	object IAsyncResult.AsyncState => asyncState;

	bool IAsyncResult.IsCompleted => completed;

	bool IAsyncResult.CompletedSynchronously => false;

	internal List<AddonDataSource> Data => data;

	internal Exception Error => error;

	internal GetDataAsyncDriver(HttpContext context, string reqId, AsyncCallback paramCallback, object asyncState)
	{
		this.context = context;
		requestId = reqId;
		callback = paramCallback;
		this.asyncState = asyncState;
		timeoutGuardCacheKey = string.Format(CultureInfo.InvariantCulture, "{0}_GetDataAsyncDriver", new object[1] { requestId });
	}

	internal void SetErrorWithLock(Exception exception)
	{
		lock (this)
		{
			if (error == null)
			{
				error = exception;
			}
		}
	}

	internal void RegisterDataSources(AddonDataSource[] sources)
	{
		ULS.SendTraceTag(963407417u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.Verbose, "Registering addon data sources");
		handlers = new Dictionary<long, AddonDataHandler>();
		AddonDataHandler addonDataHandler = null;
		foreach (AddonDataSource addonDataSource in sources)
		{
			if (!handlers.ContainsKey(addonDataSource.Id))
			{
				try
				{
					addonDataHandler = CreateDataHandler(addonDataSource);
					handlers.Add(addonDataHandler.Source.Id, addonDataHandler);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(963407457u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.High, "Failed to register data source: {0} {1}", addonDataSource.Id, ex);
					throw;
				}
				continue;
			}
			ULS.SendTraceTag(963407458u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.High, "Data source is already registered: {0}", addonDataSource.Id);
			throw new InvalidOperationException();
		}
	}

	internal void BeginGetData()
	{
		ULS.SendTraceTag(963407459u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.Verbose, "Adding timeout guard for data handler requests: {0}", timeoutGuardCacheKey);
		DateTime absoluteExpiration = DateTime.UtcNow.Add(Constants.AddonDataHandlerRequestTimeout);
		CacheItemRemovedCallback onRemoveCallback = TimeoutGuardRemovedCallback;
		context.Cache.Add(timeoutGuardCacheKey, this, null, absoluteExpiration, Cache.NoSlidingExpiration, CacheItemPriority.NotRemovable, onRemoveCallback);
		ULS.SendTraceTag(963407460u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.Verbose, "Initiating data handler requests");
		AsyncCallback asyncCallback = EndGetData;
		pendingRequestCount = handlers.Values.Count;
		IList<AddonDataHandler> list = CreatePriorityList();
		foreach (AddonDataHandler item in list)
		{
			try
			{
				item.BeginGetData(context, asyncCallback, item);
			}
			catch (Exception ex)
			{
				SetErrorWithLock(ex);
				ULS.SendTraceTag(963407461u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.High, "BeginGetData failed for handler: {0} {1}", item.Source.Id, ex);
				break;
			}
			if (item.Error != null)
			{
				SetErrorWithLock(item.Error);
				break;
			}
		}
		if (error != null)
		{
			context.Cache.Remove(timeoutGuardCacheKey);
		}
	}

	private static AddonDataHandler CreateDataHandler(AddonDataSource source)
	{
		ULS.SendTraceTag(963407470u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.Verbose, "Parsing data module connection string...");
		DbConnectionStringBuilder dbConnectionStringBuilder = new DbConnectionStringBuilder();
		dbConnectionStringBuilder.ConnectionString = source.ConnectionString;
		object value = null;
		string text = null;
		string text2 = null;
		string text3 = null;
		if (dbConnectionStringBuilder.TryGetValue("DataModule", out value) && value != null)
		{
			text = value.ToString();
		}
		if (!string.IsNullOrEmpty(text))
		{
			dbConnectionStringBuilder.Remove("DataModule");
			char[] separator = new char[1] { ',' };
			string[] array = text.Split(separator, 2, StringSplitOptions.None);
			if (array.Length == 2)
			{
				text2 = array[1];
				text3 = array[0];
			}
		}
		ULS.SendTraceTag(963407471u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.Verbose, "Loading data handler assembly: {0}", text2);
		AssemblyName assemblyRef = new AssemblyName(text2);
		Assembly assembly = Assembly.Load(assemblyRef);
		ULS.SendTraceTag(963407472u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.Verbose, "Instantiating data handler: {0}", text3);
		object obj = assembly.CreateInstance(text3, ignoreCase: false, BindingFlags.Default, null, new object[0], null, null);
		AddonDataHandler addonDataHandler = (AddonDataHandler)obj;
		addonDataHandler.Source = source;
		return addonDataHandler;
	}

	private void EndGetData(IAsyncResult result)
	{
		ULS.SendTraceTag(963407462u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.Verbose, "Entering GetDataAsyncDriver.EndGetData");
		HttpContext.Current = context;
		if (result.AsyncState is AddonDataHandler addonDataHandler)
		{
			if (addonDataHandler.Error == null)
			{
				try
				{
					addonDataHandler.Source.Data = addonDataHandler.EndGetData(result);
				}
				catch (Exception ex)
				{
					SetErrorWithLock(ex);
					addonDataHandler.Source.Data = null;
					ULS.SendTraceTag(963407463u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.High, "EndGetData failed for handler: {0} {1}", addonDataHandler.Source.Id, ex);
				}
			}
			else
			{
				SetErrorWithLock(addonDataHandler.Error);
				addonDataHandler.Source.Data = null;
			}
		}
		else
		{
			SetErrorWithLock(new InvalidOperationException());
			ULS.SendTraceTag(963407464u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.High, "AsyncState not preserved by handler.");
		}
		checked
		{
			lock (this)
			{
				pendingRequestCount--;
				if (pendingRequestCount <= 0 || error != null)
				{
					context.Cache.Remove(timeoutGuardCacheKey);
				}
			}
		}
	}

	private void TimeoutGuardRemovedCallback(string key, object value, CacheItemRemovedReason removedReason)
	{
		try
		{
			ULS.SendTraceTag(963407465u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.Verbose, "Entering GetDataAsyncDriver.TimeoutGuardRemovedCallback");
			HttpContext.Current = context;
			if (removedReason == CacheItemRemovedReason.Expired)
			{
				SetErrorWithLock(new AddonDataHandlerException(StringResourceManager.GetString("AddonDataHandlerTimeoutError")));
			}
			Cancel();
			if (Error == null)
			{
				data = new List<AddonDataSource>();
				foreach (AddonDataHandler value2 in handlers.Values)
				{
					data.Add(value2.Source);
				}
			}
		}
		catch (Exception ex)
		{
			SetErrorWithLock(ex);
			ULS.SendTraceTag(963407468u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.High, "TimeoutGuardRemovedCallback failed: {0}", ex);
		}
		SetCompleted();
	}

	private void Cancel()
	{
		foreach (AddonDataHandler value in handlers.Values)
		{
			try
			{
				value.Cancel();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(963407469u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.Verbose, "Failed to cancel data handler request: {0} {1}", value.Source.Id, ex);
			}
		}
	}

	private void SetCompleted()
	{
		completed = true;
		callback(this);
	}

	private IList<AddonDataHandler> CreatePriorityList()
	{
		IList<AddonDataHandler> list = new List<AddonDataHandler>();
		foreach (AddonDataHandler value in handlers.Values)
		{
			if (value is EcsDataHandler)
			{
				list.Add(value);
			}
			else
			{
				list.Insert(0, value);
			}
		}
		return list;
	}
}
