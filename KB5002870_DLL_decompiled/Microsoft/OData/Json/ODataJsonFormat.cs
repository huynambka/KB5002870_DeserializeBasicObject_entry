using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.OData.JsonLight;

namespace Microsoft.OData.Json;

internal sealed class ODataJsonFormat : ODataFormat
{
	public override string ToString()
	{
		return "JsonLight";
	}

	public override IEnumerable<ODataPayloadKind> DetectPayloadKind(ODataMessageInfo messageInfo, ODataMessageReaderSettings settings)
	{
		ExceptionUtils.CheckArgumentNotNull(messageInfo, "messageInfo");
		return DetectPayloadKindImplementation(messageInfo, settings);
	}

	public override ODataInputContext CreateInputContext(ODataMessageInfo messageInfo, ODataMessageReaderSettings messageReaderSettings)
	{
		ExceptionUtils.CheckArgumentNotNull(messageInfo, "messageInfo");
		ExceptionUtils.CheckArgumentNotNull(messageReaderSettings, "messageReaderSettings");
		return new ODataJsonLightInputContext(messageInfo, messageReaderSettings);
	}

	public override ODataOutputContext CreateOutputContext(ODataMessageInfo messageInfo, ODataMessageWriterSettings messageWriterSettings)
	{
		ExceptionUtils.CheckArgumentNotNull(messageInfo, "messageInfo");
		ExceptionUtils.CheckArgumentNotNull(messageWriterSettings, "messageWriterSettings");
		return new ODataJsonLightOutputContext(messageInfo, messageWriterSettings);
	}

	public override Task<IEnumerable<ODataPayloadKind>> DetectPayloadKindAsync(ODataMessageInfo messageInfo, ODataMessageReaderSettings settings)
	{
		ExceptionUtils.CheckArgumentNotNull(messageInfo, "messageInfo");
		return DetectPayloadKindImplementationAsync(messageInfo, settings);
	}

	public override Task<ODataInputContext> CreateInputContextAsync(ODataMessageInfo messageInfo, ODataMessageReaderSettings messageReaderSettings)
	{
		ExceptionUtils.CheckArgumentNotNull(messageInfo, "messageInfo");
		ExceptionUtils.CheckArgumentNotNull(messageReaderSettings, "messageReaderSettings");
		return Task.FromResult((ODataInputContext)new ODataJsonLightInputContext(messageInfo, messageReaderSettings));
	}

	public override Task<ODataOutputContext> CreateOutputContextAsync(ODataMessageInfo messageInfo, ODataMessageWriterSettings messageWriterSettings)
	{
		ExceptionUtils.CheckArgumentNotNull(messageInfo, "messageInfo");
		ExceptionUtils.CheckArgumentNotNull(messageWriterSettings, "messageWriterSettings");
		return Task.FromResult((ODataOutputContext)new ODataJsonLightOutputContext(messageInfo, messageWriterSettings));
	}

	private static IEnumerable<ODataPayloadKind> DetectPayloadKindImplementation(ODataMessageInfo messageInfo, ODataMessageReaderSettings settings)
	{
		ODataPayloadKindDetectionInfo oDataPayloadKindDetectionInfo = new ODataPayloadKindDetectionInfo(messageInfo, settings);
		messageInfo.Encoding = oDataPayloadKindDetectionInfo.GetEncoding();
		using ODataJsonLightInputContext oDataJsonLightInputContext = new ODataJsonLightInputContext(messageInfo, settings);
		return oDataJsonLightInputContext.DetectPayloadKind(oDataPayloadKindDetectionInfo);
	}

	private static Task<IEnumerable<ODataPayloadKind>> DetectPayloadKindImplementationAsync(ODataMessageInfo messageInfo, ODataMessageReaderSettings settings)
	{
		ODataPayloadKindDetectionInfo oDataPayloadKindDetectionInfo = new ODataPayloadKindDetectionInfo(messageInfo, settings);
		messageInfo.Encoding = oDataPayloadKindDetectionInfo.GetEncoding();
		ODataJsonLightInputContext jsonLightInputContext = new ODataJsonLightInputContext(messageInfo, settings);
		return jsonLightInputContext.DetectPayloadKindAsync(oDataPayloadKindDetectionInfo).FollowAlwaysWith(delegate
		{
			jsonLightInputContext.Dispose();
		});
	}
}
