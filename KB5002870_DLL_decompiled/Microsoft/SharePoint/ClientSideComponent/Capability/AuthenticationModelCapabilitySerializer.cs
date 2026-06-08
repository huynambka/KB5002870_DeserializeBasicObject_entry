using System;
using Newtonsoft.Json;

namespace Microsoft.SharePoint.ClientSideComponent.Capability;

internal class AuthenticationModelCapabilitySerializer : JsonConverter
{
	public override bool CanConvert(Type objectType)
	{
		return typeof(AuthenticationModelCapability).IsAssignableFrom(objectType);
	}

	public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
	{
		AuthenticationModel[] array = serializer.Deserialize<AuthenticationModel[]>(reader);
		if (array == null)
		{
			return null;
		}
		AuthenticationModelCapability authenticationModelCapability = new AuthenticationModelCapability();
		authenticationModelCapability.Value = array;
		return authenticationModelCapability;
	}

	public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
	{
		AuthenticationModelCapability authenticationModelCapability = value as AuthenticationModelCapability;
		serializer.Serialize(writer, (object)authenticationModelCapability.Value);
	}
}
