using System;
using System.Collections;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002395 RID: 9109
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SiteAdministrationSelector : ContextSelector<SPSiteAdministration>
	{
		// Token: 0x06016521 RID: 91425 RVA: 0x0088AB80 File Offset: 0x00888D80
		public SiteAdministrationSelector()
		{
			base.DialogHeight = uint.Parse(SPResource.GetString("SiteSelectorHeight", new object[0]), NumberFormatInfo.InvariantInfo);
			base.DialogWidth = uint.Parse(SPResource.GetString("SiteSelectorWidth", new object[0]), NumberFormatInfo.InvariantInfo);
		}

		// Token: 0x17006AA8 RID: 27304
		// (get) Token: 0x06016522 RID: 91426 RVA: 0x0088ABD3 File Offset: 0x00888DD3
		internal virtual SPSiteCollection.CollectionType SiteCollectionType
		{
			get
			{
				return SPSiteCollection.CollectionType.NonRedirected;
			}
		}

		// Token: 0x17006AA9 RID: 27305
		// (get) Token: 0x06016523 RID: 91427 RVA: 0x0088ABD6 File Offset: 0x00888DD6
		// (set) Token: 0x06016524 RID: 91428 RVA: 0x0088ABDE File Offset: 0x00888DDE
		internal bool UseContentDatabaseOnly
		{
			get
			{
				return this.m_UseContentDatabaseOnly;
			}
			set
			{
				this.m_UseContentDatabaseOnly = value;
			}
		}

		// Token: 0x17006AAA RID: 27306
		// (get) Token: 0x06016525 RID: 91429 RVA: 0x0088ABE7 File Offset: 0x00888DE7
		// (set) Token: 0x06016526 RID: 91430 RVA: 0x0088ABEF File Offset: 0x00888DEF
		internal SPContentDatabase ContentDatabase
		{
			get
			{
				return this.m_ContentDatabase;
			}
			set
			{
				this.m_ContentDatabase = value;
			}
		}

		// Token: 0x17006AAB RID: 27307
		// (get) Token: 0x06016527 RID: 91431 RVA: 0x0088ABF8 File Offset: 0x00888DF8
		protected override string NavigateUrl
		{
			get
			{
				string text = SPUtilityInternal.AppendQueryStringParameterToUrl("/_admin/SelectSite.aspx", "Mode", this.SiteCollectionType.ToString());
				if (this.UseContentDatabaseOnly)
				{
					text = SPUtilityInternal.AppendQueryStringParameterToUrl(text, "UseContentDatabase", "1");
				}
				if (this.AllowAdministrationWebApplication)
				{
					return text;
				}
				return SPUtilityInternal.AppendQueryStringParameterToUrl(text, "AllowAdministrationWebApplication", "false");
			}
		}

		// Token: 0x17006AAC RID: 27308
		// (get) Token: 0x06016528 RID: 91432 RVA: 0x0088AC58 File Offset: 0x00888E58
		protected override string TypeName
		{
			get
			{
				return SPResource.GetString("SiteTypeName", new object[0]);
			}
		}

		// Token: 0x17006AAD RID: 27309
		// (get) Token: 0x06016529 RID: 91433 RVA: 0x0088AC6A File Offset: 0x00888E6A
		// (set) Token: 0x0601652A RID: 91434 RVA: 0x0088AC95 File Offset: 0x00888E95
		public bool AllowAdministrationWebApplication
		{
			get
			{
				return this.ViewState["AllowAdministrationWebApplication"] == null || (bool)this.ViewState["AllowAdministrationWebApplication"];
			}
			set
			{
				this.ViewState["AllowAdministrationWebApplication"] = value;
			}
		}

		// Token: 0x0601652B RID: 91435 RVA: 0x0088ACB0 File Offset: 0x00888EB0
		protected override SPSiteAdministration GetItem()
		{
			try
			{
				if (!string.IsNullOrEmpty(base.CurrentId))
				{
					Guid guid = new Guid(base.CurrentId);
					SPSiteCache.ClearLookupIdCacheEntry(guid);
					SPSiteAdministration spsiteAdministration;
					if (!this.UseContentDatabaseOnly)
					{
						spsiteAdministration = new SPSiteAdministration(guid);
					}
					else
					{
						spsiteAdministration = new SPSiteAdministration(this.ContentDatabase, SPUnattachedDatabaseUtility.LookupServerRelativeUrlContentDatabase(this.ContentDatabase, guid));
						this.ContentDatabase.SetUnattachedDatabase(true);
					}
					if (spsiteAdministration.Exists)
					{
						if (!this.AllowAdministrationWebApplication)
						{
							SPWebApplication webApplication = spsiteAdministration.WebApplication;
							if (webApplication is SPAdministrationWebApplication && !this.UseContentDatabaseOnly)
							{
								return null;
							}
						}
						return spsiteAdministration;
					}
				}
			}
			catch
			{
			}
			return null;
		}

		// Token: 0x17006AAE RID: 27310
		// (get) Token: 0x0601652C RID: 91436 RVA: 0x0088AD5C File Offset: 0x00888F5C
		public override string CurrentName
		{
			get
			{
				if (base.CurrentItem != null)
				{
					return base.CurrentItem.Url;
				}
				return string.Empty;
			}
		}

		// Token: 0x17006AAF RID: 27311
		// (get) Token: 0x0601652D RID: 91437 RVA: 0x0088AD77 File Offset: 0x00888F77
		protected override string Key
		{
			get
			{
				return "SiteId";
			}
		}

		// Token: 0x0601652E RID: 91438 RVA: 0x0088AD80 File Offset: 0x00888F80
		protected override string DefaultSelectionId()
		{
			if (this.UseContentDatabaseOnly)
			{
				if (this.ContentDatabase != null)
				{
					using (IEnumerator enumerator = this.ContentDatabase.Sites.GetEnumerator())
					{
						if (enumerator.MoveNext())
						{
							SPSite spsite = (SPSite)enumerator.Current;
							return spsite.ID.ToString();
						}
					}
				}
				return null;
			}
			SPWebService contentService = SPWebService.ContentService;
			if (contentService != null)
			{
				foreach (SPWebApplication spwebApplication in contentService.WebApplications)
				{
					using (IEnumerator enumerator3 = spwebApplication.Sites.GetEnumerator())
					{
						if (enumerator3.MoveNext())
						{
							SPSite spsite2 = (SPSite)enumerator3.Current;
							return spsite2.ID.ToString();
						}
					}
				}
			}
			return null;
		}

		// Token: 0x0400E40D RID: 58381
		private bool m_UseContentDatabaseOnly;

		// Token: 0x0400E40E RID: 58382
		private SPContentDatabase m_ContentDatabase;
	}
}
