using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Linq;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class CustomMappingAttribute : Attribute
{
	public string[] Columns { get; set; }
}
