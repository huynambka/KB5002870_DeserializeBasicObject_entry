namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public sealed class IsEmptyPredicate : PredicateConditionCommon
{
	private const string TargetPropertyName = "target";

	private TextTargetProperty textTarget;

	public override string Name => "IsEmpty";

	private IsEmptyPredicate()
	{
	}

	public override void Link(LinkingContext context)
	{
		textTarget.Link(context);
	}

	public override bool OnEvaluate(PolicyEvaluationContext context)
	{
		string text = textTarget.Evaluate(context);
		if (text == null)
		{
			throw new PolicyEvaluationPermanentException($"IsEmpty target property '{textTarget.Name}' cannot be null");
		}
		if (string.IsNullOrWhiteSpace(text))
		{
			return true;
		}
		return false;
	}

	internal static IsEmptyPredicate Create(ConditionData conditionData, CreationContext creationContext, Loader loader)
	{
		string stringProperty = LoaderUtilities.GetStringProperty(conditionData.Properties, "target", conditionData.Name);
		if (string.IsNullOrWhiteSpace(stringProperty))
		{
			throw new CompliancePolicyValidationException("IsEmpty predicate requires a target property.");
		}
		IsEmptyPredicate isEmptyPredicate = new IsEmptyPredicate();
		isEmptyPredicate.textTarget = TextTargetProperty.Create(stringProperty, conditionData.Name);
		return isEmptyPredicate;
	}
}
