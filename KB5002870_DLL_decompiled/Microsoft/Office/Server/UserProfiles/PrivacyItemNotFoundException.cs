using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class PrivacyItemNotFoundException : PrivacyItemException
{
	public PrivacyItemNotFoundException()
	{
	}

	public PrivacyItemNotFoundException(string msg)
	{
	}

	public PrivacyItemNotFoundException(string msg, Exception e)
	{
	}

	protected PrivacyItemNotFoundException(SerializationInfo info, StreamingContext context)
	{
	}
}
