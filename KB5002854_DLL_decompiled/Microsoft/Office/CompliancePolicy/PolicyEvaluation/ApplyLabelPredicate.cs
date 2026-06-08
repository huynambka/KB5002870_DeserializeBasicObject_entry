using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

[Serializable]
public class ApplyLabelPredicate : PredicateCondition
{
	private static readonly Version requiredMinVersion = new Version("1.01.0000.000");

	public static Version RequiredMinVersion => requiredMinVersion;

	public override Version MinimumVersion => RequiredMinVersion;

	public override string Name => "apply";

	public IList<KeyValuePair<Property, Value>> PropertyBag { get; set; }

	public IList<KeyValuePair<string, string>> ApplySettings { get; set; }

	public ApplyLabelPredicate(string key, string value)
		: base(new Property(key, typeof(string)), new List<string> { value })
	{
	}

	public static string ToJson(ApplyLabelPredicate applyLabelPredicate)
	{
		ArgumentValidator.ThrowIfNull("applyLabelPredicate", applyLabelPredicate);
		return JsonConvert.SerializeObject((object)JObject.FromObject((object)new
		{
			Key = applyLabelPredicate.Property.Name,
			Value = applyLabelPredicate.Value.ParsedValue.ToString(),
			Properties = ((applyLabelPredicate.PropertyBag == null) ? null : applyLabelPredicate.PropertyBag.Select((KeyValuePair<Property, Value> x) => new
			{
				Name = x.Key.Name,
				Value = x.Value.ParsedValue,
				Type = x.Key.Type.ToString()
			}).ToArray()),
			Settings = ((applyLabelPredicate.ApplySettings == null) ? null : applyLabelPredicate.ApplySettings)
		}));
	}

	public static ApplyLabelPredicate FromJson(string json)
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		ApplyLabelPredicate applyLabelPredicate = null;
		if (!string.IsNullOrWhiteSpace(json))
		{
			JObject val = JObject.Parse(json);
			applyLabelPredicate = new ApplyLabelPredicate((string)val.GetValue("Key", StringComparison.OrdinalIgnoreCase), (string)val.GetValue("Value", StringComparison.OrdinalIgnoreCase));
			JToken obj = val.GetValue("Properties", StringComparison.OrdinalIgnoreCase);
			JArray val2 = (JArray)(object)((obj is JArray) ? obj : null);
			if (val2 != null && ((JContainer)val2).Count > 0)
			{
				applyLabelPredicate.PropertyBag = new List<KeyValuePair<Property, Value>>();
				foreach (JObject item in ((JToken)val2).Children<JObject>())
				{
					applyLabelPredicate.PropertyBag.Add(new KeyValuePair<Property, Value>(new Property((string)item.GetValue("Name", StringComparison.OrdinalIgnoreCase), Type.GetType((string)item.GetValue("Type", StringComparison.OrdinalIgnoreCase))), new Value((string)item.GetValue("Value", StringComparison.OrdinalIgnoreCase))));
				}
			}
			JToken obj2 = val.GetValue("Settings", StringComparison.OrdinalIgnoreCase);
			JArray val3 = (JArray)(object)((obj2 is JArray) ? obj2 : null);
			if (val3 != null && ((JContainer)val3).Count > 0)
			{
				applyLabelPredicate.ApplySettings = new List<KeyValuePair<string, string>>();
				foreach (JObject item2 in ((JToken)val3).Children<JObject>())
				{
					applyLabelPredicate.ApplySettings.Add(new KeyValuePair<string, string>((string)item2.GetValue("Key", StringComparison.OrdinalIgnoreCase), (string)item2.GetValue("Value", StringComparison.OrdinalIgnoreCase)));
				}
			}
		}
		return applyLabelPredicate;
	}

	public override bool OnEvaluate(PolicyEvaluationContext context)
	{
		return true;
	}

	public override string ToString()
	{
		return ToJson(this);
	}
}
