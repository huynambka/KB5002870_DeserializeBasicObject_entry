using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Client;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SocialRestUnauthorizedException : ClientServiceException
{
	protected SocialRestUnauthorizedException(SerializationInfo si, StreamingContext context)
	{
	}

	public SocialRestUnauthorizedException(string message, Exception innerException)
	{
	}

	public SocialRestUnauthorizedException()
	{
	}

	public SocialRestUnauthorizedException(string strMessage)
	{
	}
}
