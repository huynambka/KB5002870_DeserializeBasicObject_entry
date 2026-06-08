using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.Common.Utils.Concurrent;
using Microsoft.Ceres.Common.Utils.LogFront.ClientApi;
using Microsoft.Ceres.ContentEngine.ContentPush.AzurePushApi;
using Microsoft.Ceres.CoreServices.Services.Container;
using Microsoft.Ceres.CoreServices.Utils.Azure;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.SearchCore.Services.IndexController;

namespace Microsoft.Ceres.ContentEngine.ContentPush.MetaDataRequests;

internal sealed class MetaDataRequestHandler : IAzurePushApiClient
{
	private sealed class Mutex
	{
	}

	private const int MaxQueuedMetaDataRequests = 64;

	private readonly ILogFront logger;

	private readonly IClock clock;

	private readonly IAzurePushApiClient client;

	private readonly string farm;

	private readonly Mutex mutex = new Mutex();

	private readonly TimeSpan waitForFetcherInjectionTimeout = TimeSpan.FromMinutes(1.0);

	private List<IDocumentMetaDataFetcher> metaDataFetchers = new List<IDocumentMetaDataFetcher>();

	private ConditionalExtractThrottlingQueue<MetaDataOp> metaDataRequests;

	private volatile bool started;

	private readonly Random rnd = new Random();

	internal MetaDataRequestHandler(IAzurePushApiClient client, IClock clock, ILogFactory logFactory, string farm)
	{
		logger = logFactory.CreateLogger((LogCategory)2, "Azure Broker");
		((ILevelMessageLogger)logger.ManualTag(TaggingUtilities.ReserveTag(7637192u), ".ctor", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\ContentEngine\\ContentPush\\MetaDataRequests\\MetaDataRequestHandler.cs", 55)).High("Metadata request handler created", new object[0]);
		this.client = client;
		this.clock = clock;
		this.farm = farm;
	}

	internal void Start(ITaskScheduler scheduler)
	{
		if (started)
		{
			throw new InvalidOperationException("Handler is already started");
		}
		metaDataRequests = new ConditionalExtractThrottlingQueue<MetaDataOp>(scheduler.Token, 64);
		((ILevelMessageLogger)logger.ManualTag(TaggingUtilities.ReserveTag(7459484u), "Start", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\ContentEngine\\ContentPush\\MetaDataRequests\\MetaDataRequestHandler.cs", 70)).High("Starting metadata request handler thread.", new object[0]);
		scheduler.RunActionInLoop(Tick, "ProcessMetaDataRequests");
		started = true;
	}

	internal void UpdateMetaDataFetcher(IDocumentMetaDataFetcher fetcher, bool retract)
	{
		((ILevelMessageLogger)logger.ManualTag(TaggingUtilities.ReserveTag(7459485u), "UpdateMetaDataFetcher", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\ContentEngine\\ContentPush\\MetaDataRequests\\MetaDataRequestHandler.cs", 78)).High("Updating metadata fetcher. {0} {1} => {2}.", new object[3]
		{
			retract ? "Retracting instance" : "Injecting new instance",
			RuntimeHelpers.GetHashCode(fetcher),
			RuntimeHelpers.GetHashCode(this)
		});
		lock (mutex)
		{
			if (retract)
			{
				metaDataFetchers.Remove(fetcher);
				return;
			}
			metaDataFetchers.Add(fetcher);
			Monitor.PulseAll(mutex);
		}
	}

	internal void Stop()
	{
		((ILevelMessageLogger)logger.ManualTag(TaggingUtilities.ReserveTag(7459486u), "Stop", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\ContentEngine\\ContentPush\\MetaDataRequests\\MetaDataRequestHandler.cs", 99)).High("Stopping metadata fetcher while there were {0} metadata requests in queue", new object[1] { metaDataRequests.Count });
		foreach (MetaDataOp item in metaDataRequests.Take((MetaDataOp op) => true, 64, 0))
		{
			((ILevelMessageLogger)logger.ManualTag(TaggingUtilities.ReserveTag(7637193u), "Stop", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\ContentEngine\\ContentPush\\MetaDataRequests\\MetaDataRequestHandler.cs", 104)).High("Failing metadata operation as we are about to shut down content engine.", new object[0]);
			WriteReply(item);
		}
	}

	public IEnumerable<Request> Read(int maxRequests)
	{
		VerifyStarted();
		foreach (Request req in client.Read(maxRequests))
		{
			if (req.GetOperation().type == "metadata")
			{
				MetaDataOp metaDataOp = new MetaDataOp(req.GetOperation(), farm, clock.UtcNow);
				if (metaDataRequests.TryAdd(metaDataOp))
				{
					((ILevelMessageLogger)logger.ManualTag(TaggingUtilities.ReserveTag(7459489u), "Read", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\ContentEngine\\ContentPush\\MetaDataRequests\\MetaDataRequestHandler.cs", 120)).High("Received metadata request {0}", new object[1] { metaDataOp });
					continue;
				}
				((ILevelMessageLogger)logger.ManualTag(TaggingUtilities.ReserveTag(7459487u), "Read", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\ContentEngine\\ContentPush\\MetaDataRequests\\MetaDataRequestHandler.cs", 125)).High("Too many metadata requests enqueued. Failing incoming request {0}", new object[1] { metaDataOp });
				((ILevelMessageLogger)logger.ManualTag(TaggingUtilities.ReserveTag(7459488u), "Read", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\ContentEngine\\ContentPush\\MetaDataRequests\\MetaDataRequestHandler.cs", 130)).High("Metadata request queue full at {0} elements. Unexpected amount of load.", new object[1] { 64 });
				metaDataOp.SetFailure("Already " + 64 + " enqueued. Ignoring request.");
				WriteReply(metaDataOp);
			}
			else
			{
				yield return req;
			}
		}
	}

	public IEnumerable<Request> Read(int maxRequests, IDictionary<string, object> parameters)
	{
		return Read(maxRequests);
	}

	public void Write(IAzureRequest reply)
	{
		VerifyStarted();
		client.Write(reply);
	}

	public void Write(IList<IAzureRequest> replies)
	{
		VerifyStarted();
		client.Write(replies);
	}

	internal void Tick()
	{
		if (!ProcessMetaDataRequests())
		{
			lock (mutex)
			{
				WorkerMonitor.Wait((object)mutex, TimeSpan.FromMilliseconds(1000.0));
			}
		}
	}

	internal bool ProcessMetaDataRequests()
	{
		VerifyStarted();
		IDocumentMetaDataFetcher val = null;
		lock (mutex)
		{
			int count = metaDataFetchers.Count;
			if (count > 0)
			{
				int index = rnd.Next(count);
				val = metaDataFetchers[index];
			}
		}
		if (val == null)
		{
			return HandleRequestTimeout();
		}
		List<MetaDataOp> source = metaDataRequests.Take((MetaDataOp metaop) => true, 1, 1).ToList();
		if (source.Any())
		{
			HandleFetchMetaDataRequest(source.First(), val);
		}
		return true;
	}

	private void HandleFetchMetaDataRequest(MetaDataOp op, IDocumentMetaDataFetcher fetcher)
	{
		//IL_015a: Expected O, but got Unknown
		((ILevelMessageLogger)logger.ManualTag(TaggingUtilities.ReserveTag(7637194u), "HandleFetchMetaDataRequest", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\ContentEngine\\ContentPush\\MetaDataRequests\\MetaDataRequestHandler.cs", 211)).High("Starting to process metadata request {0} with {1} in {2}", new object[3]
		{
			op,
			RuntimeHelpers.GetHashCode(fetcher),
			RuntimeHelpers.GetHashCode(this)
		});
		try
		{
			int num = ((op.DocumentChunkSize > 0) ? op.DocumentChunkSize : 131072);
			op.SetResult(fetcher.RetrieveDocumentMetaData(op.IndexSystem, num, op.Tenant, op.ContinuationToken));
		}
		catch (OperationCanceledException ex)
		{
			throw Extensions.PreserveStackTrace((Exception)ex);
		}
		catch (ThreadInterruptedException ex2)
		{
			throw Extensions.PreserveStackTrace((Exception)ex2);
		}
		catch (OutOfMemoryException ex3)
		{
			throw Extensions.PreserveStackTrace((Exception)ex3);
		}
		catch (ThreadAbortException ex4)
		{
			throw Extensions.PreserveStackTrace((Exception)ex4);
		}
		catch (StaleServiceReferenceException)
		{
			((ILevelMessageLogger)logger.ManualTag(TaggingUtilities.ReserveTag(7459490u), "HandleFetchMetaDataRequest", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\ContentEngine\\ContentPush\\MetaDataRequests\\MetaDataRequestHandler.cs", 239)).High("Stale service exception caught. No longer using outdated metadata provider. {0} in {1}", new object[2]
			{
				RuntimeHelpers.GetHashCode(fetcher),
				RuntimeHelpers.GetHashCode(this)
			});
			op.SetFailure("No longer in contact with the index controller of farm " + op.FarmLabel);
			lock (mutex)
			{
				metaDataFetchers.Remove(fetcher);
			}
		}
		catch (ServiceInvocationException ex6)
		{
			ServiceInvocationException ex7 = ex6;
			((ILevelMessageLogger)logger.ManualTag(TaggingUtilities.ReserveTag(7459491u), "HandleFetchMetaDataRequest", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\ContentEngine\\ContentPush\\MetaDataRequests\\MetaDataRequestHandler.cs", 251)).High("Intermittent failure when fetching metadata {0} in {1}: {2}", new object[3]
			{
				RuntimeHelpers.GetHashCode(fetcher),
				RuntimeHelpers.GetHashCode(this),
				ex7
			});
			op.SetFailure("Failed to communicate with index controller for farm " + op.FarmLabel + ": " + ((Exception)(object)ex7).Message);
		}
		catch (Exception ex8)
		{
			((ILevelMessageLogger)logger.ManualTag(TaggingUtilities.ReserveTag(7459520u), "HandleFetchMetaDataRequest", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\ContentEngine\\ContentPush\\MetaDataRequests\\MetaDataRequestHandler.cs", 260)).High("Unexpected failure when fetching metadata: {0} in {1}: {2}", new object[3]
			{
				RuntimeHelpers.GetHashCode(fetcher),
				RuntimeHelpers.GetHashCode(this),
				ex8
			});
			op.SetFailure(ex8.Message);
		}
		WriteReply(op);
	}

	private bool HandleRequestTimeout()
	{
		DateTime timeoutTime = clock.UtcNow - waitForFetcherInjectionTimeout;
		List<MetaDataOp> list = metaDataRequests.Take((MetaDataOp op) => op.ReceivedTime < timeoutTime, 1000, 0).ToList();
		foreach (MetaDataOp item in list)
		{
			((ILevelMessageLogger)logger.ManualTag(TaggingUtilities.ReserveTag(7459521u), "HandleRequestTimeout", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\ContentEngine\\ContentPush\\MetaDataRequests\\MetaDataRequestHandler.cs", 277)).High("Timing out metadata request as we have no injected host controller to ask for data from.", new object[0]);
			item.SetFailure("No document metadata fetcher injected into content push layer in content engine. Timing out request after timeout of " + waitForFetcherInjectionTimeout);
			WriteReply(item);
		}
		return list.Any();
	}

	private void WriteReply(MetaDataOp op)
	{
		((ILevelMessageLogger)logger.ManualTag(TaggingUtilities.ReserveTag(7459522u), "WriteReply", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\ContentEngine\\ContentPush\\MetaDataRequests\\MetaDataRequestHandler.cs", 289)).Medium("Replying to metadata operation {0}", new object[1] { op });
		client.Write((IAzureRequest)(object)op);
		((ILevelMessageLogger)logger.ManualTag(TaggingUtilities.ReserveTag(7637195u), "WriteReply", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\ContentEngine\\ContentPush\\MetaDataRequests\\MetaDataRequestHandler.cs", 292)).Medium("Done replying to metadata request. Thread free to process next request.", new object[1] { op });
	}

	private void VerifyStarted()
	{
		if (!started)
		{
			throw new InvalidOperationException("Attempt to call prior to starting the request handler");
		}
	}
}
