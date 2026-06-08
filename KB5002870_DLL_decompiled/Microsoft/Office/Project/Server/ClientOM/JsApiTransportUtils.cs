using System.Web.Script.Serialization;

namespace Microsoft.Office.Project.Server.ClientOM;

internal static class JsApiTransportUtils
{
	private static TransportConverter _converter = new TransportConverter();

	public static JavaScriptSerializer GetSerializerInstance()
	{
		JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
		javaScriptSerializer.RegisterConverters(new TransportConverter[1] { _converter });
		return javaScriptSerializer;
	}

	public static JavaScriptSerializer GetSerializerInstanceWithMaxJsonLength(int maxCharacters)
	{
		JavaScriptSerializer serializerInstance = GetSerializerInstance();
		serializerInstance.MaxJsonLength = maxCharacters;
		return serializerInstance;
	}
}
