using System;

namespace Microsoft.Office.Server.UserProfiles;

internal class DSAccessDeniedException : Microsoft.Office.Server.UserProfiles.DSException
{
	public DSAccessDeniedException(string msg)
	{
	}

	public DSAccessDeniedException(string msg, Exception e)
	{
	}
}
