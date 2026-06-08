using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x0200268E RID: 9870
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileEventsSaveNavigation : SPMobileSaveNavigation
	{
		// Token: 0x1700733B RID: 29499
		// (get) Token: 0x06017DCC RID: 97740 RVA: 0x00909204 File Offset: 0x00907404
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

		// Token: 0x06017DCD RID: 97741 RVA: 0x00909230 File Offset: 0x00907430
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

		// Token: 0x1700733C RID: 29500
		// (get) Token: 0x06017DCE RID: 97742 RVA: 0x009093AB File Offset: 0x009075AB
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
