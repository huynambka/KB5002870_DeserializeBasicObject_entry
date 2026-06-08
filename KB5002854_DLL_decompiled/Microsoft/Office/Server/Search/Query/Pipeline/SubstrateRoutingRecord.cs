using Microsoft.Office.Server.Search.Query.Pipeline.RuleEvaluation;
using Microsoft.Office.Server.Search.Query.Rules;

namespace Microsoft.Office.Server.Search.Query.Pipeline;

internal sealed class SubstrateRoutingRecord : QueryRoutingRecord
{
	internal QueryRuleEvaluationRecord QueryRuleEvaluation { get; set; }

	internal QueryTransform SourceQueryTranform { get; set; }

	internal QueryAction _QueryAction { get; set; }

	internal QueryAction QueryAction
	{
		get
		{
			return _QueryAction;
		}
		set
		{
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			_QueryAction = value;
			if (_QueryAction != null)
			{
				base.QueryRule = _QueryAction.Parent;
				base.QueryTranform = ((ChangeQueryAction)_QueryAction).QueryTransform;
			}
		}
	}

	internal string UI_MatchedActionTooltip { get; set; }

	internal SubstrateRoutingRecord(string queryId, QueryType queryType)
		: base(queryId, queryType)
	{
	}
}
