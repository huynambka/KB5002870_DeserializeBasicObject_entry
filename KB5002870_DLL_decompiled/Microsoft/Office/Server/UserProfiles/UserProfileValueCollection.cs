using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class UserProfileValueCollection : ProfileValueCollectionBase
{
	protected override void CheckUpdatePermissions()
	{
	}

	internal UserProfileValueCollection(UserProfile profile, UserProfileManager mgr, string propertyName, object[] propertyValue, bool bPlaceHolder)
	{
	}
}
