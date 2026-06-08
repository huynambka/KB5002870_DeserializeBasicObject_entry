using System;

namespace Microsoft.Office.Server.Search.Analytics;

internal sealed class SearchAnalyticsDocument
{
	public string FromUrl;

	public long Id;

	public byte[] Payload;

	public short Pid;

	public Guid TenantId;

	public bool Deleted;

	public int? IndexedChecksum;

	public DateTime TimeStamp = DateTime.MinValue;
}
