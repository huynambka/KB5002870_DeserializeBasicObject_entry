using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200005C RID: 92
	internal class HelpPanelUsage : SPSimpleUsageEvent
	{
		// Token: 0x06000381 RID: 897 RVA: 0x00077D50 File Offset: 0x00075F50
		public HelpPanelUsage(string pEventName, string pSearchTerm, string pSelectedTitle, string pSelectedUrl, string pProductVersion, string pSiteTemplate, string pPageName, string pLanguage, string pUserRole, string pWebparts, string pListTemplateName, string pSubscriptions)
		{
			this.EventName = pEventName;
			this.SearchTerm = pSearchTerm;
			this.SelectedTitle = pSelectedTitle;
			this.SelectedUrl = pSelectedUrl;
			this.ProductVersion = pProductVersion;
			this.SiteTemplate = pSiteTemplate;
			this.PageName = pPageName;
			this.Language = pLanguage;
			this.UserRole = pUserRole;
			this.Webparts = pWebparts;
			this.ListTemplateName = pListTemplateName;
			this.Subscriptions = pSubscriptions;
		}

		// Token: 0x06000382 RID: 898 RVA: 0x00077DC0 File Offset: 0x00075FC0
		internal HelpPanelUsage()
		{
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x06000383 RID: 899 RVA: 0x00077DC8 File Offset: 0x00075FC8
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "EventName", this.EventName },
					{ "SearchTerm", this.SearchTerm },
					{ "SelectedTitle", this.SelectedTitle },
					{ "SelectedUrl", this.SelectedUrl },
					{ "ProductVersion", this.ProductVersion },
					{ "SiteTemplate", this.SiteTemplate },
					{ "PageName", this.PageName },
					{ "Language", this.Language },
					{ "UserRole", this.UserRole },
					{ "Webparts", this.Webparts },
					{ "ListTemplateName", this.ListTemplateName },
					{ "Subscriptions", this.Subscriptions }
				};
			}
		}

		// Token: 0x06000384 RID: 900 RVA: 0x00077EA8 File Offset: 0x000760A8
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("HelpPanelUsage", this.PropertyDictionary);
		}

		// Token: 0x06000385 RID: 901 RVA: 0x00077EBC File Offset: 0x000760BC
		public static void WriteLog(string pEventName, string pSearchTerm, string pSelectedTitle, string pSelectedUrl, string pProductVersion, string pSiteTemplate, string pPageName, string pLanguage, string pUserRole, string pWebparts, string pListTemplateName, string pSubscriptions)
		{
			SPSimpleUsageEventLog.WriteLog("HelpPanelUsage", new Dictionary<string, object>
			{
				{ "EventName", pEventName },
				{ "SearchTerm", pSearchTerm },
				{ "SelectedTitle", pSelectedTitle },
				{ "SelectedUrl", pSelectedUrl },
				{ "ProductVersion", pProductVersion },
				{ "SiteTemplate", pSiteTemplate },
				{ "PageName", pPageName },
				{ "Language", pLanguage },
				{ "UserRole", pUserRole },
				{ "Webparts", pWebparts },
				{ "ListTemplateName", pListTemplateName },
				{ "Subscriptions", pSubscriptions }
			});
		}

		// Token: 0x040001BF RID: 447
		internal string EventName;

		// Token: 0x040001C0 RID: 448
		internal string SearchTerm;

		// Token: 0x040001C1 RID: 449
		internal string SelectedTitle;

		// Token: 0x040001C2 RID: 450
		internal string SelectedUrl;

		// Token: 0x040001C3 RID: 451
		internal string ProductVersion;

		// Token: 0x040001C4 RID: 452
		internal string SiteTemplate;

		// Token: 0x040001C5 RID: 453
		internal string PageName;

		// Token: 0x040001C6 RID: 454
		internal string Language;

		// Token: 0x040001C7 RID: 455
		internal string UserRole;

		// Token: 0x040001C8 RID: 456
		internal string Webparts;

		// Token: 0x040001C9 RID: 457
		internal string ListTemplateName;

		// Token: 0x040001CA RID: 458
		internal string Subscriptions;
	}
}
