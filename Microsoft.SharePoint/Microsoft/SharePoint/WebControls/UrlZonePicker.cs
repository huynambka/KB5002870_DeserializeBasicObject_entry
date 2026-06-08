using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002242 RID: 8770
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class UrlZonePicker : DropDownList
	{
		// Token: 0x17006625 RID: 26149
		// (get) Token: 0x0601580D RID: 88077 RVA: 0x00842B90 File Offset: 0x00840D90
		// (set) Token: 0x0601580E RID: 88078 RVA: 0x00842B98 File Offset: 0x00840D98
		internal SPWebApplication WebApplication
		{
			get
			{
				return this.m_webApplication;
			}
			set
			{
				if (null != value)
				{
					this.m_webApplication = value;
					this.PopulateUrlZones();
				}
			}
		}

		// Token: 0x0601580F RID: 88079 RVA: 0x00842BB0 File Offset: 0x00840DB0
		private void PopulateUrlZones()
		{
			this.Items.Clear();
			this.Items.Add(this.NoneOption);
			foreach (SPAlternateUrl spalternateUrl in this.WebApplication.AlternateUrls)
			{
				if (spalternateUrl != null)
				{
					CultureInfo invariantCulture = CultureInfo.InvariantCulture;
					string @string = SPResource.GetString("UrlZonePickerTextFormat", new object[0]);
					string zoneName = SPAlternateUrl.GetZoneName(spalternateUrl.UrlZone);
					string text = ((spalternateUrl != null) ? spalternateUrl.IncomingUrl : string.Empty);
					string text2 = string.Format(invariantCulture, @string, new object[] { zoneName, text });
					string text3 = Convert.ToString((int)spalternateUrl.UrlZone, invariantCulture);
					this.Items.Add(new ListItem(text2, text3));
				}
			}
		}

		// Token: 0x17006626 RID: 26150
		// (get) Token: 0x06015810 RID: 88080 RVA: 0x00842C9C File Offset: 0x00840E9C
		private ListItem NoneOption
		{
			get
			{
				string @string = SPResource.GetString("DropDownListNoneValue", new object[0]);
				string text = "-1";
				return new ListItem(@string, text);
			}
		}

		// Token: 0x0400DE88 RID: 56968
		private SPWebApplication m_webApplication;
	}
}
