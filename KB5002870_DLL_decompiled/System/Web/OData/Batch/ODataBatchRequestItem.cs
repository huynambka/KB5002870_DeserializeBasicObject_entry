using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http;

namespace System.Web.OData.Batch;

public abstract class ODataBatchRequestItem : IDisposable
{
	public static async Task<HttpResponseMessage> SendMessageAsync(HttpMessageInvoker invoker, HttpRequestMessage request, CancellationToken cancellationToken, Dictionary<string, string> contentIdToLocationMapping)
	{
		if (invoker == null)
		{
			throw Error.ArgumentNull("invoker");
		}
		if (request == null)
		{
			throw Error.ArgumentNull("request");
		}
		if (contentIdToLocationMapping != null)
		{
			string uriString = ContentIdHelpers.ResolveContentId(request.RequestUri.OriginalString, contentIdToLocationMapping);
			request.RequestUri = new Uri(uriString);
			request.SetODataContentIdMapping(contentIdToLocationMapping);
		}
		HttpResponseMessage response = await invoker.SendAsync(request, cancellationToken);
		string contentId = request.GetODataContentId();
		if (contentIdToLocationMapping != null && contentId != null)
		{
			ContentIdHelpers.AddLocationHeaderToMapping(response, contentIdToLocationMapping, contentId);
		}
		return response;
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	public abstract IEnumerable<IDisposable> GetResourcesForDisposal();

	public abstract Task<ODataBatchResponseItem> SendRequestAsync(HttpMessageInvoker invoker, CancellationToken cancellationToken);

	protected abstract void Dispose(bool disposing);
}
