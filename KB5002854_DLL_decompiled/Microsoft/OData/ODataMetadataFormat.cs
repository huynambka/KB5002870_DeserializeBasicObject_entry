using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Xml;
using Microsoft.OData.Metadata;

namespace Microsoft.OData;

internal sealed class ODataMetadataFormat : ODataFormat
{
	public override string ToString()
	{
		return "Metadata";
	}

	public override IEnumerable<ODataPayloadKind> DetectPayloadKind(ODataMessageInfo messageInfo, ODataMessageReaderSettings settings)
	{
		ExceptionUtils.CheckArgumentNotNull(messageInfo, "messageInfo");
		if (!messageInfo.IsResponse)
		{
			return Enumerable.Empty<ODataPayloadKind>();
		}
		return DetectPayloadKindImplementation(messageInfo, settings);
	}

	public override ODataInputContext CreateInputContext(ODataMessageInfo messageInfo, ODataMessageReaderSettings messageReaderSettings)
	{
		ExceptionUtils.CheckArgumentNotNull(messageInfo, "messageInfo");
		ExceptionUtils.CheckArgumentNotNull(messageReaderSettings, "messageReaderSettings");
		return new ODataMetadataInputContext(messageInfo, messageReaderSettings);
	}

	public override ODataOutputContext CreateOutputContext(ODataMessageInfo messageInfo, ODataMessageWriterSettings messageWriterSettings)
	{
		ExceptionUtils.CheckArgumentNotNull(messageInfo, "messageInfo");
		ExceptionUtils.CheckArgumentNotNull(messageWriterSettings, "messageWriterSettings");
		return new ODataMetadataOutputContext(messageInfo, messageWriterSettings);
	}

	public override Task<IEnumerable<ODataPayloadKind>> DetectPayloadKindAsync(ODataMessageInfo messageInfo, ODataMessageReaderSettings settings)
	{
		ExceptionUtils.CheckArgumentNotNull(messageInfo, "messageInfo");
		if (!messageInfo.IsResponse)
		{
			return TaskUtils.GetCompletedTask(Enumerable.Empty<ODataPayloadKind>());
		}
		return Task.FromResult(DetectPayloadKindImplementation(messageInfo, settings));
	}

	public override Task<ODataInputContext> CreateInputContextAsync(ODataMessageInfo messageInfo, ODataMessageReaderSettings messageReaderSettings)
	{
		ExceptionUtils.CheckArgumentNotNull(messageInfo, "messageInfo");
		ExceptionUtils.CheckArgumentNotNull(messageReaderSettings, "messageReaderSettings");
		throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataMetadataFormat_CreateInputContextAsync));
	}

	public override Task<ODataOutputContext> CreateOutputContextAsync(ODataMessageInfo messageInfo, ODataMessageWriterSettings messageWriterSettings)
	{
		ExceptionUtils.CheckArgumentNotNull(messageInfo, "messageInfo");
		ExceptionUtils.CheckArgumentNotNull(messageWriterSettings, "messageWriterSettings");
		throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataMetadataFormat_CreateOutputContextAsync));
	}

	private static IEnumerable<ODataPayloadKind> DetectPayloadKindImplementation(ODataMessageInfo messageInfo, ODataMessageReaderSettings settings)
	{
		ODataPayloadKindDetectionInfo oDataPayloadKindDetectionInfo = new ODataPayloadKindDetectionInfo(messageInfo, settings);
		try
		{
			using XmlReader xmlReader = ODataMetadataReaderUtils.CreateXmlReader(messageInfo.MessageStream, oDataPayloadKindDetectionInfo.GetEncoding(), oDataPayloadKindDetectionInfo.MessageReaderSettings);
			if (xmlReader.TryReadToNextElement() && string.CompareOrdinal("Edmx", xmlReader.LocalName) == 0 && xmlReader.NamespaceURI == "http://docs.oasis-open.org/odata/ns/edmx")
			{
				return new ODataPayloadKind[1] { ODataPayloadKind.MetadataDocument };
			}
		}
		catch (XmlException)
		{
		}
		return Enumerable.Empty<ODataPayloadKind>();
	}
}
