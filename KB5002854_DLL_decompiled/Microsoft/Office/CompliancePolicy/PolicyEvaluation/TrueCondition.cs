namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public sealed class TrueCondition : Condition
{
	public override ConditionType ConditionType => ConditionType.True;

	public override bool Evaluate(PolicyEvaluationContext context)
	{
		return true;
	}

	internal static TrueCondition Create(ConditionData conditionData, CreationContext creationContext, Loader loader)
	{
		return Condition.True;
	}
}
