using System.Collections.Generic;
using System.Net.Http.Formatting;
using System.Net.Http.Headers;
using System.Text;
using System.Web.OData.Formatter.Deserialization;
using System.Web.OData.Formatter.Serialization;
using Microsoft.OData;

namespace System.Web.OData.Formatter;

public static class ODataMediaTypeFormatters
{
	private const string DollarFormat = "$format";

	private const string JsonFormat = "json";

	private const string XmlFormat = "xml";

	public static IList<ODataMediaTypeFormatter> Create()
	{
		return Create(ODataSerializerProviderProxy.Instance, ODataDeserializerProviderProxy.Instance);
	}

	public static IList<ODataMediaTypeFormatter> Create(ODataSerializerProvider serializerProvider, ODataDeserializerProvider deserializerProvider)
	{
		List<ODataMediaTypeFormatter> list = new List<ODataMediaTypeFormatter>();
		list.Add(CreateApplicationJson(serializerProvider, deserializerProvider));
		list.Add(CreateApplicationXml(serializerProvider, deserializerProvider));
		list.Add(CreateRawValue(serializerProvider, deserializerProvider));
		return list;
	}

	private static void AddSupportedEncodings(MediaTypeFormatter formatter)
	{
		formatter.SupportedEncodings.Add(new UTF8Encoding(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true));
		formatter.SupportedEncodings.Add(new UnicodeEncoding(bigEndian: false, byteOrderMark: true, throwOnInvalidBytes: true));
	}

	private static ODataMediaTypeFormatter CreateRawValue(ODataSerializerProvider serializerProvider, ODataDeserializerProvider deserializerProvider)
	{
		ODataMediaTypeFormatter oDataMediaTypeFormatter = CreateFormatterWithoutMediaTypes(serializerProvider, deserializerProvider, (ODataPayloadKind)5);
		((MediaTypeFormatter)oDataMediaTypeFormatter).MediaTypeMappings.Add((MediaTypeMapping)(object)new ODataPrimitiveValueMediaTypeMapping());
		((MediaTypeFormatter)oDataMediaTypeFormatter).MediaTypeMappings.Add((MediaTypeMapping)(object)new ODataEnumValueMediaTypeMapping());
		((MediaTypeFormatter)oDataMediaTypeFormatter).MediaTypeMappings.Add((MediaTypeMapping)(object)new ODataBinaryValueMediaTypeMapping());
		((MediaTypeFormatter)oDataMediaTypeFormatter).MediaTypeMappings.Add((MediaTypeMapping)(object)new ODataCountMediaTypeMapping());
		return oDataMediaTypeFormatter;
	}

	private static ODataMediaTypeFormatter CreateApplicationJson(ODataSerializerProvider serializerProvider, ODataDeserializerProvider deserializerProvider)
	{
		ODataMediaTypeFormatter oDataMediaTypeFormatter = CreateFormatterWithoutMediaTypes(serializerProvider, deserializerProvider, default(ODataPayloadKind), (ODataPayloadKind)1, (ODataPayloadKind)2, (ODataPayloadKind)3, (ODataPayloadKind)4, (ODataPayloadKind)7, (ODataPayloadKind)8, (ODataPayloadKind)10, (ODataPayloadKind)12, (ODataPayloadKind)14);
		((MediaTypeFormatter)oDataMediaTypeFormatter).SupportedMediaTypes.Add(ODataMediaTypes.ApplicationJsonODataMinimalMetadataStreamingTrue);
		((MediaTypeFormatter)oDataMediaTypeFormatter).SupportedMediaTypes.Add(ODataMediaTypes.ApplicationJsonODataMinimalMetadataStreamingFalse);
		((MediaTypeFormatter)oDataMediaTypeFormatter).SupportedMediaTypes.Add(ODataMediaTypes.ApplicationJsonODataMinimalMetadata);
		((MediaTypeFormatter)oDataMediaTypeFormatter).SupportedMediaTypes.Add(ODataMediaTypes.ApplicationJsonODataFullMetadataStreamingTrue);
		((MediaTypeFormatter)oDataMediaTypeFormatter).SupportedMediaTypes.Add(ODataMediaTypes.ApplicationJsonODataFullMetadataStreamingFalse);
		((MediaTypeFormatter)oDataMediaTypeFormatter).SupportedMediaTypes.Add(ODataMediaTypes.ApplicationJsonODataFullMetadata);
		((MediaTypeFormatter)oDataMediaTypeFormatter).SupportedMediaTypes.Add(ODataMediaTypes.ApplicationJsonODataNoMetadataStreamingTrue);
		((MediaTypeFormatter)oDataMediaTypeFormatter).SupportedMediaTypes.Add(ODataMediaTypes.ApplicationJsonODataNoMetadataStreamingFalse);
		((MediaTypeFormatter)oDataMediaTypeFormatter).SupportedMediaTypes.Add(ODataMediaTypes.ApplicationJsonODataNoMetadata);
		((MediaTypeFormatter)oDataMediaTypeFormatter).SupportedMediaTypes.Add(ODataMediaTypes.ApplicationJsonStreamingTrue);
		((MediaTypeFormatter)oDataMediaTypeFormatter).SupportedMediaTypes.Add(ODataMediaTypes.ApplicationJsonStreamingFalse);
		((MediaTypeFormatter)oDataMediaTypeFormatter).SupportedMediaTypes.Add(ODataMediaTypes.ApplicationJson);
		oDataMediaTypeFormatter.AddDollarFormatQueryStringMappings();
		MediaTypeFormatterExtensions.AddQueryStringMapping((MediaTypeFormatter)(object)oDataMediaTypeFormatter, "$format", "json", ODataMediaTypes.ApplicationJson);
		return oDataMediaTypeFormatter;
	}

	private static ODataMediaTypeFormatter CreateApplicationXml(ODataSerializerProvider serializerProvider, ODataDeserializerProvider deserializerProvider)
	{
		ODataMediaTypeFormatter oDataMediaTypeFormatter = CreateFormatterWithoutMediaTypes(serializerProvider, deserializerProvider, (ODataPayloadKind)9);
		((MediaTypeFormatter)oDataMediaTypeFormatter).SupportedMediaTypes.Add(ODataMediaTypes.ApplicationXml);
		oDataMediaTypeFormatter.AddDollarFormatQueryStringMappings();
		MediaTypeFormatterExtensions.AddQueryStringMapping((MediaTypeFormatter)(object)oDataMediaTypeFormatter, "$format", "xml", ODataMediaTypes.ApplicationXml);
		return oDataMediaTypeFormatter;
	}

	private static ODataMediaTypeFormatter CreateFormatterWithoutMediaTypes(ODataSerializerProvider serializerProvider, ODataDeserializerProvider deserializerProvider, params ODataPayloadKind[] payloadKinds)
	{
		ODataMediaTypeFormatter oDataMediaTypeFormatter = new ODataMediaTypeFormatter(deserializerProvider, serializerProvider, payloadKinds);
		AddSupportedEncodings((MediaTypeFormatter)(object)oDataMediaTypeFormatter);
		return oDataMediaTypeFormatter;
	}

	private static void AddDollarFormatQueryStringMappings(this ODataMediaTypeFormatter formatter)
	{
		ICollection<MediaTypeHeaderValue> supportedMediaTypes = ((MediaTypeFormatter)formatter).SupportedMediaTypes;
		foreach (MediaTypeHeaderValue item2 in supportedMediaTypes)
		{
			QueryStringMediaTypeMapping item = new QueryStringMediaTypeMapping("$format", item2);
			((MediaTypeFormatter)formatter).MediaTypeMappings.Add((MediaTypeMapping)(object)item);
		}
	}
}
