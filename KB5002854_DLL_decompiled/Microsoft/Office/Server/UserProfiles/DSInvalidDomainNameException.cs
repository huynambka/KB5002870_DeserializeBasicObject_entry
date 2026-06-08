using System;

namespace Microsoft.Office.Server.UserProfiles;

internal class DSInvalidDomainNameException : Microsoft.Office.Server.UserProfiles.DSException
{
	public DSInvalidDomainNameException(string msg)
	{
	}

	public DSInvalidDomainNameException(string msg, Exception e)
	{
	}
}
