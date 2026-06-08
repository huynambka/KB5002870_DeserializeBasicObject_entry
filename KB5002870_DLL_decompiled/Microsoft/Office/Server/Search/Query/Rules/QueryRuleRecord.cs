using System;
using Microsoft.Office.Server.Search.Administration;

namespace Microsoft.Office.Server.Search.Query.Rules;

internal class QueryRuleRecord
{
	public Guid Id { get; set; }

	public string DisplayName { get; set; }

	public Guid OwnerId { get; set; }

	public SearchObjectOwner Owner { get; set; }

	public bool IsSystem { get; set; }

	public DateTime? StartDate { get; set; }

	public DateTime? EndDate { get; set; }

	public DateTime? ReviewDate { get; set; }

	public string Contact { get; set; }

	public DateTime LastModified { get; set; }

	public bool IsActive { get; set; }

	public bool IsStoredInSql { get; set; }

	public bool IsBestBetOnly { get; set; }

	public DateTime CreationDate { get; set; }
}
