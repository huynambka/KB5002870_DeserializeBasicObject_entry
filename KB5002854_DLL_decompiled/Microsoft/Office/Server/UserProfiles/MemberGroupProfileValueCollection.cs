using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public sealed class MemberGroupProfileValueCollection : ProfileValueCollectionBase
{
	internal MemberGroupProfileValueCollection(MemberGroup profile, string propertyName)
	{
	}

	protected override void CheckUpdatePermissions()
	{
	}
}
