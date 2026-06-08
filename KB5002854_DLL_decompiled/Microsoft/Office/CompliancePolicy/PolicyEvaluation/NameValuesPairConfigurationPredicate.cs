using System;
using System.Collections.Generic;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public class NameValuesPairConfigurationPredicate : PredicateCondition
{
	public override string Name => "NameValuesPairConfiguration";

	public override Version MinimumVersion => new Version("1.00.0001.000");

	public override ConditionType ConditionType => ConditionType.Predicate;

	internal NameValuesPairConfigurationPredicate(Property property, List<string> values)
		: base(property, values)
	{
		if ((Property.Type != typeof(string) && !Property.IsCollectionOfType(typeof(string))) || (base.Value.Type != typeof(string) && !base.Value.IsCollectionOfType(typeof(string))))
		{
			throw new CompliancePolicyValidationException($"Predicate '{Name}' requires string property and value");
		}
	}

	internal NameValuesPairConfigurationPredicate(ConditionData conditionData, CreationContext creationContext, Loader loader)
		: this(Property.CreateProperty(conditionData, creationContext), conditionData.TextEntries)
	{
	}

	public override bool OnEvaluate(PolicyEvaluationContext context)
	{
		throw new CompliancePolicyException("Evaluate method is not supported on NameValuesPairConfigurationPredicate!");
	}

	internal static NameValuesPairConfigurationPredicate Create(ConditionData conditionData, CreationContext creationContext, Loader loader)
	{
		return new NameValuesPairConfigurationPredicate(conditionData, creationContext, loader);
	}
}
