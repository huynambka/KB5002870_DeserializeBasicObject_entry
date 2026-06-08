using System.ComponentModel;
using System.Security.Permissions;
using Microsoft.SharePoint.Applications.GroupBoard.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Applications.GroupBoard;

[EditorBrowsable(EditorBrowsableState.Never)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public class SPFieldFreeBusy : SPFieldText
{
	public override BaseFieldControl FieldRenderingControl
	{
		get
		{
			BaseFieldControl baseFieldControl = new FreeBusyField();
			baseFieldControl.FieldName = base.InternalName;
			return baseFieldControl;
		}
	}

	public SPFieldFreeBusy(SPFieldCollection fields, string fieldName)
		: base(fields, fieldName)
	{
	}

	public SPFieldFreeBusy(SPFieldCollection fields, string typeName, string displayName)
		: base(fields, typeName, displayName)
	{
	}

	internal SPFieldFreeBusy(SPFieldCollection fields, int index)
		: base(fields, index)
	{
	}
}
