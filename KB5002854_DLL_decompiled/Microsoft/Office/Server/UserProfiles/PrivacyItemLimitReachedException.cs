using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class PrivacyItemLimitReachedException : PrivacyItemException
{
	public PrivacyItemLimitReachedException()
	{
	}

	public PrivacyItemLimitReachedException(string msg)
	{
	}

	public PrivacyItemLimitReachedException(string msg, Exception e)
	{
	}

	protected PrivacyItemLimitReachedException(SerializationInfo info, StreamingContext context)
	{
	}
}
