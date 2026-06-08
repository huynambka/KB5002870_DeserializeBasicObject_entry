using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.SharePoint.Client.Rest;

namespace Microsoft.SharePoint.Client;

public static class JsonUtility
{
	private static Regex s_dateUnspecifiedRegEx = new Regex("(^|[^\\\\])\\\"\\\\/Date\\(([0-9]+(?:,[0-9]+){2,6})\\)\\\\/\\\"", RegexOptions.Compiled);

	private static Regex s_dateLocalRegEx = new Regex("(^|[^\\\\])\\\"\\\\/Date\\((-?[0-9]+)(?:[a-zA-Z]|(?:\\+|-)[0-9]{4})\\)\\\\/\\\"", RegexOptions.Compiled);

	private static Regex s_dateUtcRegEx = new Regex("(^|[^\\\\])\\\"\\\\/Date\\((-?[0-9]+)\\)\\\\/\\\"", RegexOptions.Compiled);

	private static Regex s_guidRegEx = new Regex("(^|[^\\\\])\\\"\\\\/Guid\\(([0-9a-fA-F\\-]+)\\)\\\\/\\\"", RegexOptions.Compiled);

	private static Regex s_byteArrayRegEx = new Regex("(^|[^\\\\])\\\"\\\\/Base64Binary\\(([^\\)]*)\\)\\\\/\\\"", RegexOptions.Compiled);

	public static string SerializeToJson(object value)
	{
		StringBuilder stringBuilder = new StringBuilder();
		using (TextWriter textWriter = new StringWriter(stringBuilder, CultureInfo.InvariantCulture))
		{
			SerializeToJson(value, textWriter, null);
			textWriter.Flush();
		}
		return stringBuilder.ToString();
	}

	public static void SerializeToJson(object value, TextWriter writer, JsonSerializationOptions options)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		using JsonWriter jsonWriter = new JsonWriter(writer);
		ProxyContext proxyContext = new ProxyContext();
		DataConverter.WriteAsJson(jsonWriter, value, proxyContext, options);
		jsonWriter.Flush();
	}

	public static void SerializeToODataJson(object value, ODataProtocolVersion protocolVersion, Uri baseUri, TextWriter writer)
	{
		SerializeToODataJson(value, protocolVersion, baseUri, writer, null);
	}

	public static void SerializeToODataJson(object value, ODataProtocolVersion protocolVersion, Uri baseUri, TextWriter writer, ODataSerializationOptions options)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		if (baseUri == null)
		{
			throw new ArgumentNullException("baseUri");
		}
		IRESTfulService iRESTfulService = null;
		if (protocolVersion == ODataProtocolVersion.V4)
		{
			ProxyContext proxyContext = new ProxyContext();
			iRESTfulService = (IRESTfulService)Activator.CreateInstance(ClientRequestService.GetOData4RestServiceType(proxyContext.ServiceHost));
		}
		else
		{
			iRESTfulService = new RestService();
		}
		iRESTfulService.SerializeToOData(value, baseUri, options, writer);
	}

	internal static string ReplaceStringTokens(string responseData)
	{
		responseData = s_dateUtcRegEx.Replace(responseData, "$1SP.DataConvert.createUtcDateTime($2)");
		responseData = s_dateLocalRegEx.Replace(responseData, "$1SP.DataConvert.createLocalDateTime($2)");
		responseData = s_dateUnspecifiedRegEx.Replace(responseData, "$1SP.DataConvert.createUnspecifiedDateTime($2)");
		responseData = s_guidRegEx.Replace(responseData, "$1new SP.Guid(\"$2\")");
		responseData = s_byteArrayRegEx.Replace(responseData, "$1new SP.Base64EncodedByteArray(\"$2\")");
		return responseData;
	}
}
