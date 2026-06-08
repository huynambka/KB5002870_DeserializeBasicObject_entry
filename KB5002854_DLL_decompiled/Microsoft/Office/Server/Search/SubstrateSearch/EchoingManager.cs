using System;
using System.Diagnostics;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.SubstrateSearch;

internal class EchoingManager<T> : IDisposable
{
	public delegate void EchoRequestDelegate(T request);

	private readonly LogContext logContext;

	private readonly DispatchCollection<T> collection;

	private readonly string echoType;

	private readonly EchoRequestDelegate echoRequestDelegate;

	private bool disposed;

	public EchoingManager(EchoRequestDelegate echoRequestDelegate, string echoClientType, int queueCapacity, int queueConsumers)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected O, but got Unknown
		Stopwatch stopwatch = new Stopwatch();
		echoType = echoClientType;
		logContext = new LogContext($"Echo:{echoType}:");
		stopwatch.Start();
		this.echoRequestDelegate = echoRequestDelegate;
		collection = new DispatchCollection<T>(ExecuteQuery, queueCapacity, queueConsumers, echoType);
		collection.TryConsume();
		stopwatch.Stop();
		ULS.SendTraceTag(25041049u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, logContext.Format("Echo Manager Init Completed. Took {0} ms.", new object[1] { stopwatch.ElapsedMilliseconds }));
	}

	public bool DispatchEchoRequest(T parameters, Guid requestId)
	{
		return collection.TryAdd(parameters, requestId);
	}

	public void Dispose()
	{
		Dispose(userRequested: true);
		GC.SuppressFinalize(this);
	}

	private void ExecuteQuery(T parameters)
	{
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		try
		{
			echoRequestDelegate(parameters);
			ULS.SendTraceTag(25041050u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, logContext.Format("Echoed execute completed. Duration: {0} ms.", new object[1] { stopwatch.ElapsedMilliseconds }));
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(25041051u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, logContext.Format("Echoed execute failed. Duration: {0} ms, Error: {1}.", new object[2]
			{
				stopwatch.ElapsedMilliseconds,
				Logs.FormatException(ex)
			}));
		}
		finally
		{
			stopwatch.Stop();
		}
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
