using System.IO;
using Newtonsoft.Json;

namespace Microsoft.Office.Server.Search.ContentPush;

public class OfficeGraphClaim
{
	public string Type { get; set; }

	public string Value { get; set; }

	public string OriginalIssuer { get; set; }

	public string ValueType => "http://www.w3.org/2001/XMLSchema#string";

	public string ToJson()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		StringWriter stringWriter = new StringWriter();
		JsonTextWriter val = new JsonTextWriter((TextWriter)stringWriter);
		((JsonWriter)val).WriteStartObject();
		((JsonWriter)val).WritePropertyName("Type");
		((JsonWriter)val).WriteValue(Type);
		((JsonWriter)val).WritePropertyName("Value");
		((JsonWriter)val).WriteValue(Value);
		((JsonWriter)val).WritePropertyName("OriginalIssuer");
		((JsonWriter)val).WriteValue(OriginalIssuer);
		((JsonWriter)val).WritePropertyName("ValueType");
		((JsonWriter)val).WriteValue(ValueType);
		((JsonWriter)val).WriteEndObject();
		return stringWriter.ToString();
	}
}
