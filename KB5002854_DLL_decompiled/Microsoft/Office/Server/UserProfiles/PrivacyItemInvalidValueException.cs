using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class PrivacyItemInvalidValueException : PrivacyItemException
{
	public PrivacyItemInvalidValueException()
	{
	}

	public PrivacyItemInvalidValueException(string msg)
	{
	}

	public PrivacyItemInvalidValueException(string msg, Exception e)
	{
	}

	protected PrivacyItemInvalidValueException(SerializationInfo info, StreamingContext context)
	{
	}
}
