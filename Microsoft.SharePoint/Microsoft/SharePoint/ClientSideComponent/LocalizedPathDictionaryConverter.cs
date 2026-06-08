using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x02001054 RID: 4180
	internal class LocalizedPathDictionaryConverter : JsonConverter
	{
		// Token: 0x1700335D RID: 13149
		// (get) Token: 0x0600A959 RID: 43353 RVA: 0x00446F59 File Offset: 0x00445159
		public override bool CanRead
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700335E RID: 13150
		// (get) Token: 0x0600A95A RID: 43354 RVA: 0x00446F5C File Offset: 0x0044515C
		public override bool CanWrite
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600A95B RID: 43355 RVA: 0x00446F80 File Offset: 0x00445180
		public override bool CanConvert(Type objectType)
		{
			if (objectType == null)
			{
				return false;
			}
			return objectType.GetInterfaces().Count<Type>((Type i) => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IDictionary<, >)) > 0;
		}

		// Token: 0x0600A95C RID: 43356 RVA: 0x00446FB8 File Offset: 0x004451B8
		public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
		{
			if (reader.TokenType == JsonToken.Null)
			{
				return null;
			}
			JObject jobject = JObject.Load(reader);
			string text = jobject.ToString();
			Dictionary<string, object> dictionary = JsonConvert.DeserializeObject<Dictionary<string, object>>(text);
			if (dictionary != null)
			{
				return new Dictionary<string, object>(dictionary, StringComparer.OrdinalIgnoreCase);
			}
			return null;
		}

		// Token: 0x0600A95D RID: 43357 RVA: 0x00446FF6 File Offset: 0x004451F6
		public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
		{
			throw new NotSupportedException();
		}
	}
}
