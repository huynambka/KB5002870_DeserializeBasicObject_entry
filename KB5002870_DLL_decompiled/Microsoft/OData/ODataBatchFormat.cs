using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Microsoft.OData;

internal sealed class ODataBatchFormat : ODataFormat
{
	public override string ToString()
	{
		return "Batch";
	}

	public override IEnumerable<ODataPayloadKind> DetectPayloadKind(ODataMessageInfo messageInfo, ODataMessageReaderSettings settings)
	{
		ExceptionUtils.CheckArgumentNotNull(messageInfo, "messageInfo");
		return DetectPayloadKindImplementation(messageInfo.MediaType);
	}

	public override ODataInputContext CreateInputContext(ODataMessageInfo messageInfo, ODataMessageReaderSettings messageReaderSettings)
	{
		ExceptionUtils.CheckArgumentNotNull(messageInfo, "messageInfo");
		ExceptionUtils.CheckArgumentNotNull(messageReaderSettings, "messageReaderSettings");
		return new ODataRawInputContext(this, messageInfo, messageReaderSettings);
	}

	public override ODataOutputContext CreateOutputContext(ODataMessageInfo messageInfo, ODataMessageWriterSettings messageWriterSettings)
	{
		ExceptionUtils.CheckArgumentNotNull(messageInfo, "messageInfo");
		ExceptionUtils.CheckArgumentNotNull(messageWriterSettings, "messageWriterSettings");
		return new ODataRawOutputContext(this, messageInfo, messageWriterSettings);
	}

	public override Task<IEnumerable<ODataPayloadKind>> DetectPayloadKindAsync(ODataMessageInfo messageInfo, ODataMessageReaderSettings settings)
	{
		ExceptionUtils.CheckArgumentNotNull(messageInfo, "messageInfo");
		return TaskUtils.GetTaskForSynchronousOperation(() => DetectPayloadKindImplementation(messageInfo.MediaType));
	}

	public override Task<ODataInputContext> CreateInputContextAsync(ODataMessageInfo messageInfo, ODataMessageReaderSettings messageReaderSettings)
	{
		ExceptionUtils.CheckArgumentNotNull(messageInfo, "messageInfo");
		ExceptionUtils.CheckArgumentNotNull(messageReaderSettings, "messageReaderSettings");
		return Task.FromResult((ODataInputContext)new ODataRawInputContext(this, messageInfo, messageReaderSettings));
	}

	public override Task<ODataOutputContext> CreateOutputContextAsync(ODataMessageInfo messageInfo, ODataMessageWriterSettings messageWriterSettings)
	{
		ExceptionUtils.CheckArgumentNotNull(messageInfo, "messageInfo");
		ExceptionUtils.CheckArgumentNotNull(messageWriterSettings, "messageWriterSettings");
		return Task.FromResult((ODataOutputContext)new ODataRawOutputContext(this, messageInfo, messageWriterSettings));
	}

	private static IEnumerable<ODataPayloadKind> DetectPayloadKindImplementation(ODataMediaType contentType)
	{
		if (HttpUtils.CompareMediaTypeNames("multipart", contentType.Type) && HttpUtils.CompareMediaTypeNames("mixed", contentType.SubType) && contentType.Parameters != null && contentType.Parameters.Any((KeyValuePair<string, string> kvp) => HttpUtils.CompareMediaTypeParameterNames("boundary", kvp.Key)))
		{
			return new ODataPayloadKind[1] { ODataPayloadKind.Batch };
		}
		return Enumerable.Empty<ODataPayloadKind>();
	}
}
