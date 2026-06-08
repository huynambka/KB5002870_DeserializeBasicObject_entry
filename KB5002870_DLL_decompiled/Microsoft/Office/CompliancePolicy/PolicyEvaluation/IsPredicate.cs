using System;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public class IsPredicate : PredicateCondition
{
	private static readonly Version minVersion = new Version("1.00.0002.000");

	public override string Name => "is";

	public override Version MinimumVersion
	{
		get
		{
			if (Property.Type == typeof(string) || Property.IsCollectionOfType(typeof(string)) || Property.Type == typeof(Guid))
			{
				return base.MinimumVersion;
			}
			return minVersion;
		}
	}

	public object WorkloadContext { get; set; }

	public IsPredicate(Property property, List<string> entries)
		: base(property, entries)
	{
		if (!entries.Any())
		{
			throw new ArgumentException("entries can not be empty");
		}
		if (!Property.IsEquatableType && !Property.IsEquatableCollectionType)
		{
			throw new CompliancePolicyValidationException($"Property type {Property.Type} is not supported by Predicate '{Name}'");
		}
	}

	public IsPredicate(ConditionData conditionData, CreationContext creationContext, Loader loader)
		: this(Property.CreateProperty(conditionData, creationContext), conditionData.TextEntries)
	{
	}

	public override bool OnEvaluate(PolicyEvaluationContext context)
	{
		if (Property.IsEquatableTo(base.Value))
		{
			object obj = Property.GetValue(context);
			object obj2 = base.Value.GetValue(context);
			if (obj == null && obj2 == null)
			{
				return true;
			}
			if (obj == null || obj2 == null)
			{
				return false;
			}
			if (!Argument.IsTypeEquatable(obj2.GetType()) && !Argument.IsTypeEquatableCollection(obj2.GetType()))
			{
				throw new CompliancePolicyValidationException($"Rule '{context.CurrentRule.Name}' contains an invalid property '{Property.Name}'");
			}
			if (obj.GetType() == typeof(string) || Argument.IsTypeCollectionOfType(obj.GetType(), typeof(string)))
			{
				return PolicyUtils.CompareStringValues(obj, obj2, CaseInsensitiveStringComparer.Instance);
			}
			if (obj.GetType() == typeof(Guid) || Argument.IsTypeCollectionOfType(obj.GetType(), typeof(Guid)))
			{
				return PolicyUtils.CompareGuidValues(obj, obj2);
			}
			return PolicyUtils.CompareValues(obj, obj2);
		}
		throw new CompliancePolicyValidationException($"Rule '{context.CurrentRule.Name}' is in inconsitent state due to unknown property '{Property.Name}'");
	}

	internal virtual List<string> ConvertToWorkloadComparableValues(List<string> conditionValues)
	{
		return conditionValues;
	}

	internal static IsPredicate Create(ConditionData conditionData, CreationContext creationContext, Loader loader)
	{
		return new IsPredicate(conditionData, creationContext, loader);
	}
}
