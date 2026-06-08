using System.Diagnostics;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.JSGrid;

[DebuggerDisplay("RecordKey = {RecordKey}, Delta = {LevelDelta}")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class OutlineLevelUpdate : Update
{
	public override UpdateType Type => UpdateType.Level;

	public int LevelDelta { get; set; }

	public OutlineLevelUpdate(object recordKey, int levelDelta)
		: base(recordKey)
	{
		LevelDelta = levelDelta;
	}
}
