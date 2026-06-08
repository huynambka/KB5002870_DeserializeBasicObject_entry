using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Mobile.Controls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x0200255A RID: 9562
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPMobileRecurrenceField : SPMobileBaseFieldControl
	{
		// Token: 0x1700707E RID: 28798
		// (get) Token: 0x06017751 RID: 96081 RVA: 0x008F109F File Offset: 0x008EF29F
		public override bool SPReadOnly
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06017752 RID: 96082 RVA: 0x008F10A2 File Offset: 0x008EF2A2
		protected override Control CreateControlForNew()
		{
			return null;
		}

		// Token: 0x06017753 RID: 96083 RVA: 0x008F10A8 File Offset: 0x008EF2A8
		protected override Control CreateControlForEdit()
		{
			SPRecurrenceEventType recurrenceEventType = SPMobileUtility.GetRecurrenceEventType(this.Item);
			if (recurrenceEventType == SPRecurrenceEventType.Event_Excp_Delete || recurrenceEventType == SPRecurrenceEventType.Event_Recurring || SPMobileUtility.NeedRecurrenceId(this.Item, this.SharePointContext))
			{
				string @string = SPResource.GetString(CultureInfo.CurrentUICulture, "MobileCannotUpdateRecurrentItem", new object[0]);
				throw new SPException(@string);
			}
			return base.CreateControlForEdit();
		}

		// Token: 0x06017754 RID: 96084 RVA: 0x008F1100 File Offset: 0x008EF300
		protected override Label CreateControlAsLabel()
		{
			Label label = null;
			if (this.ItemId >= 0)
			{
				string text = "ID";
				string text2 = this.Field.FieldRenderingControl.PageUri.ToString();
				string text3 = string.Empty;
				if (string.IsNullOrEmpty(this.ListItem.RecurrenceID))
				{
					text3 = Convert.ToString(this.ItemId, CultureInfo.InvariantCulture);
				}
				else
				{
					text3 = this.ListItem.RecurrenceID;
				}
				SPStringCallback spstringCallback = new SPStringCallback();
				this.Web.Request.RenderColumn(text2, this.List.InternalName, this.Field.InternalName, this.Field.FieldRenderingControl.DisplaySize, true, text, text3, null, null, "DisplayMode", "Display", spstringCallback);
				this.LabelControl.Text = spstringCallback.StringResult;
				label = this.LabelControl;
			}
			return label;
		}
	}
}
