using System;
using System.Collections.Generic;
using System.Globalization;
using Newtonsoft.Json.Linq;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint.Signals.Model;

internal sealed class SignalAction : JsonConvertibleWithPropertyBag
{
	private const string Iso8601DateTimePatternId = "o";

	public string ActionType { get; set; }

	public DateTime UserTime { get; set; }

	public DateTime Expires { get; set; }

	public SignalAction(string actionType)
	{
		ActionType = actionType;
	}

	protected internal override JObject GetJson()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		JObject val = new JObject();
		val.Add("ActionType", (JToken)(object)JsonConvertible.CreateStringValueSafely(ActionType));
		JObject val2 = val;
		if (UserTime != DateTime.MinValue)
		{
			val2.Add("UserTime", (JToken)(object)JValue.CreateString(UserTime.ToString("o", CultureInfo.InvariantCulture)));
		}
		if (Expires != DateTime.MinValue)
		{
			val2.Add("Expires", (JToken)(object)JValue.CreateString(Expires.ToString("o", CultureInfo.InvariantCulture)));
		}
		foreach (KeyValuePair<string, JToken> item in base.GetJson())
		{
			val2.Add(item.Key, item.Value);
		}
		return val2;
	}
}
