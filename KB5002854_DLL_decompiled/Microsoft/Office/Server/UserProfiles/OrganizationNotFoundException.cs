using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[Obsolete("This class is no longer supported.")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public class OrganizationNotFoundException : UserProfileException
{
	public OrganizationNotFoundException()
	{
	}

	public OrganizationNotFoundException(string msg)
	{
	}

	public OrganizationNotFoundException(string msg, Exception e)
	{
	}

	protected OrganizationNotFoundException(SerializationInfo info, StreamingContext context)
	{
	}
}
