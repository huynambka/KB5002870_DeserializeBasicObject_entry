using System;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class WSSUserSyncException : Exception
{
	public WSSUserSyncException(string message)
		: base(message)
	{
	}
}
