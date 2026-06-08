using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public abstract class TextFeatureExtractor : PropertyBase
{
	internal TextFeatureExtractor()
	{
	}

	protected TextFeatureExtractor(TextFeatureExtractorData textFeatureData, CreationContext creationContext)
		: base(textFeatureData, creationContext)
	{
	}

	public virtual string Evaluate(PolicyEvaluationContext evaluationContext)
	{
		if (evaluationContext.SessionCache.TryGetStringValue(base.CacheKey, out var value))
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

	protected virtual void UpdateEvaluationHistory(PolicyEvaluationContext context, string evaluationResult, TimeSpan timeSpent)
	{
		if (context != null && context.ComplianceItemPagedReader == null)
		{
			RuleEvaluationResult currentRuleResult = context.RulesEvaluationHistory.GetCurrentRuleResult(context);
			if (currentRuleResult != null)
			{
				string item = ((evaluationResult == null) ? "<null>" : evaluationResult.Length.ToString());
				currentRuleResult.Properties.Add(new PropertyEvaluationResult(GetType(), new List<string> { item }, timeSpent, base.Id));
			}
		}
	}

	protected abstract string OnEvaluate(PolicyEvaluationContext evaluationContext);
}
