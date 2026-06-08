using System;
using System.Collections.Generic;
using System.Data;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000BE8 RID: 3048
	[Obsolete("Site inventory collection is no longer necessary for the new analytics platform.")]
	[Guid("4eef28b4-97d9-4f29-b18e-d75eacd0f1d4")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPSiteInventoryUsageProvider : SPUsageProvider
	{
		// Token: 0x0600833B RID: 33595 RVA: 0x003AC8AD File Offset: 0x003AAAAD
		public SPSiteInventoryUsageProvider()
		{
		}

		// Token: 0x0600833C RID: 33596 RVA: 0x003AC8B5 File Offset: 0x003AAAB5
		public SPSiteInventoryUsageProvider(SPFarm farm)
			: base(farm)
		{
		}

		// Token: 0x170026E6 RID: 9958
		// (get) Token: 0x0600833D RID: 33597 RVA: 0x003AC8BE File Offset: 0x003AAABE
		public override string TableName
		{
			get
			{
				return "SiteInventory";
			}
		}

		// Token: 0x170026E7 RID: 9959
		// (get) Token: 0x0600833E RID: 33598 RVA: 0x003AC8C8 File Offset: 0x003AAAC8
		public override IList<SPColumnDefinition> Columns
		{
			get
			{
				if (this.m_Columns == null)
				{
					this.m_Columns = new List<SPColumnDefinition>
					{
						new SPColumnDefinition("WebApplicationId", SqlDbType.UniqueIdentifier),
						new SPColumnDefinition("ServerUrl", SqlDbType.NVarChar, 256),
						new SPColumnDefinition("SiteId", SqlDbType.UniqueIdentifier),
						new SPColumnDefinition("SiteUrl", SqlDbType.NVarChar, 256),
						new SPColumnDefinition("SiteTemplate", SqlDbType.NVarChar, 256),
						new SPColumnDefinition("SiteSize", SqlDbType.BigInt),
						new SPColumnDefinition("WebId", SqlDbType.UniqueIdentifier),
						new SPColumnDefinition("WebUrl", SqlDbType.NVarChar, 256),
						new SPColumnDefinition("ParentWebId", SqlDbType.UniqueIdentifier),
						new SPColumnDefinition("Metrics", SqlDbType.Xml),
						new SPColumnDefinition("MaxStorage", SqlDbType.BigInt)
					};
				}
				return this.m_Columns;
			}
		}

		// Token: 0x170026E8 RID: 9960
		// (get) Token: 0x0600833F RID: 33599 RVA: 0x003AC9CB File Offset: 0x003AABCB
		public override Type UsageEntryType
		{
			get
			{
				return typeof(SPSiteInventoryUsageEntry);
			}
		}

		// Token: 0x170026E9 RID: 9961
		// (get) Token: 0x06008340 RID: 33600 RVA: 0x003AC9D7 File Offset: 0x003AABD7
		public override bool Hidden
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170026EA RID: 9962
		// (get) Token: 0x06008341 RID: 33601 RVA: 0x003AC9DA File Offset: 0x003AABDA
		public override string Description
		{
			get
			{
				return SPResource.GetString("SPSiteInventoryUsageDefinitionDescription", new object[0]);
			}
		}

		// Token: 0x170026EB RID: 9963
		// (get) Token: 0x06008342 RID: 33602 RVA: 0x003AC9EC File Offset: 0x003AABEC
		public static SPSiteInventoryUsageProvider Local
		{
			get
			{
				return SPUsageDefinition.GetLocal<SPSiteInventoryUsageProvider>();
			}
		}

		// Token: 0x06008343 RID: 33603 RVA: 0x003AC9F4 File Offset: 0x003AABF4
		public override void Update()
		{
			ULS.SendTraceTag(946303345U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Begin Site Inventory Usage Provider update.");
			SPWebService contentService = SPWebService.ContentService;
			if (contentService != null)
			{
				foreach (SPWebApplication spwebApplication in contentService.WebApplications)
				{
					ULS.SendTraceTag(946303346U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Checking if site inventory job in web application '{0}' needs to be updated.", new object[] { spwebApplication.Name });
					SPSiteInventoryCollectionJobDefinition value = spwebApplication.JobDefinitions.GetValue<SPSiteInventoryCollectionJobDefinition>("job-site-inventory-usage-collection");
					if (value != null && value.IsDisabled == this.Enabled)
					{
						ULS.SendTraceTag(946303347U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Updating site inventory job in web application '{0}' (old IsDisabled:{1}).", new object[] { spwebApplication.Name, value.IsDisabled });
						value.IsDisabled = !this.Enabled;
						value.Update();
						ULS.SendTraceTag(946303348U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Updated site inventory job in web application '{0}' (new IsDisabled:{1}).", new object[] { spwebApplication.Name, value.IsDisabled });
					}
				}
			}
			ULS.SendTraceTag(946303349U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Updating Site Inventory Usage Provider...");
			base.Update();
			ULS.SendTraceTag(946303350U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Ended Site Inventory Usage Provider update.");
		}

		// Token: 0x06008344 RID: 33604 RVA: 0x003ACB7C File Offset: 0x003AAD7C
		public override SPUsageEntry ParseLogFileEntry(object[] value)
		{
			return new SPSiteInventoryUsageEntry(value);
		}

		// Token: 0x040049C6 RID: 18886
		private const string ProviderName = "SiteInventory";

		// Token: 0x040049C7 RID: 18887
		private List<SPColumnDefinition> m_Columns;
	}
}
