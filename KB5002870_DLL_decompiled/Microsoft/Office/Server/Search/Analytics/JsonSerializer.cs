using System.Collections.Generic;
using System.Web.Script.Serialization;

namespace Microsoft.Office.Server.Search.Analytics;

internal static class JsonSerializer
{
	public static string ToJson(Dictionary<string, string> data)
	{
		return new JavaScriptSerializer().Serialize(data);
	}

	public static Dictionary<string, string> FromJson(string toDeserialize)
	{
		return new JavaScriptSerializer().Deserialize<Dictionary<string, string>>(toDeserialize);
	}
}
