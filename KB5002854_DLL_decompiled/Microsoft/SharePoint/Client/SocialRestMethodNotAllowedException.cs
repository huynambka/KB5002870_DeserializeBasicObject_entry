using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Client;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SocialRestMethodNotAllowedException : ClientServiceException
{
	protected SocialRestMethodNotAllowedException(SerializationInfo si, StreamingContext context)
	{
	}

	public SocialRestMethodNotAllowedException(string message, Exception innerException)
	{
	}

	public SocialRestMethodNotAllowedException()
	{
	}

	public SocialRestMethodNotAllowedException(string strMessage)
	{
	}
}
