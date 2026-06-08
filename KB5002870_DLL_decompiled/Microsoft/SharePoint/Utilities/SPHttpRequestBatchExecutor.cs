using System.Web;
using Cobalt;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.PerformanceTracing;
using Cobalt.Server;
using Microsoft.SharePoint.FileStore;

namespace Microsoft.SharePoint.Utilities;

internal sealed class SPHttpRequestBatchExecutor : HttpRequestBatchExecutor
{
	public override CobaltUser CobaltUser => SPCobaltUser.CreateFromContext();

	public override ArrayGuid CorrelationId => SPRequestBatchExecutorShared.GetCorrelationId();

	public static void Execute(HttpCobaltRequestHandler.Request request, HttpCobaltRequestHandler.Response response)
	{
		using DisposalEscrow disposal = new DisposalEscrow();
		using (PushInstrumentationScope.CreateIfNotPushed<SPInstrumentationScope>())
		{
			SPHttpRequestBatchExecutor sPHttpRequestBatchExecutor = new SPHttpRequestBatchExecutor(disposal, request, response);
			sPHttpRequestBatchExecutor.Execute();
		}
	}

	private SPHttpRequestBatchExecutor(DisposalEscrow disposal, HttpCobaltRequestHandler.Request request, HttpCobaltRequestHandler.Response response)
		: base(disposal, request, response)
	{
	}

	protected override void OnExecuteRequestBatch(RequestBatch requestBatch)
	{
		SPRequestBatchExecutorShared.ExecuteRequestBatch(requestBatch, SPContext.Current.Web, null, null, null, base.OperationResult, base.Disposal);
		if (HttpContext.Current != null)
		{
			HttpContext.Current.Items["CanaryValidationFailure"] = null;
			SPUtility.AddCanaryHeaderToResponse(HttpContext.Current);
		}
	}

	protected override void OnCachePerformanceTrace(PerformanceTrace performanceTrace, Atom key)
	{
		SPRequestBatchExecutorShared.CachePerformanceTrace(performanceTrace, key);
	}

	protected override Atom OnGetKeyForCachedPerformanceTrace()
	{
		return SPRequestBatchExecutorShared.GetKeyForCachePerformanceTrace();
	}
}
