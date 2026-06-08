namespace Microsoft.OData;

public sealed class ODataPayloadKindDetectionResult
{
	private readonly ODataPayloadKind payloadKind;

	private readonly ODataFormat format;

	public ODataPayloadKind PayloadKind => payloadKind;

	public ODataFormat Format => format;

	internal ODataPayloadKindDetectionResult(ODataPayloadKind payloadKind, ODataFormat format)
	{
		this.payloadKind = payloadKind;
		this.format = format;
	}
}
