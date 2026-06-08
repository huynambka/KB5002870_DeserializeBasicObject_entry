using System;

namespace Microsoft.Office.Server.Search.Query.Rules;

internal class QueryRuleGroupMembershipRecord
{
	public Guid GroupId { get; set; }

	public Guid QueryRuleId { get; set; }

	public byte Order { get; set; }

	public GroupProcessingDirective ProcessingDirective { get; set; }

	public Guid OwnerId { get; set; }
}
