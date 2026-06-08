using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Xml.XPath;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.SiteHealth;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPSiteHealthUnsupportedLanguagePackReferencesRule : SPSiteHealthNonrepairableRule
{
	private HashSet<int> globalInstalledLCIDs = new HashSet<int>();

	private HashSet<CultureInfo> missingCultureInfos = new HashSet<CultureInfo>();

	public SPSiteHealthUnsupportedLanguagePackReferencesRule(SPSite spSite, IXPathNavigable metadata)
		: base(spSite, metadata, new Guid("99C946F7-5751-417c-89D3-B9C8BB2D1F66"), "SiteHealthCheckRule_UnsupportedLanguagePackReferences", "WSSEndUser_SHCRUnsupportedLPK")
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
		return GenerateResult((missingCultureInfos.Count > 0) ? SPSiteHealthStatusType.FailedError : SPSiteHealthStatusType.Passed);
	}

	protected override void Clear()
	{
		missingCultureInfos.Clear();
	}

	protected override void ProcessWeb(SPWeb spWeb)
	{
		CultureInfo languageCulture = spWeb.LanguageCulture;
		if (!globalInstalledLCIDs.Contains(languageCulture.LCID))
		{
			missingCultureInfos.Add(languageCulture);
		}
	}

	protected override void GenerateMessage()
	{
		if (base.Status == SPSiteHealthStatusType.Passed)
		{
			MessageAppend(ResourceTag("SiteHealthCheckRule_UnsupportedLanguagePackReferences_Passed"));
			return;
		}
		MessageAppend(ResourceTag("SiteHealthCheckRule_UnsupportedLanguagePackReferences_FailedHeader"));
		MessageChildrenStart();
		foreach (CultureInfo missingCultureInfo in missingCultureInfos)
		{
			MessageChildStart();
			MessageAppend(FormatTag(ResourceTag("SiteHealthCheckRule_UnsupportedLanguagePackReferences_FailedItem"), StringTag(missingCultureInfo.DisplayName), StringTag(missingCultureInfo.LCID)));
			MessageChildEnd();
		}
		MessageChildrenEnd();
		MessageAppend(ResourceTag("SiteHealthCheckRule_UnsupportedLanguagePackReferences_FailedFooter"));
	}
}
