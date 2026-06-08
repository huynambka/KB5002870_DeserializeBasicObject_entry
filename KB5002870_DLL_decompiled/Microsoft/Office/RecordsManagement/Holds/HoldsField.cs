using System.Security.Permissions;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.RecordsManagement.Holds;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class HoldsField : SPField
{
	public override BaseFieldControl FieldRenderingControl
	{
		get
		{
			BaseFieldControl val = (BaseFieldControl)(object)new HoldsFieldControl();
			((FieldMetadata)val).FieldName = ((SPField)this).InternalName;
			return val;
		}
	}

	public HoldsField(SPFieldCollection fields, string fieldName)
		: base(fields, fieldName)
	{
	}

	public HoldsField(SPFieldCollection fields, string typeName, string displayName)
		: base(fields, typeName, displayName)
	{
	}
}
