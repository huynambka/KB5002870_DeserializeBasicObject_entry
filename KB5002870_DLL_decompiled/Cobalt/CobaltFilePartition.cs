using System;
using System.Collections.Generic;
using System.Diagnostics;
using Cobalt.AllMetrics;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.BlobStorage;
using Cobalt.PerformanceTracing;

namespace Cobalt;

public class CobaltFilePartition : RequestExecutor
{
	public enum Schema
	{
		Unknown,
		StreamBlob,
		ShreddedCobalt,
		StreamBlobVirtual
	}

	public enum FileDataExclusion
	{
		NoExclusion,
		ExcludeObjectDataBlob
	}

	private bool _deferredAccess;

	private FilePartitionId? _filePartitionId;

	private HostBlobStore _hostBlobStore;

	private BlobStore _mrtStore;

	private CellStorageConfig _cellStorageConfig;

	private readonly DisposalEscrow _disposal;

	private StreamStorageConfig _streamStorageConfig;

	private Schema _schema;

	private SchemaHandler _schemaHandler;

	private bool _configured;

	private CobaltFileMetrics _metrics;

	private CachedLength _cachedLength;

	private Action<long> _repairCachedLength;

	protected bool Zombied;

	private DataHashingMetrics _dataHashingMetrics;

	private HostMetadataStore _metadataStore;

	public bool Configured => _configured;

	public bool? LastObservedCellSchemaIsGenericFda
	{
		get
		{
			if (!_configured)
			{
				return null;
			}
			return SchemaHandler.CellSchemaIsGenericFda;
		}
	}

	public ExtendedCoherencyMode ExtendedCoherencyMode => SchemaHandler.ExtendedCoherencyMode;

	public virtual HostBlobStore BaseHostBlobStore => _hostBlobStore;

	public bool HasPendingChanges => SchemaHandler.HasPendingChanges;

	public static ExtendedGuid ContentStreamId => GenericFda.ContentStreamId;

	public RequestProcessor CobaltEndpoint
	{
		get
		{
			if (!_configured)
			{
				throw new InvalidOperationException("Configure must have been called prior to this method");
			}
			return SchemaHandler.CobaltEndpoint;
		}
	}

	public ArrayGuid? CellSchemaId => SchemaHandler.CellSchemaId;

	public bool? CellSchemaIsGenericFda => SchemaHandler.CellSchemaIsGenericFda;

	private SchemaHandler SchemaHandler
	{
		get
		{
			return _schemaHandler;
		}
		set
		{
			if (_schemaHandler != null)
			{
				_schemaHandler.ChangeEvent -= SchemaHandlerOnChangeEvent;
			}
			_schemaHandler = value;
			if (_schemaHandler != null)
			{
				_schemaHandler.ChangeEvent += SchemaHandlerOnChangeEvent;
			}
		}
	}

	public event EventHandler<EventArgs> ChangeEvent;

	public CobaltFilePartition(bool deferredAccess, DisposalEscrow disposal)
	{
		if (disposal == null)
		{
			throw new ArgumentNullException("disposal");
		}
		_deferredAccess = deferredAccess;
		_disposal = disposal;
		if (_deferredAccess)
		{
			SchemaHandler = new DeferredSchemaHandler();
		}
	}

	public static CobaltFilePartition Create(DisposalEscrow disposal, HostBlobStore hostBlobStore, bool newFile)
	{
		CobaltFilePartition cobaltFilePartition = new CobaltFilePartition(deferredAccess: false, disposal);
		cobaltFilePartition.Configure(FilePartitionId.Content, hostBlobStore, null, Schema.ShreddedCobalt, newFile, null, new CellStorageConfig
		{
			ComputeDataHashes = true
		});
		return cobaltFilePartition;
	}

	public static HostBlobStore CreateVolatileHostBlobStoreForPartition(DisposalEscrow disposal)
	{
		LocalHostBlobStore.Config config = new LocalHostBlobStore.Config();
		config.EnableMultiSessionUpdates = true;
		config.TargetBlobSize = 1uL;
		LocalHostBlobStore localHostBlobStore = new LocalHostBlobStore(config);
		disposal.Add(localHostBlobStore);
		return localHostBlobStore;
	}

	public virtual void Configure(FilePartitionId? partitionId, HostBlobStore hostBlobStore, BlobStore mrtStore, Schema schema, bool newFile, bool? cellSchemaIsGenericFdaHint = null, CellStorageConfig cellStorageConfig = null, FileDataExclusion fileDataExclusion = FileDataExclusion.NoExclusion, DataHashingMetrics hashingMetrics = null, HostMetadataStore metadataStore = null, StreamStorageConfig streamStorageConfig = null)
	{
		using (ComponentTracer.CreateWithDescriptionFormat(ComponentId.CobaltFile, Log.Level.Info, "CobaltFilePartition.Configure"))
		{
			if (_configured)
			{
				throw new InvalidOperationException("Already configured");
			}
			if (newFile)
			{
				_hostBlobStore = new HostBlobStoreEmptyOverride(hostBlobStore);
			}
			else
			{
				_hostBlobStore = hostBlobStore;
			}
			_filePartitionId = partitionId;
			_mrtStore = mrtStore;
			_cellStorageConfig = cellStorageConfig;
			_dataHashingMetrics = hashingMetrics;
			_metadataStore = metadataStore;
			_streamStorageConfig = streamStorageConfig;
			if (_mrtStore != null && _mrtStore is BlobAggregator blobAggregator)
			{
				blobAggregator.ConfigureAsMrtStoreHackForO15();
			}
			SchemaHandler schemaHandler;
			switch (schema)
			{
			case Schema.StreamBlob:
			case Schema.StreamBlobVirtual:
				schemaHandler = new StreamBlobSchemaHandler(_hostBlobStore);
				break;
			case Schema.ShreddedCobalt:
				if (fileDataExclusion != FileDataExclusion.NoExclusion)
				{
					_cachedLength = null;
				}
				schemaHandler = new ShreddedCobaltSchemaHandler(_filePartitionId, _hostBlobStore, _mrtStore, cellSchemaIsGenericFdaHint, _cachedLength, _cellStorageConfig, fileDataExclusion, hashingMetrics, _metadataStore, _disposal, _streamStorageConfig, _repairCachedLength);
				break;
			default:
				throw new ArgumentException("Invalid schema");
			}
			if (_deferredAccess)
			{
				using (new LogScope(ComponentId.CobaltFile, Log.Level.Verbose, Log.LogFlags.LogElapsedTime, "Deferred access, copying deferred state"))
				{
					DeferredSchemaHandler deferredSchemaHandler = (DeferredSchemaHandler)SchemaHandler;
					foreach (KeyValuePair<ExtendedGuid, Bytes> fullWrite in deferredSchemaHandler.FullWrites)
					{
						schemaHandler.SetStream(fullWrite.Key, fullWrite.Value, out var _);
					}
				}
			}
			_metrics = new CobaltFileMetrics
			{
				HostBlobStore = hostBlobStore.GetMetrics(),
				ShreddedCobaltSchema = ((schemaHandler is ShreddedCobaltSchemaHandler) ? ((ShreddedCobaltSchemaHandler)schemaHandler).Metrics : null)
			};
			SchemaHandler = schemaHandler;
			SchemaHandler.SetHowToHandleRequestExceptionHandler(GetHowToHandleRequestException);
			_schema = schema;
			_deferredAccess = false;
			_configured = true;
		}
	}

	public void Configure(CobaltFilePartitionConfig config)
	{
		Configure(config.PartitionId, config.HostBlobStore, config.MrtStore, config.Schema, config.IsNewFile, config.cellSchemaIsGenericFda, config.CellStorageConfig, FileDataExclusion.NoExclusion, null, config.MetadataStore);
	}

	public void PrimeCachedFileLength(ulong length, Action<long> repairCachedLength = null)
	{
		if (_cachedLength != null)
		{
			_cachedLength.Invalidate();
		}
		_cachedLength = new CachedLength(length);
		_repairCachedLength = repairCachedLength;
	}

	public byte[] GetFileHash(out bool success, DataHashComputeOption dataHashComputeOption = DataHashComputeOption.ComputeNothing, bool commitHash = true)
	{
		checked
		{
			using (ComponentTracer.Create(ComponentId.CobaltFile, Log.Level.Info, "GetFileHash", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\CobaltFile.cs", 583))
			{
				if (!_configured && !_deferredAccess)
				{
					throw new InvalidOperationException("Configure must have been called prior to this method");
				}
				if (DebugFlag.IsActive(25076) && Zombied)
				{
					throw new InvalidOperationException("Calling GetFileHash on zombied cobalt file partition");
				}
				if (SchemaHandler is ShreddedCobaltSchemaHandler shreddedCobaltSchemaHandler)
				{
					int readBlobsFound = _hostBlobStore.GetMetrics().ReadBlobsFound;
					ulong readBlobBytes = _hostBlobStore.GetMetrics().ReadBlobBytes;
					Stopwatch stopwatch = new Stopwatch();
					stopwatch.Start();
					byte[] fileHash = shreddedCobaltSchemaHandler.GetFileHash(out success, commitHash, dataHashComputeOption);
					stopwatch.Stop();
					if (_dataHashingMetrics != null)
					{
						_dataHashingMetrics.BlobsRead += _hostBlobStore.GetMetrics().ReadBlobsFound - readBlobsFound;
						_dataHashingMetrics.BlobBytesRead += _hostBlobStore.GetMetrics().ReadBlobBytes - readBlobBytes;
						_dataHashingMetrics.TimeSpentHashingInMilliseconds += stopwatch.ElapsedMilliseconds;
					}
					return fileHash;
				}
				success = false;
				return null;
			}
		}
	}

	public override bool HandlesRequest(Request request)
	{
		return SchemaHandler.HandlesRequest(request);
	}

	protected override void OnExecuteRequest(Request request)
	{
		SchemaHandler.ExecuteRequest(request);
	}

	protected override void OnSetHowToHandleRequestExceptionHandler(HowToHandleRequestExceptionHandler howToHandleRequestExceptionHandler)
	{
		if (SchemaHandler != null)
		{
			SchemaHandler.SetHowToHandleRequestExceptionHandler(howToHandleRequestExceptionHandler);
		}
	}

	public Bytes GetStream(ExtendedGuid streamId)
	{
		using (ComponentTracer.Create(ComponentId.CobaltFile, "GetStream", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\CobaltFile.cs", 646))
		{
			if (!_configured && !_deferredAccess)
			{
				throw new InvalidOperationException("Configure must have been called prior to this method");
			}
			if (Zombied)
			{
				Log.WriteTag(20254918u, ComponentId.CobaltFile, Log.Level.Warning, "Getting stream from zombied cobalt file partition");
			}
			return SchemaHandler.GetStream(streamId);
		}
	}

	public void SetStream(ExtendedGuid streamId, Atom source, out Metrics metrics)
	{
		using (ComponentTracer.Create(ComponentId.CobaltFile, "SetStream", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\CobaltFile.cs", 667))
		{
			if (!_configured && !_deferredAccess)
			{
				throw new InvalidOperationException("Configure must have been called prior to this method");
			}
			SchemaHandler.SetStream(streamId, source, out metrics);
		}
	}

	public void SetStream(ExtendedGuid streamId, Atom source)
	{
		using (ComponentTracer.Create(ComponentId.CobaltFile, "SetStream", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\CobaltFile.cs", 683))
		{
			if (!_configured && !_deferredAccess)
			{
				throw new InvalidOperationException("Configure must have been called prior to this method");
			}
			SchemaHandler.SetStream(streamId, source, out var _);
		}
	}

	public void SetStream(ExtendedGuid streamId, Bytes source, out Metrics metrics)
	{
		using (ComponentTracer.Create(ComponentId.CobaltFile, "SetStream", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\CobaltFile.cs", 705))
		{
			if (!_configured && !_deferredAccess)
			{
				throw new InvalidOperationException("Configure must have been called prior to this method");
			}
			if (Zombied)
			{
				Log.WriteTag(20254919u, ComponentId.CobaltFile, Log.Level.Warning, "Setting stream on zombied cobalt file partition");
			}
			SchemaHandler.SetStream(streamId, source, out metrics);
		}
	}

	public void SetStream(ExtendedGuid streamId, Bytes source)
	{
		using (ComponentTracer.Create(ComponentId.CobaltFile, "SetStream", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\CobaltFile.cs", 724))
		{
			if (!_configured && !_deferredAccess)
			{
				throw new InvalidOperationException("Configure must have been called prior to this method");
			}
			if (Zombied)
			{
				Log.WriteTag(20254920u, ComponentId.CobaltFile, Log.Level.Warning, "Setting stream on zombied cobalt file partition");
			}
			SchemaHandler.SetStream(streamId, source, out var _);
		}
	}

	public void StartExtendedCoherencyMode(bool okIfNotSupported = false)
	{
		using (ComponentTracer.Create(ComponentId.CobaltFile, "StartExtendedCoherencyMode", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\CobaltFile.cs", 759))
		{
			if (!_configured)
			{
				throw new InvalidOperationException("Configure must have been called prior to this method");
			}
			if (Zombied)
			{
				Log.WriteTag(20254921u, ComponentId.CobaltFile, Log.Level.Warning, "Starting extended coherency mode on zombied cobalt file partition");
			}
			SchemaHandler.StartExtendedCoherencyMode(okIfNotSupported);
		}
	}

	public void FinishExtendedCoherencyMode(bool okIfNotSupported = false)
	{
		using (ComponentTracer.Create(ComponentId.CobaltFile, "FinishExtendedCoherencyMode", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\CobaltFile.cs", 777))
		{
			if (!_configured)
			{
				throw new InvalidOperationException("Configure must have been called prior to this method");
			}
			if (Zombied)
			{
				Log.WriteTag(20254922u, ComponentId.CobaltFile, Log.Level.Warning, "Finishing extended coherency mode on zombied cobalt file partition");
			}
			SchemaHandler.FinishExtendedCoherencyMode(okIfNotSupported);
		}
	}

	public virtual void OnChangeEvent()
	{
		this.ChangeEvent?.Invoke(this, EventArgs.Empty);
	}

	public bool ConvertToSchema(Schema newSchema)
	{
		using (ComponentTracer.Create(ComponentId.CobaltFile, "ConvertToSchema", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\CobaltFile.cs", 828))
		{
			if (!_configured)
			{
				throw new InvalidOperationException("Configure must have been called prior to this method");
			}
			if (_schema.IsSameAs(newSchema))
			{
				return false;
			}
			if (_cachedLength != null)
			{
				_cachedLength.Invalidate();
			}
			HostBlobStoreEmptyOverride hostBlobStore = new HostBlobStoreEmptyOverride(_hostBlobStore);
			SchemaHandler schemaHandler;
			switch (newSchema)
			{
			case Schema.StreamBlob:
			case Schema.StreamBlobVirtual:
				schemaHandler = new StreamBlobSchemaHandler(hostBlobStore);
				break;
			case Schema.ShreddedCobalt:
				schemaHandler = new ShreddedCobaltSchemaHandler(_filePartitionId, hostBlobStore, _mrtStore, null, _cachedLength, _cellStorageConfig, FileDataExclusion.NoExclusion, _dataHashingMetrics, _metadataStore, _disposal, _streamStorageConfig, _repairCachedLength);
				break;
			default:
				throw new ArgumentException("Invalid schema");
			}
			if (SchemaHandler.SupportsCobalt && schemaHandler.SupportsCobalt)
			{
				throw new NotImplementedException();
			}
			schemaHandler.SetStream(ContentStreamId, Atom.CreateFromStream(new StreamFromBytes(SchemaHandler.GetStream(ContentStreamId))), out var _);
			_schema = newSchema;
			SchemaHandler = schemaHandler;
			_metrics.ShreddedCobaltSchema = ((SchemaHandler is ShreddedCobaltSchemaHandler) ? ((ShreddedCobaltSchemaHandler)SchemaHandler).Metrics : null);
			return true;
		}
	}

	public virtual void CommitChanges()
	{
		using (ComponentTracer.Create(ComponentId.CobaltFile, "CommitChanges", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\CobaltFile.cs", 902))
		{
			if (Zombied)
			{
				throw new InvalidOperationException("Object has been zombied");
			}
			if (!_configured)
			{
				throw new InvalidOperationException("Configure must have been called prior to this method");
			}
			using (new LogScope(ComponentId.CobaltFile, Log.Level.Verbose, Log.LogFlags.LogElapsedTime, "CobaltFilePartition CommitChanges"))
			{
				SchemaHandler.Commit();
			}
		}
	}

	public void AbortChanges()
	{
		using (ComponentTracer.Create(ComponentId.CobaltFile, "AbortChanges", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\CobaltFile.cs", 925))
		{
			if (Zombied)
			{
				throw new InvalidOperationException("Object has been zombied");
			}
			if (!_configured)
			{
				throw new InvalidOperationException("Configure must have been called prior to this method");
			}
			SchemaHandler.Abort();
		}
	}

	public CobaltFileMetrics GetMetrics()
	{
		return _metrics;
	}

	public virtual void Zombie()
	{
		_hostBlobStore = null;
		_mrtStore = null;
		SchemaHandler = null;
		Zombied = true;
	}

	private void SchemaHandlerOnChangeEvent(object sender, EventArgs eventArgs)
	{
		OnChangeEvent();
	}
}
