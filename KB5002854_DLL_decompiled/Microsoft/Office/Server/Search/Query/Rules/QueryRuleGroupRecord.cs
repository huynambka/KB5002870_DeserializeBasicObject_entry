using System;
using Microsoft.Office.Server.Search.Administration;

namespace Microsoft.Office.Server.Search.Query.Rules;

internal class QueryRuleGroupRecord
{
	public Guid Id { get; set; }

	public string Name { get; set; }

	public Guid OwnerId { get; set; }

	public SearchObjectOwner Owner { get; set; }

	public QueryRuleGroupMembersCollection QueryRules { get; set; }

	public DateTime LastModified { get; set; }

	public bool IsStoredInSql { get; set; }

	public DateTime CreationDate { get; set; }
}
