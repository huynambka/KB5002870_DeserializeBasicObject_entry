using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Linq;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class DerivedEntityClassAttribute : Attribute
{
	public Type Type { get; set; }
}
