using System.Diagnostics;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.JSGrid;

[DebuggerDisplay("RecordKey = {RecordKey}")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class RemoveRecordUpdate : Update
{
	public override UpdateType Type => UpdateType.Delete;

	public RemoveRecordUpdate(object recordKey)
		: base(recordKey)
	{
	}
}
