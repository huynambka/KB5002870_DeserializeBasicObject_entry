using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Xml.XPath;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.SiteHealth
{
	// Token: 0x0200309D RID: 12445
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPSiteHealthUnsupportedLanguagePackReferencesRule : SPSiteHealthNonrepairableRule
	{
		// Token: 0x0601E1F6 RID: 123382 RVA: 0x00A69E04 File Offset: 0x00A68004
		public SPSiteHealthUnsupportedLanguagePackReferencesRule(SPSite spSite, IXPathNavigable metadata)
			: base(spSite, metadata, new Guid("99C946F7-5751-417c-89D3-B9C8BB2D1F66"), "SiteHealthCheckRule_UnsupportedLanguagePackReferences", "WSSEndUser_SHCRUnsupportedLPK")
		{
			SPLanguageCollection globalInstalledLanguages = SPLanguageSettings.GetGlobalInstalledLanguages(15);
			foreach (object obj in globalInstalledLanguages)
			{
				SPLanguage splanguage = (SPLanguage)obj;
				this.globalInstalledLCIDs.Add(splanguage.LCID);
			}
		}

		// Token: 0x0601E1F7 RID: 123383 RVA: 0x00A69EA0 File Offset: 0x00A680A0
		public override SPSiteHealthResult Test()
		{
			base.ProcessWebs();
			return base.GenerateResult((this.missingCultureInfos.Count <= 0) ? SPSiteHealthStatusType.Passed : SPSiteHealthStatusType.FailedError);
		}

		// Token: 0x0601E1F8 RID: 123384 RVA: 0x00A69EC0 File Offset: 0x00A680C0
		protected override void Clear()
		{
			this.missingCultureInfos.Clear();
		}

		// Token: 0x0601E1F9 RID: 123385 RVA: 0x00A69ED0 File Offset: 0x00A680D0
		protected override void ProcessWeb(SPWeb spWeb)
		{
			CultureInfo languageCulture = spWeb.LanguageCulture;
			if (!this.globalInstalledLCIDs.Contains(languageCulture.LCID))
			{
				this.missingCultureInfos.Add(languageCulture);
			}
		}

		// Token: 0x0601E1FA RID: 123386 RVA: 0x00A69F04 File Offset: 0x00A68104
		protected override void GenerateMessage()
		{
			if (base.Status == SPSiteHealthStatusType.Passed)
			{
				base.MessageAppend(new string[] { base.ResourceTag("SiteHealthCheckRule_UnsupportedLanguagePackReferences_Passed") });
				return;
			}
			base.MessageAppend(new string[] { base.ResourceTag("SiteHealthCheckRule_UnsupportedLanguagePackReferences_FailedHeader") });
			base.MessageChildrenStart();
			foreach (CultureInfo cultureInfo in this.missingCultureInfos)
			{
				base.MessageChildStart();
				base.MessageAppend(new string[] { base.FormatTag(base.ResourceTag("SiteHealthCheckRule_UnsupportedLanguagePackReferences_FailedItem"), new object[]
				{
					base.StringTag(cultureInfo.DisplayName),
					base.StringTag(cultureInfo.LCID)
				}) });
				base.MessageChildEnd();
			}
			base.MessageChildrenEnd();
			base.MessageAppend(new string[] { base.ResourceTag("SiteHealthCheckRule_UnsupportedLanguagePackReferences_FailedFooter") });
		}

		// Token: 0x04019217 RID: 102935
		private HashSet<int> globalInstalledLCIDs = new HashSet<int>();

		// Token: 0x04019218 RID: 102936
		private HashSet<CultureInfo> missingCultureInfos = new HashSet<CultureInfo>();
	}
}
