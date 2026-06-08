using System;
using System.Security.Permissions;
using System.Web;

namespace Microsoft.SharePoint.WebPartPages;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AttributeUsage(AttributeTargets.Property)]
public sealed class FriendlyNameAttribute : Attribute
{
	private string propertyName;

	public string FriendlyName => propertyName;

	public FriendlyNameAttribute(string name)
	{
		propertyName = name;
	}
}
