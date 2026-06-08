using System;
using System.Collections.Generic;
using System.Linq;
using Cobalt.AllMetrics;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.BlobStorage;
using Cobalt.PerformanceTracing;

namespace Cobalt;

public class MonitoredHostBlobStore : HostBlobStore
{
	public class UpdateImpl : Update
	{
		private readonly ComponentId _componentId;

		private readonly Update _baseUpdate;

		public UpdateImpl(MonitoredHostBlobStore monitoredHostBlobStore, Update baseUpdate, StoreUpdateOptions options, IHostBlobStoreIdAllocator idAllocator)
			: base(monitoredHostBlobStore, options, idAllocator)
		{
			_componentId = monitoredHostBlobStore._componentId;
			_baseUpdate = baseUpdate;
		}

		public override ulong GetTargetBlobSize(BlobChangeFrequency freq)
		{
			using (ComponentTracer.Create(_componentId, Log.Level.VerboseEx, "GetTargetBlobSize", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\BlobStorage\\HostBlobStoreUtils.cs", 1154))
			{
				return _baseUpdate.GetTargetBlobSize(freq);
			}
		}

		protected override Blob OnPutBlob(ulong hostBlobId, Atom data, BlobChangeFrequency changeFrequency, BlobTag tag)
		{
			using (ComponentTracer.Create(_componentId, Log.Level.VerboseEx, "OnPutBlob", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\BlobStorage\\HostBlobStoreUtils.cs", 1162))
			{
				return _baseUpdate.PutBlob(hostBlobId, data, changeFrequency, tag);
			}
		}

		protected override void OnPutBlob(ulong hostBlobId, ulong bsn, Atom data, BlobChangeFrequency changeFrequency = BlobChangeFrequency.Unknown, BlobTag tag = BlobTag.General)
		{
			using (ComponentTracer.Create(_componentId, Log.Level.VerboseEx, "OnPutBlob", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\BlobStorage\\HostBlobStoreUtils.cs", 1175))
			{
				_baseUpdate.PutBlob(hostBlobId, bsn, data, changeFrequency, tag);
			}
		}

		protected override void OnCommitMultiSessionUpdateBlob(ulong hostBlobId)
		{
			using (ComponentTracer.Create(_componentId, Log.Level.VerboseEx, "OnCommitMultiSessionUpdateBlob", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\BlobStorage\\HostBlobStoreUtils.cs", 1183))
			{
				_baseUpdate.CommitMultiSessionUpdateBlob(hostBlobId);
			}
		}

		protected override void OnDeleteBlob(ulong hostBlobId)
		{
			using (ComponentTracer.Create(_componentId, Log.Level.VerboseEx, "OnDeleteBlob", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\BlobStorage\\HostBlobStoreUtils.cs", 1191))
			{
				_baseUpdate.DeleteBlob(hostBlobId);
			}
		}

		protected override void OnDeleteAllExistingState()
		{
			using (ComponentTracer.Create(_componentId, Log.Level.VerboseEx, "OnDeleteAllExistingState", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\BlobStorage\\HostBlobStoreUtils.cs", 1199))
			{
				_baseUpdate.DeleteAllExistingState();
			}
		}

		public override void Abort()
		{
			using (ComponentTracer.Create(_componentId, Log.Level.VerboseEx, "Abort", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\BlobStorage\\HostBlobStoreUtils.cs", 1208))
			{
				_baseUpdate.Abort();
			}
		}

		protected override void OnCommit()
		{
			using (ComponentTracer.Create(_componentId, Log.Level.VerboseEx, "OnCommit", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\BlobStorage\\HostBlobStoreUtils.cs", 1216))
			{
				_baseUpdate.Commit();
			}
		}
	}

	private readonly HostBlobStore _hostBlobStore;

	private readonly ComponentId _componentId;

	public HostBlobStore BaseStore => _hostBlobStore;

	public override ArrayGuid UniqueId => _hostBlobStore.UniqueId;

	public override HostBlobStoreReader Reader
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public override SupportedQueriesFlags SupportedQueries => _hostBlobStore.SupportedQueries;

	public override HostBlobStoreIds HostBlobStoreIds
	{
		get
		{
			using (ComponentTracer.Create(_componentId, Log.Level.VerboseEx, "HostBlobStoreIds", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\BlobStorage\\HostBlobStoreUtils.cs", 1233))
			{
				return _hostBlobStore.HostBlobStoreIds;
			}
		}
	}

	public override ulong MaxStoreSize
	{
		get
		{
			using (ComponentTracer.Create(_componentId, Log.Level.VerboseEx, "MaxStoreSize", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\BlobStorage\\HostBlobStoreUtils.cs", 1265))
			{
				return _hostBlobStore.MaxStoreSize;
			}
		}
	}

	public override bool MultiSessionUpdatesSupported
	{
		get
		{
			using (ComponentTracer.Create(_componentId, Log.Level.VerboseEx, "MultiSessionUpdatesSupported", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\BlobStorage\\HostBlobStoreUtils.cs", 1276))
			{
				return _hostBlobStore.MultiSessionUpdatesSupported;
			}
		}
	}

	public static HostBlobStore Create(HostBlobStore hostBlobStore, ComponentId componentId)
	{
		if (!ThreadTracer.IsTracingEnabledForComponent(componentId))
		{
			return hostBlobStore;
		}
		return new MonitoredHostBlobStore(hostBlobStore, componentId);
	}

	private MonitoredHostBlobStore(HostBlobStore hostBlobStore, ComponentId componentId)
	{
		_hostBlobStore = hostBlobStore;
		_componentId = componentId;
	}

	private Blob WrapBlob(Blob blob)
	{
		if (blob == null)
		{
			return null;
		}
		return new Blob(blob.HostBlobId, blob.Bsn, MonitoredAtom.Create(blob.Data, _componentId), blob.ChangeFrequency, blob.Tag, blob.CommitType);
	}

	public override void ExecuteQuery(IEnumerable<StoreQuery> queries)
	{
		using (ComponentTracer.Create(_componentId, Log.Level.Verbose, "ExecuteQuery", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\BlobStorage\\HostBlobStoreUtils.cs", 1077))
		{
			_hostBlobStore.ExecuteQuery(queries);
			foreach (StoreQuery query in queries)
			{
				if (query is BlobQuery blobQuery)
				{
					blobQuery.QueriedBlob = WrapBlob(blobQuery.QueriedBlob);
				}
				if (query is ChangesQuery { QueriedBlobs: not null } changesQuery)
				{
					changesQuery.QueriedBlobs = changesQuery.QueriedBlobs.Select(WrapBlob).ToArray();
				}
			}
		}
	}

	public override Update CreateUpdate(StoreUpdateOptions options = null, IHostBlobStoreIdAllocator idAllocator = null)
	{
		using (ComponentTracer.Create(_componentId, Log.Level.Verbose, "CreateUpdate", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\BlobStorage\\HostBlobStoreUtils.cs", 1103))
		{
			return new UpdateImpl(this, _hostBlobStore.CreateUpdate(options), options, idAllocator);
		}
	}

	public override IHostBlobStoreIdAllocator CreateIdAllocator(TransactionContext transactionContext = TransactionContext.Normal, HostBlobStoreIds allocatorStartingPoint = null)
	{
		using (ComponentTracer.Create(_componentId, Log.Level.Verbose, "CreateIdAllocator", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\BlobStorage\\HostBlobStoreUtils.cs", 1113))
		{
			return _hostBlobStore.CreateIdAllocator(transactionContext, allocatorStartingPoint);
		}
	}

	public override IHostBlobStoreIdAllocator CreateIdAllocator(TransactionContext transactionContext, HostBlobStoreIds coherencyIdState, HostBlobStoreIds allocatorStartingPoint)
	{
		using (ComponentTracer.Create(_componentId, Log.Level.Verbose, "CreateIdAllocator", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\BlobStorage\\HostBlobStoreUtils.cs", 1124))
		{
			return _hostBlobStore.CreateIdAllocator(transactionContext, coherencyIdState, allocatorStartingPoint);
		}
	}

	public override ulong GetTargetBlobSize(BlobChangeFrequency freq, bool isNewFile)
	{
		using (ComponentTracer.Create(_componentId, Log.Level.Verbose, "GetTargetBlobSize", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\BlobStorage\\HostBlobStoreUtils.cs", 1132))
		{
			return _hostBlobStore.GetTargetBlobSize(freq, isNewFile);
		}
	}

	public override ulong GetCurrentStoreBsn(TransactionContext transactionContext)
	{
		using (ComponentTracer.Create(_componentId, Log.Level.VerboseEx, "GetCurrentStoreBsn", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\BlobStorage\\HostBlobStoreUtils.cs", 1242))
		{
			return _hostBlobStore.GetCurrentStoreBsn(transactionContext);
		}
	}

	public override void RefreshCoherentView()
	{
		using (ComponentTracer.Create(_componentId, Log.Level.VerboseEx, "RefreshCoherentView", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\BlobStorage\\HostBlobStoreUtils.cs", 1250))
		{
			_hostBlobStore.RefreshCoherentView();
		}
	}

	public override HostBlobStoreMetrics GetMetrics()
	{
		return _hostBlobStore.GetMetrics();
	}
}
