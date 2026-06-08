using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Xml.XPath;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.SiteHealth
{
	// Token: 0x0200309C RID: 12444
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPSiteHealthMissingTemplatesRule : SPSiteHealthNonrepairableRule
	{
		// Token: 0x0601E1F0 RID: 123376 RVA: 0x00A69B94 File Offset: 0x00A67D94
		public SPSiteHealthMissingTemplatesRule(SPSite spSite, IXPathNavigable metadata)
			: base(spSite, metadata, new Guid("5258CCF5-E7D6-4df7-B8AE-12FCC0513EBD"), "SiteHealthCheckRule_MissingTemplates", "WSSEndUser_SHCRMissingTemplate")
		{
		}

		// Token: 0x0601E1F1 RID: 123377 RVA: 0x00A69BC8 File Offset: 0x00A67DC8
		public override SPSiteHealthResult Test()
		{
			base.ProcessWebs();
			return base.GenerateResult((this.missingWebTemplates.Count <= 0) ? SPSiteHealthStatusType.Passed : SPSiteHealthStatusType.FailedError);
		}

		// Token: 0x0601E1F2 RID: 123378 RVA: 0x00A69BE8 File Offset: 0x00A67DE8
		protected override void Clear()
		{
			this.missingWebTemplates.Clear();
		}

		// Token: 0x0601E1F3 RID: 123379 RVA: 0x00A69BF8 File Offset: 0x00A67DF8
		protected override void ProcessWeb(SPWeb spWeb)
		{
			string webTemplateConfiguration = spWeb.WebTemplateConfiguration;
			if (spWeb.Configuration >= 0 && !this.WebTemplateIsAvailable(spWeb.Language, webTemplateConfiguration))
			{
				this.missingWebTemplates[spWeb.Url] = webTemplateConfiguration;
			}
		}

		// Token: 0x0601E1F4 RID: 123380 RVA: 0x00A69C38 File Offset: 0x00A67E38
		protected override void GenerateMessage()
		{
			if (base.Status == SPSiteHealthStatusType.Passed)
			{
				base.MessageAppend(new string[] { base.ResourceTag("SiteHealthCheckRule_MissingTemplates_Passed") });
				return;
			}
			base.MessageAppend(new string[] { base.ResourceTag("SiteHealthCheckRule_MissingTemplates_FailedHeader") });
			base.MessageChildrenStart();
			foreach (string text in this.missingWebTemplates.Keys)
			{
				base.MessageChildStart();
				base.MessageAppend(new string[] { base.FormatTag(base.ResourceTag("SiteHealthCheckRule_MissingTemplates_FailedItem"), new object[]
				{
					base.StringTag(text),
					base.StringTag(this.missingWebTemplates[text])
				}) });
				base.MessageChildEnd();
			}
			base.MessageChildrenEnd();
			base.MessageAppend(new string[] { base.ResourceTag("SiteHealthCheckRule_MissingTemplates_FailedFooter") });
		}

		// Token: 0x0601E1F5 RID: 123381 RVA: 0x00A69D54 File Offset: 0x00A67F54
		private bool WebTemplateIsAvailable(uint LCID, string webTemplateConfiguration)
		{
			if (!this.availableWebTemplates.ContainsKey(LCID))
			{
				HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
				this.availableWebTemplates[LCID] = hashSet;
				SPWebTemplateCollection webTemplates = base.Site.GetWebTemplates(LCID, 15);
				foreach (object obj in webTemplates)
				{
					SPWebTemplate spwebTemplate = (SPWebTemplate)obj;
					if (spwebTemplate.ProductVersion == 15)
					{
						hashSet.Add(spwebTemplate.Name);
					}
				}
			}
			return this.availableWebTemplates[LCID].Contains(webTemplateConfiguration);
		}

		// Token: 0x04019215 RID: 102933
		private Dictionary<uint, HashSet<string>> availableWebTemplates = new Dictionary<uint, HashSet<string>>();

		// Token: 0x04019216 RID: 102934
		private Dictionary<string, string> missingWebTemplates = new Dictionary<string, string>();
	}
}
