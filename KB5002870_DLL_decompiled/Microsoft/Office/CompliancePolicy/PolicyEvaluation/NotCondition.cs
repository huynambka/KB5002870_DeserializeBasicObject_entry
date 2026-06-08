using System;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public sealed class NotCondition : Condition
{
	private Condition subCondition;

	public override ConditionType ConditionType => ConditionType.Not;

	public Condition SubCondition => subCondition;

	public override Version MinimumVersion => subCondition.MinimumVersion;

	public NotCondition(Condition subCondition)
	{
		this.subCondition = subCondition;
	}

	public override void Link(LinkingContext context)
	{
		subCondition.Link(context);
	}

	public override bool Evaluate(PolicyEvaluationContext context)
	{
		return !subCondition.Evaluate(context);
	}

	public override void GetSupplementalData(SupplementalData data)
	{
		SubCondition.GetSupplementalData(data);
	}

	internal static NotCondition Create(ConditionData conditionData, CreationContext creationContext, Loader loader)
	{
		if (conditionData.SubConditionsData.Count != 1)
		{
			throw new CompliancePolicyValidationException("A single sub condition is required.");
		}
		Condition condition = loader.CreateCondition(conditionData.SubConditionsData[0], creationContext);
		return new NotCondition(condition);
	}
}
