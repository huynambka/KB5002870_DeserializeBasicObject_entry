using Newtonsoft.Json.Linq;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint.Signals.Model;

internal sealed class Signal : JsonConvertible
{
	public string Source { get; set; }

	public SignalActor SignalActor { get; set; }

	public SignalAction SignalAction { get; set; }

	public SignalItem SignalItem { get; set; }

	protected internal override JObject GetJson()
	{
		JObject json = base.GetJson();
		if (SignalActor != null)
		{
			json.Add("Actor", (JToken)(object)SignalActor.GetJson());
		}
		if (SignalAction != null)
		{
			json.Add("Action", (JToken)(object)SignalAction.GetJson());
		}
		if (SignalItem != null)
		{
			json.Add("Item", (JToken)(object)SignalItem.GetJson());
		}
		json.Add("Source", (JToken)(object)JsonConvertible.CreateStringValueSafely(Source));
		return json;
	}
}
