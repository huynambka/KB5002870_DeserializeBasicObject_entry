using System;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public class RulesEvaluationHistory
{
	public IList<RuleEvaluationResult> History { get; private set; }

	public TimeSpan TimeSpent => History.Aggregate(default(TimeSpan), (TimeSpan current, RuleEvaluationResult result) => current + result.TimeSpent);

	internal RulesEvaluationHistory()
	{
		History = new List<RuleEvaluationResult>(0);
	}

	public void AddRuleEvaluationResult(PolicyEvaluationContext context)
	{
		if (context != null && context.CurrentRule != null)
		{
			RuleEvaluationResult ruleEvaluationResult = new RuleEvaluationResult(context.CurrentRule.ImmutableId);
			if (context.ComplianceItemPagedReader != null)
			{
				ruleEvaluationResult.Predicates.Add(new PredicateEvaluationResult
				{
					IsMatch = true
				});
			}
			History.Add(ruleEvaluationResult);
		}
	}

	public void RemoveRuleEvaluationResult(PolicyEvaluationContext context)
	{
		if (context != null && context.CurrentRule != null)
		{
			RuleEvaluationResult ruleEvaluationResult = History.FirstOrDefault((RuleEvaluationResult h) => h.RuleId == context.CurrentRule.ImmutableId);
			if (ruleEvaluationResult != null)
			{
				History.Remove(ruleEvaluationResult);
			}
		}
	}

	public PredicateEvaluationResult AddPredicateEvaluationResult(PolicyEvaluationContext context)
	{
		if (context != null && context.CurrentRule != null && context.ComplianceItemPagedReader == null)
		{
			RuleEvaluationResult ruleEvaluationResult = History.FirstOrDefault((RuleEvaluationResult h) => h.RuleId == context.CurrentRule.ImmutableId);
			if (ruleEvaluationResult != null)
			{
				PredicateEvaluationResult predicateEvaluationResult = new PredicateEvaluationResult();
				ruleEvaluationResult.Predicates.Add(predicateEvaluationResult);
				return predicateEvaluationResult;
			}
		}
		return null;
	}

	public RuleEvaluationResult GetCurrentRuleResult(PolicyEvaluationContext context)
	{
		RuleEvaluationResult result = null;
		if (context != null && context.CurrentRule != null)
		{
			result = History.FirstOrDefault((RuleEvaluationResult h) => h.RuleId == context.CurrentRule.ImmutableId);
		}
		return result;
	}
}
