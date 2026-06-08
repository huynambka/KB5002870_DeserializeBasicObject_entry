using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public abstract class PredicateConditionCommon : Condition
{
	public override ConditionType ConditionType => ConditionType.Predicate;

	public virtual Property Property { get; protected set; }

	public abstract string Name { get; }

	public abstract bool OnEvaluate(PolicyEvaluationContext context);

	public sealed override bool Evaluate(PolicyEvaluationContext context)
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		bool flag = OnEvaluate(context);
		stopwatch.Stop();
		UpdateEvaluationHistory(context, flag, stopwatch.Elapsed);
		return flag;
	}

	public virtual void UpdateEvaluationHistory(PolicyEvaluationContext context, bool isMatch, TimeSpan timeSpent)
	{
		if (context != null && context.ComplianceItemPagedReader == null)
		{
			context.RulesEvaluationHistory.GetCurrentRuleResult(context)?.Predicates.Add(new PredicateEvaluationResult(GetType(), isMatch, GetMatchingResults(context) ?? EmptyCollections<string>.EmptyList, 0, timeSpent, (Property == null) ? string.Empty : Property.Name));
		}
	}

	protected virtual IEnumerable<string> GetMatchingResults(PolicyEvaluationContext context)
	{
		return null;
	}
}
