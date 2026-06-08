using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Client;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SocialRestInternalServerErrorException : ClientServiceException
{
	protected SocialRestInternalServerErrorException(SerializationInfo si, StreamingContext context)
	{
	}

	public SocialRestInternalServerErrorException(string message, Exception innerException)
	{
	}

	public SocialRestInternalServerErrorException()
	{
	}

	public SocialRestInternalServerErrorException(string strMessage)
	{
	}
}
