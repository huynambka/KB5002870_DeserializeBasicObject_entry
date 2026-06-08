using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[Obsolete("This class is no longer supported.")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public sealed class OrganizationProfileValueCollection : ProfileValueCollectionBase
{
	internal OrganizationProfileValueCollection(OrganizationProfile profile, string propertyName)
	{
	}

	protected override void CheckUpdatePermissions()
	{
	}
}
