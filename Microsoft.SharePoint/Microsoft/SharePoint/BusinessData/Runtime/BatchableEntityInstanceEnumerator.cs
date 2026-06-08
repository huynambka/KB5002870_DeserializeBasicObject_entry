using System;
using System.Collections;
using System.Collections.Generic;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;

namespace Microsoft.SharePoint.BusinessData.Runtime
{
	// Token: 0x020036EE RID: 14062
	internal abstract class BatchableEntityInstanceEnumerator : MarshalByRefObject, IBatchableEntityInstanceEnumerator, IEntityInstanceEnumerator, IEnumerator<IEntityInstance>, IDisposable, IEnumerator, ICloseable
	{
		// Token: 0x0602084D RID: 133197 RVA: 0x00B437BC File Offset: 0x00B419BC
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
			this.numberOfItemsInCurrentBatch = 0;
			this.currentBatchEnumerator = executionCallBack(this.entity, this.methodInstance, this.filters, this.lobSystemInstance);
		}

		// Token: 0x0602084E RID: 133198
		protected abstract void InitializeFilterForNextBatch(IFilter filter);

		// Token: 0x0602084F RID: 133199 RVA: 0x00B43870 File Offset: 0x00B41A70
		protected virtual bool HasMoreBatches(IFilterCollection filtersToCheck)
		{
			return this.numberOfItemsInCurrentBatch > 0;
		}

		// Token: 0x06020850 RID: 133200 RVA: 0x00B4387B File Offset: 0x00B41A7B
		protected virtual void ProcessEntityInstanceEnumerated(IEntityInstance iei)
		{
			this.numberOfItemsInCurrentBatch++;
		}

		// Token: 0x06020851 RID: 133201 RVA: 0x00B4388C File Offset: 0x00B41A8C
		~BatchableEntityInstanceEnumerator()
		{
			this.Dispose(false);
		}

		// Token: 0x140000DC RID: 220
		// (add) Token: 0x06020852 RID: 133202 RVA: 0x00B438BC File Offset: 0x00B41ABC
		// (remove) Token: 0x06020853 RID: 133203 RVA: 0x00B438F4 File Offset: 0x00B41AF4
		public event BatchCompletionEventHandler OnBatchCompletion;

		// Token: 0x1700A5EC RID: 42476
		// (get) Token: 0x06020854 RID: 133204 RVA: 0x00B43929 File Offset: 0x00B41B29
		public IFilterCollection Filters
		{
			get
			{
				this.ThrowIfDisposed();
				return this.filters;
			}
		}

		// Token: 0x1700A5ED RID: 42477
		// (get) Token: 0x06020855 RID: 133205 RVA: 0x00B43937 File Offset: 0x00B41B37
		// (set) Token: 0x06020856 RID: 133206 RVA: 0x00B43945 File Offset: 0x00B41B45
		public bool IsBatchingEnabled
		{
			get
			{
				this.ThrowIfDisposed();
				return this.isBatchingEnabled;
			}
			set
			{
				this.ThrowIfDisposed();
				this.isBatchingEnabled = value;
			}
		}

		// Token: 0x1700A5EE RID: 42478
		// (get) Token: 0x06020857 RID: 133207 RVA: 0x00B43954 File Offset: 0x00B41B54
		public ISharedEntityState SharedEntityState
		{
			get
			{
				this.ThrowIfDisposed();
				return this.currentBatchEnumerator.SharedEntityState;
			}
		}

		// Token: 0x06020858 RID: 133208 RVA: 0x00B43967 File Offset: 0x00B41B67
		public void Close()
		{
			this.ThrowIfDisposed();
			this.currentBatchEnumerator.Close();
		}

		// Token: 0x1700A5EF RID: 42479
		// (get) Token: 0x06020859 RID: 133209 RVA: 0x00B4397A File Offset: 0x00B41B7A
		public IEntityInstance Current
		{
			get
			{
				this.ThrowIfDisposed();
				return this.currentBatchEnumerator.Current;
			}
		}

		// Token: 0x0602085A RID: 133210 RVA: 0x00B43990 File Offset: 0x00B41B90
		protected virtual void Dispose(bool disposing)
		{
			if (!this.isDisposed)
			{
				this.isDisposed = true;
				if (disposing && this.currentBatchEnumerator != null)
				{
					this.currentBatchEnumerator.Close();
					this.currentBatchEnumerator.Dispose();
					this.currentBatchEnumerator = null;
				}
				this.filters = null;
				this.methodInstance = null;
				this.lobSystemInstance = null;
				this.executionCallBack = null;
				this.entity = null;
				if (disposing)
				{
					GC.SuppressFinalize(this);
				}
			}
		}

		// Token: 0x0602085B RID: 133211 RVA: 0x00B43A00 File Offset: 0x00B41C00
		public void Dispose()
		{
			this.Dispose(true);
		}

		// Token: 0x0602085C RID: 133212 RVA: 0x00B43A09 File Offset: 0x00B41C09
		private void ThrowIfDisposed()
		{
			if (this.isDisposed)
			{
				throw new ObjectDisposedException("BatchableEntityInstanceEnumerator");
			}
		}

		// Token: 0x1700A5F0 RID: 42480
		// (get) Token: 0x0602085D RID: 133213 RVA: 0x00B43A1E File Offset: 0x00B41C1E
		object IEnumerator.Current
		{
			get
			{
				return this.Current;
			}
		}

		// Token: 0x0602085E RID: 133214 RVA: 0x00B43A28 File Offset: 0x00B41C28
		public bool MoveNext()
		{
			this.ThrowIfDisposed();
			bool flag = this.currentBatchEnumerator.MoveNext();
			if (!flag)
			{
				if (this.isBatchingEnabled)
				{
					BatchableEntityInstanceEnumerator.BatchProcessingCompleteEventArgs e = new BatchableEntityInstanceEnumerator.BatchProcessingCompleteEventArgs(this.HasMoreBatches(this.filters));
					if (this.OnBatchCompletion != null)
					{
						this.OnBatchCompletion(this, e);
					}
					if (e.AdvanceToNextBatch && e.HasMoreBatches)
					{
						this.currentBatchEnumerator.Close();
						this.currentBatchEnumerator.Dispose();
						this.InitializeFiltersForNextBatch(this.filters);
						this.currentBatchEnumerator = this.executionCallBack(this.entity, this.methodInstance, this.filters, this.lobSystemInstance);
						flag = this.MoveNext();
					}
				}
			}
			else
			{
				this.ProcessEntityInstanceEnumerated(this.currentBatchEnumerator.Current);
			}
			return flag;
		}

		// Token: 0x0602085F RID: 133215 RVA: 0x00B43AF5 File Offset: 0x00B41CF5
		public void Reset()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06020860 RID: 133216 RVA: 0x00B43AFC File Offset: 0x00B41CFC
		private void InitializeFiltersForNextBatch(IFilterCollection filtersToCheck)
		{
			this.numberOfItemsInCurrentBatch = 0;
			if (filtersToCheck == null)
			{
				throw new ArgumentNullException("filters");
			}
			foreach (IFilter filter in filtersToCheck)
			{
				this.InitializeFilterForNextBatch(filter);
			}
		}

		// Token: 0x0401A966 RID: 108902
		private IEntity entity;

		// Token: 0x0401A967 RID: 108903
		private IMethodInstance methodInstance;

		// Token: 0x0401A968 RID: 108904
		private IFilterCollection filters;

		// Token: 0x0401A969 RID: 108905
		private ILobSystemInstance lobSystemInstance;

		// Token: 0x0401A96A RID: 108906
		private ExecutionCallBack executionCallBack;

		// Token: 0x0401A96B RID: 108907
		private IEntityInstanceEnumerator currentBatchEnumerator;

		// Token: 0x0401A96C RID: 108908
		private bool isDisposed;

		// Token: 0x0401A96D RID: 108909
		protected int numberOfItemsInCurrentBatch;

		// Token: 0x0401A96E RID: 108910
		private bool isBatchingEnabled;

		// Token: 0x020036EF RID: 14063
		internal class BatchProcessingCompleteEventArgs : BatchCompletionEventArgs
		{
			// Token: 0x1700A5F1 RID: 42481
			// (get) Token: 0x06020861 RID: 133217 RVA: 0x00B43B5C File Offset: 0x00B41D5C
			// (set) Token: 0x06020862 RID: 133218 RVA: 0x00B43B64 File Offset: 0x00B41D64
			public override bool AdvanceToNextBatch
			{
				get
				{
					return this.advanceToNextBatch;
				}
				set
				{
					this.advanceToNextBatch = this.advanceToNextBatch && value;
				}
			}

			// Token: 0x1700A5F2 RID: 42482
			// (get) Token: 0x06020863 RID: 133219 RVA: 0x00B43B78 File Offset: 0x00B41D78
			public override bool HasMoreBatches
			{
				get
				{
					return this.hasMoreBatches;
				}
			}

			// Token: 0x06020864 RID: 133220 RVA: 0x00B43B80 File Offset: 0x00B41D80
			internal BatchProcessingCompleteEventArgs(bool hasMoreBatches)
			{
				this.hasMoreBatches = hasMoreBatches;
				this.advanceToNextBatch = true;
			}

			// Token: 0x0401A970 RID: 108912
			private bool advanceToNextBatch;

			// Token: 0x0401A971 RID: 108913
			private bool hasMoreBatches;
		}
	}
}
