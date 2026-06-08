using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Web.Common.Util;

[DataContract]
public class WelcomeEmailRequest : IWireSerializable, IWireDeserializable
{
	public string Puid;

	public string Cid;

	public string Locale;

	public string Application;

	public bool Flight;

	public string Email;

	public void Deserialize(WireDeserializer deserializer)
	{
		using IEnumerator<string> enumerator = deserializer.GetKeys().GetEnumerator();
		while (enumerator.MoveNext())
		{
			switch (enumerator.Current)
			{
			case "puid":
				Puid = deserializer.GetString();
				break;
			case "cid":
				Cid = deserializer.GetString();
				break;
			case "locale":
				Locale = deserializer.GetString();
				break;
			case "application":
				Application = deserializer.GetString();
				break;
			case "flight":
				Flight = deserializer.GetBoolean();
				break;
			case "email":
				Email = deserializer.GetString();
				break;
			}
		}
	}

	public void Serialize(IWireSerializer serializer)
	{
		serializer.AddValue("puid", Puid);
		serializer.AddValue("cid", Cid);
		serializer.AddValue("locale", Locale);
		serializer.AddValue("application", Application);
		serializer.AddValue("flight", Flight);
		serializer.AddValue("email", Email);
	}

	public string Serialize()
	{
		return WireSerializer.Serialize(this);
	}
}
