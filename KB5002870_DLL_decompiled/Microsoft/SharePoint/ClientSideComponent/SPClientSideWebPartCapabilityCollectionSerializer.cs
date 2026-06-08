using System;
using System.Collections.Generic;
using Microsoft.SharePoint.ClientSideComponent.Capability;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Microsoft.SharePoint.ClientSideComponent;

internal class SPClientSideWebPartCapabilityCollectionSerializer : JsonConverter
{
	private static Dictionary<string, Type> CapabilityMap = new Dictionary<string, Type>
	{
		{
			"BingMapsKey",
			typeof(BingMapsKeyCapability)
		},
		{
			"AuthenticationModel",
			typeof(AuthenticationModelCapability)
		}
	};

	public override bool CanConvert(Type objectType)
	{
		return typeof(SPClientSideWebPartCapabilityCollection).IsAssignableFrom(objectType);
	}

	public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		if ((int)reader.TokenType == 11)
		{
			return null;
		}
		SPClientSideWebPartCapabilityCollection sPClientSideWebPartCapabilityCollection = new SPClientSideWebPartCapabilityCollection();
		sPClientSideWebPartCapabilityCollection.Capabilities = new Dictionary<string, ICapability>();
		SPClientSideWebPartCapabilityCollection sPClientSideWebPartCapabilityCollection2 = sPClientSideWebPartCapabilityCollection;
		JObject val = JObject.Load(reader);
		foreach (JProperty item in val.Properties())
		{
			if (CapabilityMap.TryGetValue(item.Name, out var value))
			{
				ICapability value2 = (ICapability)serializer.Deserialize(item.Value.CreateReader(), value);
				sPClientSideWebPartCapabilityCollection2.Capabilities.Add(item.Name, value2);
			}
		}
		return sPClientSideWebPartCapabilityCollection2;
	}

	public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
	{
		SPClientSideWebPartCapabilityCollection sPClientSideWebPartCapabilityCollection = value as SPClientSideWebPartCapabilityCollection;
		writer.WriteStartObject();
		foreach (KeyValuePair<string, ICapability> capability in sPClientSideWebPartCapabilityCollection.Capabilities)
		{
			writer.WritePropertyName(capability.Key);
			serializer.Serialize(writer, (object)capability.Value);
		}
		writer.WriteEndObject();
	}
}
