using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Linq;

[AttributeUsage(AttributeTargets.Field, AllowMultiple = false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ChoiceAttribute : DataAttribute
{
	public string Value { get; set; }
}
