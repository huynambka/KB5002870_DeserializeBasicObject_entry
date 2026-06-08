using System;
using System.Security.Permissions;
using System.Web;

namespace Microsoft.SharePoint.WebPartPages;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
public sealed class SupportsAttributeMarkupAttribute : Attribute
{
	private bool _supportsAttributeMarkup;

	public bool SupportsAttributeMarkup => _supportsAttributeMarkup;

	public SupportsAttributeMarkupAttribute(bool supportsAttributeMarkup)
	{
		_supportsAttributeMarkup = supportsAttributeMarkup;
	}

	public SupportsAttributeMarkupAttribute()
	{
		_supportsAttributeMarkup = true;
	}
}
