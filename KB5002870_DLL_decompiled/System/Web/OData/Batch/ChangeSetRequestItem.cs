using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http;

namespace System.Web.OData.Batch;

public class ChangeSetRequestItem : ODataBatchRequestItem
{
	public IEnumerable<HttpRequestMessage> Requests { get; private set; }

	public ChangeSetRequestItem(IEnumerable<HttpRequestMessage> requests)
	{
		if (requests == null)
		{
			throw Error.ArgumentNull("requests");
		}
		Requests = requests;
	}

	public override async Task<ODataBatchResponseItem> SendRequestAsync(HttpMessageInvoker invoker, CancellationToken cancellationToken)
	{
		if (invoker == null)
		{
			throw Error.ArgumentNull("invoker");
		}
		Dictionary<string, string> contentIdToLocationMapping = new Dictionary<string, string>();
		List<HttpResponseMessage> responses = new List<HttpResponseMessage>();
		try
		{
			foreach (HttpRequestMessage request in Requests)
			{
				HttpResponseMessage response = await ODataBatchRequestItem.SendMessageAsync(invoker, request, cancellationToken, contentIdToLocationMapping);
				if (response.IsSuccessStatusCode)
				{
					responses.Add(response);
					continue;
				}
				DisposeResponses(responses);
				responses.Clear();
				responses.Add(response);
				return new ChangeSetResponseItem(responses);
			}
		}
		catch
		{
			DisposeResponses(responses);
			throw;
		}
		return new ChangeSetResponseItem(responses);
	}

	public override IEnumerable<IDisposable> GetResourcesForDisposal()
	{
		List<IDisposable> list = new List<IDisposable>();
		foreach (HttpRequestMessage request in Requests)
		{
			if (request != null)
			{
				list.AddRange(HttpRequestMessageExtensions.GetResourcesForDisposal(request));
			}
		}
		return list;
	}

	protected override void Dispose(bool disposing)
	{
		if (!disposing)
		{
			return;
		}
		foreach (HttpRequestMessage request in Requests)
		{
			request?.Dispose();
		}
	}

	internal static void DisposeResponses(List<HttpResponseMessage> responses)
	{
		foreach (HttpResponseMessage response in responses)
		{
			response?.Dispose();
		}
	}
}
