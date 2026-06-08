using System.Collections.Generic;
using System.Linq;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public class ExistsPredicate : PredicateCondition
{
	public override string Name => "exists";

	public ExistsPredicate(Property property, List<string> entries)
		: base(property, entries)
	{
	}

	public ExistsPredicate(ConditionData conditionData, CreationContext creationContext, Loader loader)
		: this(Property.CreateProperty(conditionData, creationContext), conditionData.TextEntries)
	{
	}

	public override bool OnEvaluate(PolicyEvaluationContext context)
	{
		object obj = Property.GetValue(context);
		if (obj == null)
		{
			return false;
		}
		if (obj is IEnumerable<string> source)
		{
			return source.Any();
		}
		return true;
	}

	internal static ExistsPredicate Create(ConditionData conditionData, CreationContext creationContext, Loader loader)
	{
		return new ExistsPredicate(conditionData, creationContext, loader);
	}

	protected override Value BuildValue(List<string> entries)
	{
		if (entries.Count != 0)
		{
			throw new CompliancePolicyValidationException($"Predicate '{Name}' does not support values");
		}
		return null;
	}
}
