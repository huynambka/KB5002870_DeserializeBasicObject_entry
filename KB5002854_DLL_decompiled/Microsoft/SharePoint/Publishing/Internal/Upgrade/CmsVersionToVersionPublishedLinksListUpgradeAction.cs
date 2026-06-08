using System;
using System.Globalization;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.Internal.Upgrade;

[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public sealed class CmsVersionToVersionPublishedLinksListUpgradeAction : BaseUpgradeAction
{
	public CmsVersionToVersionPublishedLinksListUpgradeAction(SPSite site, SPLog log)
		: base(site, log)
	{
	}

	protected override bool ShouldUpgrade()
	{
		if (base.Site.RootWeb.WebTemplateId == 40 || PublishingSite.IsPublishingSite(base.Site))
		{
			return true;
		}
		return false;
	}

	protected override void UpgradePublishingSite(SPSite site)
	{
		CommonUtilities.ConfirmNotNull(site, "site");
		base.Log.InfoTag(2467357u, "Begin CmsVersionToVersionPublishedLinksListUpgradeAction::UpgradePublishingSite() on site {0}.", new object[1] { site.Url });
		if (site.RootWeb.WebTemplateId == 40)
		{
			base.Log.InfoTag(2467358u, "Site {0} is the SSP web, adding Asset Library to choice field.", new object[1] { site.Url });
			try
			{
				CmsSecurityUtilities.RunWithWebCulture(site.RootWeb, delegate
				{
					string text = Resources.GetString("ProfileStorePublishedLinksListTitle");
					SPList val = TryGetListByDisplayName(site.RootWeb, text);
					if (val != null)
					{
						AddAssetLibraryToChoiceField(val);
					}
					else
					{
						base.Log.InfoTag(2467359u, "Failed to get list with title '{0}' from site collection {1}.  This appears to be an SSP without UserProfileService", new object[2] { text, site.Url });
					}
				});
			}
			catch (Exception ex)
			{
				base.Log.ErrorTag(2467360u, "Failed to upgrade Published Links list on SSP site {0}.}", ex, new object[1] { site.Url });
				throw;
			}
			base.Log.InfoTag(2467361u, "Finished adding Asset Library to choice field in site {0}.", new object[1] { site.Url });
		}
		if (PublishingSite.IsPublishingSite(site))
		{
			bool flag = true;
			base.Log.InfoTag(2467362u, "Site {0} is a PublishingSite, checking for the PublishedLinks list.", new object[1] { site.Url });
			try
			{
				PublishingWeb publishingWeb = PublishingWeb.GetPublishingWeb(base.Site.RootWeb);
				SPList publishingListWithCleanup = publishingWeb.GetPublishingListWithCleanup(PublishingWeb.PublishingListType.PublishedLinks, throwExceptionOnInvalidWeb: false);
				if (publishingListWithCleanup != null)
				{
					flag = false;
					base.Log.InfoTag(2467363u, "Published Links list already exists on Site {0}, skipping this part of the upgrade.", new object[1] { site.Url });
				}
			}
			catch (Exception ex2)
			{
				base.Log.InfoTag(2467392u, "Exception thrown while trying to get the Published Links list.  This is expected if the list does not exist yet.", ex2, new object[1] { site.Url });
			}
			if (flag)
			{
				base.Log.InfoTag(2467393u, "Published Links list does not exist on Site {0}, creating it.", new object[1] { site.Url });
				RootProvisioner rootProvisioner = new RootProvisioner(site, allowRss: true, ProvisioningHelper.VersioningSettings.Major, ProvisioningHelper.VersioningSettings.Major, ProvisioningHelper.VersioningSettings.Major, enableModerationOnDocuments: false, enableModerationOnImages: false, enableModerationOnReusableContent: false, enableApprovalWorkflowOnDocuments: false, enableApprovalWorkflowOnImages: false, requireCheckoutOnDocuments: false, requireCheckoutOnImages: false, enableSchedulingOnDocuments: false, enableSchedulingOnImages: false, site.RootWeb.AllowAutomaticASPXPageIndexing);
				try
				{
					rootProvisioner.CreatePublishedLinksList();
				}
				catch (Exception ex3)
				{
					base.Log.ErrorTag(2467394u, "Exception thrown while creating the Published Links list.", ex3, new object[1] { site.Url });
					throw;
				}
				base.Log.InfoTag(2467395u, "Finished creating Published Links list on site {0}.", new object[1] { site.Url });
			}
		}
		base.Log.InfoTag(2467396u, "End CmsVersionToVersionPublishedLinksListUpgradeAction::UpgradePublishingSite() on site {0}.", new object[1] { site.Url });
	}

	private void AddAssetLibraryToChoiceField(SPList list)
	{
		Guid fieldId = new Guid("{C5531FF8-D3EA-4b0f-BE24-07FF1BDF9800}");
		SPField val = BaseUpgradeAction.TryGetField(base.Log, list.Fields, fieldId);
		if (val != null)
		{
			string schemaXml = val.SchemaXml;
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.LoadXml(schemaXml);
			XmlNodeList elementsByTagName = xmlDocument.GetElementsByTagName("CHOICES");
			if (elementsByTagName != null && elementsByTagName.Count == 1)
			{
				string localizedString = SPUtility.GetLocalizedString("$Resources:osrvcore,ProfileStore_PublishedLinks_Choice8;", (string)null, checked((uint)CultureInfo.CurrentUICulture.LCID));
				XmlNode xmlNode = elementsByTagName[0];
				foreach (XmlNode childNode in xmlNode.ChildNodes)
				{
					if (childNode.InnerXml == localizedString)
					{
						base.Log.InfoTag(2467397u, "Choice '{0}' already exists. Upgrade was already performed.", new object[1] { localizedString });
						return;
					}
				}
				XmlElement xmlElement = xmlDocument.CreateElement("CHOICE");
				xmlElement.AppendChild(xmlDocument.CreateTextNode(localizedString));
				xmlNode.AppendChild(xmlElement);
				val.SchemaXml = xmlDocument.OuterXml;
			}
			else
			{
				base.Log.ErrorTag(2467398u, "The PublishedLinkType field ({0}) was found in list {1} ({2}) on site {3}, but the schemaXml did not contain CHOICES or contained multiple CHOICES ({4})", new object[5]
				{
					fieldId.ToString("B"),
					list.Title,
					list.ID,
					base.Site.Url,
					schemaXml
				});
			}
		}
		else
		{
			base.Log.ErrorTag(2467399u, "Failed to find PublishedLinkType field ({0}) in list {1} ({2}) on site {3}", new object[4]
			{
				fieldId.ToString("B"),
				list.Title,
				list.ID,
				base.Site.Url
			});
		}
	}
}
