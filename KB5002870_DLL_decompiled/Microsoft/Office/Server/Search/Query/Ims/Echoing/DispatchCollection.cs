using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Flighting.Runtime;

namespace Microsoft.Office.Server.Search.Query.Ims.Echoing;

internal class DispatchCollection : IDisposable
{
	private readonly LogContext logContext;

	private readonly Action<QueryProperties, VariantConfigurationSnapshot> consumeAction;

	private readonly BlockingCollection<Tuple<QueryProperties, ExecutionContext, SPServiceContext, VariantConfigurationSnapshot>> collection;

	private readonly int maxConsumers;

	private int blockedConsumerCount;

	private int consumerCount;

	private bool disposed;

	public int ConsumerCount => Volatile.Read(ref consumerCount);

	public int BlockedConsumerCount => Volatile.Read(ref blockedConsumerCount);

	public int Count => collection.Count;

	public DispatchCollection(Action<QueryProperties, VariantConfigurationSnapshot> consumeAction, int capacity)
		: this(consumeAction, capacity, 1)
	{
	}

	public DispatchCollection(Action<QueryProperties, VariantConfigurationSnapshot> consumeAction, int capacity, int maxConsumers)
		: this(consumeAction, capacity, maxConsumers, "Default")
	{
	}

	public DispatchCollection(Action<QueryProperties, VariantConfigurationSnapshot> consumeAction, int capacity, int maxConsumers, string echoType)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected O, but got Unknown
		logContext = new LogContext(string.Format("[ {0} ] [ {1} ]", "QueryEchoing", echoType));
		if (capacity < 1)
		{
			throw new ArgumentException("Capacity must be larger than 0", "capacity");
		}
		if (maxConsumers < 1)
		{
			throw new ArgumentException("Max consumers must be larger than 0", "maxConsumers");
		}
		collection = new BlockingCollection<Tuple<QueryProperties, ExecutionContext, SPServiceContext, VariantConfigurationSnapshot>>(capacity);
		this.consumeAction = consumeAction;
		this.maxConsumers = maxConsumers;
	}

	public bool TryAdd(QueryProperties properties)
	{
		Guid correlationId = properties.CorrelationId;
		Guid guid = (properties.CorrelationId = Guid.NewGuid());
		ULS.SendTraceTag(17876555u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Monitorable, logContext.Format("Scheduling Echo. Request: {0}, Echo: {1}", new object[2] { correlationId, guid }));
		ExecutionContext item = ExecutionContext.Capture();
		SPServiceContext current = SPServiceContext.Current;
		VariantConfigurationSnapshot newSnapshot;
		if (SPContext.Current != null)
		{
			KeyValuePair<string, string>[] defaultContext = VariantConfiguration.GetDefaultContext(SPContext.Current);
			newSnapshot = VariantConfiguration.GetNewSnapshot(defaultContext);
		}
		else
		{
			ULS.SendTraceTag(23163399u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Monitorable, logContext.Format("SPContext is null. Getting snapshot without context.", new object[0]));
			newSnapshot = VariantConfiguration.GetNewSnapshot(new KeyValuePair<string, string>[0]);
		}
		if (!collection.TryAdd(Tuple.Create<QueryProperties, ExecutionContext, SPServiceContext, VariantConfigurationSnapshot>(properties, item, current, newSnapshot)))
		{
			ULS.SendTraceTag(17876556u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Monitorable, logContext.Format("Dispatch Queue Full. Request: {0}, Echo: {1} Dropped.", new object[2] { correlationId, guid }));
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
		Tuple<QueryProperties, ExecutionContext, SPServiceContext, VariantConfigurationSnapshot> queryProperties = await TryTake();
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

	private async Task<Tuple<QueryProperties, ExecutionContext, SPServiceContext, VariantConfigurationSnapshot>> UnsafeTake()
	{
		return await Task.Factory.StartNew(() => collection.Take());
	}

	private async Task Execute(Tuple<QueryProperties, ExecutionContext, SPServiceContext, VariantConfigurationSnapshot> executionTuple)
	{
		if (executionTuple != null)
		{
			await Task.Factory.StartNew(delegate
			{
				SafeConsume(consumeAction, executionTuple);
			});
		}
	}

	private void SafeConsume(Action<QueryProperties, VariantConfigurationSnapshot> unsafeAction, Tuple<QueryProperties, ExecutionContext, SPServiceContext, VariantConfigurationSnapshot> executionTuple)
	{
		QueryProperties queryProperties = executionTuple.Item1;
		ExecutionContext item = executionTuple.Item2;
		SPServiceContext spServiceContext = executionTuple.Item3;
		VariantConfigurationSnapshot snapshot = executionTuple.Item4;
		ExecutionContext.Run(item, delegate
		{
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			try
			{
				SPServiceContextScope val = ((spServiceContext == (SPServiceContext)null) ? ((SPServiceContextScope)null) : new SPServiceContextScope(spServiceContext));
				try
				{
					ULS.CorrelationCloseExistingAndStartNew(queryProperties.CorrelationId);
					ULS.SendTraceTag(17876557u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, logContext.Format("Echoing Query : Correlation Id : {0}", new object[1] { queryProperties.CorrelationId }));
					unsafeAction(queryProperties, snapshot);
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(17876558u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Monitorable, logContext.Format("Uncaught exception while consuming item on queue: {0}", new object[1] { Logs.ExceptionInfo(ex) }));
			}
			finally
			{
				ULS.CorrelationEnd();
			}
		}, null);
	}

	private async Task<Tuple<QueryProperties, ExecutionContext, SPServiceContext, VariantConfigurationSnapshot>> TryTake()
	{
		if (Interlocked.CompareExchange(ref blockedConsumerCount, 1, 0) == 0)
		{
			Tuple<QueryProperties, ExecutionContext, SPServiceContext, VariantConfigurationSnapshot> task;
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
