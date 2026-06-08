using System;
using System.Drawing;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Publishing.Fields;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[ToolboxBitmap(typeof(Calendar))]
public sealed class PublishingScheduleFieldControl : BaseFieldControl
{
	private PublishingScheduleControl scheduleControl;

	public override object Value
	{
		get
		{
			((Control)(object)this).EnsureChildControls();
			return scheduleControl.Value;
		}
		set
		{
			((Control)(object)this).EnsureChildControls();
			scheduleControl.Value = (DateTime)value;
		}
	}

	internal PublishingScheduleControl PublishingScheduleControl
	{
		get
		{
			((Control)(object)this).EnsureChildControls();
			return scheduleControl;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		if (((FieldMetadata)this).Field != null)
		{
			((BaseFieldControl)this).CreateChildControls();
			scheduleControl = new PublishingScheduleControl();
			if (((FieldMetadata)this).Field is PublishingScheduleEndDateField)
			{
				scheduleControl.UseAsEndDate = true;
			}
			((Control)(object)this).Controls.Add((Control)(object)scheduleControl);
		}
	}

	protected override void RenderFieldForDisplay(HtmlTextWriter output)
	{
		bool flag = true;
		if (((BaseFieldControl)this).ItemFieldValue != null)
		{
			DateTime dateTime = (DateTime)((BaseFieldControl)this).ItemFieldValue;
			if (dateTime == ScheduledItem.ImmediateDate)
			{
				output.WriteEncodedText(Resources.GetString("DeployStatusNowTime"));
				flag = false;
			}
			else if (dateTime == ScheduledItem.NeverEndDate)
			{
				output.WriteEncodedText(Resources.GetString("DeployStatusNeverTime"));
				flag = false;
			}
		}
		if (flag)
		{
			((BaseFieldControl)this).RenderFieldForDisplay(output);
		}
	}
}
