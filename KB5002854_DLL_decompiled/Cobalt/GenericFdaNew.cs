using System;
using System.Collections.Generic;
using System.Linq;
using Cobalt.AllMetrics;
using Cobalt.Base;
using Cobalt.Base.Collections;
using Cobalt.CellStorage;
using Cobalt.PerformanceTracing;

namespace Cobalt;

public class GenericFdaNew : IDiagnosticDumpable
{
	public sealed class UpdateTransaction : IDisposable
	{
		private readonly GenericFdaNew _genericFda;

		private readonly CellGraphUpdate _cellGraphUpdate;

		public UpdateTransaction(GenericFdaNew genericFda)
		{
			_genericFda = genericFda;
			_cellGraphUpdate = _genericFda._graphInternal.CreateUpdateTransaction();
		}

		public void Commit()
		{
			using (ComponentTracer.CreateWithDescriptionFormat(ComponentId.GenericFda, Log.Level.Verbose, "GenericFda CommitChanges"))
			{
				foreach (GenericFdaStreamNew stream in _genericFda._streams)
				{
					stream.OnBeforeCommitChanges();
				}
				_cellGraphUpdate.Commit();
			}
		}

		public void Abort()
		{
			_cellGraphUpdate.Abort();
		}

		public void Dispose()
		{
			_cellGraphUpdate.Dispose();
		}
	}

	public class Config : GenericFdaGraphNew.Config
	{
	}

	private bool _haveRefreshedOnce;

	private readonly List<GenericFdaStreamNew> _streams = new List<GenericFdaStreamNew>();

	private readonly GenericFdaGraphNew _graphInternal;

	private readonly Config _config;

	private readonly GenericFdaShreddingMetrics _metrics = new GenericFdaShreddingMetrics();

	public static readonly ArrayGuid SchemaId = CellStorageUsageConstants.GenericFdaSchemaId;

	public IEnumerable<ExtendedGuid> StreamIds
	{
		get
		{
			if (TheGraph.RootCell != null)
			{
				return TheGraph.RootCell.RootObjects.Select((ValueTuple<CellGraphObjectNode, RootId> x) => x.Item2.Value);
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

	public Knowledge CurrentKnowledgeState
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public GenericFdaGraphNew.GenericFdaCell RootCell => TheGraph.RootCell;

	public ulong ObjectBatchSize => _config.ObjectBatchSize;

	public bool DataHashingEnabled => _config.ComputeDataHashes;

	public GenericFdaShreddingMetrics Metrics => _metrics;

	public GenericFdaGraphNew TheGraph
	{
		get
		{
			Refresh(onlyIfFirstTime: true);
			return _graphInternal;
		}
	}

	public FormattedString DiagnosticDumpName => "GenericFda";

	public UpdateTransaction CreateUpdateTransaction()
	{
		return new UpdateTransaction(this);
	}

	public GenericFdaNew(CellDataElementGraph dataElementGraph, Config config = null)
	{
		_graphInternal = new GenericFdaGraphNew(dataElementGraph, config);
		_config = config ?? new Config();
	}

	public GenericFdaNew(HostBlobStore hostBlobStore, Config config = null)
		: this(new CellDataElementGraph(hostBlobStore), config)
	{
	}

	public GenericFdaStreamNew GetStream(ExtendedGuid streamId, bool forceInitialChecks = false, bool onlyIfExists = false)
	{
		if (forceInitialChecks)
		{
			Refresh(onlyIfFirstTime: true);
		}
		if (_streams.FindFirst(out var found, (GenericFdaStreamNew x) => x.StreamId == streamId))
		{
			return found;
		}
		if (onlyIfExists && (TheGraph.RootCell == null || TheGraph.RootCell.RootObjects.All((ValueTuple<CellGraphObjectNode, RootId> x) => x.Item2.Value != streamId)))
		{
			return null;
		}
		return new GenericFdaStreamNew(this, streamId);
	}

	public void DeleteStream(ExtendedGuid streamId)
	{
		if (TheGraph.RootCell != null)
		{
			TheGraph.RootCell.RemoveRoot(new RootId(streamId));
		}
	}

	public GenericFdaStreamNew GetContentStream()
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
			_graphInternal.Load(allowSchemaChange, refreshDataElementGraph);
			_haveRefreshedOnce = true;
			foreach (GenericFdaStreamNew stream in _streams)
			{
				stream.OnAfterRefresh();
			}
		}
		_graphInternal.RootCell.CalculateFetchObjectBatches();
	}

	internal void AddStream(GenericFdaStreamNew stream)
	{
		if (_streams.Any((GenericFdaStreamNew x) => x.StreamId == stream.StreamId))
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
