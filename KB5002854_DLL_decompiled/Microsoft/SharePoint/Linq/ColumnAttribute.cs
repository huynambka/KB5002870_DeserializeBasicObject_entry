using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Linq;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ColumnAttribute : DataAttribute
{
	public bool Required { get; set; }

	public string FieldType { get; set; }

	public bool IsLookupId { get; set; }

	public bool IsLookupValue { get; set; }

	public bool IsCalculated { get; set; }
}
