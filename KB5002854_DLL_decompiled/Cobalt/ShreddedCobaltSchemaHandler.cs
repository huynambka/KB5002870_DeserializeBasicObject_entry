using System;
using System.Diagnostics;
using Cobalt.AllMetrics;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.BlobStorage;

namespace Cobalt;

public class ShreddedCobaltSchemaHandler : SchemaHandler
{
	private static readonly Guid HostBlobStoreCommitBufferKillSwitchId = new Guid("{240BB601-FF56-4AC8-A696-5DF198E66BF1}");

	private readonly HostBlobStore _hostBlobStore;

	private readonly BlobStore _mrtStore;

	private readonly DisposalEscrow _disposal;

	private readonly CachedLength _cachedLength;

	private ArrayGuid? _lastObservedSchemaId;

	private bool? _lastObservedCellSchemaIsGenericFda;

	private readonly ICommitBuffer _commitBuffer;

	private FdaManager _fdaManager;

	private readonly CellStorageMetrics _cellStorageMetrics;

	private readonly RequestProcessor _candidateEndpoint;

	private ExtendedCoherencyMode _extendedCoherencyMode;

	private readonly CobaltFilePartition.FileDataExclusion _fileDataExclusion;

	private readonly bool _computeDataHashes;

	private readonly DataHashingMetrics _hashingMetrics;

	private readonly HostMetadataStore _metadataStore;

	private readonly ShreddedSchemaMetrics _metrics;

	private readonly StreamStorageConfig _streamStorageConfig;

	private readonly Action<long> _repairCachedLength;

	public override bool SupportsCobalt => true;

	public override RequestProcessor CobaltEndpoint
	{
		get
		{
			if (base.Zombied)
			{
				throw new InvalidOperationException("Object has been zombied");
			}
			return this;
		}
	}

	public override bool HasPendingChanges => _commitBuffer.HasBufferedChanges;

	public override ArrayGuid? CellSchemaId => _lastObservedSchemaId;

	public override bool? CellSchemaIsGenericFda
	{
		get
		{
			if (_lastObservedCellSchemaIsGenericFda.HasValue)
			{
				return _lastObservedCellSchemaIsGenericFda.Value;
			}
			if (_lastObservedSchemaId.HasValue)
			{
				return _lastObservedSchemaId.Value == GenericFda.SchemaId;
			}
			return null;
		}
	}

	public override ExtendedCoherencyMode ExtendedCoherencyMode => _extendedCoherencyMode;

	public ShreddedSchemaMetrics Metrics => _metrics;

	public byte[] CachedComputedDataHash { get; private set; }

	private FdaManager TheFdaManager
	{
		get
		{
			if (_fdaManager == null)
			{
				_fdaManager = new FdaManager(_candidateEndpoint, CellSchemaIsGenericFda, delegate(ArrayGuid observedSchemaId)
				{
					_lastObservedSchemaId = observedSchemaId;
				}, _cachedLength, _fileDataExclusion, singleUseOnFailure: true, _computeDataHashes, _hashingMetrics, _streamStorageConfig, _repairCachedLength);
			}
			return _fdaManager;
		}
	}

	public ShreddedCobaltSchemaHandler(FilePartitionId? partitionId, HostBlobStore hostBlobStore, BlobStore mrtStore, bool? cellSchemaIsGenericFdaHint, CachedLength cachedLength, CellStorageConfig cellStorageConfig, CobaltFilePartition.FileDataExclusion fileDataExclusion, DataHashingMetrics hashingMetrics, HostMetadataStore metadataStore, DisposalEscrow disposal, StreamStorageConfig streamStorageConfig, Action<long> repairCachedLength = null)
	{
		if (hostBlobStore == null)
		{
			throw new ArgumentNullException("hostBlobStore");
		}
		_hostBlobStore = hostBlobStore;
		_mrtStore = mrtStore;
		_disposal = disposal;
		_lastObservedCellSchemaIsGenericFda = cellSchemaIsGenericFdaHint;
		_cachedLength = cachedLength;
		_fileDataExclusion = fileDataExclusion;
		_hashingMetrics = hashingMetrics;
		_metadataStore = metadataStore;
		_streamStorageConfig = streamStorageConfig;
		_repairCachedLength = repairCachedLength;
		if (cellStorageConfig == null)
		{
			cellStorageConfig = new CellStorageConfig();
		}
		_computeDataHashes = cellStorageConfig.ComputeDataHashes;
		BxStore bxStore;
		if (KillSwitch.IsActive(HostBlobStoreCommitBufferKillSwitchId, "3/12/2018", "HostBlobStoreCommitBufferKillSwitchId"))
		{
			BxStore baseStore = BxStoreOnBlobStore.Create(_hostBlobStore);
			bxStore = (BxStore)(_commitBuffer = new BxStoreCommitBuffer(baseStore, _disposal));
		}
		else
		{
			HostBlobStoreCommitBuffer hostBlobStoreCommitBuffer = new HostBlobStoreCommitBuffer(_hostBlobStore);
			bxStore = BxStoreOnBlobStore.Create(hostBlobStoreCommitBuffer);
			_commitBuffer = hostBlobStoreCommitBuffer;
		}
		_cellStorageMetrics = new CellStorageMetrics();
		_candidateEndpoint = EndpointUtils.CreateCobaltEndpoint(_disposal, bxStore, cellStorageConfig, _mrtStore, _cellStorageMetrics, null, partitionId, metadataStore);
		_metrics = new ShreddedSchemaMetrics
		{
			BxStore = bxStore.Metrics
		};
	}

	public override bool HandlesRequest(Request request)
	{
		return _candidateEndpoint.HandlesRequest(request);
	}

	protected override void OnExecuteRequest(Request request)
	{
		EnsureFdaCommittedToCommitBuffer();
		_candidateEndpoint.ExecuteRequest(request);
		if (_cellStorageMetrics.LastObservedSchemaId.HasValue)
		{
			_lastObservedSchemaId = _cellStorageMetrics.LastObservedSchemaId;
		}
		if (_computeDataHashes && (request is PutChangesRequest || request is SetStreamDataRequest || request is CommitStreamUpdateRequest) && request.CompletedSuccessfully && request.PartitionId == FilePartitionId.Content && (!(request is PutChangesRequest) || ((PutChangesRequest)request).Input.PutChangesType != PutChangesRequest.Type.Partial))
		{
			ComputeHashesForAnyLoadedData();
		}
		if (request.HasSideEffects)
		{
			OnChangeEvent();
		}
		if (request.HasSideEffects && _cachedLength != null)
		{
			_cachedLength.Invalidate();
		}
	}

	public override Bytes GetStream(ExtendedGuid streamId)
	{
		if (base.Zombied)
		{
			throw new InvalidOperationException("Object has been zombied");
		}
		return TheFdaManager.GetStream(streamId);
	}

	public override void SetStream(ExtendedGuid streamId, Atom source, out Metrics metrics)
	{
		if (base.Zombied)
		{
			throw new InvalidOperationException("Object has been zombied");
		}
		TheFdaManager.SetStream(streamId, source, out metrics);
		_metrics.GenericFda = metrics as GenericFdaShreddingMetrics;
	}

	public override void SetStream(ExtendedGuid streamId, Bytes source, out Metrics metrics)
	{
		if (base.Zombied)
		{
			throw new InvalidOperationException("Object has been zombied");
		}
		TheFdaManager.SetStream(streamId, source, out metrics);
		_metrics.GenericFda = metrics as GenericFdaShreddingMetrics;
	}

	public override void StartExtendedCoherencyMode(bool okIfNotSupported)
	{
		if (_extendedCoherencyMode != ExtendedCoherencyMode.None)
		{
			throw new InvalidOperationException("Extended coherency mode is already active");
		}
		EnsureFdaCommittedToCommitBuffer();
		_extendedCoherencyMode = ExtendedCoherencyMode.NormalExtendedCoherency;
	}

	public override void FinishExtendedCoherencyMode(bool okIfNotSupported)
	{
		if (_extendedCoherencyMode == ExtendedCoherencyMode.None)
		{
			throw new InvalidOperationException("Extended coherency mode is not active");
		}
		EnsureFdaCommittedToCommitBuffer();
		_extendedCoherencyMode = ExtendedCoherencyMode.None;
	}

	public override void Commit()
	{
		EnsureFdaCommittedToCommitBuffer();
		_commitBuffer.Commit();
		CachedComputedDataHash = null;
	}

	public override void Abort()
	{
		_commitBuffer.Clear();
		_fdaManager = null;
	}

	protected override void OnSetHowToHandleRequestExceptionHandler(HowToHandleRequestExceptionHandler howToHandleRequestExceptionHandler)
	{
		if (!Equals(CobaltEndpoint))
		{
			CobaltEndpoint.SetHowToHandleRequestExceptionHandler(howToHandleRequestExceptionHandler);
		}
		if (_candidateEndpoint != null)
		{
			_candidateEndpoint.SetHowToHandleRequestExceptionHandler(howToHandleRequestExceptionHandler);
		}
	}

	public byte[] GetFileHash(out bool success, bool commitHash, DataHashComputeOption dataHashComputeOption = DataHashComputeOption.ComputeNothing)
	{
		if (CachedComputedDataHash != null)
		{
			success = true;
			return CachedComputedDataHash;
		}
		CachedComputedDataHash = TheFdaManager.GetDataHashForCommittedGraph(out success, dataHashComputeOption);
		if (commitHash && dataHashComputeOption != DataHashComputeOption.ComputeNothing)
		{
			TheFdaManager.CommitChanges(ExtendedCoherencyMode.NormalExtendedCoherency);
		}
		return CachedComputedDataHash;
	}

	private void ComputeHashesForAnyLoadedData()
	{
		checked
		{
			if (TheFdaManager.DataHashingEnabled)
			{
				int readBlobsFound = _hostBlobStore.GetMetrics().ReadBlobsFound;
				ulong readBlobBytes = _hostBlobStore.GetMetrics().ReadBlobBytes;
				Stopwatch stopwatch = new Stopwatch();
				stopwatch.Start();
				CachedComputedDataHash = TheFdaManager.GetDataHashForCommittedGraph(out var _, DataHashComputeOption.ComputeUnhashedNodes);
				TheFdaManager.CommitChanges(ExtendedCoherencyMode.NormalExtendedCoherency);
				stopwatch.Stop();
				if (_hashingMetrics != null)
				{
					_hashingMetrics.BlobBytesRead = _hostBlobStore.GetMetrics().ReadBlobBytes - readBlobBytes;
					_hashingMetrics.BlobsRead = _hostBlobStore.GetMetrics().ReadBlobsFound - readBlobsFound;
					_hashingMetrics.TimeSpentHashingInMilliseconds = stopwatch.ElapsedMilliseconds;
				}
			}
			else
			{
				CachedComputedDataHash = null;
			}
		}
	}

	private void EnsureFdaCommittedToCommitBuffer()
	{
		if (_fdaManager != null)
		{
			_fdaManager.CommitChanges(_extendedCoherencyMode);
		}
	}
}
