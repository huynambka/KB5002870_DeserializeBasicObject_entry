using System;
using Cobalt.AllMetrics;
using Cobalt.Base;
using Cobalt.Base.Collections;
using Cobalt.Base.IO;

namespace Cobalt;

public class FdaManager
{
	public class UnderFdaManager : PushToCallContext<UnderFdaManager>
	{
		public static bool IsUnder => PushToCallContext<UnderFdaManager>.CurrentInstance != null;

		public UnderFdaManager()
		{
		}

		public override StackItem<UnderFdaManager> Clone(ItemManagedStack<UnderFdaManager> stack)
		{
			return new UnderFdaManager(stack);
		}

		public UnderFdaManager(ItemManagedStack<UnderFdaManager> stack)
			: base(stack)
		{
		}
	}

	private readonly CobaltEndpoint _endpoint;

	private bool? _cellSchemaIsGenericFdaHint;

	private readonly Action<ArrayGuid> _onObservedSchemaId;

	private readonly CachedLength _cachedLength;

	private readonly bool _singleUseOnFailure;

	private readonly bool _computeFileDataHashes;

	private readonly DataHashingMetrics _hashingMetrics;

	private readonly StreamStorageConfig _streamStorageConfig;

	private readonly Action<long> _repairCachedLength;

	private FdaHandler _handler;

	private bool _handlerDirty;

	private bool _handlerUsedExternally;

	private readonly CobaltFilePartition.FileDataExclusion _fileDataExclusion;

	public bool DataHashingEnabled
	{
		get
		{
			using (new UnderFdaManager())
			{
				return _computeFileDataHashes;
			}
		}
	}

	public FdaManager(CobaltEndpoint endpoint, bool? cellSchemaIsGenericFdaHint, Action<ArrayGuid> onObservedSchemaId, CachedLength cachedLength, CobaltFilePartition.FileDataExclusion fileDataExclusion, bool singleUseOnFailure, bool computeFileDataHashes = false, DataHashingMetrics hashingMetrics = null, StreamStorageConfig streamStorageConfig = null, Action<long> repairCachedLength = null)
	{
		_endpoint = endpoint;
		_cellSchemaIsGenericFdaHint = cellSchemaIsGenericFdaHint;
		_onObservedSchemaId = onObservedSchemaId;
		_cachedLength = cachedLength;
		_fileDataExclusion = fileDataExclusion;
		_singleUseOnFailure = singleUseOnFailure;
		_computeFileDataHashes = computeFileDataHashes;
		_hashingMetrics = hashingMetrics;
		_streamStorageConfig = streamStorageConfig;
		_repairCachedLength = repairCachedLength;
	}

	public Bytes GetStream(ExtendedGuid streamId)
	{
		if (GenericFda.ContentStreamId == streamId)
		{
			return new OnDemandBytes(() => GetStreamInternal(streamId), null, OnSetHandlerDirtyState, _cachedLength, _repairCachedLength);
		}
		return new OnDemandBytes(() => GetStreamInternal(streamId), null, OnSetHandlerDirtyState);
	}

	public void SetStream(ExtendedGuid streamId, Atom source, out Metrics metrics)
	{
		using (new UnderFdaManager())
		{
			EnsureHandler(source);
			_handler.SetStream(streamId, source, out metrics);
			_handlerDirty = true;
		}
	}

	public void SetStream(ExtendedGuid streamId, Bytes source, out Metrics metrics)
	{
		using (new UnderFdaManager())
		{
			EnsureHandler(source);
			_handler.SetStream(streamId, source, out metrics);
			_handlerDirty = true;
		}
	}

	public void CommitChanges(ExtendedCoherencyMode extendedCoherencyMode)
	{
		using (new UnderFdaManager())
		{
			if (_handler != null)
			{
				_handler.CommitChanges(extendedCoherencyMode);
				_handlerDirty = false;
			}
		}
	}

	public byte[] GetDataHashForCommittedGraph(out bool success, DataHashComputeOption option = DataHashComputeOption.ComputeNothing)
	{
		using (new UnderFdaManager())
		{
			SetHandlerForCurrentSchema();
			if (_handler == null || !_handler.DataHashingEnabled)
			{
				success = false;
				return null;
			}
			return _handler.GetDataHashForCommittedGraph(out success, option);
		}
	}

	private Bytes GetStreamInternal(ExtendedGuid streamId)
	{
		using (new UnderFdaManager())
		{
			EnsureHandler();
			if (!_handler.GetStream(streamId, out var bytes))
			{
				if (_handler is GenericFdaHandler)
				{
					_handler = new PackagingFdaHandler(_endpoint, _onObservedSchemaId, _fileDataExclusion);
				}
				else
				{
					if (!(_handler is PackagingFdaHandler))
					{
						throw new CatastrophicBugException("");
					}
					_handler = new GenericFdaHandler(_endpoint, _onObservedSchemaId, _singleUseOnFailure, _computeFileDataHashes, _hashingMetrics);
				}
				if (!_handler.GetStream(streamId, out bytes))
				{
					Log.WriteTag(7438748u, ComponentId.FdaManager, Log.Level.Critical, "InternalImplementationFailure FdaManager failed to get stream");
					throw new ErrorExceptionTag(18998687u, ErrorValue.InternalImplementationFailure27, "InternalImplementationFailure FdaManager failed to get stream");
				}
			}
			_handlerUsedExternally = true;
			return bytes;
		}
	}

	private void EnsureHandler(Bytes sniff = null)
	{
		if (sniff != null)
		{
			if (PackagingFda.IsPackage(sniff, out var _))
			{
				_handler = new PackagingFdaHandler(_endpoint, _onObservedSchemaId, _fileDataExclusion);
				_cellSchemaIsGenericFdaHint = false;
				return;
			}
			if (!(_handler is GenericFdaHandler))
			{
				_handler = new GenericFdaHandler(_endpoint, _onObservedSchemaId, _singleUseOnFailure, _computeFileDataHashes, _hashingMetrics, _streamStorageConfig);
			}
			_cellSchemaIsGenericFdaHint = true;
		}
		else if (_handler == null)
		{
			if (!_cellSchemaIsGenericFdaHint.HasValue || _cellSchemaIsGenericFdaHint.Value)
			{
				_handler = new GenericFdaHandler(_endpoint, _onObservedSchemaId, _singleUseOnFailure, _computeFileDataHashes, _hashingMetrics, _streamStorageConfig);
			}
			else
			{
				_handler = new PackagingFdaHandler(_endpoint, _onObservedSchemaId, _fileDataExclusion);
			}
		}
	}

	private void SetHandlerForCurrentSchema()
	{
		if (_handler != null && (_handlerDirty || _handlerUsedExternally))
		{
			return;
		}
		StorageManifest storageManifest = CellStorageUtils.GetStorageManifest(_endpoint);
		Type type = ((storageManifest == null) ? null : ((!(storageManifest.SchemaId == GenericFda.SchemaId)) ? typeof(PackagingFdaHandler) : typeof(GenericFdaHandler)));
		if (type != ((_handler != null) ? _handler.GetType() : null))
		{
			if (type == typeof(GenericFdaHandler))
			{
				_handler = new GenericFdaHandler(_endpoint, _onObservedSchemaId, _singleUseOnFailure, _computeFileDataHashes, _hashingMetrics);
			}
			else if (type == typeof(PackagingFdaHandler))
			{
				_handler = new PackagingFdaHandler(_endpoint, _onObservedSchemaId, _fileDataExclusion);
			}
			else if (type == null)
			{
				_handler = null;
			}
		}
	}

	private void OnSetHandlerDirtyState()
	{
		_handlerDirty = true;
	}
}
