using System.Security.Permissions;
using Microsoft.SharePoint.Publishing.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Fields;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class PublishingScheduleStartDateField : PublishingScheduleFieldBase
{
	public override BaseFieldControl FieldRenderingControl
	{
		get
		{
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			PublishingScheduleFieldControl publishingScheduleFieldControl = new PublishingScheduleFieldControl();
			((FieldMetadata)publishingScheduleFieldControl).FieldName = ((SPField)this).InternalName;
			if ((int)SPContext.Current.FormContext.FormMode != 0)
			{
				publishingScheduleFieldControl.PublishingScheduleControl.UseAsEndDate = false;
			}
			return (BaseFieldControl)(object)publishingScheduleFieldControl;
		}
	}

	public PublishingScheduleStartDateField(SPFieldCollection fields, string fieldName)
		: base(fields, fieldName)
	{
	}

	public PublishingScheduleStartDateField(SPFieldCollection fields, string typeName, string displayName)
		: base(fields, typeName, displayName)
	{
	}
}
