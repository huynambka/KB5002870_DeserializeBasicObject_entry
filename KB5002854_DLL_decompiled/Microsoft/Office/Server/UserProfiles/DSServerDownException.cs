using System;

namespace Microsoft.Office.Server.UserProfiles;

internal class DSServerDownException : Microsoft.Office.Server.UserProfiles.DSException
{
	public DSServerDownException(string msg)
	{
	}

	public DSServerDownException(string msg, Exception e)
	{
	}
}
