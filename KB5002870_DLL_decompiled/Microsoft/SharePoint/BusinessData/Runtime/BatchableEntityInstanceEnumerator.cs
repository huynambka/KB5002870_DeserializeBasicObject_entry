using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;

namespace Microsoft.SharePoint.BusinessData.Runtime;

internal abstract class BatchableEntityInstanceEnumerator : MarshalByRefObject, IBatchableEntityInstanceEnumerator, IEntityInstanceEnumerator, IEnumerator<IEntityInstance>, IDisposable, IEnumerator, ICloseable
{
	internal class BatchProcessingCompleteEventArgs : BatchCompletionEventArgs
	{
		private bool advanceToNextBatch;

		private bool hasMoreBatches;

		public override bool AdvanceToNextBatch
		{
			get
			{
				return advanceToNextBatch;
			}
			set
			{
				advanceToNextBatch = advanceToNextBatch && value;
			}
		}

		public override bool HasMoreBatches => hasMoreBatches;

		internal BatchProcessingCompleteEventArgs(bool hasMoreBatches)
		{
			this.hasMoreBatches = hasMoreBatches;
			advanceToNextBatch = true;
		}
	}

	private IEntity entity;

	private IMethodInstance methodInstance;

	private IFilterCollection filters;

	private ILobSystemInstance lobSystemInstance;

	private ExecutionCallBack executionCallBack;

	private IEntityInstanceEnumerator currentBatchEnumerator;

	private bool isDisposed;

	protected int numberOfItemsInCurrentBatch;

	private bool isBatchingEnabled;

	private BatchCompletionEventHandler m_OnBatchCompletion;

	public IFilterCollection Filters
	{
		get
		{
			ThrowIfDisposed();
			return filters;
		}
	}

	public bool IsBatchingEnabled
	{
		get
		{
			ThrowIfDisposed();
			return isBatchingEnabled;
		}
		set
		{
			ThrowIfDisposed();
			isBatchingEnabled = value;
		}
	}

	public ISharedEntityState SharedEntityState
	{
		get
		{
			ThrowIfDisposed();
			return currentBatchEnumerator.SharedEntityState;
		}
	}

	public IEntityInstance Current
	{
		get
		{
			ThrowIfDisposed();
			return ((IEnumerator<IEntityInstance>)currentBatchEnumerator).Current;
		}
	}

	object IEnumerator.Current => Current;

	public event BatchCompletionEventHandler OnBatchCompletion
	{
		add
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected O, but got Unknown
			BatchCompletionEventHandler val = this.m_OnBatchCompletion;
			BatchCompletionEventHandler val2;
			do
			{
				val2 = val;
				BatchCompletionEventHandler value2 = (BatchCompletionEventHandler)Delegate.Combine((Delegate)(object)val2, (Delegate)(object)value);
				val = Interlocked.CompareExchange(ref this.m_OnBatchCompletion, value2, val2);
			}
			while (val != val2);
		}
		remove
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected O, but got Unknown
			BatchCompletionEventHandler val = this.m_OnBatchCompletion;
			BatchCompletionEventHandler val2;
			do
			{
				val2 = val;
				BatchCompletionEventHandler value2 = (BatchCompletionEventHandler)Delegate.Remove((Delegate)(object)val2, (Delegate)(object)value);
				val = Interlocked.CompareExchange(ref this.m_OnBatchCompletion, value2, val2);
			}
			while (val != val2);
		}
	}

	protected BatchableEntityInstanceEnumerator(IEntity entity, IMethodInstance methodInstance, IFilterCollection filters, ILobSystemInstance lobSystemInstance, ExecutionCallBack executionCallBack, bool isBatchingEnabled)
	{
		if (entity == null)
		{
			throw new ArgumentNullException("entity");
		}
		if (methodInstance == null)
		{
			throw new ArgumentNullException("methodInstance");
		}
		if (filters == null)
		{
			throw new ArgumentNullException("filters");
		}
		if (lobSystemInstance == null)
		{
			throw new ArgumentNullException("lobSystemInstance");
		}
		if (executionCallBack == null)
		{
			throw new ArgumentNullException("executionCallBack");
		}
		this.isBatchingEnabled = isBatchingEnabled;
		this.entity = entity;
		this.methodInstance = methodInstance;
		this.filters = filters;
		this.lobSystemInstance = lobSystemInstance;
		this.executionCallBack = executionCallBack;
		numberOfItemsInCurrentBatch = 0;
		currentBatchEnumerator = executionCallBack(this.entity, this.methodInstance, this.filters, this.lobSystemInstance);
	}

	protected abstract void InitializeFilterForNextBatch(IFilter filter);

	protected virtual bool HasMoreBatches(IFilterCollection filtersToCheck)
	{
		return numberOfItemsInCurrentBatch > 0;
	}

	protected virtual void ProcessEntityInstanceEnumerated(IEntityInstance iei)
	{
		numberOfItemsInCurrentBatch++;
	}

	~BatchableEntityInstanceEnumerator()
	{
		Dispose(disposing: false);
	}

	public void Close()
	{
		ThrowIfDisposed();
		((ICloseable)currentBatchEnumerator).Close();
	}

	protected virtual void Dispose(bool disposing)
	{
		if (!isDisposed)
		{
			isDisposed = true;
			if (disposing && currentBatchEnumerator != null)
			{
				((ICloseable)currentBatchEnumerator).Close();
				((IDisposable)currentBatchEnumerator).Dispose();
				currentBatchEnumerator = null;
			}
			filters = null;
			methodInstance = null;
			lobSystemInstance = null;
			executionCallBack = null;
			entity = null;
			if (disposing)
			{
				GC.SuppressFinalize(this);
			}
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
	}

	private void ThrowIfDisposed()
	{
		if (isDisposed)
		{
			throw new ObjectDisposedException("BatchableEntityInstanceEnumerator");
		}
	}

	public bool MoveNext()
	{
		ThrowIfDisposed();
		bool flag = ((IEnumerator)currentBatchEnumerator).MoveNext();
		if (!flag)
		{
			if (isBatchingEnabled)
			{
				BatchProcessingCompleteEventArgs e = new BatchProcessingCompleteEventArgs(HasMoreBatches(filters));
				if (this.OnBatchCompletion != null)
				{
					this.OnBatchCompletion.Invoke((object)this, (BatchCompletionEventArgs)(object)e);
				}
				if (((BatchCompletionEventArgs)e).AdvanceToNextBatch && ((BatchCompletionEventArgs)e).HasMoreBatches)
				{
					((ICloseable)currentBatchEnumerator).Close();
					((IDisposable)currentBatchEnumerator).Dispose();
					InitializeFiltersForNextBatch(filters);
					currentBatchEnumerator = executionCallBack(entity, methodInstance, filters, lobSystemInstance);
					flag = MoveNext();
				}
			}
		}
		else
		{
			ProcessEntityInstanceEnumerated(((IEnumerator<IEntityInstance>)currentBatchEnumerator).Current);
		}
		return flag;
	}

	public void Reset()
	{
		throw new NotSupportedException();
	}

	private void InitializeFiltersForNextBatch(IFilterCollection filtersToCheck)
	{
		numberOfItemsInCurrentBatch = 0;
		if (filtersToCheck == null)
		{
			throw new ArgumentNullException("filters");
		}
		foreach (IFilter item in (IEnumerable<IFilter>)filtersToCheck)
		{
			InitializeFilterForNextBatch(item);
		}
	}
}
