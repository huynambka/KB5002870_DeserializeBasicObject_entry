using System;

namespace Microsoft.Office.Server.UserProfiles;

internal class DSDomainNotFoundException : Microsoft.Office.Server.UserProfiles.DSException
{
	public DSDomainNotFoundException(string msg)
	{
	}

	public DSDomainNotFoundException(string msg, Exception e)
	{
	}
}
