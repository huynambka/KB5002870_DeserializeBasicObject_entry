using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Microsoft.SharePoint.ClientSideComponent;

internal class LocalizedPathDictionaryConverter : JsonConverter
{
	public override bool CanRead => true;

	public override bool CanWrite => false;

	public override bool CanConvert(Type objectType)
	{
		if (objectType == null)
		{
			return false;
		}
		return objectType.GetInterfaces().Count((Type i) => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IDictionary<, >)) > 0;
	}

	public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		if ((int)reader.TokenType == 11)
		{
			return null;
		}
		JObject val = JObject.Load(reader);
		string text = ((object)val).ToString();
		Dictionary<string, object> dictionary = JsonConvert.DeserializeObject<Dictionary<string, object>>(text);
		if (dictionary != null)
		{
			return new Dictionary<string, object>(dictionary, StringComparer.OrdinalIgnoreCase);
		}
		return null;
	}

	public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
	{
		throw new NotSupportedException();
	}
}
