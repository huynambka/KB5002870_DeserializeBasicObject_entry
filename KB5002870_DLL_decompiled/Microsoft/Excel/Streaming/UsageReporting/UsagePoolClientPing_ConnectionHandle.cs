using System;

namespace Microsoft.Excel.Streaming.UsageReporting;

internal class UsagePoolClientPing_ConnectionHandle
{
	public Guid ConnectionHandle { get; set; }

	public UsagePoolClientPing_ModelHandle ModelHandle { get; set; }

	public int InactivityCount { get; set; }

	public UsagePoolClientPing_ConnectionHandle(Guid connectionHandle, UsagePoolClientPing_ModelHandle modelHandle)
	{
		ConnectionHandle = connectionHandle;
		ModelHandle = modelHandle;
		InactivityCount = 0;
	}

	public void Clear()
	{
		ModelHandle = null;
	}
}
