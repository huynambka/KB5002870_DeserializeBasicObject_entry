using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using Microsoft.Office.Server.Diagnostics;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint.REST.SearchResult;

internal static class JsonSearchResultUtils
{
	private static readonly DataContractJsonSerializer Serializer = new DataContractJsonSerializer(typeof(JsonResponseWrapper<JsonSearchResultWrapper>));

	public static JsonSearchResult UnwrapResponseStream(this Stream stream)
	{
		try
		{
			stream.StripUtf8Bom();
			JsonResponseWrapper<JsonSearchResultWrapper> jsonResponseWrapper = (JsonResponseWrapper<JsonSearchResultWrapper>)Serializer.ReadObject(stream);
			if (jsonResponseWrapper != null)
			{
				JsonSearchResultWrapper d = jsonResponseWrapper.D;
				if (d != null)
				{
					return d.postquery ?? d.query;
				}
			}
		}
		catch (SerializationException ex)
		{
			ULS.SendTraceTag(7123462u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "Failed to parse search result: {0}", ex.Message);
		}
		return null;
	}

	public static bool TryParseErrorCodeAndMessageFromJsonError(string content, out string errorCode, out string errorMessage)
	{
		errorCode = null;
		errorMessage = null;
		try
		{
			JObject val = JObject.Parse(content);
			JToken value = val.GetValue("error");
			JObject val2 = (JObject)(object)((value is JObject) ? value : null);
			if (val2 != null)
			{
				JToken value2 = val2.GetValue("code");
				if (value2 != null)
				{
					JToken value3 = val2.GetValue("message");
					JObject val3 = (JObject)(object)((value3 is JObject) ? value3 : null);
					if (val3 != null)
					{
						JToken value4 = val3.GetValue("value");
						if (value4 != null)
						{
							errorCode = ((object)value2).ToString();
							errorMessage = ((object)value4).ToString();
							return true;
						}
					}
				}
			}
		}
		catch (JsonException)
		{
		}
		return false;
	}

	private static void StripUtf8Bom(this Stream stream)
	{
		if (239 != stream.ReadByte() || 187 != stream.ReadByte() || 191 != stream.ReadByte())
		{
			stream.Position = 0L;
		}
	}
}
