using System;
using System.Collections.Generic;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.NlpBase.RichTypes;

namespace Microsoft.Office.Server.Search.Query.Pipeline;

internal sealed class BestBetRoutingRecord : QueryRoutingRecord
{
	private Guid _SourceId = Guid.Empty;

	internal List<Guid?> QueryRuleIds { get; set; }

	internal ITextualField QueryTextField { get; set; }

	internal override Guid SourceId
	{
		get
		{
			return _SourceId;
		}
		set
		{
			_SourceId = value;
		}
	}

	internal BestBetRoutingRecord(string queryId, QueryType queryType)
		: base(queryId, queryType)
	{
		QueryRuleIds = new List<Guid?>();
	}

	internal override IEnumerable<KeyValuePair<string, object>> AddFieldsToInput(QueryConfiguration queryConfiguration)
	{
		object queryTextField = null;
		if (QueryTextField != null && !((IField)QueryTextField).IsNull())
		{
			queryTextField = ((IField)QueryTextField).Value;
		}
		yield return new KeyValuePair<string, object>("TextualQueryText", queryTextField);
		yield return new KeyValuePair<string, object>("QueryRules", QueryRuleIds);
		base.AddFieldsToInput(queryConfiguration);
	}
}
