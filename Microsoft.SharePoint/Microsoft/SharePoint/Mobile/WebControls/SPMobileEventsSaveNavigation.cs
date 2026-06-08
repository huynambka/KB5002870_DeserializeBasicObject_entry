using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x020025C4 RID: 9668
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileEventsSaveNavigation : SPMobileSaveNavigation
	{
		// Token: 0x1700712F RID: 28975
		// (get) Token: 0x06017953 RID: 96595 RVA: 0x008F9797 File Offset: 0x008F7997
		private SPTimeZone TimeZone
		{
			get
			{
				if (this.Web != null && this.Web.RegionalSettings != null)
				{
					return this.Web.RegionalSettings.TimeZone;
				}
				return null;
			}
		}

		// Token: 0x06017954 RID: 96596 RVA: 0x008F97C0 File Offset: 0x008F79C0
		public override bool TrySaveItem()
		{
			if (this.PageType == PAGETYPE.PAGE_DISPLAYFORM)
			{
				return false;
			}
			string text = "fAllDayEvent";
			bool booleanFieldValue = SPMobileUtility.GetBooleanFieldValue(this.Item, text);
			string text2 = "EventDate";
			string text3 = "EndDate";
			bool flag = SPMobileUtility.IsValidField(this.Item, text2);
			bool flag2 = SPMobileUtility.IsValidField(this.Item, text3);
			if (booleanFieldValue && flag && flag2)
			{
				object obj = this.ListItem[text2];
				object obj2 = this.ListItem[text3];
				if (obj is DateTime && obj2 is DateTime)
				{
					DateTime date = ((DateTime)obj).Date;
					DateTime dateTime = new DateTime(((DateTime)obj2).Year, ((DateTime)obj2).Month, ((DateTime)obj2).Day, 23, 59, 0, new GregorianCalendar());
					this.ListItem[text2] = this.TimeZone.UTCToLocalTime(date);
					this.ListItem[text3] = this.TimeZone.UTCToLocalTime(dateTime);
				}
			}
			if (this.List.ContentTypesEnabled && this.List.ContentTypes.Count > 0)
			{
				this.ListItem["ContentTypeId"] = this.List.ContentTypes[0].Id;
			}
			return base.TrySaveItem();
		}

		// Token: 0x17007130 RID: 28976
		// (get) Token: 0x06017955 RID: 96597 RVA: 0x008F993B File Offset: 0x008F7B3B
		protected override bool DisplayNavigation
		{
			get
			{
				if (base.DisplayNavigation)
				{
					return !SPMobileUtility.NeedRecurrenceId(this.Item, this.SharePointContext);
				}
				return base.DisplayNavigation;
			}
		}
	}
}
