using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Batch;
using Microsoft.OData;

namespace System.Web.OData.Batch;

public abstract class ODataBatchHandler : HttpBatchHandler
{
	internal const string PreferenceContinueOnError = "odata.continue-on-error";

	private ODataMessageQuotas _messageQuotas;

	public ODataMessageQuotas MessageQuotas => _messageQuotas;

	public string ODataRouteName { get; set; }

	internal bool ContinueOnError { get; set; }

	protected ODataBatchHandler(HttpServer httpServer)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		ODataMessageQuotas val = new ODataMessageQuotas();
		val.MaxReceivedMessageSize = long.MaxValue;
		_messageQuotas = val;
		((HttpBatchHandler)this)._002Ector(httpServer);
	}

	public virtual Task<HttpResponseMessage> CreateResponseMessageAsync(IEnumerable<ODataBatchResponseItem> responses, HttpRequestMessage request, CancellationToken cancellationToken)
	{
		if (request == null)
		{
			throw Error.ArgumentNull("request");
		}
		return request.CreateODataBatchResponseAsync(responses, MessageQuotas);
	}

	public virtual void ValidateRequest(HttpRequestMessage request)
	{
		if (request == null)
		{
			throw Error.ArgumentNull("request");
		}
		request.ValidateODataBatchRequest();
	}

	public virtual Uri GetBaseUri(HttpRequestMessage request)
	{
		if (request == null)
		{
			throw Error.ArgumentNull("request");
		}
		return request.GetODataBatchBaseUri(ODataRouteName);
	}
}
