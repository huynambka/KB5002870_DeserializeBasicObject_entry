using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Xml.XPath;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.SiteHealth;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPSiteHealthMissingGalleriesRule : SPSiteHealthRepairableRule
{
	private class Gallery
	{
		public SPListTemplateType ListTemplateType { get; private set; }

		public string Title { get; private set; }

		public string CorrectRootFolderUrl { get; private set; }

		public bool RootWebOnly { get; private set; }

		public Gallery(SPListTemplateType spListTemplateType, string title, string correctRootFolderUrl, bool rootWebOnly)
		{
			ListTemplateType = spListTemplateType;
			Title = title;
			CorrectRootFolderUrl = correctRootFolderUrl;
			RootWebOnly = rootWebOnly;
		}
	}

	private class MissingGalleries
	{
		public List<SPListTemplateType> ListTemplateTypes { get; private set; }

		public Dictionary<SPListTemplateType, string> MovedRootFolderMap { get; private set; }

		public MissingGalleries(List<SPListTemplateType> listTemplateTypes, Dictionary<SPListTemplateType, string> movedRootFolderMap)
		{
			ListTemplateTypes = listTemplateTypes;
			MovedRootFolderMap = movedRootFolderMap;
		}
	}

	private Dictionary<SPListTemplateType, Gallery> galleries = new Dictionary<SPListTemplateType, Gallery>();

	private Dictionary<string, MissingGalleries> missingGalleriesMap = new Dictionary<string, MissingGalleries>();

	public SPSiteHealthMissingGalleriesRule(SPSite spSite, IXPathNavigable metadata)
		: base(spSite, metadata, new Guid("EE967197-CCBE-4C00-88E4-E6FAB81145E1"), "SiteHealthCheckRule_MissingGalleries", "WSSEndUser_SHCRMissingGalleries")
	{
		AddGallery(new Gallery(SPListTemplateType.ListTemplateCatalog, "SiteSettings_ListTemplates_Title", "_catalogs/lt", rootWebOnly: true));
		AddGallery(new Gallery(SPListTemplateType.MasterPageCatalog, "SiteSettings_MasterPageCatalog_Title", "_catalogs/masterpage", rootWebOnly: false));
		AddGallery(new Gallery(SPListTemplateType.ThemeCatalog, "SiteSettings_ThemeGallery_Title", "_catalogs/theme", rootWebOnly: true));
		AddGallery(new Gallery(SPListTemplateType.SolutionCatalog, "SiteSettings_Solutions_Title", "_catalogs/solutions", rootWebOnly: true));
		AddGallery(new Gallery(SPListTemplateType.WebPartCatalog, "SiteSettings_WebParts_Title", "_catalogs/wp", rootWebOnly: true));
		if (base.Site.CompatibilityLevel >= 15)
		{
			AddGallery(new Gallery(SPListTemplateType.DesignCatalog, "SiteSettings_DesignGallery_Title", "_catalogs/design", rootWebOnly: false));
		}
	}

	public override SPSiteHealthResult Test(bool repair)
	{
		ProcessWebs(repair);
		return GenerateResult((!repair && missingGalleriesMap.Count > 0) ? SPSiteHealthStatusType.FailedError : SPSiteHealthStatusType.Passed, repair);
	}

	protected override void Clear()
	{
		missingGalleriesMap.Clear();
	}

	protected override void ProcessWeb(SPWeb spWeb)
	{
		Dictionary<SPListTemplateType, bool> dictionary = new Dictionary<SPListTemplateType, bool>();
		Dictionary<SPListTemplateType, string> dictionary2 = new Dictionary<SPListTemplateType, string>();
		foreach (Gallery value in galleries.Values)
		{
			if (spWeb == base.Site.RootWeb || !value.RootWebOnly)
			{
				dictionary[value.ListTemplateType] = false;
			}
		}
		foreach (SPList list2 in spWeb.Lists)
		{
			if (dictionary.ContainsKey(list2.BaseTemplate))
			{
				dictionary[list2.BaseTemplate] = true;
				if (!list2.RootFolder.Url.Equals(galleries[list2.BaseTemplate].CorrectRootFolderUrl))
				{
					dictionary2[list2.BaseTemplate] = list2.RootFolder.Url;
				}
			}
		}
		List<SPListTemplateType> list = new List<SPListTemplateType>();
		foreach (SPListTemplateType key in dictionary.Keys)
		{
			if (dictionary[key])
			{
				if (dictionary2.ContainsKey(key))
				{
					list.Add(key);
				}
			}
			else
			{
				list.Add(key);
			}
		}
		if (list.Count > 0)
		{
			missingGalleriesMap[spWeb.Url] = new MissingGalleries(list, dictionary2);
		}
	}

	protected override void Repair()
	{
		if (missingGalleriesMap.Count <= 0)
		{
			return;
		}
		using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.AddAndCustomizePages))
		{
			foreach (string key in missingGalleriesMap.Keys)
			{
				using SPWeb spWeb = new SPWeb(base.Site, key);
				RepairWeb(spWeb);
			}
		}
	}

	protected override void GenerateMessage(bool repair)
	{
		if (base.Status == SPSiteHealthStatusType.Passed)
		{
			if (repair)
			{
				MessageAppend(ResourceTag("SiteHealthCheckRule_MissingGalleries_RepairedHeader"));
				MessageChildrenStart();
				foreach (string key in missingGalleriesMap.Keys)
				{
					MissingGalleries missingGalleries = missingGalleriesMap[key];
					foreach (SPListTemplateType listTemplateType in missingGalleries.ListTemplateTypes)
					{
						MessageChildStart();
						MessageAppend(FormatTag(ResourceTag("SiteHealthCheckRule_MissingGalleries_RepairedItem"), ResourceTag(galleries[listTemplateType].Title), StringTag(key)));
						MessageChildrenStart();
						MessageChildStart();
						MessageAppend(ResourceTag("SiteHealthCheckRule_MissingGalleries_RepairedSuccessfully"));
						MessageChildEnd();
						MessageChildrenEnd();
						MessageChildEnd();
					}
				}
				MessageChildrenEnd();
				MessageAppend(ResourceTag("SiteHealthCheckRule_MissingGalleries_RepairedFooter"));
			}
			else
			{
				MessageAppend(ResourceTag("SiteHealthCheckRule_MissingGalleries_Passed"));
			}
			return;
		}
		MessageAppend(ResourceTag("SiteHealthCheckRule_MissingGalleries_FailedHeader"));
		MessageChildrenStart();
		foreach (string key2 in missingGalleriesMap.Keys)
		{
			MissingGalleries missingGalleries2 = missingGalleriesMap[key2];
			foreach (SPListTemplateType listTemplateType2 in missingGalleries2.ListTemplateTypes)
			{
				MessageChildStart();
				MessageAppend(FormatTag(ResourceTag("SiteHealthCheckRule_MissingGalleries_FailedItem"), ResourceTag(galleries[listTemplateType2].Title), StringTag(key2)));
				MessageChildEnd();
			}
		}
		MessageChildrenEnd();
		MessageAppend(ResourceTag("SiteHealthCheckRule_MissingGalleries_FailedFooter"));
	}

	private void AddGallery(Gallery gallery)
	{
		galleries[gallery.ListTemplateType] = gallery;
	}

	private void RepairWeb(SPWeb spWeb)
	{
		MissingGalleries missingGalleries = missingGalleriesMap[spWeb.Url];
		foreach (SPListTemplateType key in missingGalleries.MovedRootFolderMap.Keys)
		{
			SPFolder folder = spWeb.GetFolder(galleries[key].CorrectRootFolderUrl);
			if (folder.Exists)
			{
				folder.MoveTo(folder.Url + "_" + Guid.NewGuid());
			}
			SPFolder folder2 = spWeb.GetFolder(missingGalleries.MovedRootFolderMap[key]);
			folder2.MoveTo(galleries[key].CorrectRootFolderUrl);
		}
		spWeb.Request.AddOnProvision(spWeb.Url, 0, 0, bProvisionOnlyUnique: true);
	}
}
