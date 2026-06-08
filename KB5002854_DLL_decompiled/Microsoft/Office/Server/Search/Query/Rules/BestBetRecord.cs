using System;
using Microsoft.Office.Server.Search.Administration;

namespace Microsoft.Office.Server.Search.Query.Rules;

internal class BestBetRecord
{
	public Guid Id { get; set; }

	public Guid OwnerId { get; set; }

	public SearchObjectOwner Owner { get; set; }

	public Uri Url { get; set; }

	public string Title { get; set; }

	public string Description { get; set; }

	public bool IsVisualBestBet { get; set; }

	public bool DeleteIfUnused { get; set; }

	public DateTime LastModified { get; set; }

	public bool IsStoredInSql { get; set; }
}
