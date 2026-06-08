using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class PrivacyItemDataException : PrivacyItemException
{
	public PrivacyItemDataException()
	{
	}

	public PrivacyItemDataException(string msg)
	{
	}

	public PrivacyItemDataException(string msg, Exception e)
	{
	}

	protected PrivacyItemDataException(SerializationInfo info, StreamingContext context)
	{
	}
}
