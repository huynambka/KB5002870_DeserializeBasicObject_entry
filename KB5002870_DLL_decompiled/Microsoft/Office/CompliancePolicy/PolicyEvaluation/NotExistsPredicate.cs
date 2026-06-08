using System.Collections.Generic;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public class NotExistsPredicate : ExistsPredicate
{
	public override string Name => "notExists";

	public NotExistsPredicate(Property property, List<string> entries)
		: base(property, entries)
	{
	}

	public NotExistsPredicate(ConditionData conditionData, CreationContext creationContext, Loader loader)
		: this(Property.CreateProperty(conditionData, creationContext), conditionData.TextEntries)
	{
	}

	public override bool OnEvaluate(PolicyEvaluationContext context)
	{
		return !base.OnEvaluate(context);
	}

	internal new static NotExistsPredicate Create(ConditionData conditionData, CreationContext creationContext, Loader loader)
	{
		return new NotExistsPredicate(conditionData, creationContext, loader);
	}
}
