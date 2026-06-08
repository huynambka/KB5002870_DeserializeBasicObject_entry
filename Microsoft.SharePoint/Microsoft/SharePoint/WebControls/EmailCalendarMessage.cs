using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020022D7 RID: 8919
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class EmailCalendarMessage : FormComponent
	{
		// Token: 0x17006828 RID: 26664
		// (get) Token: 0x06015DF5 RID: 89589 RVA: 0x00860AAC File Offset: 0x0085ECAC
		public override bool Visible
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return !base.ItemContext.InSavePostBack && (base.ControlMode == SPControlMode.Edit && base.List.BaseTemplate == SPListTemplateType.Events && base.List.Fields.Contains(SPBuiltInFieldId.EmailSender) && !string.IsNullOrEmpty(SPUtility.EmailSender(base.Item as SPListItem)));
			}
		}

		// Token: 0x17006829 RID: 26665
		// (get) Token: 0x06015DF6 RID: 89590 RVA: 0x00860B11 File Offset: 0x0085ED11
		public override bool ComponentRequiresPostback
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06015DF7 RID: 89591 RVA: 0x00860B14 File Offset: 0x0085ED14
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
			if (this.Visible)
			{
				output.Write(SPHttpUtility.HtmlEncode(SPResource.GetString("CalendarEditNoAttendeeUpdates", new object[0])));
			}
		}
	}
}
