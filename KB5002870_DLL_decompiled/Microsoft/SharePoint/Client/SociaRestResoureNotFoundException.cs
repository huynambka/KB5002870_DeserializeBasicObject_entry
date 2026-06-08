using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Client;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SociaRestResoureNotFoundException : ClientServiceException
{
	protected SociaRestResoureNotFoundException(SerializationInfo si, StreamingContext context)
	{
	}

	public SociaRestResoureNotFoundException(string message, Exception innerException)
	{
	}

	public SociaRestResoureNotFoundException()
	{
	}

	public SociaRestResoureNotFoundException(string strMessage)
	{
	}
}
