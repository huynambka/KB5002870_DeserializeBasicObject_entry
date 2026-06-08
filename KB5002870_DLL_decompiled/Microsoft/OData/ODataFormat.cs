using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.OData.Json;

namespace Microsoft.OData;

public abstract class ODataFormat
{
	private static ODataJsonFormat JsonFormat = new ODataJsonFormat();

	private static ODataRawValueFormat rawValueFormat = new ODataRawValueFormat();

	private static ODataBatchFormat batchFormat = new ODataBatchFormat();

	private static ODataMetadataFormat metadataFormat = new ODataMetadataFormat();

	public static ODataFormat Json => JsonFormat;

	public static ODataFormat RawValue => rawValueFormat;

	public static ODataFormat Batch => batchFormat;

	public static ODataFormat Metadata => metadataFormat;

	public abstract IEnumerable<ODataPayloadKind> DetectPayloadKind(ODataMessageInfo messageInfo, ODataMessageReaderSettings settings);

	public abstract ODataInputContext CreateInputContext(ODataMessageInfo messageInfo, ODataMessageReaderSettings messageReaderSettings);

	public abstract ODataOutputContext CreateOutputContext(ODataMessageInfo messageInfo, ODataMessageWriterSettings messageWriterSettings);

	public abstract Task<IEnumerable<ODataPayloadKind>> DetectPayloadKindAsync(ODataMessageInfo messageInfo, ODataMessageReaderSettings settings);

	public abstract Task<ODataInputContext> CreateInputContextAsync(ODataMessageInfo messageInfo, ODataMessageReaderSettings messageReaderSettings);

	public abstract Task<ODataOutputContext> CreateOutputContextAsync(ODataMessageInfo messageInfo, ODataMessageWriterSettings messageWriterSettings);
}
