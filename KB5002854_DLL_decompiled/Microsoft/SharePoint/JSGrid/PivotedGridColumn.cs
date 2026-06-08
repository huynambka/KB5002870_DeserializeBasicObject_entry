using System.Collections.Generic;
using System.Diagnostics;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.JSGrid;

[DebuggerDisplay("ColumnKey = {ColumnKey}, Name = {Name}")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class PivotedGridColumn : BaseGridColumn
{
	public override IEnumerable<string> FieldKeys { get; set; }
}
