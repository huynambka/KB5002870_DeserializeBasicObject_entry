using System;
using System.Collections.Generic;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

[Serializable]
public class LabelAction
{
	private static readonly Dictionary<Tuple<string, string>, LabelActionType> WellKnownLabelActionTypeMappings = new Dictionary<Tuple<string, string>, LabelActionType>
	{
		{
			new Tuple<string, string>("retention", null),
			LabelActionType.Retention
		},
		{
			new Tuple<string, string>("dlp", null),
			LabelActionType.DLP
		},
		{
			new Tuple<string, string>("encrypt", null),
			LabelActionType.Encrypt
		},
		{
			new Tuple<string, string>("applycontentmarking", "header"),
			LabelActionType.ApplyContentMarkingHeader
		},
		{
			new Tuple<string, string>("applycontentmarking", "footer"),
			LabelActionType.ApplyContentMarkingFooter
		},
		{
			new Tuple<string, string>("watermark", null),
			LabelActionType.Watermark
		},
		{
			new Tuple<string, string>("applylabeltosubject", null),
			LabelActionType.AppendLabelToSubject
		},
		{
			new Tuple<string, string>("accessmembership", null),
			LabelActionType.AccessMembership
		},
		{
			new Tuple<string, string>("sitelabel", null),
			LabelActionType.SiteLabel
		}
	};

	public string Type { get; set; }

	public string SubType { get; set; }

	public IList<KeyValuePair<string, string>> Settings { get; set; }

	public static string ToJson(LabelAction labelAction)
	{
		ArgumentValidator.ThrowIfNull("labelAction", labelAction);
		return JsonConvert.SerializeObject((object)JObject.FromObject((object)new
		{
			Type = labelAction.Type,
			SubType = labelAction.SubType,
			Settings = ((labelAction.Settings == null) ? null : labelAction.Settings)
		}));
	}

	public static LabelAction FromJson(string json)
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Expected O, but got Unknown
		LabelAction labelAction = null;
		if (!string.IsNullOrWhiteSpace(json))
		{
			JObject val = JObject.Parse(json);
			LabelAction labelAction2 = new LabelAction();
			labelAction2.Type = (string)val["Type"];
			labelAction2.SubType = (string)val["SubType"];
			labelAction = labelAction2;
			if (val["Settings"] != null)
			{
				JArray val2 = (JArray)val["Settings"];
				if (val2 != null && ((JContainer)val2).Count > 0)
				{
					labelAction.Settings = new List<KeyValuePair<string, string>>();
					foreach (JToken item in val2)
					{
						labelAction.Settings.Add(new KeyValuePair<string, string>((string)item[(object)"Key"], (string)item[(object)"Value"]));
					}
				}
			}
		}
		return labelAction;
	}

	public static LabelActionType GetLabelActionType(LabelAction action)
	{
		LabelActionType value = LabelActionType.None;
		WellKnownLabelActionTypeMappings.TryGetValue(new Tuple<string, string>(string.IsNullOrWhiteSpace(action.Type) ? string.Empty : action.Type.ToLower(), string.IsNullOrWhiteSpace(action.SubType) ? null : action.SubType.ToLower()), out value);
		return value;
	}

	public override string ToString()
	{
		return ToJson(this);
	}
}
