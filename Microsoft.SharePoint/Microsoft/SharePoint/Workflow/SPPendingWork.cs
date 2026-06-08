using System;
using System.Transactions;

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x020024E9 RID: 9449
	internal sealed class SPPendingWork
	{
		// Token: 0x06017219 RID: 94745 RVA: 0x008D49E1 File Offset: 0x008D2BE1
		internal SPPendingWork(SPWorkflowExternalDataExchangeService.BatchOperation method, PostProcess postSuccess, params object[] args)
			: this(method, postSuccess, SPWorkflowPendingWorkOptions.None, args)
		{
		}

		// Token: 0x0601721A RID: 94746 RVA: 0x008D49ED File Offset: 0x008D2BED
		internal SPPendingWork(SPWorkflowExternalDataExchangeService.BatchOperation method, PostProcess postSuccess, SPWorkflowPendingWorkOptions options, params object[] args)
		{
			this._method = method;
			this._postSuccess = postSuccess;
			this._args = args;
			this._options = options;
		}

		// Token: 0x0601721B RID: 94747 RVA: 0x008D4A12 File Offset: 0x008D2C12
		internal SPPendingWork(SPWorkflowExternalDataExchangeService.BatchOperation method, params object[] args)
			: this(method, null, SPWorkflowPendingWorkOptions.None, args)
		{
		}

		// Token: 0x0601721C RID: 94748 RVA: 0x008D4A1E File Offset: 0x008D2C1E
		internal SPPendingWork(SPWorkflowExternalDataExchangeService.BatchOperation method, SPWorkflowPendingWorkOptions options, params object[] args)
			: this(method, null, options, args)
		{
		}

		// Token: 0x0601721D RID: 94749 RVA: 0x008D4A2A File Offset: 0x008D2C2A
		public void PerformWorkNow(Transaction txn)
		{
			if (this._method != null)
			{
				this._method(txn, this._args);
			}
		}

		// Token: 0x0601721E RID: 94750 RVA: 0x008D4A46 File Offset: 0x008D2C46
		public void Cleanup(bool succeeded)
		{
			if (succeeded && this._postSuccess != null)
			{
				this._postSuccess(this._args);
			}
		}

		// Token: 0x17006E8D RID: 28301
		// (get) Token: 0x0601721F RID: 94751 RVA: 0x008D4A64 File Offset: 0x008D2C64
		public SPWorkflowExternalDataExchangeService.BatchOperation Method
		{
			get
			{
				return this._method;
			}
		}

		// Token: 0x17006E8E RID: 28302
		// (get) Token: 0x06017220 RID: 94752 RVA: 0x008D4A6C File Offset: 0x008D2C6C
		public object[] Args
		{
			get
			{
				return this._args;
			}
		}

		// Token: 0x17006E8F RID: 28303
		// (get) Token: 0x06017221 RID: 94753 RVA: 0x008D4A74 File Offset: 0x008D2C74
		public SPWorkflowPendingWorkOptions Options
		{
			get
			{
				return this._options;
			}
		}

		// Token: 0x0400EFBC RID: 61372
		private object[] _args;

		// Token: 0x0400EFBD RID: 61373
		private SPWorkflowExternalDataExchangeService.BatchOperation _method;

		// Token: 0x0400EFBE RID: 61374
		private PostProcess _postSuccess;

		// Token: 0x0400EFBF RID: 61375
		private SPWorkflowPendingWorkOptions _options;
	}
}
