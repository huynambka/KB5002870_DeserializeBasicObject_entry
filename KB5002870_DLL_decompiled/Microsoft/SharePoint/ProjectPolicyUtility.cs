using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

public static class ProjectPolicyUtility
{
	public const string ProjectPolicyOptionPropertyName = "PolicyOption";

	public const string ProjectPolicyIdPropertyName = "ProjectPolicyId";

	internal const string SiteHasExpirationPolicyPropertyName = "dlc_siteHasExpirationPolicy";

	internal const string NSContentTypeSync = "Microsoft.SharePoint.Taxonomy.ContentTypeSync";

	internal const string XmlAttributeContentTypeId = "ContentTypeId";

	internal const string PackageListUrl = "/Lists/PackageList";

	internal const string ProjectPolicyContentTypeId = "0x010085EC78BE64F9478aAE3ED069093B9963";

	internal static readonly SPContentTypeId ProjectPolicyCTId = new SPContentTypeId("0x010085EC78BE64F9478aAE3ED069093B9963");

	internal static Guid ContentTypeHubFeatureId = new Guid("9A447926-5937-44cb-857A-D3829301C73B");

	internal static Guid FieldIdPackageType = new Guid("6E30AA0F-F7AB-4fe2-924F-940DB6902091");

	internal static Guid FieldIdUnpublished = new Guid("C8EA4A6F-AB6A-4746-9AF2-D620933764CB");

	internal static Guid FieldIdPackageId = new Guid("760174EC-25DE-4115-A633-D0CE6D9665B8");

	internal static Guid TypeIdContentType = new Guid("{B4AD3A44-D934-4c91-8D1F-463ACEADE443}");

	internal static ProjectPolicyOption GetProjectPolicyOption(SPWebApplication webApp)
	{
		ProjectPolicyOption result = ProjectPolicyOption.NotHavePolicy;
		if (webApp.Properties.Contains("PolicyOption"))
		{
			string value = webApp.Properties["PolicyOption"] as string;
			if (!string.IsNullOrEmpty(value))
			{
				result = (ProjectPolicyOption)Enum.Parse(typeof(ProjectPolicyOption), value);
			}
		}
		return result;
	}

	internal static List<ProjectPolicyInfo> GetProjectPolicyInfoListFromParentSite(SPSite site)
	{
		List<ProjectPolicyInfo> list = new List<ProjectPolicyInfo>();
		foreach (SPContentType contentType in site.RootWeb.ContentTypes)
		{
			SPContentTypeId id = contentType.Id;
			if (id.IsChildOf(ProjectPolicyCTId) && !id.Equals(ProjectPolicyCTId))
			{
				ProjectPolicyInfo item = new ProjectPolicyInfo(contentType.Name, contentType.Description, contentType.Id);
				list.Add(item);
			}
		}
		return list;
	}

	internal static List<ProjectPolicyInfo> GetProjectPolicyInfoListFromRootSite(SPSite site)
	{
		List<ProjectPolicyInfo> list = new List<ProjectPolicyInfo>();
		Hashtable hashtable = null;
		bool flag = IsContentTypeHubSite(site);
		if (flag)
		{
			hashtable = GetPublishedContentTypeIds(site);
		}
		foreach (SPContentType contentType in site.RootWeb.ContentTypes)
		{
			SPContentTypeId id = contentType.Id;
			if (id.IsChildOf(ProjectPolicyCTId) && !id.Equals(ProjectPolicyCTId) && (IsSharedContentType(contentType) || (flag && hashtable.Contains(contentType.Id.ToString()))))
			{
				ProjectPolicyInfo item = new ProjectPolicyInfo(contentType.Name, contentType.Description, contentType.Id);
				list.Add(item);
			}
		}
		return list;
	}

	internal static bool IsSharedContentType(SPContentType ct)
	{
		bool result = false;
		string text = ct.XmlDocuments["Microsoft.SharePoint.Taxonomy.ContentTypeSync"];
		if (!string.IsNullOrEmpty(text))
		{
			XmlDocument xmlDocument = new XmlDocument();
			using XmlReader reader = XmlReader.Create(new StringReader(text));
			xmlDocument.Load(reader);
			XmlAttribute xmlAttribute = xmlDocument.DocumentElement.Attributes["ContentTypeId"];
			if (xmlAttribute != null)
			{
				try
				{
					result = new SPContentTypeId(xmlAttribute.Value).Equals(ct.Id);
				}
				catch (ArgumentException)
				{
					result = false;
				}
			}
		}
		return result;
	}

	internal static bool IsContentTypeHubSite(SPSite site)
	{
		return site.Features[ContentTypeHubFeatureId] != null;
	}

	internal static SPList GetPackageList(SPSite site)
	{
		SPWeb rootWeb = site.RootWeb;
		string strUrl = SPUtility.ConcatUrls(rootWeb.ServerRelativeUrl, "/Lists/PackageList");
		SPList sPList = null;
		try
		{
			return rootWeb.GetList(strUrl);
		}
		catch (FileNotFoundException)
		{
			return null;
		}
	}

	internal static Hashtable GetPublishedContentTypeIds(SPSite site)
	{
		Hashtable hashtable = new Hashtable(StringComparer.OrdinalIgnoreCase);
		SPList packageList = GetPackageList(site);
		if (packageList != null)
		{
			SPQuery sPQuery = new SPQuery();
			sPQuery.RowLimit = site.WebApplication.MaxItemsPerThrottledOperation;
			do
			{
				SPListItemCollection items = packageList.GetItems(sPQuery);
				foreach (SPListItem item in items)
				{
					string g = (string)item[FieldIdPackageType];
					bool flag = (bool)item[FieldIdUnpublished];
					Guid empty = Guid.Empty;
					try
					{
						empty = new Guid(g);
					}
					catch (FormatException)
					{
						empty = Guid.Empty;
					}
					if (!(empty == TypeIdContentType) || flag)
					{
						continue;
					}
					string text = (string)item[FieldIdPackageId];
					if (string.IsNullOrEmpty(text))
					{
						continue;
					}
					try
					{
						SPContentTypeId sPContentTypeId = new SPContentTypeId(text);
						if (!hashtable.Contains(sPContentTypeId.ToString()))
						{
							hashtable.Add(sPContentTypeId.ToString(), string.Empty);
						}
					}
					catch (ArgumentException)
					{
					}
				}
				sPQuery.ListItemCollectionPosition = items.ListItemCollectionPosition;
			}
			while (sPQuery.ListItemCollectionPosition != null);
		}
		return hashtable;
	}

	internal static bool HasExpirationPolicy(SPSite site)
	{
		object obj = site.RootWeb.Properties["dlc_siteHasExpirationPolicy"];
		if (obj != null)
		{
			return 0 == CaseInsensitiveComparer.DefaultInvariant.Compare(bool.TrueString, obj);
		}
		return false;
	}

	internal static void MarkAsHavingExpirationPolicy(SPWeb web)
	{
		SPSite site = web.Site;
		if (HasExpirationPolicy(site))
		{
			return;
		}
		SPSecurity.RunWithElevatedPrivileges(delegate
		{
			using SPSite sPSite = new SPSite(site.ID);
			SPWeb rootWeb = sPSite.RootWeb;
			bool allowUnsafeUpdates = rootWeb.AllowUnsafeUpdates;
			try
			{
				rootWeb.AllowUnsafeUpdates = true;
				rootWeb.Properties["dlc_siteHasExpirationPolicy"] = bool.TrueString;
				rootWeb.Properties.Update();
			}
			finally
			{
				rootWeb.AllowUnsafeUpdates = allowUnsafeUpdates;
			}
		});
	}
}
