using System;
using System.Collections.Generic;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public class EqualPredicate : PredicateCondition
{
	private static readonly Version minVersion = new Version("1.00.0002.000");

	public override string Name => "equal";

	public override Version MinimumVersion
	{
		get
		{
			if (Property.IsEnumType || Property.Type == typeof(long) || Property.Type == typeof(bool) || Property.Type == typeof(string) || Property.Type == typeof(Guid))
			{
				return minVersion;
			}
			return base.MinimumVersion;
		}
	}

	public EqualPredicate(Property property, List<string> entries)
		: base(property, entries)
	{
		if (!Property.IsEquatableType)
		{
			throw new CompliancePolicyValidationException($"Type {Property.Type} is not supported by Predicate '{Name}'");
		}
	}

	public EqualPredicate(ConditionData conditionData, CreationContext creationContext, Loader loader)
		: this(Property.CreateProperty(conditionData, creationContext), conditionData.TextEntries)
	{
	}

	public override bool OnEvaluate(PolicyEvaluationContext context)
	{
		return CompareEquatablePropertyAndValue(context);
	}

	internal static EqualPredicate Create(ConditionData conditionData, CreationContext creationContext, Loader loader)
	{
		return new EqualPredicate(conditionData, creationContext, loader);
	}
}
