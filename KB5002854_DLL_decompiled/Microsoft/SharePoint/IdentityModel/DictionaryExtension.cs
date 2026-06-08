using System.Collections.Generic;
using System.Web.Script.Serialization;

namespace Microsoft.SharePoint.IdentityModel;

internal static class DictionaryExtension
{
	public static string EncodeToJson(this IDictionary<string, string> self)
	{
		JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
		return javaScriptSerializer.Serialize(self);
	}

	public static string EncodeToJson(this IDictionary<string, object> self)
	{
		JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
		return javaScriptSerializer.Serialize(self);
	}
}
