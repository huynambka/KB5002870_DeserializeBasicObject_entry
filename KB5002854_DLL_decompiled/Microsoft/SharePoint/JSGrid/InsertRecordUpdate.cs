using System.Collections.Generic;
using System.Diagnostics;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.JSGrid;

[DebuggerDisplay("RecordKey = {RecordKey}, AfterRecordKey = {AfterRecordKey}, Outline = {NewOutlineLevel}")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class InsertRecordUpdate : Update
{
	public override UpdateType Type => UpdateType.Insert;

	public int NewOutlineLevel { get; set; }

	public object AfterRecordKey { get; set; }

	public IDictionary<string, object> DefaultValues { get; set; }

	public InsertRecordUpdate(object recordKey, object afterRecordKey, int newOutlineLevel)
		: base(recordKey)
	{
		AfterRecordKey = afterRecordKey;
		NewOutlineLevel = newOutlineLevel;
	}
}
