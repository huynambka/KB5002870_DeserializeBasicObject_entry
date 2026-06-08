using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class PrivacyItemFieldNotEditableException : PrivacyItemException
{
	public PrivacyItemFieldNotEditableException()
	{
	}

	public PrivacyItemFieldNotEditableException(string msg)
	{
	}

	public PrivacyItemFieldNotEditableException(string msg, Exception e)
	{
	}

	protected PrivacyItemFieldNotEditableException(SerializationInfo info, StreamingContext context)
	{
	}
}
