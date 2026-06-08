using System;
using System.Diagnostics;
using System.Threading;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Flighting.Runtime;

namespace Microsoft.Office.Server.Search.Query.Ims.Echoing;

internal class QueryEchoingManager : IDisposable
{
	public delegate void ExecuteRequestDelegate(QueryProperties properties, VariantConfigurationSnapshot snapshot, Stopwatch stopwatch, Action<ResultTableCollection> postProcess, Action<ResultTableCollection> logSuccess, Action<Exception> logFailure);

	private readonly LogContext logContext;

	private readonly DispatchCollection collection;

	private readonly string echoType;

	private readonly ExecuteRequestDelegate executeRequestDelegate;

	private int successCount;

	private int failCount;

	private bool disposed;

	public int SuccessCount => Thread.VolatileRead(ref successCount);

	public int FailCount => Thread.VolatileRead(ref failCount);

	public QueryEchoingManager(ExecuteRequestDelegate executeRequestDelegate, string echoClientType, int queueCapacity, int queueConsumers)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		Stopwatch stopwatch = new Stopwatch();
		echoType = echoClientType;
		logContext = new LogContext(string.Format("[ {0} ] [ {1} ]", "QueryEchoing", echoType));
		stopwatch.Start();
		this.executeRequestDelegate = executeRequestDelegate;
		collection = new DispatchCollection(ExecuteQuery, queueCapacity, queueConsumers, echoType);
		collection.TryConsume();
		stopwatch.Stop();
		ULS.SendTraceTag(17876559u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, logContext.Format("Echo Manager Init Completed. Took {0} ms.", new object[1] { stopwatch.ElapsedMilliseconds }));
	}

	private void ExecuteQuery(QueryProperties properties, VariantConfigurationSnapshot snapshot)
	{
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		try
		{
			executeRequestDelegate(properties, snapshot, stopwatch, PostProcess, LogSuccess, LogFailure);
			ULS.SendTraceTag(17876560u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, logContext.Format("Echoed execute completed. Request: {0}, Duration: {1} ms.", new object[2] { properties.CorrelationId, stopwatch.ElapsedMilliseconds }));
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(17876561u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, logContext.Format("Echoed execute failed. Request: {0}, Duration: {1} ms, Error: {2}.", new object[3]
			{
				properties.CorrelationId,
				stopwatch.ElapsedMilliseconds,
				Logs.FormatException(ex)
			}));
		}
		finally
		{
			stopwatch.Stop();
		}
	}

	private void PostProcess(ResultTableCollection results)
	{
	}

	public void LogSuccess(ResultTableCollection results)
	{
		Interlocked.Increment(ref successCount);
		ULS.SendTraceTag(17876562u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, logContext.Format("Success.", new object[0]));
	}

	private void LogFailure(Exception ex)
	{
		Interlocked.Increment(ref failCount);
		ULS.SendTraceTag(17876563u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, logContext.Format("Failure.", new object[0]));
	}

	public bool DispatchQuery(QueryProperties properties)
	{
		return collection.TryAdd(properties);
	}

	public void Dispose()
	{
		Dispose(userRequested: true);
		GC.SuppressFinalize(this);
	}

	private void Dispose(bool userRequested)
	{
		if (!disposed)
		{
			collection.Dispose();
			disposed = true;
		}
	}
}
