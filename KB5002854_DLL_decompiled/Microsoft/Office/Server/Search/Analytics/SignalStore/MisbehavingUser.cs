using System;

namespace Microsoft.Office.Server.Search.Analytics.SignalStore;

internal class MisbehavingUser
{
	public Guid TenantId { get; private set; }

	public string FromExternalNodeId { get; private set; }

	public int LastWindowSignalCount { get; private set; }

	public long LastWindowSignalSize { get; private set; }

	public MisbehavingUser(Guid tenantId, string fromExternalNodeId, int lastWindowSignalCount, long lastWindowSignalSize)
	{
		TenantId = tenantId;
		FromExternalNodeId = fromExternalNodeId;
		LastWindowSignalCount = lastWindowSignalCount;
		LastWindowSignalSize = lastWindowSignalSize;
	}
}
