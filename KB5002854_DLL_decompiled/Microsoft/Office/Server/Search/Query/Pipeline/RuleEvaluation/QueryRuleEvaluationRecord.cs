using System.Collections.Generic;
using Microsoft.Office.Server.Search.Query.Rules;

namespace Microsoft.Office.Server.Search.Query.Pipeline.RuleEvaluation;

internal sealed class QueryRuleEvaluationRecord
{
	private QueryRuleEvaluationType requiredEvaluations;

	private QueryRuleEvaluationType completedEvaluations;

	private bool failed;

	private List<QueryConditionEvaluationRecord> matchedQueryConditions;

	private List<ContextCondition> matchedContextConditions;

	public QueryRule QueryRule { get; private set; }

	public bool Completed
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			if (requiredEvaluations != completedEvaluations)
			{
				return failed;
			}
			return true;
		}
	}

	public bool Triggered
	{
		get
		{
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			if (!failed)
			{
				return requiredEvaluations == completedEvaluations;
			}
			return false;
		}
	}

	public bool NeedContextConditionEvaluation
	{
		get
		{
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Invalid comparison between Unknown and I4
			if (!failed && (requiredEvaluations & 1) != 0)
			{
				return (completedEvaluations & 1) == 0;
			}
			return false;
		}
	}

	public bool NeedQueryConditionEvaluation
	{
		get
		{
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Invalid comparison between Unknown and I4
			if (!failed && (requiredEvaluations & 2) != 0)
			{
				return (completedEvaluations & 2) == 0;
			}
			return false;
		}
	}

	public IEnumerable<QueryConditionEvaluationRecord> MatchedQueryConditions => matchedQueryConditions;

	public IEnumerable<ContextCondition> MatchedContextConditions => matchedContextConditions;

	public QueryRuleEvaluationRecord(QueryRule queryRule)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		QueryRule = queryRule;
		if (((OrderedCollectionBase<QueryCondition>)(object)QueryRule.QueryConditions).Count > 0)
		{
			requiredEvaluations = (QueryRuleEvaluationType)(requiredEvaluations | 2);
		}
		if (((OrderedCollectionBase<ContextCondition>)(object)QueryRule.ContextConditions).Count > 0)
		{
			requiredEvaluations = (QueryRuleEvaluationType)(requiredEvaluations | 1);
		}
	}

	public void CompleteContextConditionEvaluation(bool fail, List<ContextCondition> matched)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		if (!failed)
		{
			failed = fail;
		}
		completedEvaluations = (QueryRuleEvaluationType)(completedEvaluations | 1);
		matchedContextConditions = matched;
	}

	public void CompleteQueryConditionEvaluation(bool fail, List<QueryConditionEvaluationRecord> matched)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		if (!failed)
		{
			failed = fail;
		}
		completedEvaluations = (QueryRuleEvaluationType)(completedEvaluations | 2);
		matchedQueryConditions = matched;
	}

	public void ExcludeEvaluation()
	{
		failed = true;
	}
}
