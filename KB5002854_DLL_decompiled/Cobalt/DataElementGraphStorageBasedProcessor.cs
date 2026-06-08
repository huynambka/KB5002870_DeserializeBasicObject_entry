using System;
using System.Diagnostics;
using Cobalt.AllMetrics;
using Cobalt.BlobStorage;

namespace Cobalt;

public abstract class DataElementGraphStorageBasedProcessor : RequestExecutor
{
	protected abstract class RequestHandler<TRequest> where TRequest : Request
	{
		private readonly TRequest _request;

		private DataElementGraphOnStore _graph;

		private readonly CellStorageStore _cellStorageStore;

		private bool _executed;

		private readonly ExtendedGuid _blobWaterlineGuid;

		private readonly ExtendedGuid _indexWaterlineGuid;

		private Stopwatch _requestStartStopwatch;

		protected TRequest Request => _request;

		protected BlobStore MrtStore => _cellStorageStore.MrtStore;

		protected DataElementGraphOnStore Graph => _graph;

		protected CellStorageConfig TheConfig => _cellStorageStore.TheConfig;

		protected bool SupportsMultiSessionUpdates => _cellStorageStore.MultiSessionUpdatesSupported;

		protected CellStorageMetrics TheCellStorageMetrics => _cellStorageStore.Metrics;

		protected bool VerboseEnabled { get; private set; }

		protected bool VerboseExEnabled { get; private set; }

		protected CellStorageStore CellStorageStore => _cellStorageStore;

		protected ExtendedGuid BlobWaterlineGuid => _blobWaterlineGuid;

		protected ExtendedGuid IndexWaterlineGuid => _indexWaterlineGuid;

		protected RequestHandler(TRequest request, CellStorageStore cellStorageStore)
		{
			_request = request;
			_cellStorageStore = cellStorageStore;
			_blobWaterlineGuid = new ExtendedGuid(TheConfig.WaterlineGuid, 1u);
			_indexWaterlineGuid = new ExtendedGuid(TheConfig.WaterlineGuid, 2u);
			VerboseEnabled = Log.IsEnabled(ComponentId.CellStorage, Log.Level.Verbose);
			VerboseExEnabled = Log.IsEnabled(ComponentId.CellStorage, Log.Level.VerboseEx);
		}

		public void ExecuteRequest()
		{
			if (_executed)
			{
				throw new InvalidOperationException("Already executed");
			}
			try
			{
				if (_cellStorageStore.TheConfig.RequestTimeout.HasValue)
				{
					_requestStartStopwatch = Stopwatch.StartNew();
				}
				_graph = _cellStorageStore.CheckoutGraph(OnGetTransactionContextForGraph(), OnGetMultiSessionGraphMode());
				OnExecute();
				TRequest request = _request;
				if (request.HasSideEffects)
				{
					_cellStorageStore.UpdateMetrics(_graph);
				}
				else
				{
					_cellStorageStore.CheckinGraph(_graph);
				}
				_graph = null;
			}
			finally
			{
				_executed = true;
				_graph = null;
			}
		}

		protected void AddBlackBoxRecordsToGraphStore(DataElementGraphOnStore graph)
		{
		}

		protected virtual TransactionContext OnGetTransactionContextForGraph()
		{
			return TransactionContext.Normal;
		}

		protected virtual MultiSessionGraphMode OnGetMultiSessionGraphMode()
		{
			return MultiSessionGraphMode.Standard;
		}

		protected abstract void OnExecute();

		protected void ThrowIfTimeoutReached(uint tag)
		{
			if (_requestStartStopwatch != null && _cellStorageStore.TheConfig.RequestTimeout.HasValue && _requestStartStopwatch.Elapsed > _cellStorageStore.TheConfig.RequestTimeout.Value)
			{
				throw new ErrorExceptionTag(tag, ErrorValue.RequestTimeout);
			}
		}
	}

	private readonly CellStorageStore _cellStorageStore;

	protected CellStorageStore CellStorageStore => _cellStorageStore;

	protected DataElementGraphStorageBasedProcessor(CellStorageStore cellStorageStore)
	{
		_cellStorageStore = cellStorageStore;
	}
}
