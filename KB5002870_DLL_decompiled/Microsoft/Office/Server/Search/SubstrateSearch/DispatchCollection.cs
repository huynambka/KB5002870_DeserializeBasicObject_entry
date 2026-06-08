using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Flighting.Runtime;

namespace Microsoft.Office.Server.Search.SubstrateSearch;

internal class DispatchCollection<T> : IDisposable
{
	private readonly LogContext logContext;

	private readonly Action<T> consumeAction;

	private readonly BlockingCollection<EchoContext<T>> collection;

	private readonly int maxConsumers;

	private int blockedConsumerCount;

	private int consumerCount;

	private bool disposed;

	public int ConsumerCount => Volatile.Read(ref consumerCount);

	public int BlockedConsumerCount => Volatile.Read(ref blockedConsumerCount);

	public int Count => collection.Count;

	public DispatchCollection(Action<T> consumeAction, int capacity)
		: this(consumeAction, capacity, 1)
	{
	}

	public DispatchCollection(Action<T> consumeAction, int capacity, int maxConsumers)
		: this(consumeAction, capacity, maxConsumers, "Default")
	{
	}

	public DispatchCollection(Action<T> consumeAction, int capacity, int maxConsumers, string echoType)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected O, but got Unknown
		logContext = new LogContext($"Echo:{echoType}:");
		if (capacity < 1)
		{
			throw new ArgumentException("Capacity must be larger than 0", "capacity");
		}
		if (maxConsumers < 1)
		{
			throw new ArgumentException("Max consumers must be larger than 0", "maxConsumers");
		}
		collection = new BlockingCollection<EchoContext<T>>(capacity);
		this.consumeAction = consumeAction;
		this.maxConsumers = maxConsumers;
	}

	public bool TryAdd(T parameters, Guid correlationId)
	{
		ULS.SendTraceTag(25041044u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Monitorable, logContext.Format("Scheduling Echo. Request: {0}", new object[1] { correlationId }));
		ExecutionContext executionContext = ExecutionContext.Capture();
		SPServiceContext current = SPServiceContext.Current;
		if (SPContext.Current != null)
		{
			KeyValuePair<string, string>[] defaultContext = VariantConfiguration.GetDefaultContext(SPContext.Current);
			VariantConfiguration.GetNewSnapshot(defaultContext);
		}
		else
		{
			ULS.SendTraceTag(25041045u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Monitorable, logContext.Format("SPContext is null. Getting snapshot without context.", new object[0]));
			VariantConfiguration.GetNewSnapshot(new KeyValuePair<string, string>[0]);
		}
		if (!collection.TryAdd(new EchoContext<T>(parameters, executionContext, current, correlationId)))
		{
			ULS.SendTraceTag(25041046u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Monitorable, logContext.Format("Dispatch Queue Full. Echo: {0} Dropped.", new object[1] { correlationId }));
			return false;
		}
		return true;
	}

	public async Task TryConsume()
	{
		if (Thread.VolatileRead(ref consumerCount) >= maxConsumers)
		{
			return;
		}
		EchoContext<T> queryProperties = await TryTake();
		if (queryProperties != null)
		{
			Interlocked.Increment(ref consumerCount);
			TryConsume();
			try
			{
				await Execute(queryProperties);
			}
			finally
			{
				Interlocked.Decrement(ref consumerCount);
			}
			TryConsume();
		}
	}

	private async Task<EchoContext<T>> UnsafeTake()
	{
		return await Task.Factory.StartNew(() => collection.Take());
	}

	private async Task Execute(EchoContext<T> echoContext)
	{
		if (echoContext != null)
		{
			await Task.Factory.StartNew(delegate
			{
				SafeConsume(consumeAction, echoContext);
			});
		}
	}

	private void SafeConsume(Action<T> unsafeAction, EchoContext<T> context)
	{
		T queryProperties = context.Parameters;
		ExecutionContext executionContext = context.ExecutionContext;
		SPServiceContext spServiceContext = context.SPServiceContext;
		ExecutionContext.Run(executionContext, delegate
		{
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			try
			{
				SPServiceContextScope val = ((spServiceContext == (SPServiceContext)null) ? ((SPServiceContextScope)null) : new SPServiceContextScope(spServiceContext));
				try
				{
					ULS.CorrelationCloseExistingAndStartNew(context.CorrelationId);
					ULS.SendTraceTag(25041047u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, logContext.Format("Echoing Query : Correlation Id : {0}", new object[1] { context.CorrelationId }));
					unsafeAction(queryProperties);
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(25041048u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Monitorable, logContext.Format("Uncaught exception while consuming item on queue: {0}", new object[1] { Logs.ExceptionInfo(ex) }));
			}
			finally
			{
				ULS.CorrelationEnd();
			}
		}, null);
	}

	private async Task<EchoContext<T>> TryTake()
	{
		if (Interlocked.CompareExchange(ref blockedConsumerCount, 1, 0) == 0)
		{
			EchoContext<T> task;
			try
			{
				task = await UnsafeTake();
			}
			finally
			{
				Interlocked.Exchange(ref blockedConsumerCount, 0);
			}
			return task;
		}
		return null;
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
