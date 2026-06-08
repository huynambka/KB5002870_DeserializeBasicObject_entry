using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public class SPFieldAllDayEvent : SPFieldBoolean
{
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public override BaseFieldControl FieldRenderingControl
	{
		get
		{
			BaseFieldControl baseFieldControl = new AllDayEventField();
			baseFieldControl.FieldName = base.InternalName;
			return baseFieldControl;
		}
	}

	public SPFieldAllDayEvent(SPFieldCollection fields, string fieldName)
		: base(fields, fieldName)
	{
	}

	public SPFieldAllDayEvent(SPFieldCollection fields, string typeName, string displayName)
		: base(fields, typeName, displayName)
	{
	}

	internal SPFieldAllDayEvent(SPFieldCollection fields, int index)
		: base(fields, index)
	{
	}
}
