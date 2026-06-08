using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Client;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SociaRestUserNotFoundException : ClientServiceException
{
	protected SociaRestUserNotFoundException(SerializationInfo si, StreamingContext context)
	{
	}

	public SociaRestUserNotFoundException(string message, Exception innerException)
	{
	}

	public SociaRestUserNotFoundException()
	{
	}

	public SociaRestUserNotFoundException(string strMessage)
	{
	}
}
