using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[Serializable]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPAlertUpdateException : Exception
{
	public SPAlertUpdateException()
	{
	}

	public SPAlertUpdateException(string strMessage)
		: base(strMessage)
	{
	}

	public SPAlertUpdateException(string strMessage, Exception innerEx)
		: base(strMessage, innerEx)
	{
	}

	private SPAlertUpdateException(SerializationInfo si, StreamingContext sc)
		: base(si, sc)
	{
	}
}
