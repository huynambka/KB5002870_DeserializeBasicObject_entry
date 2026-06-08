using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Xml.XPath;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.SiteHealth;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPSiteHealthUnsupportedMUIReferencesRule : SPSiteHealthNonrepairableRule
{
	private HashSet<int> globalInstalledLCIDs = new HashSet<int>();

	private HashSet<CultureInfo> missingCultureInfos = new HashSet<CultureInfo>();

	public SPSiteHealthUnsupportedMUIReferencesRule(SPSite spSite, IXPathNavigable metadata)
		: base(spSite, metadata, new Guid("6DA06AAB-C539-4e0d-B111-B1DA4408859A"), "SiteHealthCheckRule_UnsupportedMUIReferences", "WSSEndUser_SHCRUnsupportedMUI")
	{
		SPLanguageCollection globalInstalledLanguages = SPLanguageSettings.GetGlobalInstalledLanguages(15);
		foreach (SPLanguage item in globalInstalledLanguages)
		{
			globalInstalledLCIDs.Add(item.LCID);
		}
	}

	public override SPSiteHealthResult Test()
	{
		ProcessWebs();
		return GenerateResult((missingCultureInfos.Count > 0) ? SPSiteHealthStatusType.FailedWarning : SPSiteHealthStatusType.Passed);
	}

	protected override void Clear()
	{
		missingCultureInfos.Clear();
	}

	protected override void ProcessWeb(SPWeb spWeb)
	{
		foreach (CultureInfo supportedUICulture in spWeb.SupportedUICultures)
		{
			if (!globalInstalledLCIDs.Contains(supportedUICulture.LCID))
			{
				missingCultureInfos.Add(supportedUICulture);
			}
		}
	}

	protected override void GenerateMessage()
	{
		if (base.Status == SPSiteHealthStatusType.Passed)
		{
			MessageAppend(ResourceTag("SiteHealthCheckRule_UnsupportedMUIReferences_Passed"));
			return;
		}
		MessageAppend(ResourceTag("SiteHealthCheckRule_UnsupportedMUIReferences_FailedHeader"));
		MessageChildrenStart();
		foreach (CultureInfo missingCultureInfo in missingCultureInfos)
		{
			MessageChildStart();
			MessageAppend(FormatTag(ResourceTag("SiteHealthCheckRule_UnsupportedMUIReferences_FailedItem"), StringTag(missingCultureInfo.DisplayName), StringTag(missingCultureInfo.LCID)));
			MessageChildEnd();
		}
		MessageChildrenEnd();
		MessageAppend(ResourceTag("SiteHealthCheckRule_UnsupportedMUIReferences_FailedFooter"));
	}
}
