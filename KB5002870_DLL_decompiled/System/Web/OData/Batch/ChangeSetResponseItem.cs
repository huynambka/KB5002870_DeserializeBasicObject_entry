using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http;
using Microsoft.OData;

namespace System.Web.OData.Batch;

public class ChangeSetResponseItem : ODataBatchResponseItem
{
	public IEnumerable<HttpResponseMessage> Responses { get; private set; }

	public ChangeSetResponseItem(IEnumerable<HttpResponseMessage> responses)
	{
		if (responses == null)
		{
			throw Error.ArgumentNull("responses");
		}
		Responses = responses;
	}

	public override async Task WriteResponseAsync(ODataBatchWriter writer, CancellationToken cancellationToken)
	{
		if (writer == null)
		{
			throw Error.ArgumentNull("writer");
		}
		writer.WriteStartChangeset();
		foreach (HttpResponseMessage responseMessage in Responses)
		{
			await ODataBatchResponseItem.WriteMessageAsync(writer, responseMessage, cancellationToken);
		}
		writer.WriteEndChangeset();
	}

	internal override bool IsResponseSuccessful()
	{
		return Responses.All((HttpResponseMessage r) => r.IsSuccessStatusCode);
	}

	protected override void Dispose(bool disposing)
	{
		if (!disposing)
		{
			return;
		}
		foreach (HttpResponseMessage response in Responses)
		{
			response?.Dispose();
		}
	}
}
