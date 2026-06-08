using System.Collections.Generic;
using Newtonsoft.Json.Linq;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint.Signals.Model;

internal abstract class JsonConvertibleWithId : JsonConvertibleWithPropertyBag
{
	public string Id { get; set; }

	protected internal override JObject GetJson()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		JObject val = new JObject();
		val.Add("Id", (JToken)(object)JsonConvertible.CreateStringValueSafely(Id));
		JObject val2 = val;
		foreach (KeyValuePair<string, JToken> item in base.GetJson())
		{
			val2.Add(item.Key, item.Value);
		}
		return val2;
	}
}
