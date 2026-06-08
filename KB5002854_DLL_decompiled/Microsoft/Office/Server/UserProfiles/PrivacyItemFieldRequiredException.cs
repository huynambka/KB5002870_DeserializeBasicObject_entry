using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class PrivacyItemFieldRequiredException : PrivacyItemException
{
	public PrivacyItemFieldRequiredException()
	{
	}

	public PrivacyItemFieldRequiredException(string msg)
	{
	}

	public PrivacyItemFieldRequiredException(string msg, Exception e)
	{
	}

	protected PrivacyItemFieldRequiredException(SerializationInfo info, StreamingContext context)
	{
	}
}
