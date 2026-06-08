using System;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.Excel.Streaming.UsageReporting;

internal class UsagePoolClientPing_ModelHandle
{
	public Guid ModelHandle { get; set; }

	public UsagePoolClientPing Connection { get; set; }

	public int InactivityCount { get; set; }

	public List<UsagePoolClientPing_ConnectionHandle> ConnectionHandles { get; set; }

	public UsagePoolClientPing_ModelHandle(Guid modelHandle, UsagePoolClientPing connection)
	{
		ModelHandle = modelHandle;
		Connection = connection;
		InactivityCount = 0;
		ConnectionHandles = new List<UsagePoolClientPing_ConnectionHandle>();
	}

	public void Clear(out List<Guid> connectionHandles)
	{
		Connection = null;
		connectionHandles = ConnectionHandles.Select((UsagePoolClientPing_ConnectionHandle ch) => ch.ConnectionHandle).ToList();
		foreach (UsagePoolClientPing_ConnectionHandle connectionHandle in ConnectionHandles)
		{
			connectionHandle.Clear();
		}
		ConnectionHandles.Clear();
	}
}
