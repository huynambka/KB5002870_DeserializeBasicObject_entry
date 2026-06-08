using System;

namespace Microsoft.Office.Server.Search.Query.Rules;

internal class QueryRuleOptOutRecord
{
	public Guid QueryRuleId { get; set; }

	public Guid ConsumerId { get; set; }
}
