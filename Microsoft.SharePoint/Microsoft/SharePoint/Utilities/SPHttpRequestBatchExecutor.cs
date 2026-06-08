using System;
using System.Web;
using Cobalt;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.PerformanceTracing;
using Cobalt.Server;
using Microsoft.SharePoint.FileStore;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02001108 RID: 4360
	internal sealed class SPHttpRequestBatchExecutor : HttpRequestBatchExecutor
	{
		// Token: 0x170034FC RID: 13564
		// (get) Token: 0x0600AF9E RID: 44958 RVA: 0x0046AFC6 File Offset: 0x004691C6
		public override CobaltUser CobaltUser
		{
			get
			{
				return SPCobaltUser.CreateFromContext();
			}
		}

		// Token: 0x170034FD RID: 13565
		// (get) Token: 0x0600AF9F RID: 44959 RVA: 0x0046AFCD File Offset: 0x004691CD
		public override ArrayGuid CorrelationId
		{
			get
			{
				return SPRequestBatchExecutorShared.GetCorrelationId();
			}
		}

		// Token: 0x0600AFA0 RID: 44960 RVA: 0x0046AFDC File Offset: 0x004691DC
		public static void Execute(HttpCobaltRequestHandler.Request request, HttpCobaltRequestHandler.Response response)
		{
			using (DisposalEscrow disposalEscrow = new DisposalEscrow())
			{
				using (PushInstrumentationScope.CreateIfNotPushed<SPInstrumentationScope>())
				{
					SPHttpRequestBatchExecutor sphttpRequestBatchExecutor = new SPHttpRequestBatchExecutor(disposalEscrow, request, response);
					sphttpRequestBatchExecutor.Execute();
				}
			}
		}

		// Token: 0x0600AFA1 RID: 44961 RVA: 0x0046B038 File Offset: 0x00469238
		private SPHttpRequestBatchExecutor(DisposalEscrow disposal, HttpCobaltRequestHandler.Request request, HttpCobaltRequestHandler.Response response)
			: base(disposal, request, response)
		{
		}

		// Token: 0x0600AFA2 RID: 44962 RVA: 0x0046B044 File Offset: 0x00469244
		protected override void OnExecuteRequestBatch(RequestBatch requestBatch)
		{
			SPRequestBatchExecutorShared.ExecuteRequestBatch(requestBatch, SPContext.Current.Web, null, null, null, base.OperationResult, base.Disposal);
			if (HttpContext.Current != null)
			{
				HttpContext.Current.Items["CanaryValidationFailure"] = null;
				SPUtility.AddCanaryHeaderToResponse(HttpContext.Current);
			}
		}

		// Token: 0x0600AFA3 RID: 44963 RVA: 0x0046B09E File Offset: 0x0046929E
		protected override void OnCachePerformanceTrace(PerformanceTrace performanceTrace, Atom key)
		{
			SPRequestBatchExecutorShared.CachePerformanceTrace(performanceTrace, key);
		}

		// Token: 0x0600AFA4 RID: 44964 RVA: 0x0046B0A7 File Offset: 0x004692A7
		protected override Atom OnGetKeyForCachedPerformanceTrace()
		{
			return SPRequestBatchExecutorShared.GetKeyForCachePerformanceTrace();
		}
	}
}
