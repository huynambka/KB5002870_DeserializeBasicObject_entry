using Microsoft.Office.Server.Search.Query.Pipeline.RuleEvaluation;
using Microsoft.Office.Server.Search.Query.Rules;

namespace Microsoft.Office.Server.Search.Query.Pipeline;

internal sealed class ResultBlockRoutingRecord : QueryRoutingRecord
{
	internal string ResultTitle { get; set; }

	internal string ResultTitleUrl { get; set; }

	internal string GroupTemplateId { get; set; }

	internal string ItemTemplateId { get; set; }

	internal QueryRuleEvaluationRecord QueryRuleEvaluation { get; set; }

	internal bool IsHighConfidenceQuery { get; set; }

	internal bool AlwaysShow { get; set; }

	internal int ResultBlockOrder { get; set; }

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
				base.QueryTranform = ((CreateResultBlockAction)_QueryAction).QueryTransform;
			}
		}
	}

	internal ResultBlockRoutingRecord(string queryId, QueryType queryType)
		: base(queryId, queryType)
	{
	}
}
