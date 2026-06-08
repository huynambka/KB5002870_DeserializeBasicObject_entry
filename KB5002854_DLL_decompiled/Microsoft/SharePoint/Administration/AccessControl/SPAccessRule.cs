using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.AccessControl;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class SPAccessRule : IAccessRule
{
	public abstract string Name { get; }

	public abstract string Description { get; }

	public abstract SPObjectRights AllowedObjectRights { get; }

	string IAccessRule.Name => Name;

	string IAccessRule.DisplayName => Description;

	IAccessRights IAccessRule.AllowedRights => AllowedObjectRights;

	internal SPAccessRule()
	{
	}
}
