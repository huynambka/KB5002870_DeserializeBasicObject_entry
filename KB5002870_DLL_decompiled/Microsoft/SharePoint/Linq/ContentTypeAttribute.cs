using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Linq;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ContentTypeAttribute : Attribute
{
	public string Id { get; set; }

	public string Name { get; set; }

	public string List { get; set; }
}
