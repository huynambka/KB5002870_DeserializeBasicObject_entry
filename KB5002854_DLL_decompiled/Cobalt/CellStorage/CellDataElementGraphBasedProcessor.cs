using System;
using Cobalt.AllMetrics;
using Cobalt.BlobStorage;

namespace Cobalt.CellStorage;

public abstract class CellDataElementGraphBasedProcessor : RequestExecutor
{
	protected abstract class RequestHandler<TRequest> where TRequest : Request
	{
		private readonly CellDataElementGraphBasedProcessor _processor;

		private readonly TRequest _request;

		private bool _executed;

		private readonly ExtendedGuid _blobWaterlineGuid;

		private readonly ExtendedGuid _indexWaterlineGuid;

		protected TRequest Request => _request;

		protected CellDataElementGraph Graph { get; private set; }

		protected DataElementGraphStoreInBlobs Store { get; private set; }

		protected CellStorageConfig TheConfig => _processor._dataElementGraphRequestProcessorInput.Config;

		protected CellStorageMetrics TheCellStorageMetrics => _processor._metrics;

		protected bool VerboseEnabled { get; private set; }

		protected bool VerboseExEnabled { get; private set; }

		protected ExtendedGuid BlobWaterlineGuid => _blobWaterlineGuid;

		protected ExtendedGuid IndexWaterlineGuid => _indexWaterlineGuid;

		protected RequestHandler(TRequest request, CellDataElementGraphBasedProcessor processor)
		{
			_request = request;
			_processor = processor;
			_blobWaterlineGuid = new ExtendedGuid(TheConfig.WaterlineGuid, 1u);
			_indexWaterlineGuid = new ExtendedGuid(TheConfig.WaterlineGuid, 2u);
			VerboseEnabled = Log.IsEnabled(ComponentId.CellStorageNew, Log.Level.Verbose);
			VerboseExEnabled = Log.IsEnabled(ComponentId.CellStorageNew, Log.Level.VerboseEx);
		}

		public void ExecuteRequest()
		{
			if (_executed)
			{
				throw new InvalidOperationException("Already executed");
			}
			TransactionContext transactionContext = OnGetTransactionContextForGraph();
			if (transactionContext != TransactionContext.Normal && transactionContext != TransactionContext.MultiSession)
			{
				throw new CatastrophicBugException("Transaction context must be normal or multisession");
			}
			if (transactionContext == TransactionContext.Normal)
			{
				Graph = _processor._dataElementGraphRequestProcessorInput.Graph;
				Store = _processor._dataElementGraphRequestProcessorInput.Store;
			}
			else
			{
				Graph = _processor._dataElementGraphRequestProcessorInput.MultiSessionGraph;
				Store = _processor._dataElementGraphRequestProcessorInput.MultiSessionStore;
			}
			try
			{
				OnExecute();
			}
			finally
			{
				_executed = true;
			}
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
	}

	private readonly DataElementGraphRequestProcessorInput _dataElementGraphRequestProcessorInput;

	private readonly CellStorageMetrics _metrics;

	public FilePartitionId? TargetPartitionId { get; private set; }

	protected CellDataElementGraphBasedProcessor(DataElementGraphRequestProcessorInput dataElementGraphRequestProcessorInput, FilePartitionId? targetFilePartitionId, CellStorageMetrics metrics)
	{
		_dataElementGraphRequestProcessorInput = dataElementGraphRequestProcessorInput;
		_metrics = metrics;
		TargetPartitionId = targetFilePartitionId;
	}
}
