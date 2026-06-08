using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x020011DE RID: 4574
	public static class ProjectPolicyUtility
	{
		// Token: 0x0600B695 RID: 46741 RVA: 0x0049515C File Offset: 0x0049335C
		internal static ProjectPolicyOption GetProjectPolicyOption(SPWebApplication webApp)
		{
			ProjectPolicyOption projectPolicyOption = ProjectPolicyOption.NotHavePolicy;
			if (webApp.Properties.Contains("PolicyOption"))
			{
				string text = webApp.Properties["PolicyOption"] as string;
				if (!string.IsNullOrEmpty(text))
				{
					projectPolicyOption = (ProjectPolicyOption)Enum.Parse(typeof(ProjectPolicyOption), text);
				}
			}
			return projectPolicyOption;
		}

		// Token: 0x0600B696 RID: 46742 RVA: 0x004951B4 File Offset: 0x004933B4
		internal static List<ProjectPolicyInfo> GetProjectPolicyInfoListFromParentSite(SPSite site)
		{
			List<ProjectPolicyInfo> list = new List<ProjectPolicyInfo>();
			foreach (object obj in site.RootWeb.ContentTypes)
			{
				SPContentType spcontentType = (SPContentType)obj;
				SPContentTypeId id = spcontentType.Id;
				if (id.IsChildOf(ProjectPolicyUtility.ProjectPolicyCTId) && !id.Equals(ProjectPolicyUtility.ProjectPolicyCTId))
				{
					ProjectPolicyInfo projectPolicyInfo = new ProjectPolicyInfo(spcontentType.Name, spcontentType.Description, spcontentType.Id);
					list.Add(projectPolicyInfo);
				}
			}
			return list;
		}

		// Token: 0x0600B697 RID: 46743 RVA: 0x00495268 File Offset: 0x00493468
		internal static List<ProjectPolicyInfo> GetProjectPolicyInfoListFromRootSite(SPSite site)
		{
			List<ProjectPolicyInfo> list = new List<ProjectPolicyInfo>();
			Hashtable hashtable = null;
			bool flag = ProjectPolicyUtility.IsContentTypeHubSite(site);
			if (flag)
			{
				hashtable = ProjectPolicyUtility.GetPublishedContentTypeIds(site);
			}
			foreach (object obj in site.RootWeb.ContentTypes)
			{
				SPContentType spcontentType = (SPContentType)obj;
				SPContentTypeId id = spcontentType.Id;
				if (id.IsChildOf(ProjectPolicyUtility.ProjectPolicyCTId) && !id.Equals(ProjectPolicyUtility.ProjectPolicyCTId) && (ProjectPolicyUtility.IsSharedContentType(spcontentType) || (flag && hashtable.Contains(spcontentType.Id.ToString()))))
				{
					ProjectPolicyInfo projectPolicyInfo = new ProjectPolicyInfo(spcontentType.Name, spcontentType.Description, spcontentType.Id);
					list.Add(projectPolicyInfo);
				}
			}
			return list;
		}

		// Token: 0x0600B698 RID: 46744 RVA: 0x00495360 File Offset: 0x00493560
		internal static bool IsSharedContentType(SPContentType ct)
		{
			bool flag = false;
			string text = ct.XmlDocuments["Microsoft.SharePoint.Taxonomy.ContentTypeSync"];
			if (!string.IsNullOrEmpty(text))
			{
				XmlDocument xmlDocument = new XmlDocument();
				using (XmlReader xmlReader = XmlReader.Create(new StringReader(text)))
				{
					xmlDocument.Load(xmlReader);
					XmlAttribute xmlAttribute = xmlDocument.DocumentElement.Attributes["ContentTypeId"];
					if (xmlAttribute != null)
					{
						try
						{
							SPContentTypeId spcontentTypeId = new SPContentTypeId(xmlAttribute.Value);
							flag = spcontentTypeId.Equals(ct.Id);
						}
						catch (ArgumentException)
						{
							flag = false;
						}
					}
				}
			}
			return flag;
		}

		// Token: 0x0600B699 RID: 46745 RVA: 0x00495414 File Offset: 0x00493614
		internal static bool IsContentTypeHubSite(SPSite site)
		{
			return site.Features[ProjectPolicyUtility.ContentTypeHubFeatureId] != null;
		}

		// Token: 0x0600B69A RID: 46746 RVA: 0x0049542C File Offset: 0x0049362C
		internal static SPList GetPackageList(SPSite site)
		{
			SPWeb rootWeb = site.RootWeb;
			string text = SPUtility.ConcatUrls(rootWeb.ServerRelativeUrl, "/Lists/PackageList");
			SPList splist = null;
			try
			{
				splist = rootWeb.GetList(text);
			}
			catch (FileNotFoundException)
			{
				splist = null;
			}
			return splist;
		}

		// Token: 0x0600B69B RID: 46747 RVA: 0x00495474 File Offset: 0x00493674
		internal static Hashtable GetPublishedContentTypeIds(SPSite site)
		{
			Hashtable hashtable = new Hashtable(StringComparer.OrdinalIgnoreCase);
			SPList packageList = ProjectPolicyUtility.GetPackageList(site);
			if (packageList != null)
			{
				SPQuery spquery = new SPQuery();
				spquery.RowLimit = site.WebApplication.MaxItemsPerThrottledOperation;
				do
				{
					SPListItemCollection items = packageList.GetItems(spquery);
					foreach (object obj in items)
					{
						SPListItem splistItem = (SPListItem)obj;
						string text = (string)splistItem[ProjectPolicyUtility.FieldIdPackageType];
						bool flag = (bool)splistItem[ProjectPolicyUtility.FieldIdUnpublished];
						Guid guid = Guid.Empty;
						try
						{
							guid = new Guid(text);
						}
						catch (FormatException)
						{
							guid = Guid.Empty;
						}
						if (guid == ProjectPolicyUtility.TypeIdContentType && !flag)
						{
							string text2 = (string)splistItem[ProjectPolicyUtility.FieldIdPackageId];
							if (!string.IsNullOrEmpty(text2))
							{
								try
								{
									SPContentTypeId spcontentTypeId = new SPContentTypeId(text2);
									if (!hashtable.Contains(spcontentTypeId.ToString()))
									{
										hashtable.Add(spcontentTypeId.ToString(), string.Empty);
									}
								}
								catch (ArgumentException)
								{
								}
							}
						}
					}
					spquery.ListItemCollectionPosition = items.ListItemCollectionPosition;
				}
				while (spquery.ListItemCollectionPosition != null);
			}
			return hashtable;
		}

		// Token: 0x0600B69C RID: 46748 RVA: 0x004955E4 File Offset: 0x004937E4
		internal static bool HasExpirationPolicy(SPSite site)
		{
			object obj = site.RootWeb.Properties["dlc_siteHasExpirationPolicy"];
			return obj != null && 0 == CaseInsensitiveComparer.DefaultInvariant.Compare(bool.TrueString, obj);
		}

		// Token: 0x0600B69D RID: 46749 RVA: 0x004956B0 File Offset: 0x004938B0
		internal static void MarkAsHavingExpirationPolicy(SPWeb web)
		{
			SPSite site = web.Site;
			if (!ProjectPolicyUtility.HasExpirationPolicy(site))
			{
				SPSecurity.RunWithElevatedPrivileges(delegate
				{
					using (SPSite spsite = new SPSite(site.ID))
					{
						SPWeb rootWeb = spsite.RootWeb;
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
					}
				});
			}
		}

		// Token: 0x04006B3F RID: 27455
		public const string ProjectPolicyOptionPropertyName = "PolicyOption";

		// Token: 0x04006B40 RID: 27456
		public const string ProjectPolicyIdPropertyName = "ProjectPolicyId";

		// Token: 0x04006B41 RID: 27457
		internal const string SiteHasExpirationPolicyPropertyName = "dlc_siteHasExpirationPolicy";

		// Token: 0x04006B42 RID: 27458
		internal const string NSContentTypeSync = "Microsoft.SharePoint.Taxonomy.ContentTypeSync";

		// Token: 0x04006B43 RID: 27459
		internal const string XmlAttributeContentTypeId = "ContentTypeId";

		// Token: 0x04006B44 RID: 27460
		internal const string PackageListUrl = "/Lists/PackageList";

		// Token: 0x04006B45 RID: 27461
		internal const string ProjectPolicyContentTypeId = "0x010085EC78BE64F9478aAE3ED069093B9963";

		// Token: 0x04006B46 RID: 27462
		internal static readonly SPContentTypeId ProjectPolicyCTId = new SPContentTypeId("0x010085EC78BE64F9478aAE3ED069093B9963");

		// Token: 0x04006B47 RID: 27463
		internal static Guid ContentTypeHubFeatureId = new Guid("9A447926-5937-44cb-857A-D3829301C73B");

		// Token: 0x04006B48 RID: 27464
		internal static Guid FieldIdPackageType = new Guid("6E30AA0F-F7AB-4fe2-924F-940DB6902091");

		// Token: 0x04006B49 RID: 27465
		internal static Guid FieldIdUnpublished = new Guid("C8EA4A6F-AB6A-4746-9AF2-D620933764CB");

		// Token: 0x04006B4A RID: 27466
		internal static Guid FieldIdPackageId = new Guid("760174EC-25DE-4115-A633-D0CE6D9665B8");

		// Token: 0x04006B4B RID: 27467
		internal static Guid TypeIdContentType = new Guid("{B4AD3A44-D934-4c91-8D1F-463ACEADE443}");
	}
}
