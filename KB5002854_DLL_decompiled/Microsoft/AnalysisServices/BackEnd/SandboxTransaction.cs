using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using Microsoft.AnalysisServices.Common;

namespace Microsoft.AnalysisServices.BackEnd;

public abstract class SandboxTransaction : IDisposable
{
	private const uint ERROR_NO_TRANSACTION = 3238789132u;

	private static int staticId;

	private EngineLock engineLock;

	private DataModelingSandbox sandbox;

	private bool committed;

	private bool disposed;

	private bool processRecalcRequired;

	private bool refreshOnRollback;

	private bool metadataDirtyRequired;

	private SandboxTransactionProperties transactionProperties;

	private List<string> tablesRefreshedByExcel;

	public XlTransactionImpact Impact { get; private set; }

	internal bool RaiseEvents { get; private set; }

	internal bool RecalcDone { get; private set; }

	internal int Id { get; private set; }

	public static Action SyncTransactionErrorDisplay { get; set; }

	internal DataModelingSandbox Sandbox => sandbox;

	public bool CancelRequested { get; private set; }

	internal ICancellable CurrentCancellable { get; set; }

	internal abstract DeferredUpdateSink DeferredUpdates { get; }

	internal TransactionUIRefreshBehavior UIRefreshBehavior { get; private set; }

	internal bool MetadataDirtyRequired => metadataDirtyRequired;

	internal bool SandboxRefreshOnCommitRequired { get; private set; }

	internal bool MeasuresRefreshRequired { get; private set; }

	private TransactionRecalcBehavior RecalcBehavior { get; set; }

	public TransactionCancellability Cancellability { get; private set; }

	internal List<PushedDataInfo> PushedDataResults { get; private set; }

	internal bool HasHadSuccesfulCommits { get; private set; }

	internal IEnumerable<string> TablesRefreshedByExcel
	{
		get
		{
			return tablesRefreshedByExcel;
		}
		set
		{
			if (value != null)
			{
				tablesRefreshedByExcel = new List<string>(value);
			}
			else
			{
				tablesRefreshedByExcel = new List<string>();
			}
		}
	}

	internal string DataSourceRefreshedByExcel { get; set; }

	protected abstract SandboxTransactionImpact TransactionImpact { get; }

	internal event EventHandler Committing;

	internal event EventHandler<SandboxTransactionCommittedEventArgs> Committed;

	public event EventHandler Rolledback;

	public static void StartSyncTransaction()
	{
		TransactionGate.StartTransaction(null, TransactionCancellability.Never);
	}

	public static void EndSyncTransaction()
	{
		TransactionGate.EndTransaction();
	}

	internal static SandboxTransaction CreateInstance(DataModelingSandbox sandbox, SandboxTransactionProperties properties)
	{
		if (sandbox.IsTabularMetadata)
		{
			return new SandboxTransactionTabular((DataModelingSandboxTabular)sandbox.Impl, properties);
		}
		return new SandboxTransactionAmo((DataModelingSandboxAmo)sandbox.Impl, properties);
	}

	protected SandboxTransaction(DataModelingSandbox inputSandbox, SandboxTransactionProperties properties)
	{
		Initialize(inputSandbox, properties);
		Id = Interlocked.Increment(ref staticId);
		try
		{
			StartTransaction();
		}
		catch (Exception ex)
		{
			HandleExceptionInConstructor(ex);
			throw;
		}
	}

	private void HandleExceptionInConstructor(Exception ex)
	{
		if (transactionProperties.SkipNestedSynchronization)
		{
			return;
		}
		if (ex.InnerException != null && ex.InnerException is OperationCanceledException)
		{
			if (SyncTransactionErrorDisplay != null && !transactionProperties.SuppressUIMessages)
			{
				SyncTransactionErrorDisplay();
			}
		}
		else
		{
			TransactionGate.EndTransaction();
		}
	}

	private void Initialize(DataModelingSandbox inputSandbox, SandboxTransactionProperties properties)
	{
		transactionProperties = properties;
		sandbox = inputSandbox;
		refreshOnRollback = properties.RollbackBehavior == TransactionRollbackBehavior.FullRefresh;
		UIRefreshBehavior = properties.UIRefreshBehavior;
		RecalcBehavior = properties.RecalcBehavior;
		Cancellability = properties.Cancellability;
		RecalcDone = false;
		Impact = new XlTransactionImpact();
		tablesRefreshedByExcel = new List<string>();
		RaiseEvents = properties.RaiseEvents;
		PushedDataResults = new List<PushedDataInfo>();
	}

	private void StartTransaction()
	{
		if (!transactionProperties.SkipNestedSynchronization && !DataModelingSandbox.IsCalledFromExcel)
		{
			TransactionGate.StartTransaction(this, transactionProperties.Cancellability);
		}
		if (!sandbox.IsXlServer)
		{
			engineLock = sandbox.GetEngineLock();
		}
		try
		{
			BeginTransaction();
		}
		catch (Exception innerException)
		{
			if (engineLock != null)
			{
				engineLock.Dispose();
			}
			throw new TransactionCreationFailureException(StorageSRProxy.Critical_CannotBeginTransaction_Advanced, innerException);
		}
	}

	protected abstract void BeginTransaction();

	protected abstract void BeginTransactionAfterSave();

	public IEnumerable<string> Commit()
	{
		return CommitInternal(finalCommit: true);
	}

	public void SaveAndContinue()
	{
		CommitInternal(finalCommit: false);
		try
		{
			BeginTransactionAfterSave();
		}
		catch (Exception innerException)
		{
			throw new CriticalTransactionException(StorageSRProxy.Critical_CannotBeginTransaction_Advanced, innerException);
		}
	}

	public void RollbackAndContinue()
	{
		Rollback();
		try
		{
			BeginTransactionAfterSave();
		}
		catch (Exception innerException)
		{
			throw new CriticalTransactionException(StorageSRProxy.Critical_CannotBeginTransaction_Advanced, innerException);
		}
	}

	public void RequireProcessRecalc()
	{
		processRecalcRequired = true;
	}

	internal void RequireMetadataDirty()
	{
		metadataDirtyRequired = true;
	}

	internal void DataSourceAnnotationUpdate(string tableId)
	{
		sandbox.AddTableDataSourceModifiedAnnotation(tableId);
	}

	internal abstract void AddImpact(ObjectPathImpactItem additionalImpact, bool isExtra);

	internal abstract void AddImpactUnknown();

	internal abstract void RequireMetadataDirtyOnTypeChange(DataModelingColumn columnToMonitorForTypeChange);

	public void RequireSandboxRefresh(bool measuresRefreshRequired = false)
	{
		SandboxRefreshOnCommitRequired = true;
		MeasuresRefreshRequired = measuresRefreshRequired;
	}

	protected abstract void CancelCommand();

	public void Cancel(bool sendCancelToEngine)
	{
		CancelRequested = true;
		if (CurrentCancellable != null)
		{
			try
			{
				CurrentCancellable.Cancel();
			}
			catch (Exception)
			{
			}
		}
		if (sendCancelToEngine)
		{
			try
			{
				CancelCommand();
			}
			catch
			{
			}
		}
	}

	internal void AddPushedDataInfo(PushedDataInfo pushedDataInfo)
	{
		PushedDataResults.Add(pushedDataInfo);
	}

	public abstract void CommitUpdates();

	protected abstract void RollbackTransaction();

	protected abstract void Recalc();

	protected abstract void CommitTransaction();

	protected abstract IEnumerable<string> FinishTransactionImpactOnCommit();

	protected abstract void FinishTransactionImpactOnRollback();

	private void Rollback()
	{
		//IL_0036: Expected O, but got Unknown
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected O, but got Unknown
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected O, but got Unknown
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			Sandbox.ExecuteEngineCode(DataModelingSandbox.OperationType.Rollback, DataModelingSandbox.OperationCancellability.AlwaysExecute, delegate
			{
				RollbackTransaction();
			}, RaiseEvents);
		}
		catch (StorageOperationCancelledException)
		{
		}
		catch (OperationException ex2)
		{
			OperationException ex3 = ex2;
			bool flag = false;
			foreach (XmlaResult item in (IEnumerable)ex3.Results)
			{
				XmlaResult val = item;
				foreach (XmlaMessage item2 in (IEnumerable)val.Messages)
				{
					XmlaMessage val2 = item2;
					if (val2 is XmlaError && ((XmlaError)val2).ErrorCode == -1056178164)
					{
						flag = true;
						break;
					}
				}
				if (flag)
				{
					break;
				}
			}
			if (!flag)
			{
				throw;
			}
		}
		try
		{
			if (refreshOnRollback)
			{
				sandbox.RefreshDatabase();
				sandbox.Refresh();
			}
		}
		catch (Exception)
		{
		}
	}

	protected virtual void ClearUpdateEntries()
	{
	}

	private IEnumerable<string> CommitInternal(bool finalCommit)
	{
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Expected O, but got Unknown
		IEnumerable<string> result = null;
		if (CancelRequested)
		{
			ClearUpdateEntries();
			throw new StorageOperationCancelledException();
		}
		try
		{
			Sandbox.ExecuteEngineCode(DataModelingSandbox.OperationType.Update, DataModelingSandbox.OperationCancellability.Cancellable, delegate
			{
				CommitUpdates();
			}, RaiseEvents);
		}
		catch (Exception ex)
		{
			throw new StorageException(ex.Message, ex);
		}
		bool flag = true;
		switch (RecalcBehavior)
		{
		case TransactionRecalcBehavior.Default:
			flag = finalCommit && processRecalcRequired && !sandbox.ManualMode;
			break;
		}
		if ((flag || processRecalcRequired) && !DataModelingSandbox.IsCalledFromExcel)
		{
			sandbox.RegisterImpactUpdate(new ObjectPath(new string[1] { "CalculatedData" }));
		}
		if (flag)
		{
			try
			{
				Sandbox.ExecuteEngineCode(DataModelingSandbox.OperationType.ProcessRecalc, DataModelingSandbox.OperationCancellability.Cancellable, delegate
				{
					Recalc();
				}, RaiseEvents);
				RecalcDone = true;
			}
			catch (StorageOperationCancelledException)
			{
				throw;
			}
			catch (Exception ex3)
			{
				throw new StorageException(ex3.Message, ex3);
			}
			if (CancelRequested)
			{
				throw new StorageOperationCancelledException();
			}
		}
		try
		{
			Sandbox.ExecuteEngineCode(DataModelingSandbox.OperationType.Commit, DataModelingSandbox.OperationCancellability.AlwaysExecute, delegate
			{
				CommitTransaction();
			}, RaiseEvents);
			HasHadSuccesfulCommits = true;
			if (finalCommit)
			{
				try
				{
					result = FinishTransactionImpactOnCommit();
					if (processRecalcRequired)
					{
						sandbox.ValueCache.Clear();
					}
					OnCommitting();
				}
				catch
				{
					AddImpactUnknown();
					throw;
				}
				finally
				{
					committed = true;
					if (engineLock != null)
					{
						engineLock.Dispose();
					}
					OnCommitted(TransactionImpact);
				}
			}
		}
		catch (Exception ex4)
		{
			throw new StorageException(ex4.Message, ex4);
		}
		if (!DataModelingSandbox.IsCalledFromExcel)
		{
			return null;
		}
		return result;
	}

	private void OnCommitting()
	{
		if (this.Committing != null)
		{
			try
			{
				this.Committing(this, EventArgs.Empty);
			}
			catch (Exception)
			{
			}
		}
	}

	private void OnCommitted(SandboxTransactionImpact impact)
	{
		if (this.Committed != null)
		{
			try
			{
				this.Committed(this, new SandboxTransactionCommittedEventArgs(impact));
			}
			catch (Exception)
			{
			}
		}
	}

	private void OnRolledback()
	{
		if (this.Rolledback != null)
		{
			try
			{
				this.Rolledback(this, EventArgs.Empty);
			}
			catch (Exception)
			{
			}
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (disposed)
		{
			return;
		}
		try
		{
			if (disposing && !committed)
			{
				try
				{
					Rollback();
				}
				catch (Exception)
				{
				}
				finally
				{
					try
					{
						FinishTransactionImpactOnRollback();
					}
					catch (Exception)
					{
					}
					if (engineLock != null)
					{
						engineLock.Dispose();
					}
					OnRolledback();
				}
			}
			disposed = true;
		}
		finally
		{
			if (!transactionProperties.SkipNestedSynchronization)
			{
				TransactionGate.EndTransaction();
			}
		}
	}
}
