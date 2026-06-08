using System;
using Cobalt;
using Cobalt.Base;
using Cobalt.Server;
using Microsoft.SharePoint.FileStore;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02001106 RID: 4358
	internal sealed class SPRequestBatchExecutor : RequestBatchExecutor
	{
		// Token: 0x170034F8 RID: 13560
		// (get) Token: 0x0600AF8D RID: 44941 RVA: 0x0046AC60 File Offset: 0x00468E60
		public override CobaltUser CobaltUser
		{
			get
			{
				return SPCobaltUser.CreateFromWeb(this._spFile.Web);
			}
		}

		// Token: 0x170034F9 RID: 13561
		// (get) Token: 0x0600AF8E RID: 44942 RVA: 0x0046AC72 File Offset: 0x00468E72
		public override ArrayGuid CorrelationId
		{
			get
			{
				return SPRequestBatchExecutorShared.GetCorrelationId();
			}
		}

		// Token: 0x0600AF8F RID: 44943 RVA: 0x0046AC94 File Offset: 0x00468E94
		public static void Execute(DisposalEscrow disposal, RequestBatch requestBatch, SPFile spFile, SPFileSaveBinaryParameters saveBinaryParams, SPFileLevel? levelOverride)
		{
			using (PushInstrumentationScope.CreateIfNotPushed<SPInstrumentationScope>(() => new SPInstrumentationScope(spFile)))
			{
				SPRequestBatchExecutor sprequestBatchExecutor = new SPRequestBatchExecutor(disposal, requestBatch, spFile, saveBinaryParams, levelOverride);
				sprequestBatchExecutor.Execute();
			}
		}

		// Token: 0x0600AF90 RID: 44944 RVA: 0x0046ACFC File Offset: 0x00468EFC
		private SPRequestBatchExecutor(DisposalEscrow disposal, RequestBatch requestBatch, SPFile spFile, SPFileSaveBinaryParameters saveBinaryParams, SPFileLevel? levelOverride)
			: base(disposal)
		{
			this._requestBatch = requestBatch;
			this._spFile = spFile;
			this._saveBinaryParams = saveBinaryParams;
			this._levelOverride = levelOverride;
		}

		// Token: 0x0600AF91 RID: 44945 RVA: 0x0046AD23 File Offset: 0x00468F23
		protected override RequestBatch OnGetRequestBatchInput()
		{
			return this._requestBatch;
		}

		// Token: 0x0600AF92 RID: 44946 RVA: 0x0046AD2B File Offset: 0x00468F2B
		protected override void OnExecuteRequestBatch(RequestBatch requestBatch)
		{
			SPRequestBatchExecutorShared.ExecuteRequestBatch(requestBatch, null, this._spFile, this._saveBinaryParams, this._levelOverride, base.OperationResult, base.Disposal);
		}

		// Token: 0x0600AF93 RID: 44947 RVA: 0x0046AD52 File Offset: 0x00468F52
		protected override void OnFinishedExecute(RequestBatch requestBatch, Error highLevelError)
		{
		}

		// Token: 0x0400648D RID: 25741
		private readonly RequestBatch _requestBatch;

		// Token: 0x0400648E RID: 25742
		private readonly SPFile _spFile;

		// Token: 0x0400648F RID: 25743
		private readonly SPFileSaveBinaryParameters _saveBinaryParams;

		// Token: 0x04006490 RID: 25744
		private readonly SPFileLevel? _levelOverride;
	}
}
