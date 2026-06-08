using System;
using Microsoft.Office.Server.Search.Administration;

namespace Microsoft.Office.Server.Search.Query.Rules;

internal class UserSegmentRecord
{
	public Guid Id { get; set; }

	public Guid OwnerId { get; set; }

	public SearchObjectOwner Owner { get; set; }

	public string DisplayName { get; set; }

	public string Description { get; set; }

	public bool DeleteIfUnused { get; set; }

	public DateTime LastModified { get; set; }

	public bool IsStoredInSql { get; set; }
}
