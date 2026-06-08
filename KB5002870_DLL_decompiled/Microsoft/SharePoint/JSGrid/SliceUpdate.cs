using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.JSGrid;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SliceUpdate
{
	public IEnumerable<GridField> GridFields { get; set; }

	public IEnumerable<PivotedGridColumn> PivotedColumns { get; set; }

	public IEnumerable<GridColumn> GridColumns { get; set; }

	public Func<string, string> GetAfterColumnKey { get; set; }

	public IDictionary<object, IDictionary<string, object>> NewValues { get; set; }
}
