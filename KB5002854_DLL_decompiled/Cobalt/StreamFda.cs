using System;
using System.Collections.Generic;
using System.Linq;
using Cobalt.AllMetrics;
using Cobalt.Base;
using Cobalt.Base.Collections;
using Cobalt.BlobStorage;

namespace Cobalt;

public abstract class StreamFda
{
	public class Config : StreamFdaGraph.Config
	{
	}

	private bool _haveRefreshedOnce;

	private readonly List<StreamFdaStream> _streams = new List<StreamFdaStream>();

	private readonly StreamFdaGraph _graphInternal;

	private readonly Config _config;

	private readonly StreamFdaShreddingMetrics _metrics = new StreamFdaShreddingMetrics();

	public static ExtendedGuid ContentStreamId => RootId.Default.Value;

	public Knowledge CurrentKnowledgeState => TheGraph.CurrentKnowledgeState;

	public StreamFdaRootCell RootCell => TheGraph.RootCell;

	public ulong ObjectBatchSize => _config.ObjectBatchSize;

	public StreamFdaShreddingMetrics Metrics => _metrics;

	private StreamFdaGraph TheGraph
	{
		get
		{
			Refresh(onlyIfFirstTime: true);
			return _graphInternal;
		}
	}

	public abstract ArrayGuid SchemaId { get; }

	protected StreamFda(StreamFdaGraph graph, Config config = null)
	{
		_graphInternal = graph;
		_config = config ?? new Config();
	}

	public StreamFdaStream GetStream(ExtendedGuid streamId, bool forceInitialChecks = false)
	{
		if (forceInitialChecks)
		{
			Refresh(onlyIfFirstTime: true);
		}
		if (_streams.FindFirst(out var found, (StreamFdaStream x) => x.StreamId == streamId))
		{
			return found;
		}
		return new StreamFdaStream(this, streamId);
	}

	public StreamFdaStream GetContentStream()
	{
		return GetStream(ContentStreamId);
	}

	public PluggableSchemaRootObjectNode GetContentRoot()
	{
		return (PluggableSchemaRootObjectNode)GetContentStream().RootNode;
	}

	public void Refresh(bool onlyIfFirstTime = false, bool allowSchemaChange = false)
	{
		if (onlyIfFirstTime && _haveRefreshedOnce)
		{
			return;
		}
		using (new LogScope(ComponentId.StreamFda, Log.Level.Verbose, "StreamFda Refresh"))
		{
			_graphInternal.Load(allowSchemaChange);
			_haveRefreshedOnce = true;
			foreach (StreamFdaStream stream in _streams)
			{
				stream.OnAfterRefresh();
			}
		}
		_graphInternal.RootCell.CalculateFetchObjectBatches();
	}

	public void CommitChanges(ExtendedCoherencyMode extendedCoherencyMode = ExtendedCoherencyMode.None, StoreUpdateOptions options = null)
	{
		using (new LogScope(ComponentId.StreamFda, Log.Level.Verbose, "StreamFda CommitChanges"))
		{
			foreach (StreamFdaStream stream in _streams)
			{
				stream.OnBeforeCommitChanges();
			}
			TheGraph.Save(RevisionBuildStrategy.Default, extendedCoherencyMode, options);
		}
	}

	internal void AddStream(StreamFdaStream stream)
	{
		if (_streams.Any((StreamFdaStream x) => x.StreamId == stream.StreamId))
		{
			throw new ArgumentException("Stream already exists");
		}
		_streams.Add(stream);
	}
}
