using System;
using Newtonsoft.Json;

namespace Microsoft.SharePoint.ClientSideComponent.Capability;

internal class BingMapsKeyCapabilitySerializer : JsonConverter
{
	public override bool CanConvert(Type objectType)
	{
		return typeof(BingMapsKeyCapability).IsAssignableFrom(objectType);
	}

	public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
	{
		bool? flag = serializer.Deserialize<bool?>(reader);
		if (!flag.HasValue)
		{
			return null;
		}
		BingMapsKeyCapability bingMapsKeyCapability = new BingMapsKeyCapability();
		bingMapsKeyCapability.Required = flag.Value;
		return bingMapsKeyCapability;
	}

	public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
	{
		BingMapsKeyCapability bingMapsKeyCapability = value as BingMapsKeyCapability;
		serializer.Serialize(writer, (object)bingMapsKeyCapability.Required);
	}
}
