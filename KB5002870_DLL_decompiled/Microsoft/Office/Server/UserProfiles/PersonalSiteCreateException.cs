using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class PersonalSiteCreateException : UserProfileException
{
	public PersonalSiteCreateException()
	{
	}

	public PersonalSiteCreateException(string msg)
	{
	}

	public PersonalSiteCreateException(string msg, Exception e)
	{
	}

	protected PersonalSiteCreateException(SerializationInfo i, StreamingContext c)
	{
	}
}
