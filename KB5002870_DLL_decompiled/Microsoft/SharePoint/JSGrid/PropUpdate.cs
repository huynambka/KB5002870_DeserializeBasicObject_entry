using System.Diagnostics;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.JSGrid;

[DebuggerDisplay("FieldKey = {FieldKey}, RecordKey = {RecordKey}, Prop = {NewProp}")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class PropUpdate : Update
{
	public override UpdateType Type => UpdateType.Prop;

	public string FieldKey { get; set; }

	public Prop NewProp { get; set; }

	public PropUpdate(object recordKey, string fieldKey, Prop newProp)
		: base(recordKey)
	{
		FieldKey = fieldKey;
		NewProp = newProp;
	}
}
