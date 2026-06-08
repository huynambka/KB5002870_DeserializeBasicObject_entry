using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class EmailCalendarMessage : FormComponent
{
	public override bool Visible
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (base.ItemContext.InSavePostBack)
			{
				return false;
			}
			if (base.ControlMode == SPControlMode.Edit && base.List.BaseTemplate == SPListTemplateType.Events && base.List.Fields.Contains(SPBuiltInFieldId.EmailSender) && !string.IsNullOrEmpty(SPUtility.EmailSender(base.Item as SPListItem)))
			{
				return true;
			}
			return false;
		}
	}

	public override bool ComponentRequiresPostback => false;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter output)
	{
		if (Visible)
		{
			output.Write(SPHttpUtility.HtmlEncode(SPResource.GetString("CalendarEditNoAttendeeUpdates")));
		}
	}
}
