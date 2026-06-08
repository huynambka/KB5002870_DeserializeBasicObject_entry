using System;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public class QueryPredicate : Condition
{
	public virtual string Name => "queryMatch";

	public override ConditionType ConditionType => ConditionType.DynamicQuery;

	public Condition SubCondition { get; set; }

	public QueryPredicate(Condition subcondition)
	{
		SubCondition = subcondition;
	}

	public QueryPredicate(ConditionData conditionData, CreationContext creationContext, Loader loader)
	{
		if (conditionData.SubConditionsData.Count != 1)
		{
			throw new ArgumentNullException("conditionData should only contain one SubCondition.");
		}
		SubCondition = loader.CreateCondition(conditionData.SubConditionsData[0], creationContext);
	}

	public override bool Evaluate(PolicyEvaluationContext context)
	{
		return true;
	}

	public override void GetSupplementalData(SupplementalData data)
	{
		SubCondition.GetSupplementalData(data);
	}

	public virtual string BuildQuery()
	{
		return string.Empty;
	}

	internal static QueryPredicate Create(ConditionData conditionData, CreationContext creationContext, Loader loader)
	{
		return new QueryPredicate(conditionData, creationContext, loader);
	}
}
