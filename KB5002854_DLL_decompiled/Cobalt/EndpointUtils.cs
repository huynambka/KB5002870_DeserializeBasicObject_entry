using System;
using System.Collections.Generic;
using System.IO;
using Cobalt.AllMetrics;
using Cobalt.Base.IO;
using Cobalt.BlobStorage;
using Cobalt.ProgressReporting;
using Cobalt.StreamStorage;

namespace Cobalt;

[ExternalClassApi("Cobalt.EndpointUtils")]
public static class EndpointUtils
{
	private sealed class CobaltEndpointOnExecuteRequestBatch : CobaltEndpoint
	{
		private readonly Action<RequestBatch> _executeRequestBatch;

		public CobaltEndpointOnExecuteRequestBatch(Action<RequestBatch> executeRequestBatch)
		{
			_executeRequestBatch = executeRequestBatch;
		}

		public override void ExecuteRequestBatch(RequestBatch requestBatch)
		{
			_executeRequestBatch(requestBatch);
		}
	}

	private sealed class CobaltEndpointOnSerializedExecuteRequestBatch : CobaltEndpoint
	{
		private readonly ProtocolVersion _version;

		private readonly Func<Atom, Atom> _executeSerializedRequestBatchFunc;

		public CobaltEndpointOnSerializedExecuteRequestBatch(Func<Atom, Atom> executeSerializedRequestBatchFunc, ProtocolVersion version = ProtocolVersion.Any)
		{
			_version = version;
			_executeSerializedRequestBatchFunc = executeSerializedRequestBatchFunc;
		}

		public override void ExecuteRequestBatch(RequestBatch requestBatch)
		{
			object context;
			Atom arg = requestBatch.SerializeInputToProtocol(_version, out context);
			Atom data = _executeSerializedRequestBatchFunc(arg);
			requestBatch.DeserializeOutputFromProtocol(data, context);
		}
	}

	public delegate HostBlobStore CreateHostBlobStoreForPartition(FilePartitionId partitionId);

	private class EndpointImpl : RequestRouterMultiplexier
	{
		private readonly CellStorageStore _cellStorageStore;

		private readonly HostLockingStore _hostLockingStore;

		public EndpointImpl(DisposalEscrow disposal, BxStore bxStore, BlobStore mrtStore, CellStorageConfig cellStorageConfig, CellStorageMetrics cellStorageMetrics, HostLockingStore hostLockingStore, FilePartitionId? filePartitionId, HostMetadataStore metadataStore)
		{
			LocalHostBlobStore localHostBlobStore = new LocalHostBlobStore(new LocalHostBlobStore.Config
			{
				TargetBlobSize = 1uL
			});
			disposal.Add(localHostBlobStore);
			mrtStore = mrtStore ?? BlobAggregator.Create(localHostBlobStore);
			cellStorageConfig = cellStorageConfig ?? new CellStorageConfig();
			cellStorageMetrics = cellStorageMetrics ?? new CellStorageMetrics();
			_cellStorageStore = new CellStorageStore(bxStore, mrtStore, cellStorageConfig, cellStorageMetrics, filePartitionId);
			_hostLockingStore = hostLockingStore;
			AddProcessor(new EditorsTableUtils.EditorsPartitionCellProcessor(_hostLockingStore));
			AddProcessor(new CoauthProcessor(_hostLockingStore));
			AddProcessor(new CoauthExtensionsProcessor(_hostLockingStore));
			AddProcessor(new EditorsTableProcessor(_hostLockingStore));
			AddProcessor(new DocMetaInfoAndVersionProcessor(_hostLockingStore));
			AddProcessor(new FileOperationProcessor(_hostLockingStore));
			AddProcessor(new VersioningProcessor(_hostLockingStore));
			AddProcessor(new PropertiesRequestProcessor(metadataStore));
			AddProcessor(new NoOpRequestProcessor());
			AddProcessor(new CellStorageProcessor(_cellStorageStore, metadataStore));
			StreamStorageOnCellStorageStore streamStorage = new StreamStorageOnCellStorageStore(_cellStorageStore);
			if (filePartitionId.HasValue)
			{
				if (filePartitionId.Value == FilePartitionId.Content)
				{
					AddProcessor(new StreamStorageProcessor(streamStorage, ScopePath.Content));
				}
				else if (filePartitionId.Value == FilePartitionId.Preview)
				{
					AddProcessor(new StreamStorageProcessor(streamStorage, ScopePath.Preview));
				}
			}
			else
			{
				AddProcessor(new StreamStorageProcessor(streamStorage, ScopePath.Root));
			}
		}

		public EndpointImpl(DisposalEscrow disposal, CreateHostBlobStoreForPartition hostBlobStoreDelegate, IEnumerable<FilePartitionId> supportedPartitions, BlobStore mrtStore, CellStorageConfig cellStorageConfig, CellStorageMetrics cellStorageMetrics, HostLockingStore hostLockingStore, HostMetadataStore metadataStore)
		{
			if (mrtStore != null)
			{
				LocalHostBlobStore localHostBlobStore = new LocalHostBlobStore(new LocalHostBlobStore.Config
				{
					TargetBlobSize = 1uL
				});
				disposal.Add(localHostBlobStore);
				mrtStore = BlobAggregator.Create(localHostBlobStore);
			}
			cellStorageConfig = cellStorageConfig ?? new CellStorageConfig();
			cellStorageMetrics = cellStorageMetrics ?? new CellStorageMetrics();
			_hostLockingStore = hostLockingStore;
			List<RequestProcessor> list = new List<RequestProcessor>
			{
				new EditorsTableUtils.EditorsPartitionCellProcessor(_hostLockingStore),
				new CoauthProcessor(_hostLockingStore),
				new CoauthExtensionsProcessor(_hostLockingStore),
				new EditorsTableProcessor(_hostLockingStore),
				new DocMetaInfoAndVersionProcessor(_hostLockingStore),
				new FileOperationProcessor(_hostLockingStore),
				new PropertiesRequestProcessor(metadataStore),
				new VersioningProcessor(_hostLockingStore),
				new NoOpRequestProcessor()
			};
			foreach (FilePartitionId supportedPartition in supportedPartitions)
			{
				HostBlobStore hostBlobStore = hostBlobStoreDelegate(supportedPartition);
				if (supportedPartition == FilePartitionId.Content)
				{
					CellStorageStore cellStorageStore = (_cellStorageStore = new CellStorageStore(BxStoreOnBlobStore.Create(hostBlobStore), mrtStore, cellStorageConfig, cellStorageMetrics, supportedPartition));
					list.Add(new CellStorageProcessor(cellStorageStore, metadataStore));
					list.Add(new StreamStorageProcessor(new StreamStorageOnCellStorageStore(cellStorageStore), ScopePath.Content));
					continue;
				}
				CellStorageStore cellStorageStore2 = new CellStorageStore(BxStoreOnBlobStore.Create(hostBlobStore), null, new CellStorageConfig(), new CellStorageMetrics(), supportedPartition);
				list.Add(new CellStorageProcessor(cellStorageStore2, null));
				if (supportedPartition == FilePartitionId.Preview)
				{
					list.Add(new StreamStorageProcessor(new StreamStorageOnCellStorageStore(cellStorageStore2), ScopePath.Preview));
				}
			}
			foreach (RequestProcessor item in list)
			{
				AddProcessor(item);
			}
		}
	}

	public static CobaltEndpoint GetEndpoint(Action<RequestBatch> executeRequestBatch)
	{
		return new CobaltEndpointOnExecuteRequestBatch(executeRequestBatch);
	}

	public static CobaltEndpoint GetEndpoint(Func<Atom, Atom> executeSerializedRequestBatch)
	{
		return new CobaltEndpointOnSerializedExecuteRequestBatch(executeSerializedRequestBatch);
	}

	public static CobaltEndpoint GetEndpoint(Func<Stream, Stream> executeSerializedRequestBatch)
	{
		return GetEndpoint((Atom input) => Atom.CreateFromStream(executeSerializedRequestBatch(new StreamFromBytes(input))));
	}

	public static CobaltEndpoint CreateTemporaryCobaltEndpoint(DisposalEscrow disposal, CellStorageConfig cellStorageConfig = null, HostLockingStore hostLockingStore = null, FilePartitionId? filePartitionId = null, LocalHostBlobStore.Config blobStoreConfig = null)
	{
		LocalHostBlobStore.Config config = blobStoreConfig;
		if (config == null)
		{
			LocalHostBlobStore.Config config2 = new LocalHostBlobStore.Config();
			config2.TargetBlobSize = 1uL;
			config = config2;
		}
		blobStoreConfig = config;
		LocalHostBlobStore localHostBlobStore = new LocalHostBlobStore(blobStoreConfig);
		disposal.Add(localHostBlobStore);
		return CreateCobaltEndpoint(disposal, localHostBlobStore, cellStorageConfig, null, null, hostLockingStore, filePartitionId);
	}

	public static RequestProcessor CreateCobaltEndpoint(DisposalEscrow disposal, BxStore bxStore, CellStorageConfig cellStorageConfig = null, BlobStore mrtStore = null, CellStorageMetrics cellStorageMetrics = null, HostLockingStore hostLockingStore = null, FilePartitionId? filePartitionId = null, HostMetadataStore metadataStore = null)
	{
		return new EndpointImpl(disposal, bxStore, mrtStore, cellStorageConfig, cellStorageMetrics, hostLockingStore, filePartitionId, metadataStore);
	}

	public static CobaltEndpoint CreateCobaltEndpoint(DisposalEscrow disposal, CreateHostBlobStoreForPartition hostBlobStoreDelegate, IEnumerable<FilePartitionId> supportedPartitions, CellStorageConfig cellStorageConfig = null, BlobStore mrtStore = null, CellStorageMetrics cellStorageMetrics = null, HostLockingStore hostLockingStore = null, HostMetadataStore metadataStore = null)
	{
		return new EndpointImpl(disposal, hostBlobStoreDelegate, supportedPartitions, mrtStore, cellStorageConfig, cellStorageMetrics, hostLockingStore, metadataStore);
	}

	public static CobaltEndpoint CreateCobaltEndpoint(DisposalEscrow disposal, HostBlobStore hostBlobStore, CellStorageConfig cellStorageConfig = null, BlobStore mrtStore = null, CellStorageMetrics cellStorageMetrics = null, HostLockingStore hostLockingStore = null, FilePartitionId? filePartitionId = null, HostMetadataStore metadataStore = null, BlobAggregatorConfig blobAggregatorConfig = null)
	{
		return new EndpointImpl(disposal, BxStoreOnBlobStore.Create(hostBlobStore, blobAggregatorConfig), mrtStore, cellStorageConfig, cellStorageMetrics, hostLockingStore, filePartitionId, metadataStore);
	}

	[ExternalMethodApi("GetDump", new Type[]
	{
		typeof(CobaltEndpoint),
		typeof(UserAgent),
		typeof(ulong),
		typeof(bool),
		typeof(VersionToken)
	})]
	public static Atom GetDump(CobaltEndpoint endpoint, UserAgent userAgent = null, ulong bufferSize = 0uL, bool includeMultiSessionState = false, VersionToken versionToken = null)
	{
		return GetDump(endpoint, userAgent, bufferSize, includeMultiSessionState, versionToken, null, null);
	}

	public static Atom GetDump(CobaltEndpoint endpoint, UserAgent userAgent, ulong bufferSize, bool includeMultiSessionState, VersionToken versionToken, FilePartitionId? filePartitionId, Progress progress)
	{
		return HostBlobStoreDump.DownloadSerializedDumpFromEndpoint(endpoint, progress, userAgent, bufferSize, versionToken, filePartitionId, includeMultiSessionState);
	}

	public static DataElementGraphDump GetDataElementsDump(CobaltEndpoint endpoint, Progress progress, UserAgent userAgent = null, ulong bufferSize = 0uL, VersionToken version = null, bool userContentEquivalentVersionOk = false, FilePartitionId? filePartitionId = null)
	{
		return DataElementGraphDump.FromDownload(endpoint, progress, userAgent, bufferSize, version, userContentEquivalentVersionOk, filePartitionId);
	}

	public static Knowledge GetEndpointKnowledge(this CobaltEndpoint endpoint)
	{
		RequestBatch requestBatch = new RequestBatch();
		QueryChangesRequest queryChangesRequest = requestBatch.CreateRequest<QueryChangesRequest>();
		queryChangesRequest.Input = new QueryChangesRequest.InputType
		{
			TheFilter = new FilterNot(new FilterAll()),
			IncludeFilteredOutInKnowledge = true
		};
		endpoint.ExecuteRequestBatch(requestBatch);
		requestBatch.ThrowIfAnyError();
		return queryChangesRequest.Output.LearnedKnowledge;
	}

	public static bool UploadStream(this CobaltEndpoint endpoint, Stream source, StreamPath streamPath = null, Progress progress = null, bool throwAnyErrors = true)
	{
		CopyStreamToStreamStorage copyStreamToStreamStorage = new CopyStreamToStreamStorage(source, endpoint, streamPath);
		copyStreamToStreamStorage.UseSingleRequestIfUnderBlockSize = true;
		CopyStreamToStreamStorage copyStreamToStreamStorage2 = copyStreamToStreamStorage;
		return copyStreamToStreamStorage2.Copy(progress, throwAnyErrors);
	}

	public static bool UploadStream(this CobaltEndpoint endpoint, Bytes source, StreamPath streamPath = null, Progress progress = null, bool throwAnyErrors = true)
	{
		return endpoint.UploadStream(new StreamFromBytes(source), streamPath, progress, throwAnyErrors);
	}

	public static Atom DownloadStream(this CobaltEndpoint endpoint, StreamPath streamPath = null, Progress progress = null, bool throwAnyErrors = true)
	{
		AtomBuilder atomBuilder = new AtomBuilder();
		CopyStreamStorageToStream copyStreamStorageToStream = new CopyStreamStorageToStream(endpoint, atomBuilder, streamPath);
		if (!copyStreamStorageToStream.Copy(progress, throwAnyErrors))
		{
			return null;
		}
		return atomBuilder.FinishBuild();
	}

	public static IList<StreamPath> EnumerateStreams(this CobaltEndpoint endpoint, ScopePath scopePath = null, bool throwAnyErrors = true)
	{
		scopePath = scopePath ?? ScopePath.Root;
		RequestBatch requestBatch = new RequestBatch();
		EnumerateStreamsRequest enumerateStreamsRequest = requestBatch.CreateRequest<EnumerateStreamsRequest>();
		enumerateStreamsRequest.Input = new EnumerateStreamsRequest.InputType
		{
			ScopePath = scopePath
		};
		endpoint.ExecuteRequestBatch(requestBatch);
		if (!throwAnyErrors && !enumerateStreamsRequest.CompletedSuccessfully)
		{
			return null;
		}
		requestBatch.ThrowIfAnyError();
		return (IList<StreamPath>)enumerateStreamsRequest.Output.StreamPaths;
	}
}
