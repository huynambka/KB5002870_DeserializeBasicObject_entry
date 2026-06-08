using System;

namespace Microsoft.AnalysisServices.BackEnd;

public sealed class TransactionGate : IModelOperationController
{
	private SandboxTransaction activeTransaction;

	private static TransactionGate instance = new TransactionGate();

	private IModelOperationController externalController;

	private static bool externalNotified = false;

	public IModelOperationController ExternalTransactionControl
	{
		get
		{
			return externalController;
		}
		internal set
		{
			externalController = value;
		}
	}

	public bool IsTransactionActive { get; set; }

	private TransactionGate()
	{
	}

	public void SetActiveTransaction(SandboxTransaction transaction)
	{
		lock (this)
		{
			IsTransactionActive = true;
			activeTransaction = transaction;
		}
	}

	public void SetActiveTransaction()
	{
		lock (this)
		{
			SetActiveTransaction(null);
		}
	}

	public void ResetActiveTransaction()
	{
		lock (this)
		{
			IsTransactionActive = false;
			activeTransaction = null;
		}
	}

	public static TransactionGate GetInstance()
	{
		return instance;
	}

	public static void StartTransaction(SandboxTransaction activeTransaction, TransactionCancellability cancellability)
	{
		TransactionGate transactionGate = GetInstance();
		lock (instance)
		{
			if (transactionGate != null && transactionGate.IsTransactionActive)
			{
				throw new StorageException(StorageSR.TransactionAlreadyInProgress, new OperationCanceledException());
			}
			transactionGate.SetActiveTransaction(activeTransaction);
		}
		if (transactionGate.ExternalTransactionControl != null)
		{
			bool cancellable = cancellability == TransactionCancellability.Always;
			if (!transactionGate.NotifyStartOperation(cancellable))
			{
				transactionGate.ResetActiveTransaction();
				throw new StorageException(StorageSR.TransactionAlreadyInProgress, new OperationCanceledException());
			}
			externalNotified = true;
		}
	}

	public static void EndTransaction()
	{
		TransactionGate transactionGate = GetInstance();
		if (externalNotified)
		{
			externalNotified = false;
			transactionGate.NotifyEndOperation();
		}
		transactionGate.ResetActiveTransaction();
	}

	public void CancelOperation()
	{
		if (activeTransaction != null)
		{
			activeTransaction.Cancel(sendCancelToEngine: true);
		}
		else
		{
			_ = IsTransactionActive;
		}
	}

	public void EndOperation()
	{
		lock (this)
		{
			IsTransactionActive = false;
		}
		DataModelingSandboxConnection.TransactionGateNotification(obj: false);
	}

	public bool StartOperation(bool cancelable)
	{
		lock (this)
		{
			if (activeTransaction != null)
			{
				return false;
			}
			if (DataModelingSandboxConnection.TransactionStartFromExternalReady != null && !DataModelingSandboxConnection.TransactionStartFromExternalReady())
			{
				return false;
			}
			IsTransactionActive = true;
		}
		DataModelingSandboxConnection.TransactionGateNotification(obj: true);
		return true;
	}

	internal bool NotifyStartOperation(bool cancellable)
	{
		bool retVal = false;
		DataModelingSandboxConnection.InvokeActionMainThread(delegate
		{
			if (DataModelingSandboxConnection.TransactionStartReady != null && !DataModelingSandboxConnection.TransactionStartReady())
			{
				retVal = false;
			}
			else
			{
				retVal = ExternalTransactionControl.StartOperation(cancellable);
			}
		});
		return retVal;
	}

	internal void NotifyEndOperation()
	{
		DataModelingSandboxConnection.InvokeActionMainThread(delegate
		{
			ExternalTransactionControl.EndOperation();
		});
	}
}
