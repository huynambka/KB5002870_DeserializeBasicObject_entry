using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
internal class PersonalSiteProvisionBlockedException : UserProfileException
{
	public PersonalSiteProvisionBlockedException()
	{
	}

	public PersonalSiteProvisionBlockedException(string msg)
	{
	}

	public PersonalSiteProvisionBlockedException(string msg, Exception e)
	{
	}

	protected PersonalSiteProvisionBlockedException(SerializationInfo i, StreamingContext c)
	{
	}
}
