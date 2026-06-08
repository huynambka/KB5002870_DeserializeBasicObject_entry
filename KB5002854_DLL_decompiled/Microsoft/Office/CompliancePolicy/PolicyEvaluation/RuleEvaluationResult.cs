using System;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public class RuleEvaluationResult
{
	public bool IsMatch { get; set; }

	public Guid RuleId { get; set; }

	public IList<PredicateEvaluationResult> Predicates { get; set; }

	public IList<ActionExecutionResult> Actions { get; set; }

	public IList<PropertyEvaluationResult> Properties { get; set; }

	public TimeSpan TimeSpent
	{
		get
		{
			TimeSpan timeSpan = Predicates.Aggregate(default(TimeSpan), (TimeSpan current, PredicateEvaluationResult predicate) => current + predicate.TimeSpent);
			timeSpan += Actions.Aggregate(timeSpan, (TimeSpan current, ActionExecutionResult action) => current + action.TimeSpent);
			return timeSpan + Properties.Aggregate(timeSpan, (TimeSpan current, PropertyEvaluationResult property) => current + property.TimeSpent);
		}
	}

	public RuleEvaluationResult()
	{
		Predicates = new List<PredicateEvaluationResult>(0);
		Actions = new List<ActionExecutionResult>(0);
		Properties = new List<PropertyEvaluationResult>(0);
	}

	public RuleEvaluationResult(Guid ruleId)
		: this()
	{
		RuleId = ruleId;
	}
}
