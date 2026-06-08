using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Client;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SocialRestInvalidClientQueryException : ClientServiceException
{
	protected SocialRestInvalidClientQueryException(SerializationInfo si, StreamingContext context)
	{
	}

	public SocialRestInvalidClientQueryException(string message, Exception innerException)
	{
	}

	public SocialRestInvalidClientQueryException()
	{
	}

	public SocialRestInvalidClientQueryException(string strMessage)
	{
	}
}
