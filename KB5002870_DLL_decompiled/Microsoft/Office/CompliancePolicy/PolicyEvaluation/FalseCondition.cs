namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public sealed class FalseCondition : Condition
{
	public override ConditionType ConditionType => ConditionType.False;

	public override bool Evaluate(PolicyEvaluationContext context)
	{
		return false;
	}

	internal static FalseCondition Create(ConditionData conditionData, CreationContext creationContext, Loader loader)
	{
		return Condition.False;
	}
}
