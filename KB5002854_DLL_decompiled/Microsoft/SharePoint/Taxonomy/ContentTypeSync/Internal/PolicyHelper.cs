using System.Text;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Taxonomy.Internal;

namespace Microsoft.SharePoint.Taxonomy.ContentTypeSync.Internal;

internal class PolicyHelper
{
	internal const string PolicyFeatureIdRetention = "Microsoft.Office.RecordsManagement.PolicyFeatures.Expiration";

	internal static Policy GetPolicy(SPSite site, SPContentType ct)
	{
		if (ct == null)
		{
			return null;
		}
		string text = ct.XmlDocuments["office.server.policy"];
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		return new Policy(site, text, ct);
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "a734975b-7598-44d6-b521-958b9fc159a9" })]
	internal static Policy GetSiteCollectionPolicy(SPSite site, string policyId)
	{
		Policy policy = null;
		SPFolder siteCollectionResourceFolder = SPFolderHierarchy.GetSiteCollectionResourceFolder(site, "_PolicyCatalog", fEnsure: false);
		if (siteCollectionResourceFolder != null && siteCollectionResourceFolder.Files != null)
		{
			int count = ((SPBaseCollection)siteCollectionResourceFolder.Files).Count;
			for (int i = 0; i < count; i = checked(i + 1))
			{
				SPFile val = siteCollectionResourceFolder.Files[i];
				UTF8Encoding uTF8Encoding = new UTF8Encoding();
				string policyXml = uTF8Encoding.GetString(val.OpenBinary());
				policy = new Policy(site, policyXml, null);
				if (policy.Id == policyId)
				{
					break;
				}
			}
		}
		return policy;
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "37849ab3-cb4c-41d7-9972-fc8caa3318bf", "0ddeba9e-e53e-456c-a84f-9d371e2b5958", "a734975b-7598-44d6-b521-958b9fc159a9" })]
	internal static PolicyDirtyCollection GetPolicyDirtyCollection(SPSite site, Policy policy, bool createIfEmpty)
	{
		PolicyDirtyCollection result = null;
		string text = "<PolicyDirtyBag xmlns='microsoft.office.server.policy.changes' />";
		if (policy.ContentType == null)
		{
			SPFolder siteCollectionResourceFolder = SPFolderHierarchy.GetSiteCollectionResourceFolder(site, "_PolicyInternalData", fEnsure: false);
			if (siteCollectionResourceFolder != null && siteCollectionResourceFolder.Files != null)
			{
				UTF8Encoding uTF8Encoding = new UTF8Encoding();
				try
				{
					SPFile fileInFolder = ContentIterator.GetFileInFolder(siteCollectionResourceFolder, "PDB" + policy.Id);
					string xmlDirtyBag = uTF8Encoding.GetString(fileInFolder.OpenBinary());
					result = new PolicyDirtyCollection(policy, xmlDirtyBag);
				}
				catch
				{
					if (createIfEmpty)
					{
						SPFile val = siteCollectionResourceFolder.Files.Add("PDB" + policy.Id, uTF8Encoding.GetBytes(text), false);
						string xmlDirtyBag2 = uTF8Encoding.GetString(val.OpenBinary());
						result = new PolicyDirtyCollection(policy, xmlDirtyBag2);
					}
				}
			}
		}
		else
		{
			string text2 = policy.ContentType.XmlDocuments["microsoft.office.server.policy.changes"];
			if (string.IsNullOrEmpty(text2))
			{
				if (createIfEmpty)
				{
					result = new PolicyDirtyCollection(policy, text);
				}
			}
			else
			{
				result = new PolicyDirtyCollection(policy, text2);
			}
		}
		return result;
	}

	internal static bool TempUpdateSiteCollectionPolicyChanges(Policy policy)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		if (policy == null || policy.IsLocal)
		{
			return false;
		}
		Policy siteCollectionPolicy = GetSiteCollectionPolicy(policy.Site, policy.Id);
		if (siteCollectionPolicy == null)
		{
			return false;
		}
		bool flag = true;
		PolicyDirtyCollection policyDirtyCollection = GetPolicyDirtyCollection(siteCollectionPolicy.Site, siteCollectionPolicy, createIfEmpty: false);
		if (policyDirtyCollection == null)
		{
			flag = false;
		}
		ULS.SendTraceTag(1698002484u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Site collection policy for content type {0}:{1} has been updated. Temporarily update policy for this content type before exporting.", policy.ContentType.Id, policy.ContentType.Name);
		policy.Xml = CommonUtilities.LoadXml(siteCollectionPolicy.Xml.OuterXml);
		policy.IsLocal = true;
		PolicyDirtyCollection policyDirtyCollection2 = GetPolicyDirtyCollection(policy.Site, policy, createIfEmpty: true);
		if (flag)
		{
			policyDirtyCollection2.Xml = CommonUtilities.LoadXml(policyDirtyCollection.Xml.OuterXml);
		}
		UpdateContentType(policy.ContentType, policy.Xml, policyDirtyCollection2.Xml);
		return true;
	}

	internal static void UpdateContentType(SPContentType ct, XmlDocument policyXml, XmlDocument dirtyBagXml)
	{
		ct.XmlDocuments.Delete("office.server.policy");
		if (policyXml != null)
		{
			ct.XmlDocuments.Add(policyXml);
		}
		ct.XmlDocuments.Delete("microsoft.office.server.policy.changes");
		if (dirtyBagXml != null)
		{
			ct.XmlDocuments.Add(dirtyBagXml);
		}
		ct.UpdateIncludingSealedAndReadOnly(false);
	}
}
