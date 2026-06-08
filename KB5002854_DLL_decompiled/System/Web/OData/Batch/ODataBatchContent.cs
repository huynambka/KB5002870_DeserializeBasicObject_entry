using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.OData.Formatter;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OData;

namespace System.Web.OData.Batch;

public class ODataBatchContent : HttpContent
{
	private readonly IServiceProvider _requestContainer;

	private readonly ODataMessageWriterSettings _writerSettings;

	public IEnumerable<ODataBatchResponseItem> Responses { get; private set; }

	public ODataBatchContent(IEnumerable<ODataBatchResponseItem> responses, IServiceProvider requestContainer)
	{
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		if (responses == null)
		{
			throw Error.ArgumentNull("responses");
		}
		Responses = responses;
		_requestContainer = requestContainer;
		_writerSettings = ServiceProviderServiceExtensions.GetRequiredService<ODataMessageWriterSettings>(requestContainer);
		base.Headers.ContentType = MediaTypeHeaderValue.Parse(string.Format(CultureInfo.InvariantCulture, "multipart/mixed;boundary=batchresponse_{0}", new object[1] { Guid.NewGuid() }));
		ODataVersion? version = _writerSettings.Version;
		base.Headers.TryAddWithoutValidation("OData-Version", ODataUtils.ODataVersionToString((ODataVersion)(((int?)version) ?? 0)));
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing)
		{
			foreach (ODataBatchResponseItem response in Responses)
			{
				response?.Dispose();
			}
		}
		base.Dispose(disposing);
	}

	protected override async Task SerializeToStreamAsync(Stream stream, TransportContext context)
	{
		IODataResponseMessage responseMessage = (IODataResponseMessage)(object)new ODataMessageWrapper(stream, base.Headers)
		{
			Container = _requestContainer
		};
		ODataMessageWriter messageWriter = new ODataMessageWriter(responseMessage, _writerSettings);
		ODataBatchWriter writer = messageWriter.CreateODataBatchWriter();
		writer.WriteStartBatch();
		foreach (ODataBatchResponseItem response in Responses)
		{
			await response.WriteResponseAsync(writer, CancellationToken.None);
		}
		writer.WriteEndBatch();
	}

	protected override bool TryComputeLength(out long length)
	{
		length = -1L;
		return false;
	}
}
