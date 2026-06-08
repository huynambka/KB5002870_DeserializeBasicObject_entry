using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[Obsolete("This class is no longer supported.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class OrganizationProfileChangeQuery : ProfileBaseChangeQuery
{
	public bool OrganizationMembership
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public OrganizationProfileChangeQuery()
	{
	}

	public OrganizationProfileChangeQuery(bool AllChangeObjectTypes, bool AllChangeTypes)
	{
	}
}
