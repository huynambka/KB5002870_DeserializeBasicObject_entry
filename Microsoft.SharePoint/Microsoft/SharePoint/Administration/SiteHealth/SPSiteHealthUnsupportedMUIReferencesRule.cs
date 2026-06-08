using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Xml.XPath;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.SiteHealth
{
	// Token: 0x0200309E RID: 12446
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPSiteHealthUnsupportedMUIReferencesRule : SPSiteHealthNonrepairableRule
	{
		// Token: 0x0601E1FB RID: 123387 RVA: 0x00A6A01C File Offset: 0x00A6821C
		public SPSiteHealthUnsupportedMUIReferencesRule(SPSite spSite, IXPathNavigable metadata)
			: base(spSite, metadata, new Guid("6DA06AAB-C539-4e0d-B111-B1DA4408859A"), "SiteHealthCheckRule_UnsupportedMUIReferences", "WSSEndUser_SHCRUnsupportedMUI")
		{
			SPLanguageCollection globalInstalledLanguages = SPLanguageSettings.GetGlobalInstalledLanguages(15);
			foreach (object obj in globalInstalledLanguages)
			{
				SPLanguage splanguage = (SPLanguage)obj;
				this.globalInstalledLCIDs.Add(splanguage.LCID);
			}
		}

		// Token: 0x0601E1FC RID: 123388 RVA: 0x00A6A0B8 File Offset: 0x00A682B8
		public override SPSiteHealthResult Test()
		{
			base.ProcessWebs();
			return base.GenerateResult((this.missingCultureInfos.Count <= 0) ? SPSiteHealthStatusType.Passed : SPSiteHealthStatusType.FailedWarning);
		}

		// Token: 0x0601E1FD RID: 123389 RVA: 0x00A6A0D8 File Offset: 0x00A682D8
		protected override void Clear()
		{
			this.missingCultureInfos.Clear();
		}

		// Token: 0x0601E1FE RID: 123390 RVA: 0x00A6A0E8 File Offset: 0x00A682E8
		protected override void ProcessWeb(SPWeb spWeb)
		{
			foreach (CultureInfo cultureInfo in spWeb.SupportedUICultures)
			{
				if (!this.globalInstalledLCIDs.Contains(cultureInfo.LCID))
				{
					this.missingCultureInfos.Add(cultureInfo);
				}
			}
		}

		// Token: 0x0601E1FF RID: 123391 RVA: 0x00A6A150 File Offset: 0x00A68350
		protected override void GenerateMessage()
		{
			if (base.Status == SPSiteHealthStatusType.Passed)
			{
				base.MessageAppend(new string[] { base.ResourceTag("SiteHealthCheckRule_UnsupportedMUIReferences_Passed") });
				return;
			}
			base.MessageAppend(new string[] { base.ResourceTag("SiteHealthCheckRule_UnsupportedMUIReferences_FailedHeader") });
			base.MessageChildrenStart();
			foreach (CultureInfo cultureInfo in this.missingCultureInfos)
			{
				base.MessageChildStart();
				base.MessageAppend(new string[] { base.FormatTag(base.ResourceTag("SiteHealthCheckRule_UnsupportedMUIReferences_FailedItem"), new object[]
				{
					base.StringTag(cultureInfo.DisplayName),
					base.StringTag(cultureInfo.LCID)
				}) });
				base.MessageChildEnd();
			}
			base.MessageChildrenEnd();
			base.MessageAppend(new string[] { base.ResourceTag("SiteHealthCheckRule_UnsupportedMUIReferences_FailedFooter") });
		}

		// Token: 0x04019219 RID: 102937
		private HashSet<int> globalInstalledLCIDs = new HashSet<int>();

		// Token: 0x0401921A RID: 102938
		private HashSet<CultureInfo> missingCultureInfos = new HashSet<CultureInfo>();
	}
}
