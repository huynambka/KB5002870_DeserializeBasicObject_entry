using System;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public class ContainsClassificationPredicate : PredicateCondition
{
	internal const string PredicateName = "containsClassification";

	private static readonly Version minVersion = new Version("1.00.0005.000");

	public Guid LabelId { get; private set; }

	public string LabelName { get; private set; }

	public override Version MinimumVersion => minVersion;

	public override string Name => "containsClassification";

	public ContainsClassificationPredicate(Guid labelId, string labelName)
		: this("containsClassification", null, new List<List<KeyValuePair<string, string>>>
		{
			new List<KeyValuePair<string, string>>
			{
				new KeyValuePair<string, string>("label", labelId.ToString()),
				new KeyValuePair<string, string>("labelname", labelName)
			}
		})
	{
	}

	public ContainsClassificationPredicate(ConditionData conditionData, CreationContext creationContext)
		: base(Property.CreateProperty(conditionData, creationContext), conditionData.KeyValueEntries)
	{
	}

	internal ContainsClassificationPredicate(string name, Property property, List<List<KeyValuePair<string, string>>> entries)
		: base(new Property("Item.ClassificationDiscovered", typeof(List<List<KeyValuePair<string, string>>>)), entries)
	{
		if (entries != null)
		{
			IEnumerable<KeyValuePair<string, string>> collection = entries.SelectMany((List<KeyValuePair<string, string>> x) => x);
			KeyValuePair<string, string>? keyValuePair = collection.GetKeyValuePair("label");
			KeyValuePair<string, string>? keyValuePair2 = collection.GetKeyValuePair("labelName");
			LabelId = (keyValuePair.HasValue ? Guid.Parse(keyValuePair.Value.Value) : Guid.Empty);
			LabelName = (keyValuePair2.HasValue ? keyValuePair2.Value.Value : string.Empty);
		}
	}

	public override bool OnEvaluate(PolicyEvaluationContext context)
	{
		return true;
	}
}
