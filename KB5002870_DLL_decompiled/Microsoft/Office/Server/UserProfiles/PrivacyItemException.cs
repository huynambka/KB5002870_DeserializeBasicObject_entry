using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class PrivacyItemException : Exception
{
	public PrivacyItemException()
	{
	}

	public PrivacyItemException(string msg)
	{
	}

	public PrivacyItemException(string msg, Exception e)
	{
	}

	protected PrivacyItemException(SerializationInfo info, StreamingContext context)
	{
	}
}
