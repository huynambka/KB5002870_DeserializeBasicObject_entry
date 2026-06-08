using System;

namespace Microsoft.Office.Server.Search.Analytics.SignalStore;

internal class SignalStoreFilterArguments
{
	public Guid? TenantId { get; set; }

	public string FromNodeExternalId { get; set; }

	public string ToNodeExternalId { get; set; }

	public string EdgeType { get; set; }

	public string Source { get; set; }

	public DateTime? InsertionTimeFrom { get; set; }

	public DateTime? InsertionTimeTo { get; set; }

	public DateTime? ExternalTimeFrom { get; set; }

	public DateTime? ExternalTimeTo { get; set; }

	public DateTime? ExpiresFrom { get; set; }

	public DateTime? ExpiresTo { get; set; }
}
