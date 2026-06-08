using System;
using System.Security.Permissions;
using System.Web;

namespace Microsoft.SharePoint.WebPartPages;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AttributeUsage(AttributeTargets.Property)]
public sealed class RequiresDesignerPermissionAttribute : Attribute
{
	private bool _requiresDesignerPermission;

	public bool RequiresDesignerPermission => _requiresDesignerPermission;

	public RequiresDesignerPermissionAttribute()
	{
		_requiresDesignerPermission = true;
	}

	public RequiresDesignerPermissionAttribute(bool requiresDesignerPermission)
	{
		_requiresDesignerPermission = requiresDesignerPermission;
	}
}
