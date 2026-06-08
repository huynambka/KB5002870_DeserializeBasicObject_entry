using System;
using System.Collections.Generic;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Ceres.Common.Utils.Concurrent;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query.Http;

namespace Microsoft.Office.Server.Search.Query.Ims.Http;

public class GenericHttpServerWorker : AbstractWorker, IDisposable
{
	private readonly string name;

	private readonly HttpListener httpListener;

	private readonly IHttpRequestHandler requestHandler;

	private readonly int maxConcurrentRequests;

	private Semaphore semaphore;

	public GenericHttpServerWorker(string wname, IEnumerable<string> prefixes, IHttpRequestHandler handler, int concurrentRequests = 32)
		: base(wname, true)
	{
		name = wname;
		requestHandler = handler;
		maxConcurrentRequests = concurrentRequests * Environment.ProcessorCount;
		httpListener = new HttpListener();
		foreach (string prefix in prefixes)
		{
			ULS.SendTraceTag(23183363u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "GenericHttpServerWorker {0} : Adding HttpListener URI prefix [{1}]", name, prefix);
			httpListener.Prefixes.Add(prefix);
		}
	}

	protected override void DoInitially()
	{
		semaphore = new Semaphore(maxConcurrentRequests, maxConcurrentRequests);
		ULS.SendTraceTag(23183364u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "GenericHttpServerWorker {0} : Starting HttpListener", name);
		httpListener.Start();
	}

	protected override void DoWorkIteration()
	{
		semaphore.WaitOne();
		HttpListenerContext listenerContext = null;
		httpListener.GetContextAsync().ContinueWith((Func<Task<HttpListenerContext>, Task>)async delegate(Task<HttpListenerContext> contextTask)
		{
			try
			{
				listenerContext = await contextTask;
				await requestHandler.Execute((HttpListenerContextBase)new HttpListenerContextAdapter(listenerContext));
			}
			catch (HttpListenerException ex)
			{
				ULS.SendExceptionTag(23611470u, ULSCat.msoulscat_SEARCH_Query, ex, "{0}", ExceptionInfo(ex));
				throw;
			}
			catch (ObjectDisposedException ex2)
			{
				ULS.SendExceptionTag(23611471u, ULSCat.msoulscat_SEARCH_Query, ex2, "{0}", ExceptionInfo(ex2));
				throw;
			}
			catch (ThreadAbortException ex3)
			{
				ULS.SendExceptionTag(23611472u, ULSCat.msoulscat_SEARCH_Query, ex3, "{0}", ExceptionInfo(ex3));
				throw;
			}
			catch (Exception ex4)
			{
				ULS.SendExceptionTag(23611473u, ULSCat.msoulscat_SEARCH_Query, ex4, "{0}", ExceptionInfo(ex4));
			}
			finally
			{
				if (listenerContext != null && listenerContext.Response != null)
				{
					listenerContext.Response.Close();
				}
				semaphore.Release();
			}
		});
	}

	protected override void DoFinally()
	{
		if (httpListener.IsListening)
		{
			ULS.SendTraceTag(23183365u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "GenericHttpServerWorker {0} : Stopping HttpListener", name);
			httpListener.Stop();
		}
	}

	public void Dispose()
	{
		Dispose(userRequested: true);
	}

	private void Dispose(bool userRequested)
	{
		if (userRequested && httpListener != null)
		{
			ULS.SendTraceTag(23183366u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "GenericHttpServerWorker {0} : Closing HttpListener", name);
			httpListener.Close();
		}
	}

	private string ExceptionInfo(Exception e)
	{
		return string.Concat("Exception info: [ExceptionType=", e.GetType(), "], [Stacktrace=", e.StackTrace, InnerExceptionInfo(e.InnerException), "]");
	}

	private string InnerExceptionInfo(Exception e)
	{
		if (e == null)
		{
			return string.Empty;
		}
		return string.Concat(" [InnerException: [ExceptionType", e.GetType(), "], [StackTrace=", e.StackTrace, InnerExceptionInfo(e.InnerException), "]");
	}
}
