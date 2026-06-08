using System;
using System.Collections.Generic;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public class LessThanPredicate : PredicateCondition
{
	private static readonly Version minVersion = new Version("1.00.0002.000");

	public override string Name => "lessThan";

	public override Version MinimumVersion
	{
		get
		{
			if (Property.Type == typeof(long))
			{
				return minVersion;
			}
			return base.MinimumVersion;
		}
	}

	public LessThanPredicate(Property property, List<string> entries)
		: base(property, entries)
	{
		if (!Property.IsComparableType)
		{
			throw new CompliancePolicyValidationException($"Type {Property.Type} is not supported by Predicate '{Name}'");
		}
	}

	public LessThanPredicate(ConditionData conditionData, CreationContext creationContext, Loader loader)
		: this(Property.CreateProperty(conditionData, creationContext), conditionData.TextEntries)
	{
	}

	public override bool OnEvaluate(PolicyEvaluationContext context)
	{
		return CompareComparablePropertyAndValue(context) < 0;
	}

	internal static LessThanPredicate Create(ConditionData conditionData, CreationContext creationContext, Loader loader)
	{
		return new LessThanPredicate(conditionData, creationContext, loader);
	}
}
