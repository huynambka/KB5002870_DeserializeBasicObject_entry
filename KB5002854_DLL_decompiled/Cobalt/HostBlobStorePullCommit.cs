using System;
using System.Collections.Generic;
using System.Diagnostics;
using Cobalt.AllMetrics;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.BlobStorage;

namespace Cobalt;

public class HostBlobStorePullCommit : HostBlobStore, ISetOptionsHint
{
	private class UpdateImpl : Update
	{
		private HostBlobStorePullCommit _parent;

		private HostBlobStoreMetrics _metrics = new HostBlobStoreMetrics();

		private CommitResults _results;

		public UpdateImpl(HostBlobStorePullCommit parent, StoreUpdateOptions options, IHostBlobStoreIdAllocator idAllocator)
			: base(parent, options, idAllocator)
		{
			_parent = parent;
			_results = new CommitResults
			{
				StoreUpdateOptions = (options ?? new StoreUpdateOptions())
			};
		}

		public override ulong GetTargetBlobSize(BlobChangeFrequency freq)
		{
			return _parent._baseStore.GetTargetBlobSize(freq, isNewFile: false);
		}

		public override ulong GetTargetBlobSize(BlobChangeFrequency freq, bool isNewFile)
		{
			return _parent._baseStore.GetTargetBlobSize(freq, isNewFile);
		}

		protected override Blob OnPutBlob(ulong hostBlobId, Atom data, BlobChangeFrequency changeFrequency, BlobTag tag)
		{
			Stopwatch stopwatch = new Stopwatch();
			stopwatch.Start();
			Blob blob = new Blob(hostBlobId, base.IdAllocator.AllocateBsn(), data, changeFrequency, tag, (base.TransactionContext == TransactionContext.MultiSession) ? BlobCommitType.MultiSessionUpdateBlob : BlobCommitType.CommittedBlob);
			_results.PutBlobs.Add(blob);
			checked
			{
				_metrics.WrittenBlobs++;
				_metrics.WrittenBlobBytes += (ulong)data.Length;
				_metrics.EffectiveWrittenBlobBytes += HostBlobStoreMetricsExt.GetEffectiveSize((ulong)data.Length, GetTargetBlobSize(changeFrequency));
				_metrics.TimeToWriteBlobsInMilliseconds += Convert.ToUInt64(stopwatch.ElapsedMilliseconds);
				return blob;
			}
		}

		protected override void OnPutBlob(ulong hostBlobId, ulong bsn, Atom data, BlobChangeFrequency changeFrequency = BlobChangeFrequency.Unknown, BlobTag tag = BlobTag.General)
		{
			Stopwatch stopwatch = new Stopwatch();
			stopwatch.Start();
			Blob item = new Blob(hostBlobId, bsn, data, changeFrequency, tag, (base.TransactionContext == TransactionContext.MultiSession) ? BlobCommitType.MultiSessionUpdateBlob : BlobCommitType.CommittedBlob);
			_results.PutBlobs.Add(item);
			checked
			{
				_metrics.WrittenBlobs++;
				_metrics.WrittenBlobBytes += (ulong)data.Length;
				_metrics.EffectiveWrittenBlobBytes += HostBlobStoreMetricsExt.GetEffectiveSize((ulong)data.Length, GetTargetBlobSize(changeFrequency));
				_metrics.TimeToWriteBlobsInMilliseconds += Convert.ToUInt64(stopwatch.ElapsedMilliseconds);
			}
		}

		protected override void OnCommitMultiSessionUpdateBlob(ulong hostBlobId)
		{
			_results.CommitMultiSessionUpdateBlobs.Add(hostBlobId);
			checked
			{
				_metrics.CommittedMultiSessionUpdateBlobs++;
			}
		}

		protected override void OnDeleteBlob(ulong hostBlobId)
		{
			_results.DeleteBlobs.Add(hostBlobId);
			checked
			{
				_metrics.DeletedBlobs++;
			}
		}

		protected override void OnDeleteAllExistingState()
		{
			_results.DeleteAllExistingState = true;
		}

		protected override void OnCommit()
		{
			checked
			{
				_metrics.Roundtrips++;
				_metrics.Updates++;
				_parent._metrics.AddFrom(_metrics);
				_results.IdAllocator = new DefaultHostBlobStoreIdAllocator(base.IdAllocator);
				_parent._results = _results;
				_parent._finishedOnlyUpdate = true;
				_parent = null;
				_results = null;
			}
		}

		public override void Abort()
		{
			_parent._finishedOnlyUpdate = true;
			_parent = null;
			_results = null;
		}
	}

	public class CommitResults
	{
		public List<Blob> PutBlobs { get; set; }

		public List<ulong> DeleteBlobs { get; set; }

		public List<ulong> CommitMultiSessionUpdateBlobs { get; set; }

		public bool DeleteAllExistingState { get; set; }

		public StoreUpdateOptions StoreUpdateOptions { get; set; }

		public IHostBlobStoreIdAllocator IdAllocator { get; set; }

		public CommitResults()
		{
			PutBlobs = new List<Blob>();
			DeleteBlobs = new List<ulong>();
			CommitMultiSessionUpdateBlobs = new List<ulong>();
			StoreUpdateOptions = new StoreUpdateOptions();
		}

		public void ApplyToUpdate(Update update)
		{
			foreach (Blob putBlob in PutBlobs)
			{
				update.PutBlob(putBlob.HostBlobId, putBlob.Data, putBlob.ChangeFrequency, putBlob.Tag);
			}
			foreach (ulong deleteBlob in DeleteBlobs)
			{
				update.DeleteBlob(deleteBlob);
			}
			foreach (ulong commitMultiSessionUpdateBlob in CommitMultiSessionUpdateBlobs)
			{
				update.CommitMultiSessionUpdateBlob(commitMultiSessionUpdateBlob);
			}
			if (DeleteAllExistingState)
			{
				update.DeleteAllExistingState();
			}
		}
	}

	private readonly HostBlobStore _baseStore;

	private readonly HostBlobStoreMetrics _metrics = new HostBlobStoreMetrics();

	private HostBlobStoreMetrics _previousBaseMetrics = new HostBlobStoreMetrics();

	private bool _createdOnlyUpdate;

	private bool _finishedOnlyUpdate;

	private CommitResults _results;

	private StoreUpdateOptions _options;

	public HostBlobStore BaseHostBlobStore => _baseStore;

	public bool HasUpdate => _createdOnlyUpdate;

	public override ArrayGuid UniqueId => _baseStore.UniqueId;

	public override HostBlobStoreReader Reader
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public override SupportedQueriesFlags SupportedQueries => _baseStore.SupportedQueries;

	public override HostBlobStoreIds HostBlobStoreIds => _baseStore.HostBlobStoreIds;

	public override bool MultiSessionUpdatesSupported => _baseStore.MultiSessionUpdatesSupported;

	public HostBlobStorePullCommit(HostBlobStore baseStore)
	{
		_baseStore = baseStore;
	}

	public CommitResults GetResults()
	{
		if (_createdOnlyUpdate && !_finishedOnlyUpdate)
		{
			throw new InvalidOperationException("Update has not finished");
		}
		if (_results == null)
		{
			_results = new CommitResults();
		}
		_createdOnlyUpdate = true;
		_finishedOnlyUpdate = true;
		return _results;
	}

	public StoreUpdateOptions GetUpdateOptions()
	{
		return _options;
	}

	public override void ExecuteQuery(IEnumerable<StoreQuery> queries)
	{
		_baseStore.ExecuteQuery(queries);
		if (_baseStore.GetMetrics() != null)
		{
			HostBlobStoreMetrics hostBlobStoreMetrics = _baseStore.GetMetrics().CloneMetrics();
			hostBlobStoreMetrics.Subtract(_previousBaseMetrics);
			_metrics.AddFrom(hostBlobStoreMetrics);
			_previousBaseMetrics = _baseStore.GetMetrics().CloneMetrics();
		}
	}

	public override Update CreateUpdate(StoreUpdateOptions options = null, IHostBlobStoreIdAllocator idAllocator = null)
	{
		if (_createdOnlyUpdate)
		{
			throw new InvalidOperationException("HostBlobStorePullCommit only supports a single update");
		}
		_createdOnlyUpdate = true;
		_options = options;
		return new UpdateImpl(this, options, idAllocator);
	}

	public override IHostBlobStoreIdAllocator CreateIdAllocator(TransactionContext transactionContext = TransactionContext.Normal, HostBlobStoreIds allocatorStartingPoint = null)
	{
		return _baseStore.CreateIdAllocator(transactionContext, allocatorStartingPoint);
	}

	public override IHostBlobStoreIdAllocator CreateIdAllocator(TransactionContext transactionContext, HostBlobStoreIds coherencyIdState, HostBlobStoreIds allocatorStartingPoint)
	{
		return _baseStore.CreateIdAllocator(transactionContext, coherencyIdState, allocatorStartingPoint);
	}

	public override ulong GetTargetBlobSize(BlobChangeFrequency freq, bool isNewFile)
	{
		return _baseStore.GetTargetBlobSize(freq, isNewFile);
	}

	public override ulong GetCurrentStoreBsn(TransactionContext transactionContext)
	{
		return _baseStore.GetCurrentStoreBsn(transactionContext);
	}

	public override void RefreshCoherentView()
	{
		_baseStore.RefreshCoherentView();
	}

	public override HostBlobStoreMetrics GetMetrics()
	{
		return _metrics;
	}

	public void SetOptionsHint(StoreUpdateOptions updateOptions)
	{
		_options = updateOptions;
	}
}
