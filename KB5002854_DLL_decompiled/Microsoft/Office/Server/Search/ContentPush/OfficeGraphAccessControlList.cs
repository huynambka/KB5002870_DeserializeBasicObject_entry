using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;

namespace Microsoft.Office.Server.Search.ContentPush;

public class OfficeGraphAccessControlList
{
	public List<OfficeGraphAccessControlEntry> AccessControlEntries { get; set; }

	public OfficeGraphAccessControlList()
	{
		AccessControlEntries = new List<OfficeGraphAccessControlEntry>();
	}

	public string ToJson()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		StringWriter stringWriter = new StringWriter();
		JsonTextWriter val = new JsonTextWriter((TextWriter)stringWriter);
		((JsonWriter)val).WriteStartObject();
		((JsonWriter)val).WritePropertyName("AccessControlEntries");
		((JsonWriter)val).WriteStartArray();
		foreach (OfficeGraphAccessControlEntry accessControlEntry in AccessControlEntries)
		{
			((JsonWriter)val).WriteRawValue(accessControlEntry.ToJson());
		}
		((JsonWriter)val).WriteEndArray();
		((JsonWriter)val).WriteEndObject();
		return stringWriter.ToString();
	}
}
