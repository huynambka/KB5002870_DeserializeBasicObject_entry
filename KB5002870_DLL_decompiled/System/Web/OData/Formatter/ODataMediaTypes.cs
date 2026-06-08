using System.Linq;
using System.Net.Http.Headers;

namespace System.Web.OData.Formatter;

internal static class ODataMediaTypes
{
	private static readonly MediaTypeHeaderValue _applicationJson = new MediaTypeHeaderValue("application/json");

	private static readonly MediaTypeHeaderValue _applicationJsonODataFullMetadata = MediaTypeHeaderValue.Parse("application/json;odata.metadata=full");

	private static readonly MediaTypeHeaderValue _applicationJsonODataFullMetadataStreamingFalse = MediaTypeHeaderValue.Parse("application/json;odata.metadata=full;odata.streaming=false");

	private static readonly MediaTypeHeaderValue _applicationJsonODataFullMetadataStreamingTrue = MediaTypeHeaderValue.Parse("application/json;odata.metadata=full;odata.streaming=true");

	private static readonly MediaTypeHeaderValue _applicationJsonODataMinimalMetadata = MediaTypeHeaderValue.Parse("application/json;odata.metadata=minimal");

	private static readonly MediaTypeHeaderValue _applicationJsonODataMinimalMetadataStreamingFalse = MediaTypeHeaderValue.Parse("application/json;odata.metadata=minimal;odata.streaming=false");

	private static readonly MediaTypeHeaderValue _applicationJsonODataMinimalMetadataStreamingTrue = MediaTypeHeaderValue.Parse("application/json;odata.metadata=minimal;odata.streaming=true");

	private static readonly MediaTypeHeaderValue _applicationJsonODataNoMetadata = MediaTypeHeaderValue.Parse("application/json;odata.metadata=none");

	private static readonly MediaTypeHeaderValue _applicationJsonODataNoMetadataStreamingFalse = MediaTypeHeaderValue.Parse("application/json;odata.metadata=none;odata.streaming=false");

	private static readonly MediaTypeHeaderValue _applicationJsonODataNoMetadataStreamingTrue = MediaTypeHeaderValue.Parse("application/json;odata.metadata=none;odata.streaming=true");

	private static readonly MediaTypeHeaderValue _applicationJsonStreamingFalse = MediaTypeHeaderValue.Parse("application/json;odata.streaming=false");

	private static readonly MediaTypeHeaderValue _applicationJsonStreamingTrue = MediaTypeHeaderValue.Parse("application/json;odata.streaming=true");

	private static readonly MediaTypeHeaderValue _applicationXml = new MediaTypeHeaderValue("application/xml");

	public static MediaTypeHeaderValue ApplicationJson => (MediaTypeHeaderValue)((ICloneable)_applicationJson).Clone();

	public static MediaTypeHeaderValue ApplicationJsonODataFullMetadata => (MediaTypeHeaderValue)((ICloneable)_applicationJsonODataFullMetadata).Clone();

	public static MediaTypeHeaderValue ApplicationJsonODataFullMetadataStreamingFalse => (MediaTypeHeaderValue)((ICloneable)_applicationJsonODataFullMetadataStreamingFalse).Clone();

	public static MediaTypeHeaderValue ApplicationJsonODataFullMetadataStreamingTrue => (MediaTypeHeaderValue)((ICloneable)_applicationJsonODataFullMetadataStreamingTrue).Clone();

	public static MediaTypeHeaderValue ApplicationJsonODataMinimalMetadata => (MediaTypeHeaderValue)((ICloneable)_applicationJsonODataMinimalMetadata).Clone();

	public static MediaTypeHeaderValue ApplicationJsonODataMinimalMetadataStreamingFalse => (MediaTypeHeaderValue)((ICloneable)_applicationJsonODataMinimalMetadataStreamingFalse).Clone();

	public static MediaTypeHeaderValue ApplicationJsonODataMinimalMetadataStreamingTrue => (MediaTypeHeaderValue)((ICloneable)_applicationJsonODataMinimalMetadataStreamingTrue).Clone();

	public static MediaTypeHeaderValue ApplicationJsonODataNoMetadata => (MediaTypeHeaderValue)((ICloneable)_applicationJsonODataNoMetadata).Clone();

	public static MediaTypeHeaderValue ApplicationJsonODataNoMetadataStreamingFalse => (MediaTypeHeaderValue)((ICloneable)_applicationJsonODataNoMetadataStreamingFalse).Clone();

	public static MediaTypeHeaderValue ApplicationJsonODataNoMetadataStreamingTrue => (MediaTypeHeaderValue)((ICloneable)_applicationJsonODataNoMetadataStreamingTrue).Clone();

	public static MediaTypeHeaderValue ApplicationJsonStreamingFalse => (MediaTypeHeaderValue)((ICloneable)_applicationJsonStreamingFalse).Clone();

	public static MediaTypeHeaderValue ApplicationJsonStreamingTrue => (MediaTypeHeaderValue)((ICloneable)_applicationJsonStreamingTrue).Clone();

	public static MediaTypeHeaderValue ApplicationXml => (MediaTypeHeaderValue)((ICloneable)_applicationXml).Clone();

	public static ODataMetadataLevel GetMetadataLevel(MediaTypeHeaderValue contentType)
	{
		if (contentType == null)
		{
			return ODataMetadataLevel.MinimalMetadata;
		}
		if (!string.Equals(ApplicationJson.MediaType, contentType.MediaType, StringComparison.Ordinal))
		{
			return ODataMetadataLevel.MinimalMetadata;
		}
		NameValueHeaderValue nameValueHeaderValue = contentType.Parameters.FirstOrDefault((NameValueHeaderValue p) => string.Equals("odata.metadata", p.Name, StringComparison.OrdinalIgnoreCase));
		if (nameValueHeaderValue != null)
		{
			if (string.Equals("full", nameValueHeaderValue.Value, StringComparison.OrdinalIgnoreCase))
			{
				return ODataMetadataLevel.FullMetadata;
			}
			if (string.Equals("none", nameValueHeaderValue.Value, StringComparison.OrdinalIgnoreCase))
			{
				return ODataMetadataLevel.NoMetadata;
			}
		}
		return ODataMetadataLevel.MinimalMetadata;
	}
}
