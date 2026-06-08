using System.ComponentModel;
using System.Security.Permissions;
using Microsoft.SharePoint.Applications.GroupBoard.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Applications.GroupBoard;

[EditorBrowsable(EditorBrowsableState.Never)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public class SPFieldOverbook : SPFieldText
{
	public override BaseFieldControl FieldRenderingControl
	{
		get
		{
			BaseFieldControl baseFieldControl = new OverbookField();
			baseFieldControl.FieldName = base.InternalName;
			return baseFieldControl;
		}
	}

	public SPFieldOverbook(SPFieldCollection fields, string fieldName)
		: base(fields, fieldName)
	{
	}

	public SPFieldOverbook(SPFieldCollection fields, string typeName, string displayName)
		: base(fields, typeName, displayName)
	{
	}

	internal SPFieldOverbook(SPFieldCollection fields, int index)
		: base(fields, index)
	{
	}
}
