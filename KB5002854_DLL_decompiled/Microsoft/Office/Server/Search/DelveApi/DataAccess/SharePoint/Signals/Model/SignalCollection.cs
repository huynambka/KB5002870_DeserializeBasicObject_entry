using System.Collections;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint.Signals.Model;

internal sealed class SignalCollection : JsonConvertible, IEnumerable<Signal>, IEnumerable
{
	private readonly IList<Signal> signals = new List<Signal>();

	public int Count => signals.Count;

	public IEnumerator<Signal> GetEnumerator()
	{
		return signals.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public void Add(Signal signal)
	{
		signals.Add(signal);
	}

	public void Add(IEnumerable<Signal> signals)
	{
		foreach (Signal signal in signals)
		{
			Add(signal);
		}
	}

	protected internal override JObject GetJson()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		JArray val = new JArray();
		foreach (Signal signal in signals)
		{
			val.Add((JToken)(object)signal.GetJson());
		}
		JObject json = base.GetJson();
		json.Add("signals", (JToken)(object)val);
		return json;
	}

	public JArray GetInnerJson()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		JArray val = new JArray();
		foreach (Signal signal in signals)
		{
			val.Add((JToken)(object)signal.GetJson());
		}
		return val;
	}
}
