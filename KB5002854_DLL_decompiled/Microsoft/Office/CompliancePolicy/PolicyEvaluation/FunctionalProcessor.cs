using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public abstract class FunctionalProcessor : PropertyBase
{
	internal FunctionalProcessor()
	{
	}

	protected FunctionalProcessor(FunctionalProcessorData processorData, CreationContext creationContext)
		: base(processorData, creationContext)
	{
	}

	public virtual bool Evaluate(PolicyEvaluationContext evaluationContext)
	{
		if (evaluationContext.SessionCache.TryGetBoolValue(base.CacheKey, out var value))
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

	protected virtual void UpdateEvaluationHistory(PolicyEvaluationContext context, bool evaluationResult, TimeSpan timeSpent)
	{
		if (context != null && context.ComplianceItemPagedReader == null)
		{
			context.RulesEvaluationHistory.GetCurrentRuleResult(context)?.Properties.Add(new PropertyEvaluationResult(GetType(), new List<string> { evaluationResult ? "true" : "false" }, timeSpent, base.Id));
		}
	}

	protected abstract bool OnEvaluate(PolicyEvaluationContext evaluationContext);
}
