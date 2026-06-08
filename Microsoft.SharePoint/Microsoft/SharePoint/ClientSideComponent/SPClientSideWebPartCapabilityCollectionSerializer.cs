using System;
using System.Collections.Generic;
using Microsoft.SharePoint.ClientSideComponent.Capability;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x0200106B RID: 4203
	internal class SPClientSideWebPartCapabilityCollectionSerializer : JsonConverter
	{
		// Token: 0x0600AA32 RID: 43570 RVA: 0x0044842C File Offset: 0x0044662C
		public override bool CanConvert(Type objectType)
		{
			return typeof(SPClientSideWebPartCapabilityCollection).IsAssignableFrom(objectType);
		}

		// Token: 0x0600AA33 RID: 43571 RVA: 0x00448440 File Offset: 0x00446640
		public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
		{
			if (reader.TokenType == JsonToken.Null)
			{
				return null;
			}
			SPClientSideWebPartCapabilityCollection spclientSideWebPartCapabilityCollection = new SPClientSideWebPartCapabilityCollection
			{
				Capabilities = new Dictionary<string, ICapability>()
			};
			JObject jobject = JObject.Load(reader);
			foreach (JProperty jproperty in jobject.Properties())
			{
				Type type;
				if (SPClientSideWebPartCapabilityCollectionSerializer.CapabilityMap.TryGetValue(jproperty.Name, out type))
				{
					ICapability capability = (ICapability)serializer.Deserialize(jproperty.Value.CreateReader(), type);
					spclientSideWebPartCapabilityCollection.Capabilities.Add(jproperty.Name, capability);
				}
			}
			return spclientSideWebPartCapabilityCollection;
		}

		// Token: 0x0600AA34 RID: 43572 RVA: 0x004484F8 File Offset: 0x004466F8
		public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
		{
			SPClientSideWebPartCapabilityCollection spclientSideWebPartCapabilityCollection = value as SPClientSideWebPartCapabilityCollection;
			writer.WriteStartObject();
			foreach (KeyValuePair<string, ICapability> keyValuePair in spclientSideWebPartCapabilityCollection.Capabilities)
			{
				writer.WritePropertyName(keyValuePair.Key);
				serializer.Serialize(writer, keyValuePair.Value);
			}
			writer.WriteEndObject();
		}

		// Token: 0x0400619B RID: 24987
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
	}
}
