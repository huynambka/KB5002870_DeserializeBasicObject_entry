using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Xml.XPath;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.SiteHealth
{
	// Token: 0x0200309B RID: 12443
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPSiteHealthMissingParentContentTypeRule : SPSiteHealthNonrepairableRule
	{
		// Token: 0x0601E1EB RID: 123371 RVA: 0x00A69915 File Offset: 0x00A67B15
		public SPSiteHealthMissingParentContentTypeRule(SPSite spSite, IXPathNavigable metadata)
			: base(spSite, metadata, new Guid("A9A6769F-7289-4B9F-AE7F-5DB4B997D284"), "SiteHealthCheckRule_MissingParentContentType", "WSSEndUser_SHCRMissingParentContentType")
		{
		}

		// Token: 0x0601E1EC RID: 123372 RVA: 0x00A6993E File Offset: 0x00A67B3E
		public override SPSiteHealthResult Test()
		{
			base.ProcessWebs();
			return base.GenerateResult((this.orphanedChildren.Count <= 0) ? SPSiteHealthStatusType.Passed : SPSiteHealthStatusType.FailedWarning);
		}

		// Token: 0x0601E1ED RID: 123373 RVA: 0x00A6995E File Offset: 0x00A67B5E
		protected override void Clear()
		{
			this.orphanedChildren.Clear();
		}

		// Token: 0x0601E1EE RID: 123374 RVA: 0x00A6996C File Offset: 0x00A67B6C
		protected override void ProcessWeb(SPWeb spWeb)
		{
			Dictionary<string, string> contentTypesById = base.GetContentTypesById(spWeb.Language);
			HashSet<string> hashSet = null;
			foreach (object obj in spWeb.ContentTypes)
			{
				SPContentType spcontentType = (SPContentType)obj;
				if (spcontentType.Parent != null)
				{
					string text = spcontentType.Parent.StringId.ToUpperInvariant();
					if (!contentTypesById.ContainsKey(text))
					{
						if (hashSet == null)
						{
							hashSet = new HashSet<string>();
							foreach (object obj2 in spWeb.AvailableContentTypes)
							{
								SPContentType spcontentType2 = (SPContentType)obj2;
								hashSet.Add(spcontentType2.StringId.ToUpperInvariant());
							}
						}
						if (!hashSet.Contains(text))
						{
							this.orphanedChildren.Add(spcontentType);
						}
					}
				}
			}
		}

		// Token: 0x0601E1EF RID: 123375 RVA: 0x00A69A7C File Offset: 0x00A67C7C
		protected override void GenerateMessage()
		{
			if (base.Status == SPSiteHealthStatusType.Passed)
			{
				base.MessageAppend(new string[] { base.ResourceTag("SiteHealthCheckRule_MissingParentContentType_Passed") });
				return;
			}
			base.MessageAppend(new string[] { base.ResourceTag("SiteHealthCheckRule_MissingParentContentType_FailedHeader") });
			base.MessageChildrenStart();
			foreach (SPContentType spcontentType in this.orphanedChildren)
			{
				base.MessageChildStart();
				base.MessageAppend(new string[] { base.FormatTag(base.ResourceTag("SiteHealthCheckRule_MissingParentContentType_FailedItem"), new object[]
				{
					base.StringTag(spcontentType.Parent.Name),
					base.StringTag(spcontentType.Name)
				}) });
				base.MessageChildEnd();
			}
			base.MessageChildrenEnd();
			base.MessageAppend(new string[] { base.ResourceTag("SiteHealthCheckRule_MissingParentContentType_FailedFooter") });
		}

		// Token: 0x04019214 RID: 102932
		private List<SPContentType> orphanedChildren = new List<SPContentType>();
	}
}
