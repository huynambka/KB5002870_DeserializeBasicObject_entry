using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http;

namespace System.Web.OData.Batch;

public class OperationRequestItem : ODataBatchRequestItem
{
	public HttpRequestMessage Request { get; private set; }

	public OperationRequestItem(HttpRequestMessage request)
	{
		if (request == null)
		{
			throw Error.ArgumentNull("request");
		}
		Request = request;
	}

	public override async Task<ODataBatchResponseItem> SendRequestAsync(HttpMessageInvoker invoker, CancellationToken cancellationToken)
	{
		if (invoker == null)
		{
			throw Error.ArgumentNull("invoker");
		}
		return new OperationResponseItem(await ODataBatchRequestItem.SendMessageAsync(invoker, Request, cancellationToken, null));
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing)
		{
			Request.Dispose();
		}
	}

	public override IEnumerable<IDisposable> GetResourcesForDisposal()
	{
		return HttpRequestMessageExtensions.GetResourcesForDisposal(Request);
	}
}
