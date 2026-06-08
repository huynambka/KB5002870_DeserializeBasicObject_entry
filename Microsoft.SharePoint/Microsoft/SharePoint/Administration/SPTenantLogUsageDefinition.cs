using System;
using System.Collections.Generic;
using System.Data;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000BF3 RID: 3059
	[Guid("C9B49AD1-EF35-4822-B246-69F925744DED")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal sealed class SPTenantLogUsageDefinition : SPUsageProvider
	{
		// Token: 0x060083CA RID: 33738 RVA: 0x003AE9F3 File Offset: 0x003ACBF3
		public SPTenantLogUsageDefinition()
		{
		}

		// Token: 0x060083CB RID: 33739 RVA: 0x003AEA06 File Offset: 0x003ACC06
		public SPTenantLogUsageDefinition(SPFarm farm)
			: base(farm)
		{
		}

		// Token: 0x1700271D RID: 10013
		// (get) Token: 0x060083CC RID: 33740 RVA: 0x003AEA1A File Offset: 0x003ACC1A
		public override string TableName
		{
			get
			{
				return "TenantLog";
			}
		}

		// Token: 0x1700271E RID: 10014
		// (get) Token: 0x060083CD RID: 33741 RVA: 0x003AEA24 File Offset: 0x003ACC24
		public override IList<SPColumnDefinition> Columns
		{
			get
			{
				if (this.m_Columns == null)
				{
					this.m_Columns = new List<SPColumnDefinition>
					{
						new SPColumnDefinition("CategoryId", SqlDbType.Int),
						new SPColumnDefinition("Message", SqlDbType.NVarChar, 1024),
						new SPColumnDefinition("Source", SqlDbType.Int)
					};
				}
				return this.m_Columns;
			}
		}

		// Token: 0x1700271F RID: 10015
		// (get) Token: 0x060083CE RID: 33742 RVA: 0x003AEA85 File Offset: 0x003ACC85
		public override Type UsageEntryType
		{
			get
			{
				return typeof(SPTenantLogUsageEntry);
			}
		}

		// Token: 0x17002720 RID: 10016
		// (get) Token: 0x060083CF RID: 33743 RVA: 0x003AEA91 File Offset: 0x003ACC91
		public override string Description
		{
			get
			{
				return SPResource.GetString("SPTenantLogUsageDefinitionDescription", new object[0]);
			}
		}

		// Token: 0x17002721 RID: 10017
		// (get) Token: 0x060083D0 RID: 33744 RVA: 0x003AEAA3 File Offset: 0x003ACCA3
		public static SPTenantLogUsageDefinition Local
		{
			get
			{
				return SPUsageDefinition.GetLocal<SPTenantLogUsageDefinition>();
			}
		}

		// Token: 0x17002722 RID: 10018
		// (get) Token: 0x060083D1 RID: 33745 RVA: 0x003AEAAA File Offset: 0x003ACCAA
		// (set) Token: 0x060083D2 RID: 33746 RVA: 0x003AEAB2 File Offset: 0x003ACCB2
		internal DateTime LatestLogCollectionTimeInUtc
		{
			get
			{
				return this.m_LatestLogCollectionTimeInUtc;
			}
			set
			{
				this.m_LatestLogCollectionTimeInUtc = value;
			}
		}

		// Token: 0x060083D3 RID: 33747 RVA: 0x003AEABC File Offset: 0x003ACCBC
		public override void OnProvisioning()
		{
			base.OnProvisioning();
			SPTenantLogUtility.CreateIndex("IX_TenantLog_SiteSubscriptionId", new List<SPColumnDefinition>
			{
				new SPColumnDefinition("SiteSubscriptionId", SqlDbType.UniqueIdentifier),
				new SPColumnDefinition("LogTime", SqlDbType.DateTime, 0, false)
			});
			SPTenantLogUtility.CreateIndex("IX_TenantLog_CorrelationId", new List<SPColumnDefinition>
			{
				new SPColumnDefinition("CorrelationId", SqlDbType.UniqueIdentifier),
				new SPColumnDefinition("SiteSubscriptionId", SqlDbType.UniqueIdentifier),
				new SPColumnDefinition("LogTime", SqlDbType.DateTime, 0, false)
			});
			SPTenantLogUtility.CreateIndex("IX_TenantLog_UserLogin", new List<SPColumnDefinition>
			{
				new SPColumnDefinition("UserLogin", SqlDbType.NVarChar, 300),
				new SPColumnDefinition("SiteSubscriptionId", SqlDbType.UniqueIdentifier),
				new SPColumnDefinition("LogTime", SqlDbType.DateTime, 0, false)
			});
			SPTenantLogUtility.CreateTVFs();
		}

		// Token: 0x060083D4 RID: 33748 RVA: 0x003AEB9F File Offset: 0x003ACD9F
		public override SPUsageEntry ParseLogFileEntry(object[] value)
		{
			return new SPTenantLogUsageEntry(value);
		}

		// Token: 0x04004A0B RID: 18955
		private const string ProviderName = "TenantLog";

		// Token: 0x04004A0C RID: 18956
		private List<SPColumnDefinition> m_Columns;

		// Token: 0x04004A0D RID: 18957
		[Persisted]
		private DateTime m_LatestLogCollectionTimeInUtc = DateTime.MinValue;
	}
}
