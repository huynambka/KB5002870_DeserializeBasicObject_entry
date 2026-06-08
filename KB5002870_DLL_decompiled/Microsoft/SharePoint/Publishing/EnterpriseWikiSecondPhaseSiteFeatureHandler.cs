using System;
using System.Security.Permissions;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Taxonomy;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class EnterpriseWikiSecondPhaseSiteFeatureHandler : SPFeatureReceiver
{
	private const string WikiPageCategoriesInternalName = "Wiki_x0020_Page_x0020_Categories";

	private const string WikiPageCategoriesFieldGuid = "E1A5B98C-DD71-426d-ACB6-E478C7A5882F";

	private const string WikiPageCategoriesHiddenFieldXml = "<Customization><ArrayOfProperty><Property><Name>TextField</Name><Value xmlns:q6=\"http://www.w3.org/2001/XMLSchema\" p4:type=\"q6:string\" xmlns:p4=\"http://www.w3.org/2001/XMLSchema-instance\">{F863C21F-5FDB-4a91-BB0C-5AE889190DD7}</Value></Property></ArrayOfProperty></Customization>";

	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		ProvisionEnterpriseWikiFieldAndTermSet(properties);
	}

	internal static void ProvisionEnterpriseWikiFieldAndTermSet(SPFeatureReceiverProperties properties)
	{
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		CommonUtilities.ConfirmNotNull(properties, "properties");
		CommonUtilities.ConfirmNotNull(properties.Feature, "properties.Feature");
		CommonUtilities.ConfirmNotNull(properties.Feature.Parent, "properties.Feature.Parent");
		object parent = properties.Feature.Parent;
		SPSite val = (SPSite)((parent is SPSite) ? parent : null);
		CommonUtilities.ConfirmNotNull(val, "site");
		ULS.SendTraceTag(4285127u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Activating Enterprise Wiki Site Second phase feature.");
		if (!val.RootWeb.Fields.Contains(new Guid("E1A5B98C-DD71-426d-ACB6-E478C7A5882F")))
		{
			ULS.SendTraceTag(4285128u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "WikiPageCategories Field does not exist. Adding now");
			val.RootWeb.Fields.AddFieldAsXml(CreateFieldXml(Resources.GetString("WikiPageCategoriesTermSetName"), "Wiki_x0020_Page_x0020_Categories", "Wiki_x0020_Page_x0020_Categories", "E1A5B98C-DD71-426d-ACB6-E478C7A5882F", "TaxonomyFieldTypeMulti"));
			TaxonomyField taxonomyField = val.RootWeb.Fields.GetFieldByInternalName("Wiki_x0020_Page_x0020_Categories") as TaxonomyField;
			taxonomyField.IsPathRendered = false;
			taxonomyField.Open = true;
			((SPField)taxonomyField).ShowInEditForm = true;
			((SPFieldLookup)taxonomyField).AllowMultipleValues = true;
			taxonomyField.CreateValuesInEditForm = true;
			taxonomyField.TargetTemplate = SPUtility.ContextLayoutsFolder + "/Categories.aspx";
			TaxonomySession taxonomySession = new TaxonomySession(val.RootWeb, updateCache: false);
			if (taxonomySession.DefaultSiteCollectionTermStore != null)
			{
				try
				{
					Group siteCollectionGroup = taxonomySession.DefaultSiteCollectionTermStore.GetSiteCollectionGroup(val);
					TermSet termSet = null;
					try
					{
						termSet = siteCollectionGroup.TermSets[Resources.GetString("WikiPageCategoriesTermSetName")];
					}
					catch (ArgumentOutOfRangeException)
					{
						termSet = siteCollectionGroup.CreateTermSet(Resources.GetString("WikiPageCategoriesTermSetName"));
						termSet.IsOpenForTermCreation = true;
						taxonomySession.DefaultSiteCollectionTermStore.CommitAll();
					}
					taxonomyField.TermSetId = termSet.Id;
					taxonomyField.SspId = taxonomySession.DefaultSiteCollectionTermStore.Id;
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(4285129u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.High, "Failed to add term set. Error is {0}", ex2.Message);
				}
			}
			((SPField)taxonomyField).Update();
		}
		if (val.RootWeb.Fields.Contains(new Guid("E1A5B98C-DD71-426d-ACB6-E478C7A5882F")))
		{
			AddFieldToContentType(val.RootWeb.ContentTypes[ContentTypeId.EnterpriseWikiPage], val.RootWeb.Fields.GetFieldByInternalName("Wiki_x0020_Page_x0020_Categories"));
			ULS.SendTraceTag(4285130u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.High, "Enterprise Wiki Site Second phase feature is activated.");
		}
	}

	internal static void AddFieldToContentType(SPContentType contentType, SPField field)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		if (contentType != null && field != null)
		{
			SPFieldLink val = contentType.FieldLinks[field.Id];
			if (val == null)
			{
				contentType.FieldLinks.Add(new SPFieldLink(field));
				contentType.Update(true, false);
			}
		}
	}

	internal static string CreateFieldXml(string displayName, string staticName, string internalName, string fieldGuid, string type)
	{
		XmlDocument xmlDocument = new XmlDocument();
		XmlElement xmlElement = xmlDocument.CreateElement("Field");
		xmlElement.SetAttribute("Type", type);
		xmlElement.SetAttribute("DisplayName", displayName);
		xmlElement.SetAttribute("StaticName", staticName);
		xmlElement.SetAttribute("Name", internalName);
		xmlElement.SetAttribute("ID", fieldGuid);
		xmlElement.InnerXml = "<Customization><ArrayOfProperty><Property><Name>TextField</Name><Value xmlns:q6=\"http://www.w3.org/2001/XMLSchema\" p4:type=\"q6:string\" xmlns:p4=\"http://www.w3.org/2001/XMLSchema-instance\">{F863C21F-5FDB-4a91-BB0C-5AE889190DD7}</Value></Property></ArrayOfProperty></Customization>";
		return xmlElement.OuterXml;
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(4285131u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.High, "Enterprise Wiki Site Second Phase feature is deactivated.");
	}

	public override void FeatureInstalled(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(4285132u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.High, "Enterprise Wiki Site Second Phase feature is installed.");
	}

	public override void FeatureUninstalling(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(4285133u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.High, "Enterprise Wiki Site Second Phase feature is uninstalled.");
	}
}
