using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Threading;
using System.Xml.XPath;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.SiteHealth
{
	// Token: 0x02003095 RID: 12437
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPSiteHealthConflictingContentTypeRule : SPSiteHealthNonrepairableRule
	{
		// Token: 0x0601E1C9 RID: 123337 RVA: 0x00A68C04 File Offset: 0x00A66E04
		public SPSiteHealthConflictingContentTypeRule(SPSite spSite, IXPathNavigable metadata)
			: base(spSite, metadata, new Guid("BEFE203B-A8C0-48C2-B5F0-27C10F9E1622"), "SiteHealthCheckRule_ConflictingContentType", "WSSEndUser_SHCRContentTypeConflict")
		{
		}

		// Token: 0x0601E1CA RID: 123338 RVA: 0x00A68C2D File Offset: 0x00A66E2D
		public override SPSiteHealthResult Test()
		{
			base.ProcessWebs();
			return base.GenerateResult((this.conflictingContentTypeNames.Count <= 0) ? SPSiteHealthStatusType.Passed : SPSiteHealthStatusType.FailedWarning);
		}

		// Token: 0x0601E1CB RID: 123339 RVA: 0x00A68C4D File Offset: 0x00A66E4D
		protected override void Clear()
		{
			this.conflictingContentTypeNames.Clear();
		}

		// Token: 0x0601E1CC RID: 123340 RVA: 0x00A68C5C File Offset: 0x00A66E5C
		protected override void ProcessWeb(SPWeb spWeb)
		{
			Dictionary<string, string> contentTypesByName = base.GetContentTypesByName(spWeb.Language);
			foreach (object obj in spWeb.ContentTypes)
			{
				SPContentType spcontentType = (SPContentType)obj;
				CultureInfo currentUICulture = Thread.CurrentThread.CurrentUICulture;
				string name;
				try
				{
					Thread.CurrentThread.CurrentUICulture = spWeb.UICulture;
					name = spcontentType.Name;
				}
				finally
				{
					Thread.CurrentThread.CurrentUICulture = currentUICulture;
				}
				if (contentTypesByName.ContainsKey(name) && !contentTypesByName[name].Equals(spcontentType.StringId.ToUpperInvariant()) && !base.RegexExclude(spcontentType.StringId))
				{
					this.conflictingContentTypeNames.Add(name);
				}
			}
		}

		// Token: 0x0601E1CD RID: 123341 RVA: 0x00A68D40 File Offset: 0x00A66F40
		protected override void GenerateMessage()
		{
			if (base.Status == SPSiteHealthStatusType.Passed)
			{
				base.MessageAppend(new string[] { base.ResourceTag("SiteHealthCheckRule_ConflictingContentType_Passed") });
				return;
			}
			base.MessageAppend(new string[] { base.ResourceTag("SiteHealthCheckRule_ConflictingContentType_FailedHeader") });
			base.MessageChildrenStart();
			foreach (string text in this.conflictingContentTypeNames)
			{
				base.MessageChildStart();
				base.MessageAppend(new string[] { base.FormatTag(base.ResourceTag("SiteHealthCheckRule_ConflictingContentType_FailedItem"), new object[] { base.StringTag(text) }) });
				base.MessageChildEnd();
			}
			base.MessageChildrenEnd();
			base.MessageAppend(new string[] { base.ResourceTag("SiteHealthCheckRule_ConflictingContentType_FailedFooter") });
		}

		// Token: 0x0401920A RID: 102922
		private HashSet<string> conflictingContentTypeNames = new HashSet<string>();
	}
}
