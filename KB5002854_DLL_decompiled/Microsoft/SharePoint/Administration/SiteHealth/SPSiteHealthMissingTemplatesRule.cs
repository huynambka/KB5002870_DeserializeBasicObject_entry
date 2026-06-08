using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Xml.XPath;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.SiteHealth;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPSiteHealthMissingTemplatesRule : SPSiteHealthNonrepairableRule
{
	private Dictionary<uint, HashSet<string>> availableWebTemplates = new Dictionary<uint, HashSet<string>>();

	private Dictionary<string, string> missingWebTemplates = new Dictionary<string, string>();

	public SPSiteHealthMissingTemplatesRule(SPSite spSite, IXPathNavigable metadata)
		: base(spSite, metadata, new Guid("5258CCF5-E7D6-4df7-B8AE-12FCC0513EBD"), "SiteHealthCheckRule_MissingTemplates", "WSSEndUser_SHCRMissingTemplate")
	{
	}

	public override SPSiteHealthResult Test()
	{
		ProcessWebs();
		return GenerateResult((missingWebTemplates.Count > 0) ? SPSiteHealthStatusType.FailedError : SPSiteHealthStatusType.Passed);
	}

	protected override void Clear()
	{
		missingWebTemplates.Clear();
	}

	protected override void ProcessWeb(SPWeb spWeb)
	{
		string webTemplateConfiguration = spWeb.WebTemplateConfiguration;
		if (spWeb.Configuration >= 0 && !WebTemplateIsAvailable(spWeb.Language, webTemplateConfiguration))
		{
			missingWebTemplates[spWeb.Url] = webTemplateConfiguration;
		}
	}

	protected override void GenerateMessage()
	{
		if (base.Status == SPSiteHealthStatusType.Passed)
		{
			MessageAppend(ResourceTag("SiteHealthCheckRule_MissingTemplates_Passed"));
			return;
		}
		MessageAppend(ResourceTag("SiteHealthCheckRule_MissingTemplates_FailedHeader"));
		MessageChildrenStart();
		foreach (string key in missingWebTemplates.Keys)
		{
			MessageChildStart();
			MessageAppend(FormatTag(ResourceTag("SiteHealthCheckRule_MissingTemplates_FailedItem"), StringTag(key), StringTag(missingWebTemplates[key])));
			MessageChildEnd();
		}
		MessageChildrenEnd();
		MessageAppend(ResourceTag("SiteHealthCheckRule_MissingTemplates_FailedFooter"));
	}

	private bool WebTemplateIsAvailable(uint LCID, string webTemplateConfiguration)
	{
		if (!availableWebTemplates.ContainsKey(LCID))
		{
			HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			availableWebTemplates[LCID] = hashSet;
			SPWebTemplateCollection webTemplates = base.Site.GetWebTemplates(LCID, 15);
			foreach (SPWebTemplate item in webTemplates)
			{
				if (item.ProductVersion == 15)
				{
					hashSet.Add(item.Name);
				}
			}
		}
		return availableWebTemplates[LCID].Contains(webTemplateConfiguration);
	}
}
