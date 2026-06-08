using System;
using Newtonsoft.Json;

namespace Microsoft.SharePoint.ClientSideComponent.Capability
{
	// Token: 0x02001078 RID: 4216
	internal class BingMapsKeyCapabilitySerializer : JsonConverter
	{
		// Token: 0x0600AA87 RID: 43655 RVA: 0x00448CA9 File Offset: 0x00446EA9
		public override bool CanConvert(Type objectType)
		{
			return typeof(BingMapsKeyCapability).IsAssignableFrom(objectType);
		}

		// Token: 0x0600AA88 RID: 43656 RVA: 0x00448CBC File Offset: 0x00446EBC
		public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
		{
			bool? flag = serializer.Deserialize<bool?>(reader);
			if (flag == null)
			{
				return null;
			}
			return new BingMapsKeyCapability
			{
				Required = flag.Value
			};
		}

		// Token: 0x0600AA89 RID: 43657 RVA: 0x00448CF4 File Offset: 0x00446EF4
		public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
		{
			BingMapsKeyCapability bingMapsKeyCapability = value as BingMapsKeyCapability;
			serializer.Serialize(writer, bingMapsKeyCapability.Required);
		}
	}
}
