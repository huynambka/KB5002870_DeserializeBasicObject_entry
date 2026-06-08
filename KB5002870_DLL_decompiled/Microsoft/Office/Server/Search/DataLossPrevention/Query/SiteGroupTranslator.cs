using System;
using System.Collections.Generic;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.NlpBase.RichTypes.QueryTree;

namespace Microsoft.Office.Server.Search.DataLossPrevention.Query;

internal class SiteGroupTranslator
{
	private const string OneDriveSiteGroupName = "OneDrive";

	private const string SharePointSiteGroupName = "SharePoint";

	private static HashSet<string> OneDriveWorkloadInclusionTemplates = new HashSet<string>(new string[4] { "MYSITE", "SPSMSITEHOST", "SPSPERS", "SPSMSITE" }, StringComparer.OrdinalIgnoreCase);

	private static HashSet<string> SharePointWorkloadExclusionTemplates = new HashSet<string>(new string[10] { "POLICYCTR", "EDISC", "TBH", "TENANTADMIN", "OFFILE", "CENTRALADMIN", "MYSITE", "SPSMSITEHOST", "SPSPERS", "SPSMSITE" }, StringComparer.OrdinalIgnoreCase);

	public static IList<string> SiteGroups(string siteTemplateName)
	{
		List<string> list = new List<string>(2);
		if (OneDriveWorkloadInclusionTemplates.Contains(siteTemplateName))
		{
			list.Add("OneDrive");
		}
		if (!SharePointWorkloadExclusionTemplates.Contains(siteTemplateName))
		{
			list.Add("SharePoint");
		}
		if (list.Count == 0 && ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)100))
		{
			ULS.SendTraceTag(18359952u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)100, "SiteGroupTranslator.SiteGroups :: siteTemplateName={0}; This site template has no translation to any site group.", new object[1] { siteTemplateName });
		}
		return list;
	}

	public static TreeNode SiteTemplateQuery(string siteGroupName)
	{
		if (string.Equals(siteGroupName, "SharePoint", StringComparison.OrdinalIgnoreCase))
		{
			return CreateSharePointSiteTemplateQuery();
		}
		if (string.Equals(siteGroupName, "OneDrive", StringComparison.OrdinalIgnoreCase))
		{
			return CreateOneDriveSiteTemplateQuery();
		}
		throw new ArgumentException("Unknown site group: " + siteGroupName);
	}

	private static TreeNode CreateSharePointSiteTemplateQuery()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		NotNode val = new NotNode();
		OrNode val2 = new OrNode();
		foreach (string sharePointWorkloadExclusionTemplate in SharePointWorkloadExclusionTemplates)
		{
			AddSiteTemplateIdentifierAsStringNode(val2, sharePointWorkloadExclusionTemplate);
		}
		((TreeNode)val).FirstChild = (TreeNode)(object)val2;
		return (TreeNode)(object)val;
	}

	private static TreeNode CreateOneDriveSiteTemplateQuery()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		OrNode val = new OrNode();
		foreach (string oneDriveWorkloadInclusionTemplate in OneDriveWorkloadInclusionTemplates)
		{
			AddSiteTemplateIdentifierAsStringNode(val, oneDriveWorkloadInclusionTemplate);
		}
		return (TreeNode)(object)val;
	}

	private static void AddSiteTemplateIdentifierAsStringNode(OrNode parent, string siteTemplate)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		TokenNode firstChild = new TokenNode(siteTemplate);
		ScopeNode val = new ScopeNode("SiteTemplate");
		((TreeNode)val).FirstChild = (TreeNode)(object)firstChild;
		((GroupNode)parent).AddNode((TreeNode)(object)val);
	}
}
