using System;
using System.Collections.Generic;
using Cobalt.AllMetrics;
using Cobalt.Base;
using Cobalt.BlobStorage;
using Cobalt.ProgressReporting;
using Cobalt.StreamStorage;

namespace Cobalt;

public class CobaltStorageOnHostBlobStore : CobaltStorage
{
	private class RequestManipulatorForAfterEvent : RequestManipulator
	{
		private readonly CobaltStorageOnHostBlobStore _cobaltStorage;

		public RequestManipulatorForAfterEvent(CobaltStorageOnHostBlobStore cobaltStorage, RequestProcessor next)
			: base(next)
		{
			_cobaltStorage = cobaltStorage;
		}

		public override void OnAfterExecuteRequest(Request request)
		{
			_cobaltStorage.OnAfterExecuteRequest(request);
		}
	}

	private class CellStorageRequestRouter : RequestRouter
	{
		private readonly CobaltStorageOnHostBlobStore _cobaltStorage;

		public CellStorageRequestRouter(CobaltStorageOnHostBlobStore cobaltStorage)
		{
			_cobaltStorage = cobaltStorage;
		}

		public override bool HandlesRequest(Request request)
		{
			if (request.RequestCategory == RequestCategory.Cell)
			{
				return _cobaltStorage.StreamScope.PartitionId == request.PartitionId;
			}
			return false;
		}

		protected override RequestProcessor RouteRequest(Request request)
		{
			PutChangesRequest putChangesRequest = request as PutChangesRequest;
			CellStorageConfig cellStorageConfig = new CellStorageConfig();
			cellStorageConfig.StoreFragmentSize = 1048576uL;
			cellStorageConfig.WaterlineGuid = _cobaltStorage.UniqueId.NotGuid();
			cellStorageConfig.UseWaterlineGuidForSerialNumberKnowledge = request.PartitionId != FilePartitionId.O14EditorsTable && request.PartitionId != FilePartitionId.Content;
			cellStorageConfig.O15SharePointHackMainStoreChangeNotPersisted = putChangesRequest != null && putChangesRequest.Input.PutChangesType == PutChangesRequest.Type.Partial;
			cellStorageConfig.ComputeDataHashes = request.PartitionId == FilePartitionId.Content;
			CellStorageConfig config = cellStorageConfig;
			CellStorageMetrics metrics = new CellStorageMetrics();
			CellStorageStore cellStorageStore = new CellStorageStore(_cobaltStorage._bxStore, null, config, metrics, request.PartitionId);
			return new CellStorageProcessor(cellStorageStore, null);
		}
	}

	private readonly ScopePath _streamScope;

	private readonly HostBlobStore _hostBlobStore;

	private readonly BxStore _bxStore;

	private readonly RequestProcessor _requestProcessorImpl;

	private IStreamStorage _streamStorage;

	public override ArrayGuid UniqueId => _hostBlobStore.UniqueId;

	public override ScopePath StreamScope => _streamScope;

	public override IStreamStorage StreamStorage
	{
		get
		{
			if (_streamStorage == null)
			{
				if (_streamScope.IsUnderOrEqual(ScopePath.Content))
				{
					_streamStorage = OnWrapStreamStorage(new StreamStorageOnHostBlobStore(_bxStore));
				}
				else if (_streamScope.IsUnderOrEqual(ScopePath.Preview))
				{
					_streamStorage = OnWrapStreamStorage(new StreamStorageOnHostBlobStore(null, _bxStore));
				}
				else
				{
					if (!_streamScope.IsUnderOrEqual(ScopePath.DurableMetadata))
					{
						throw new NotSupportedException();
					}
					_streamStorage = OnWrapStreamStorage(new StreamStorageOnHostBlobStore(null, null, _bxStore));
				}
			}
			return _streamStorage;
		}
	}

	public override RequestProcessor RequestProcessor => _requestProcessorImpl;

	public CobaltStorageOnHostBlobStore(ScopePath streamScope, HostBlobStore hostBlobStore, ulong flushGenerationNumber = 0uL)
	{
		_streamScope = streamScope;
		_hostBlobStore = hostBlobStore;
		if (_streamScope.IsUnderOrEqual(ScopePath.Preview))
		{
			_bxStore = new BxStoreSelector(streamScope.PartitionId, _hostBlobStore, flushGenerationNumber);
		}
		else
		{
			_bxStore = BxStoreOnBlobStore.Create(_hostBlobStore);
		}
		_requestProcessorImpl = new RequestManipulatorForAfterEvent(this, new CellStorageRequestRouter(this));
	}

	public override IObjectStorage GetObjectStorage(ScopePath path)
	{
		if (!path.IsUnderOrEqual(StreamScope))
		{
			throw new ErrorExceptionTag(33690460u, ErrorValue.InvalidStreamPath);
		}
		return new ObjectStorageOnBlobStore(_hostBlobStore);
	}

	public override Dump GetDump(ScopePath path, Progress progress)
	{
		return new HostBlobStoreDump(_hostBlobStore);
	}

	protected override IList<StorageAnalysis> OnGetStorageAnalysis(ScopePath path, Progress progress)
	{
		using (progress = Progress.Ensure(progress, $"Getting storage analysis for {path}"))
		{
			HostBlobStoreDump hostBlobStoreDump = new HostBlobStoreDump(_hostBlobStore);
			DumpAnalysis dumpAnalysis;
			using (Progress progress2 = progress.CreateChildProgress(new PercentageWorkValue(50), "Generating store dump"))
			{
				dumpAnalysis = DumpAnalysis.Create(hostBlobStoreDump, progress2);
			}
			return new StorageAnalysis[1]
			{
				new StorageAnalysis(StreamScope, hostBlobStoreDump, dumpAnalysis)
			};
		}
	}

	protected virtual IStreamStorage OnWrapStreamStorage(IStreamStorage streamStorage)
	{
		return streamStorage;
	}

	protected virtual void OnAfterExecuteRequest(Request request)
	{
	}
}
