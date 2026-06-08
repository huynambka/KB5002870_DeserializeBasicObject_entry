using System;
using System.Collections.Generic;
using System.Linq;
using Cobalt.AllMetrics;
using Cobalt.Base;
using Cobalt.Base.Collections;
using Cobalt.BlobStorage;
using Cobalt.PerformanceTracing;

namespace Cobalt;

public class GenericFda : IDiagnosticDumpable
{
	public class Config : GenericFdaGraph.Config
	{
	}

	private bool _haveRefreshedOnce;

	private readonly List<GenericFdaStream> _streams = new List<GenericFdaStream>();

	private readonly GenericFdaGraph _graphInternal;

	private readonly Config _config;

	private readonly GenericFdaShreddingMetrics _metrics = new GenericFdaShreddingMetrics();

	public static readonly ArrayGuid SchemaId = CellStorageUsageConstants.GenericFdaSchemaId;

	public IEnumerable<ExtendedGuid> StreamIds
	{
		get
		{
			if (TheGraph.RootCell != null)
			{
				return TheGraph.RootCell.RootObjects.Select((Tuple<RootId, ObjectNode> x) => x.Item1.Value);
			}
			return Enumerable.Empty<ExtendedGuid>();
		}
	}

	public int CountOfStreams
	{
		get
		{
			if (TheGraph.RootCell == null)
			{
				return 0;
			}
			return TheGraph.RootCell.RootObjects.Count();
		}
	}

	public static ExtendedGuid ContentStreamId => RootId.Default.Value;

	public Knowledge CurrentKnowledgeState => TheGraph.CurrentKnowledgeState;

	public GenericFdaGraph.GenericFdaCell RootCell => TheGraph.RootCell;

	public ulong ObjectBatchSize => _config.ObjectBatchSize;

	public bool DataHashingEnabled => _config.ComputeDataHashes;

	public GenericFdaShreddingMetrics Metrics => _metrics;

	public GenericFdaGraph TheGraph
	{
		get
		{
			Refresh(onlyIfFirstTime: true);
			return _graphInternal;
		}
	}

	public FormattedString DiagnosticDumpName => "GenericFda";

	public GenericFda(ICobaltGraphEndpoint cobaltEndpoint, FilePartitionId filePartitionId, Config config = null)
	{
		_graphInternal = new GenericFdaGraph(cobaltEndpoint, filePartitionId, config);
		_config = config ?? new Config();
	}

	public GenericFda(ICobaltGraphEndpoint cobaltEndpoint, Config config = null)
		: this(cobaltEndpoint, FilePartitionId.Content, config)
	{
	}

	public GenericFda(DataElementGraph dataElementGraph, Config config = null)
	{
		_graphInternal = new GenericFdaGraph(dataElementGraph, config);
		_config = config ?? new Config();
	}

	public GenericFdaStream GetStream(ExtendedGuid streamId, bool forceInitialChecks = false, bool onlyIfExists = false)
	{
		if (forceInitialChecks)
		{
			Refresh(onlyIfFirstTime: true);
		}
		if (_streams.FindFirst(out var found, (GenericFdaStream x) => x.StreamId == streamId))
		{
			return found;
		}
		if (onlyIfExists && (TheGraph.RootCell == null || TheGraph.RootCell.RootObjects.All((Tuple<RootId, ObjectNode> x) => x.Item1.Value != streamId)))
		{
			return null;
		}
		return new GenericFdaStream(this, streamId);
	}

	public void DeleteStream(ExtendedGuid streamId)
	{
		if (TheGraph.RootCell != null)
		{
			TheGraph.RootCell.RemoveRoot(new RootId(streamId));
		}
	}

	public GenericFdaStream GetContentStream()
	{
		return GetStream(ContentStreamId);
	}

	public static string StreamIdToString(ExtendedGuid streamId)
	{
		if (streamId == ContentStreamId || streamId.IsNil)
		{
			return "Content";
		}
		return streamId.ToString();
	}

	public void Refresh(bool onlyIfFirstTime = false, bool allowSchemaChange = false, bool refreshDataElementGraph = true)
	{
		if (onlyIfFirstTime && _haveRefreshedOnce)
		{
			return;
		}
		using (ComponentTracer.CreateWithDescriptionFormat(ComponentId.GenericFda, Log.Level.Verbose, "GenericFda Refresh"))
		{
			_graphInternal.Load(allowSchemaChange, null, refreshDataElementGraph);
			_haveRefreshedOnce = true;
			foreach (GenericFdaStream stream in _streams)
			{
				stream.OnAfterRefresh();
			}
		}
		_graphInternal.RootCell.CalculateFetchObjectBatches();
	}

	public void CommitChanges(ExtendedCoherencyMode extendedCoherencyMode = ExtendedCoherencyMode.None, StoreUpdateOptions options = null)
	{
		using (ComponentTracer.CreateWithDescriptionFormat(ComponentId.GenericFda, Log.Level.Verbose, "GenericFda CommitChanges"))
		{
			foreach (GenericFdaStream stream in _streams)
			{
				stream.OnBeforeCommitChanges();
			}
			TheGraph.Save(RevisionBuildStrategy.Default, extendedCoherencyMode, options);
		}
	}

	public void CommitChanges(CellGraph.SaveTransaction saveTransaction)
	{
		using (ComponentTracer.CreateWithDescriptionFormat(ComponentId.GenericFda, Log.Level.Verbose, "GenericFda CommitChanges"))
		{
			foreach (GenericFdaStream stream in _streams)
			{
				stream.OnBeforeCommitChanges();
			}
			TheGraph.Save(saveTransaction);
		}
	}

	internal void AddStream(GenericFdaStream stream)
	{
		if (_streams.Any((GenericFdaStream x) => x.StreamId == stream.StreamId))
		{
			throw new ArgumentException("Stream already exists");
		}
		_streams.Add(stream);
	}

	public object ToDiagnosticDump()
	{
		DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
		foreach (ExtendedGuid streamId in StreamIds)
		{
			diagnosticDumpTable.AddRow((streamId == ContentStreamId) ? "Content" : $"StreamId: {streamId}", GetStream(streamId));
		}
		return diagnosticDumpTable;
	}
}
