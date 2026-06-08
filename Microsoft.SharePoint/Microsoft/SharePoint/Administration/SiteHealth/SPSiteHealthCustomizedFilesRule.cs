using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Security.Permissions;
using System.Xml.XPath;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.SiteHealth
{
	// Token: 0x02003097 RID: 12439
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPSiteHealthCustomizedFilesRule : SPSiteHealthNonrepairableRule
	{
		// Token: 0x0601E1D0 RID: 123344 RVA: 0x00A68E84 File Offset: 0x00A67084
		public SPSiteHealthCustomizedFilesRule(SPSite spSite, IXPathNavigable metadata)
			: base(spSite, metadata, new Guid("CD839B0D-9707-4950-8FAC-F306CB920F6C"), "SiteHealthCheckRule_CustomizedFiles", "WSSEndUser_SHCRCustomizedFiles")
		{
		}

		// Token: 0x0601E1D1 RID: 123345 RVA: 0x00A68EAD File Offset: 0x00A670AD
		public override SPSiteHealthResult Test()
		{
			this.ProcessSite();
			return base.GenerateResult((this.customizedFileUrls.Count <= 0) ? SPSiteHealthStatusType.Passed : SPSiteHealthStatusType.FailedWarning);
		}

		// Token: 0x0601E1D2 RID: 123346 RVA: 0x00A68ECD File Offset: 0x00A670CD
		protected override void Clear()
		{
			this.customizedFileUrls.Clear();
		}

		// Token: 0x0601E1D3 RID: 123347 RVA: 0x00A68EDC File Offset: 0x00A670DC
		private void ProcessSite()
		{
			Guid guid = Guid.Empty;
			using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.UpgradeSite, base.Site.RootWeb))
			{
				int num = 0;
				do
				{
					using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetCustomizedDocumentsInSite(new Guid?(base.Site.ID), new int?(1000), new Guid?(guid)))
					{
						num = 0;
						using (SqlDataReader sqlDataReader = base.Site.SqlSession.ExecuteReader(spsqlCommand))
						{
							while (sqlDataReader.Read())
							{
								guid = sqlDataReader.GetGuid(0);
								string @string = sqlDataReader.GetString(1);
								num++;
								if (!base.RegexExclude(@string))
								{
									this.customizedFileUrls.Add(@string);
								}
							}
						}
					}
				}
				while (num >= 1000);
			}
		}

		// Token: 0x0601E1D4 RID: 123348 RVA: 0x00A68FD4 File Offset: 0x00A671D4
		protected override void GenerateMessage()
		{
			if (base.Status == SPSiteHealthStatusType.Passed)
			{
				base.MessageAppend(new string[] { base.ResourceTag("SiteHealthCheckRule_CustomizedFiles_Passed") });
				return;
			}
			base.MessageAppend(new string[] { base.ResourceTag("SiteHealthCheckRule_CustomizedFiles_FailedHeader") });
			base.MessageChildrenStart();
			foreach (string text in this.customizedFileUrls)
			{
				base.MessageChildStart();
				string fullUrl = SPUtility.GetFullUrl(base.Site, text);
				base.MessageAppend(new string[] { base.FormatTag(base.ResourceTag("SiteHealthCheckRule_CustomizedFiles_FailedItem"), new object[]
				{
					base.StringTag(fullUrl),
					base.HyperlinkTag(base.ResourceTag("SiteHealthCheckRule_CustomizedFiles_FailedItemReset"), "reghost.aspx?Url=" + SPHttpUtility.UrlKeyValueEncode(fullUrl))
				}) });
				base.MessageChildEnd();
			}
			base.MessageChildrenEnd();
			base.MessageAppend(new string[] { base.ResourceTag("SiteHealthCheckRule_CustomizedFiles_FailedFooter") });
		}

		// Token: 0x0401920B RID: 102923
		private List<string> customizedFileUrls = new List<string>();
	}
}
