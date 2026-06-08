using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Xml.XPath;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.SiteHealth
{
	// Token: 0x02003098 RID: 12440
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPSiteHealthMissingGalleriesRule : SPSiteHealthRepairableRule
	{
		// Token: 0x0601E1D5 RID: 123349 RVA: 0x00A6910C File Offset: 0x00A6730C
		public SPSiteHealthMissingGalleriesRule(SPSite spSite, IXPathNavigable metadata)
			: base(spSite, metadata, new Guid("EE967197-CCBE-4C00-88E4-E6FAB81145E1"), "SiteHealthCheckRule_MissingGalleries", "WSSEndUser_SHCRMissingGalleries")
		{
			this.AddGallery(new SPSiteHealthMissingGalleriesRule.Gallery(SPListTemplateType.ListTemplateCatalog, "SiteSettings_ListTemplates_Title", "_catalogs/lt", true));
			this.AddGallery(new SPSiteHealthMissingGalleriesRule.Gallery(SPListTemplateType.MasterPageCatalog, "SiteSettings_MasterPageCatalog_Title", "_catalogs/masterpage", false));
			this.AddGallery(new SPSiteHealthMissingGalleriesRule.Gallery(SPListTemplateType.ThemeCatalog, "SiteSettings_ThemeGallery_Title", "_catalogs/theme", true));
			this.AddGallery(new SPSiteHealthMissingGalleriesRule.Gallery(SPListTemplateType.SolutionCatalog, "SiteSettings_Solutions_Title", "_catalogs/solutions", true));
			this.AddGallery(new SPSiteHealthMissingGalleriesRule.Gallery(SPListTemplateType.WebPartCatalog, "SiteSettings_WebParts_Title", "_catalogs/wp", true));
			if (base.Site.CompatibilityLevel >= 15)
			{
				this.AddGallery(new SPSiteHealthMissingGalleriesRule.Gallery(SPListTemplateType.DesignCatalog, "SiteSettings_DesignGallery_Title", "_catalogs/design", false));
			}
		}

		// Token: 0x0601E1D6 RID: 123350 RVA: 0x00A691EA File Offset: 0x00A673EA
		public override SPSiteHealthResult Test(bool repair)
		{
			base.ProcessWebs(repair);
			return base.GenerateResult((repair || this.missingGalleriesMap.Count <= 0) ? SPSiteHealthStatusType.Passed : SPSiteHealthStatusType.FailedError, repair);
		}

		// Token: 0x0601E1D7 RID: 123351 RVA: 0x00A6920F File Offset: 0x00A6740F
		protected override void Clear()
		{
			this.missingGalleriesMap.Clear();
		}

		// Token: 0x0601E1D8 RID: 123352 RVA: 0x00A6921C File Offset: 0x00A6741C
		protected override void ProcessWeb(SPWeb spWeb)
		{
			Dictionary<SPListTemplateType, bool> dictionary = new Dictionary<SPListTemplateType, bool>();
			Dictionary<SPListTemplateType, string> dictionary2 = new Dictionary<SPListTemplateType, string>();
			foreach (SPSiteHealthMissingGalleriesRule.Gallery gallery in this.galleries.Values)
			{
				if (spWeb == base.Site.RootWeb || !gallery.RootWebOnly)
				{
					dictionary[gallery.ListTemplateType] = false;
				}
			}
			foreach (object obj in spWeb.Lists)
			{
				SPList splist = (SPList)obj;
				if (dictionary.ContainsKey(splist.BaseTemplate))
				{
					dictionary[splist.BaseTemplate] = true;
					if (!splist.RootFolder.Url.Equals(this.galleries[splist.BaseTemplate].CorrectRootFolderUrl))
					{
						dictionary2[splist.BaseTemplate] = splist.RootFolder.Url;
					}
				}
			}
			List<SPListTemplateType> list = new List<SPListTemplateType>();
			foreach (SPListTemplateType splistTemplateType in dictionary.Keys)
			{
				if (dictionary[splistTemplateType])
				{
					if (dictionary2.ContainsKey(splistTemplateType))
					{
						list.Add(splistTemplateType);
					}
				}
				else
				{
					list.Add(splistTemplateType);
				}
			}
			if (list.Count > 0)
			{
				this.missingGalleriesMap[spWeb.Url] = new SPSiteHealthMissingGalleriesRule.MissingGalleries(list, dictionary2);
			}
		}

		// Token: 0x0601E1D9 RID: 123353 RVA: 0x00A693D0 File Offset: 0x00A675D0
		protected override void Repair()
		{
			if (this.missingGalleriesMap.Count > 0)
			{
				using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.AddAndCustomizePages))
				{
					foreach (string text in this.missingGalleriesMap.Keys)
					{
						using (SPWeb spweb = new SPWeb(base.Site, text))
						{
							this.RepairWeb(spweb);
						}
					}
				}
			}
		}

		// Token: 0x0601E1DA RID: 123354 RVA: 0x00A69480 File Offset: 0x00A67680
		protected override void GenerateMessage(bool repair)
		{
			if (base.Status != SPSiteHealthStatusType.Passed)
			{
				base.MessageAppend(new string[] { base.ResourceTag("SiteHealthCheckRule_MissingGalleries_FailedHeader") });
				base.MessageChildrenStart();
				foreach (string text in this.missingGalleriesMap.Keys)
				{
					SPSiteHealthMissingGalleriesRule.MissingGalleries missingGalleries = this.missingGalleriesMap[text];
					foreach (SPListTemplateType splistTemplateType in missingGalleries.ListTemplateTypes)
					{
						base.MessageChildStart();
						base.MessageAppend(new string[] { base.FormatTag(base.ResourceTag("SiteHealthCheckRule_MissingGalleries_FailedItem"), new object[]
						{
							base.ResourceTag(this.galleries[splistTemplateType].Title),
							base.StringTag(text)
						}) });
						base.MessageChildEnd();
					}
				}
				base.MessageChildrenEnd();
				base.MessageAppend(new string[] { base.ResourceTag("SiteHealthCheckRule_MissingGalleries_FailedFooter") });
				return;
			}
			if (repair)
			{
				base.MessageAppend(new string[] { base.ResourceTag("SiteHealthCheckRule_MissingGalleries_RepairedHeader") });
				base.MessageChildrenStart();
				foreach (string text2 in this.missingGalleriesMap.Keys)
				{
					SPSiteHealthMissingGalleriesRule.MissingGalleries missingGalleries2 = this.missingGalleriesMap[text2];
					foreach (SPListTemplateType splistTemplateType2 in missingGalleries2.ListTemplateTypes)
					{
						base.MessageChildStart();
						base.MessageAppend(new string[] { base.FormatTag(base.ResourceTag("SiteHealthCheckRule_MissingGalleries_RepairedItem"), new object[]
						{
							base.ResourceTag(this.galleries[splistTemplateType2].Title),
							base.StringTag(text2)
						}) });
						base.MessageChildrenStart();
						base.MessageChildStart();
						base.MessageAppend(new string[] { base.ResourceTag("SiteHealthCheckRule_MissingGalleries_RepairedSuccessfully") });
						base.MessageChildEnd();
						base.MessageChildrenEnd();
						base.MessageChildEnd();
					}
				}
				base.MessageChildrenEnd();
				base.MessageAppend(new string[] { base.ResourceTag("SiteHealthCheckRule_MissingGalleries_RepairedFooter") });
				return;
			}
			base.MessageAppend(new string[] { base.ResourceTag("SiteHealthCheckRule_MissingGalleries_Passed") });
		}

		// Token: 0x0601E1DB RID: 123355 RVA: 0x00A6977C File Offset: 0x00A6797C
		private void AddGallery(SPSiteHealthMissingGalleriesRule.Gallery gallery)
		{
			this.galleries[gallery.ListTemplateType] = gallery;
		}

		// Token: 0x0601E1DC RID: 123356 RVA: 0x00A69790 File Offset: 0x00A67990
		private void RepairWeb(SPWeb spWeb)
		{
			SPSiteHealthMissingGalleriesRule.MissingGalleries missingGalleries = this.missingGalleriesMap[spWeb.Url];
			foreach (SPListTemplateType splistTemplateType in missingGalleries.MovedRootFolderMap.Keys)
			{
				SPFolder folder = spWeb.GetFolder(this.galleries[splistTemplateType].CorrectRootFolderUrl);
				if (folder.Exists)
				{
					folder.MoveTo(folder.Url + "_" + Guid.NewGuid());
				}
				SPFolder folder2 = spWeb.GetFolder(missingGalleries.MovedRootFolderMap[splistTemplateType]);
				folder2.MoveTo(this.galleries[splistTemplateType].CorrectRootFolderUrl);
			}
			spWeb.Request.AddOnProvision(spWeb.Url, 0, 0, true);
		}

		// Token: 0x0401920C RID: 102924
		private Dictionary<SPListTemplateType, SPSiteHealthMissingGalleriesRule.Gallery> galleries = new Dictionary<SPListTemplateType, SPSiteHealthMissingGalleriesRule.Gallery>();

		// Token: 0x0401920D RID: 102925
		private Dictionary<string, SPSiteHealthMissingGalleriesRule.MissingGalleries> missingGalleriesMap = new Dictionary<string, SPSiteHealthMissingGalleriesRule.MissingGalleries>();

		// Token: 0x02003099 RID: 12441
		private class Gallery
		{
			// Token: 0x0601E1DD RID: 123357 RVA: 0x00A69874 File Offset: 0x00A67A74
			public Gallery(SPListTemplateType spListTemplateType, string title, string correctRootFolderUrl, bool rootWebOnly)
			{
				this.ListTemplateType = spListTemplateType;
				this.Title = title;
				this.CorrectRootFolderUrl = correctRootFolderUrl;
				this.RootWebOnly = rootWebOnly;
			}

			// Token: 0x17009ACB RID: 39627
			// (get) Token: 0x0601E1DE RID: 123358 RVA: 0x00A69899 File Offset: 0x00A67A99
			// (set) Token: 0x0601E1DF RID: 123359 RVA: 0x00A698A1 File Offset: 0x00A67AA1
			public SPListTemplateType ListTemplateType { get; private set; }

			// Token: 0x17009ACC RID: 39628
			// (get) Token: 0x0601E1E0 RID: 123360 RVA: 0x00A698AA File Offset: 0x00A67AAA
			// (set) Token: 0x0601E1E1 RID: 123361 RVA: 0x00A698B2 File Offset: 0x00A67AB2
			public string Title { get; private set; }

			// Token: 0x17009ACD RID: 39629
			// (get) Token: 0x0601E1E2 RID: 123362 RVA: 0x00A698BB File Offset: 0x00A67ABB
			// (set) Token: 0x0601E1E3 RID: 123363 RVA: 0x00A698C3 File Offset: 0x00A67AC3
			public string CorrectRootFolderUrl { get; private set; }

			// Token: 0x17009ACE RID: 39630
			// (get) Token: 0x0601E1E4 RID: 123364 RVA: 0x00A698CC File Offset: 0x00A67ACC
			// (set) Token: 0x0601E1E5 RID: 123365 RVA: 0x00A698D4 File Offset: 0x00A67AD4
			public bool RootWebOnly { get; private set; }
		}

		// Token: 0x0200309A RID: 12442
		private class MissingGalleries
		{
			// Token: 0x0601E1E6 RID: 123366 RVA: 0x00A698DD File Offset: 0x00A67ADD
			public MissingGalleries(List<SPListTemplateType> listTemplateTypes, Dictionary<SPListTemplateType, string> movedRootFolderMap)
			{
				this.ListTemplateTypes = listTemplateTypes;
				this.MovedRootFolderMap = movedRootFolderMap;
			}

			// Token: 0x17009ACF RID: 39631
			// (get) Token: 0x0601E1E7 RID: 123367 RVA: 0x00A698F3 File Offset: 0x00A67AF3
			// (set) Token: 0x0601E1E8 RID: 123368 RVA: 0x00A698FB File Offset: 0x00A67AFB
			public List<SPListTemplateType> ListTemplateTypes { get; private set; }

			// Token: 0x17009AD0 RID: 39632
			// (get) Token: 0x0601E1E9 RID: 123369 RVA: 0x00A69904 File Offset: 0x00A67B04
			// (set) Token: 0x0601E1EA RID: 123370 RVA: 0x00A6990C File Offset: 0x00A67B0C
			public Dictionary<SPListTemplateType, string> MovedRootFolderMap { get; private set; }
		}
	}
}
