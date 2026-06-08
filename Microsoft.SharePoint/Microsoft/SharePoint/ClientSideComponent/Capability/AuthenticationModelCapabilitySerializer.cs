using System;
using Newtonsoft.Json;

namespace Microsoft.SharePoint.ClientSideComponent.Capability
{
	// Token: 0x02001075 RID: 4213
	internal class AuthenticationModelCapabilitySerializer : JsonConverter
	{
		// Token: 0x0600AA7C RID: 43644 RVA: 0x00448BD2 File Offset: 0x00446DD2
		public override bool CanConvert(Type objectType)
		{
			return typeof(AuthenticationModelCapability).IsAssignableFrom(objectType);
		}

		// Token: 0x0600AA7D RID: 43645 RVA: 0x00448BE4 File Offset: 0x00446DE4
		public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
		{
			AuthenticationModel[] array = serializer.Deserialize<AuthenticationModel[]>(reader);
			if (array == null)
			{
				return null;
			}
			return new AuthenticationModelCapability
			{
				Value = array
			};
		}

		// Token: 0x0600AA7E RID: 43646 RVA: 0x00448C10 File Offset: 0x00446E10
		public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
		{
			AuthenticationModelCapability authenticationModelCapability = value as AuthenticationModelCapability;
			serializer.Serialize(writer, authenticationModelCapability.Value);
		}
	}
}
