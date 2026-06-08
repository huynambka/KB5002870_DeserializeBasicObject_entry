using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Client;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SocialRestServerObjectNullReferenceException : ClientServiceException
{
	protected SocialRestServerObjectNullReferenceException(SerializationInfo si, StreamingContext context)
	{
	}

	public SocialRestServerObjectNullReferenceException(string message, Exception innerException)
	{
	}

	public SocialRestServerObjectNullReferenceException()
	{
	}

	public SocialRestServerObjectNullReferenceException(string strMessage)
	{
	}
}
