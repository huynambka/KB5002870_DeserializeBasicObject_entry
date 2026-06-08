using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http;
using Microsoft.OData;

namespace System.Web.OData.Batch;

public class OperationResponseItem : ODataBatchResponseItem
{
	public HttpResponseMessage Response { get; private set; }

	public OperationResponseItem(HttpResponseMessage response)
	{
		if (response == null)
		{
			throw Error.ArgumentNull("response");
		}
		Response = response;
	}

	public override Task WriteResponseAsync(ODataBatchWriter writer, CancellationToken cancellationToken)
	{
		if (writer == null)
		{
			throw Error.ArgumentNull("writer");
		}
		return ODataBatchResponseItem.WriteMessageAsync(writer, Response, cancellationToken);
	}

	internal override bool IsResponseSuccessful()
	{
		return Response.IsSuccessStatusCode;
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing)
		{
			Response.Dispose();
		}
	}
}
