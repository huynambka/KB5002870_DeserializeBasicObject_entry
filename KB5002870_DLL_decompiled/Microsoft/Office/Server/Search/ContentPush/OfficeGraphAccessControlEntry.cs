using System.IO;
using Newtonsoft.Json;

namespace Microsoft.Office.Server.Search.ContentPush;

public class OfficeGraphAccessControlEntry
{
	public string AccessRight { get; set; }

	public string AccessType { get; set; }

	public OfficeGraphClaim Claim { get; set; }

	public string ToJson()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		StringWriter stringWriter = new StringWriter();
		JsonTextWriter val = new JsonTextWriter((TextWriter)stringWriter);
		((JsonWriter)val).WriteStartObject();
		((JsonWriter)val).WritePropertyName("AccessRight");
		((JsonWriter)val).WriteValue(AccessRight);
		((JsonWriter)val).WritePropertyName("AccessType");
		((JsonWriter)val).WriteValue(AccessType);
		((JsonWriter)val).WritePropertyName("Claim");
		((JsonWriter)val).WriteRawValue(Claim.ToJson());
		((JsonWriter)val).WriteEndObject();
		return stringWriter.ToString();
	}
}
