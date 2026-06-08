using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class PersonalSiteExistsException : UserProfileException
{
	public PersonalSiteExistsException()
	{
	}

	public PersonalSiteExistsException(string msg)
	{
	}

	public PersonalSiteExistsException(string msg, Exception e)
	{
	}

	protected PersonalSiteExistsException(SerializationInfo i, StreamingContext c)
	{
	}
}
