using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public interface IProfileEventInterface
{
	bool PreProfileDeleted(UserProfile profile);

	[Obsolete("use PreProfileDeleted(UserProfile profile) instead.")]
	bool PreProfileDeleted(ServerContext context, UserProfile profile);
}
