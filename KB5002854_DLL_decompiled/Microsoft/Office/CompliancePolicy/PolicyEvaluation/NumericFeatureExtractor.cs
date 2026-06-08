using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public abstract class NumericFeatureExtractor : PropertyBase
{
	internal NumericFeatureExtractor()
	{
	}

	protected NumericFeatureExtractor(NumericFeatureExtractorData numericFeatureData, CreationContext creationContext)
		: base(numericFeatureData, creationContext)
	{
	}

	public virtual long Evaluate(PolicyEvaluationContext evaluationContext)
	{
		if (evaluationContext.SessionCache.TryGetLongValue(base.CacheKey, out var value))
		{
			return value;
		}
		Stopwatch stopwatch = Stopwatch.StartNew();
		value = OnEvaluate(evaluationContext);
		stopwatch.Stop();
		UpdateEvaluationHistory(evaluationContext, value, stopwatch.Elapsed);
		evaluationContext.SessionCache.AddValue(base.CacheKey, value);
		return value;
	}

	protected virtual void UpdateEvaluationHistory(PolicyEvaluationContext context, long evaluationResult, TimeSpan timeSpent)
	{
		if (context != null && context.ComplianceItemPagedReader == null)
		{
			context.RulesEvaluationHistory.GetCurrentRuleResult(context)?.Properties.Add(new PropertyEvaluationResult(GetType(), new List<string> { evaluationResult.ToString() }, timeSpent, base.Id));
		}
	}

	protected abstract long OnEvaluate(PolicyEvaluationContext evaluationContext);
}
