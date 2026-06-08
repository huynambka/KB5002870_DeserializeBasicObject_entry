using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class PersonalSiteUpgradeExistsException : PersonalSiteExistsException
{
	public PersonalSiteUpgradeExistsException()
	{
	}

	public PersonalSiteUpgradeExistsException(string msg)
	{
	}

	public PersonalSiteUpgradeExistsException(string msg, Exception e)
	{
	}

	protected PersonalSiteUpgradeExistsException(SerializationInfo i, StreamingContext c)
	{
	}
}
