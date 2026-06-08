using System;
using System.Collections.Generic;
using System.Linq;
using Cobalt.Base;
using Cobalt.Server;

namespace Cobalt;

public class CobaltFile
{
	public delegate CobaltFilePartitionConfig GetConfigForPartitionAndVersion(FilePartitionId partition, VersionToken versionToken);

	private class Endpoint : CobaltEndpoint
	{
		private readonly CobaltFile _parent;

		public Endpoint(CobaltFile parent)
		{
			_parent = parent;
		}

		public override void ExecuteRequestBatch(RequestBatch requestBatch)
		{
			GetRequestProcessor().ExecuteRequestBatch(requestBatch);
		}

		private RequestProcessor GetRequestProcessor()
		{
			CellRequestProcessor cellRequestProcessor = new CellRequestProcessor(_parent);
			RequestProcessor[] array = ((_parent.HostFile == null) ? new RequestProcessor[9]
			{
				new EditorsTableUtils.EditorsPartitionCellProcessor(_parent.HostLockingStore),
				new CoauthProcessor(_parent.HostLockingStore),
				new CoauthExtensionsProcessor(_parent.HostLockingStore),
				new EditorsTableProcessor(_parent.HostLockingStore),
				new DocMetaInfoAndVersionProcessor(_parent.HostLockingStore),
				new VersioningProcessor(_parent.HostLockingStore),
				new PropertiesRequestProcessor(_parent.HostMetadataStore),
				new StreamingRequestExecutor(cellRequestProcessor, 8388608uL),
				cellRequestProcessor
			} : new RequestProcessor[3]
			{
				new LockAndCoauthoringRequestProcessor(_parent.HostFile),
				new StreamingRequestExecutor(cellRequestProcessor, 8388608uL),
				cellRequestProcessor
			});
			IEnumerable<RequestProcessor> processors = ((_parent._requestProcessors != null) ? _parent._requestProcessors.Concat(array) : array);
			return new RequestRouterMultiplexier(processors);
		}
	}

	private class CellRequestProcessor : RequestExecutor
	{
		private readonly CobaltFile _cobaltFile;

		public CellRequestProcessor(CobaltFile cobaltFile)
		{
			_cobaltFile = cobaltFile;
		}

		public override bool HandlesRequest(Request request)
		{
			if (request.RequestCategory != RequestCategory.Cell)
			{
				return request.RequestCategory == RequestCategory.Stream;
			}
			return true;
		}

		protected override void OnExecuteRequest(Request request)
		{
			VersionToken versionToken = null;
			QueryChangesRequest queryChangesRequest = request as QueryChangesRequest;
			if (queryChangesRequest != null && queryChangesRequest.Input.Version != null)
			{
				versionToken = queryChangesRequest.Input.Version;
			}
			if (request is QueryDiagnosticStorageDumpRequest queryDiagnosticStorageDumpRequest && queryDiagnosticStorageDumpRequest.Input.Version != null)
			{
				versionToken = queryDiagnosticStorageDumpRequest.Input.Version;
			}
			CobaltFilePartition cobaltFilePartition = _cobaltFile.GetCobaltFilePartition(request.PartitionId, versionToken);
			if (queryChangesRequest != null)
			{
				queryChangesRequest.Input.CheckForFileExists = true;
			}
			if (_cobaltFile._hostFile != null)
			{
				PutChangesRequest putChangesRequest = request as PutChangesRequest;
				WssCellRequestOption wssCellRequestOption = request.RequestOptions.OptionOrNull<WssCellRequestOption>();
				if (wssCellRequestOption != null && wssCellRequestOption.Input.ExclusiveLockId.HasValue && putChangesRequest != null && putChangesRequest.Input.PutChangesType != PutChangesRequest.Type.Partial)
				{
					HostFileUpdate hostFileUpdate = _cobaltFile._hostFile.CreateUpdate(request.PartitionId);
					DateTime timeout = DateTime.UtcNow.AddSeconds(wssCellRequestOption.Input.Timeout ?? 3600);
					ArrayGuid? clientId = null;
					if (ArrayGuid.TryParse(wssCellRequestOption.Input.ClientFileId, out var result))
					{
						clientId = result;
					}
					hostFileUpdate.LockUpdate.Lock = FileLock.TakeLock(_cobaltFile._hostFile.Lock, LockType.ExclusiveLock, wssCellRequestOption.Input.ExclusiveLockId.Value, timeout, "", clientId, allowIfTheSame: false);
					hostFileUpdate.Commit();
				}
				if (putChangesRequest != null && putChangesRequest.Input.PutChangesType != PutChangesRequest.Type.Partial && putChangesRequest.Input.LockId.HasValue && (_cobaltFile._hostFile.Lock == null || (_cobaltFile._hostFile.Lock.Type != LockType.None && _cobaltFile._hostFile.Lock.LockId != putChangesRequest.Input.LockId.Value)))
				{
					throw new ErrorExceptionTag(18698587u, ErrorValue.LockRequestFail);
				}
			}
			if (queryChangesRequest != null && _cobaltFile.HostLockingStore != null && !_cobaltFile.HostLockingStore.FileExists())
			{
				request.SetCompletedWithError(new Error(ErrorValue.FileNotFound));
				return;
			}
			cobaltFilePartition.CobaltEndpoint.ExecuteRequest(request);
			cobaltFilePartition.CommitChanges();
			if (queryChangesRequest != null && queryChangesRequest.Input.ReturnFileHash && queryChangesRequest.PartitionId == FilePartitionId.Content && queryChangesRequest.CompletedSuccessfully)
			{
				bool success;
				byte[] fileHash = _cobaltFile.GetCobaltFilePartition(FilePartitionId.Content).GetFileHash(out success);
				if (success)
				{
					queryChangesRequest.Output.FileHash = new FileHash(FileHash.HashType.AggregatedXorHash, fileHash);
				}
			}
			if (request is PutChangesRequest putChangesRequest2 && putChangesRequest2.CellRequestBatchOption.Input.ReturnVersionIdKnowledge && cobaltFilePartition.BaseHostBlobStore != null)
			{
				putChangesRequest2.Output.ResultantKnowledge = Knowledge.ReplaceContainedKnowledge(putChangesRequest2.Output.ResultantKnowledge, new VersionTokenKnowledge(new BsnVersionToken(cobaltFilePartition.BaseHostBlobStore.CurrentStoreBsn)));
			}
		}
	}

	private readonly DisposalEscrow _disposal;

	private readonly GetConfigForPartitionAndVersion _partitionConfigurations;

	private readonly HostLockingStore _hostLockingStore;

	private readonly HostFile _hostFile;

	private readonly HostMetadataStore _hostMetadataStore;

	private readonly IEnumerable<RequestProcessor> _requestProcessors;

	private readonly Dictionary<Tuple<FilePartitionId, VersionToken>, CobaltFilePartition> _partitionToCobaltFilePartition;

	private readonly Endpoint _endpoint;

	public CobaltEndpoint CobaltEndpoint => _endpoint;

	public HostLockingStore HostLockingStore => _hostLockingStore;

	public HostFile HostFile => _hostFile;

	public HostMetadataStore HostMetadataStore => _hostMetadataStore;

	public CobaltFile(DisposalEscrow disposal, GetConfigForPartitionAndVersion partitionConfigurations, HostLockingStore hostLockingStore, IEnumerable<RequestProcessor> requestProcessors = null, HostMetadataStore hostMetadataStore = null, HostFile hostFile = null)
	{
		_disposal = disposal;
		_partitionConfigurations = partitionConfigurations;
		_hostLockingStore = hostLockingStore;
		_hostFile = hostFile;
		_requestProcessors = requestProcessors;
		_partitionToCobaltFilePartition = new Dictionary<Tuple<FilePartitionId, VersionToken>, CobaltFilePartition>();
		_endpoint = new Endpoint(this);
		_hostMetadataStore = hostMetadataStore;
	}

	public void CommitChanges()
	{
		foreach (CobaltFilePartition value in _partitionToCobaltFilePartition.Values)
		{
			value.CommitChanges();
		}
	}

	public void AbortChanges()
	{
		foreach (CobaltFilePartition value in _partitionToCobaltFilePartition.Values)
		{
			value.AbortChanges();
		}
	}

	public CobaltFilePartition GetCobaltFilePartition(FilePartitionId partitionId)
	{
		return GetCobaltFilePartition(partitionId, null);
	}

	public CobaltFilePartition GetCobaltFilePartition(FilePartitionId partitionId, VersionToken versionToken)
	{
		Tuple<FilePartitionId, VersionToken> key = new Tuple<FilePartitionId, VersionToken>(partitionId, versionToken);
		if (_partitionToCobaltFilePartition.TryGetValue(key, out var value))
		{
			return value;
		}
		CobaltFilePartitionConfig cobaltFilePartitionConfig;
		try
		{
			cobaltFilePartitionConfig = _partitionConfigurations(partitionId, versionToken);
		}
		catch (Exception)
		{
			cobaltFilePartitionConfig = null;
		}
		if (cobaltFilePartitionConfig == null)
		{
			throw new ErrorExceptionTag(18698586u, ErrorValue.InvalidPartition);
		}
		if (cobaltFilePartitionConfig.PartitionId != partitionId)
		{
			throw new CatastrophicBugException("Mismatching partition ids");
		}
		value = new CobaltFilePartition(deferredAccess: false, _disposal);
		value.Configure(cobaltFilePartitionConfig);
		_partitionToCobaltFilePartition.Add(key, value);
		return value;
	}
}
