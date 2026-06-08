namespace Microsoft.OData;

public sealed class ODataMediaTypeFormat
{
	public ODataMediaType MediaType { get; internal set; }

	public ODataFormat Format { get; internal set; }

	public ODataMediaTypeFormat(ODataMediaType mediaType, ODataFormat format)
	{
		MediaType = mediaType;
		Format = format;
	}
}
