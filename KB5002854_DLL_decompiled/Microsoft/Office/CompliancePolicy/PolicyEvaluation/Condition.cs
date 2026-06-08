using System;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public abstract class Condition
{
	private static readonly TrueCondition trueCondition = new TrueCondition();

	private static readonly FalseCondition falseCondition = new FalseCondition();

	private ConditionEvaluationMode evaluationMode = ConditionEvaluationMode.Optimized;

	public static TrueCondition True => trueCondition;

	public static FalseCondition False => falseCondition;

	public ConditionEvaluationMode EvaluationMode
	{
		get
		{
			return evaluationMode;
		}
		set
		{
			evaluationMode = value;
		}
	}

	public abstract ConditionType ConditionType { get; }

	public virtual Version MinimumVersion => PolicyRule.BaseVersion;

	public virtual void Link(LinkingContext context)
	{
	}

	public abstract bool Evaluate(PolicyEvaluationContext context);

	public virtual void GetSupplementalData(SupplementalData data)
	{
	}
}
