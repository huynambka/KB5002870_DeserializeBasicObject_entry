using System.Collections.Generic;
using Newtonsoft.Json.Linq;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint.Signals.Model;

internal abstract class JsonConvertibleWithPropertyBag : JsonConvertible
{
	private IDictionary<string, string> propertyBag;

	private static readonly JObject MetaData;

	private static readonly JValue StringDesignator;

	public IDictionary<string, string> PropertyBag
	{
		get
		{
			if (propertyBag == null)
			{
				propertyBag = new Dictionary<string, string>();
			}
			return propertyBag;
		}
	}

	protected internal override JObject GetJson()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected O, but got Unknown
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected O, but got Unknown
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Expected O, but got Unknown
		JObject json = base.GetJson();
		if (propertyBag != null && 0 < propertyBag.Count)
		{
			JArray val = new JArray();
			foreach (KeyValuePair<string, string> item in propertyBag)
			{
				string value = item.Value ?? string.Empty;
				JValue val2 = JsonConvertible.CreateStringValueSafely(value);
				JObject val3 = new JObject();
				val3.Add("__metadata", (JToken)(object)MetaData);
				val3.Add("Key", (JToken)(object)JsonConvertible.CreateStringValueSafely(item.Key));
				val3.Add("Value", (JToken)(object)val2);
				val3.Add("ValueType", (JToken)(object)StringDesignator);
				JObject val4 = val3;
				val.Add((JToken)(object)val4);
			}
			JObject val5 = new JObject();
			val5.Add("results", (JToken)(object)val);
			json.Add("Properties", (JToken)(object)val5);
		}
		return json;
	}

	static JsonConvertibleWithPropertyBag()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		JObject val = new JObject();
		val.Add("type", (JToken)(object)JValue.CreateString("SP.KeyValue"));
		MetaData = val;
		StringDesignator = JValue.CreateString("Edm.String");
	}
}
