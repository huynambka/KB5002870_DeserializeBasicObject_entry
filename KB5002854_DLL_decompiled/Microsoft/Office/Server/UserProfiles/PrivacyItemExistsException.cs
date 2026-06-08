using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class PrivacyItemExistsException : PrivacyItemException
{
	public PrivacyItemExistsException()
	{
	}

	public PrivacyItemExistsException(string msg)
	{
	}

	public PrivacyItemExistsException(string msg, Exception e)
	{
	}

	protected PrivacyItemExistsException(SerializationInfo info, StreamingContext context)
	{
	}
}
