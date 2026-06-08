using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x02002611 RID: 9745
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileRecurrenceField : SPMobileBaseFieldControl
	{
		// Token: 0x17007256 RID: 29270
		// (get) Token: 0x06017B92 RID: 97170 RVA: 0x00901733 File Offset: 0x008FF933
		public override bool ReadOnly
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06017B93 RID: 97171 RVA: 0x00901736 File Offset: 0x008FF936
		protected override MobileControl CreateControlForNew()
		{
			return null;
		}

		// Token: 0x06017B94 RID: 97172 RVA: 0x0090173C File Offset: 0x008FF93C
		protected override MobileControl CreateControlForEdit()
		{
			SPRecurrenceEventType recurrenceEventType = SPMobileUtility.GetRecurrenceEventType(this.Item);
			if (recurrenceEventType == SPRecurrenceEventType.Event_Excp_Delete || recurrenceEventType == SPRecurrenceEventType.Event_Recurring || SPMobileUtility.NeedRecurrenceId(this.Item, this.SharePointContext))
			{
				string @string = SPResource.GetString("MobileCannotUpdateRecurrentItem", new object[0]);
				throw new SPException(@string);
			}
			return base.CreateControlForEdit();
		}

		// Token: 0x06017B95 RID: 97173 RVA: 0x00901790 File Offset: 0x008FF990
		protected override MobileControl CreateControlAsLabel()
		{
			MobileControl mobileControl = null;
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
				mobileControl = this.LabelControl;
			}
			return mobileControl;
		}
	}
}
