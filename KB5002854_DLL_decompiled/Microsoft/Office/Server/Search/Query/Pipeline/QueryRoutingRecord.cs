using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Search.Administration.Query;
using Microsoft.Office.Server.Search.Query.Rules;

namespace Microsoft.Office.Server.Search.Query.Pipeline;

internal class QueryRoutingRecord
{
	internal enum QueryType
	{
		ResultBlock,
		Substrate,
		BestBet,
		FillIn,
		PersonalFavorite,
		AcronymDefinition,
		Evaluation
	}

	internal string QueryId { get; private set; }

	internal QueryType Type { get; private set; }

	internal QueryProperties Properties { get; set; }

	internal QueryRule QueryRule { get; set; }

	internal QueryTransform QueryTranform { get; set; }

	internal virtual Guid SourceId
	{
		get
		{
			if (Properties != null && Properties.ContainsKey("SourceId"))
			{
				return (Guid)Properties["SourceId"];
			}
			return Guid.Empty;
		}
		set
		{
			if (Properties != null)
			{
				Properties["SourceId"] = value;
			}
		}
	}

	internal QueryRoutingRecord(string queryId, QueryType queryType)
	{
		QueryId = queryId;
		Type = queryType;
	}

	internal virtual IEnumerable<KeyValuePair<string, object>> AddFieldsToInput(QueryConfiguration queryConfiguration)
	{
		ISource source = queryConfiguration.GetSource(SourceId);
		if (source != null)
		{
			yield return new KeyValuePair<string, object>("urlTemplate", (source != null) ? source.ConnectionUrlTemplate : null);
		}
	}
}
