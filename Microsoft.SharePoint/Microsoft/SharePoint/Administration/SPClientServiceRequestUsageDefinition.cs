using System;
using System.Collections.Generic;
using System.Data;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000C0B RID: 3083
	[Guid("27ab43a3-8a36-409b-adba-c586e7dd5b51")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPClientServiceRequestUsageDefinition : SPUsageProvider
	{
		// Token: 0x060084D2 RID: 34002 RVA: 0x003B4438 File Offset: 0x003B2638
		public SPClientServiceRequestUsageDefinition()
		{
		}

		// Token: 0x060084D3 RID: 34003 RVA: 0x003B4440 File Offset: 0x003B2640
		public SPClientServiceRequestUsageDefinition(SPFarm farm)
			: base(farm)
		{
			this.UsageDatabaseEnabled = false;
		}

		// Token: 0x1700277F RID: 10111
		// (get) Token: 0x060084D4 RID: 34004 RVA: 0x003B4450 File Offset: 0x003B2650
		public override string TableName
		{
			get
			{
				return "ClientServiceRequestUsage";
			}
		}

		// Token: 0x17002780 RID: 10112
		// (get) Token: 0x060084D5 RID: 34005 RVA: 0x003B4458 File Offset: 0x003B2658
		public override IList<SPColumnDefinition> Columns
		{
			get
			{
				if (this.m_Columns == null)
				{
					this.m_Columns = new List<SPColumnDefinition>
					{
						new SPColumnDefinition("ClientTag", SqlDbType.NVarChar, 32),
						new SPColumnDefinition("UserAgent", SqlDbType.NVarChar, 512),
						new SPColumnDefinition("RequestId", SqlDbType.UniqueIdentifier),
						new SPColumnDefinition("AppId", SqlDbType.NVarChar, 256),
						new SPColumnDefinition("IsRestRequest", SqlDbType.Bit),
						new SPColumnDefinition("StartTime", SqlDbType.DateTime),
						new SPColumnDefinition("Duration", SqlDbType.BigInt),
						new SPColumnDefinition("ActionCount", SqlDbType.BigInt),
						new SPColumnDefinition("ExceptionDetails", SqlDbType.NVarChar, 3800),
						new SPColumnDefinition("RequestUrl", SqlDbType.NVarChar, 260),
						new SPColumnDefinition("ErrorCode", SqlDbType.Int),
						new SPColumnDefinition("AppTitle", SqlDbType.NVarChar, 256),
						new SPColumnDefinition("ProductId", SqlDbType.UniqueIdentifier),
						new SPColumnDefinition("AssetId", SqlDbType.NVarChar, 16),
						new SPColumnDefinition("ContentMarket", SqlDbType.NVarChar, 10),
						new SPColumnDefinition("AppSource", SqlDbType.TinyInt),
						new SPColumnDefinition("ApplicationName", SqlDbType.NVarChar, 256),
						new SPColumnDefinition("IfMatchHeader", SqlDbType.NVarChar, 512),
						new SPColumnDefinition("ContentTypeHeader", SqlDbType.NVarChar, 256),
						new SPColumnDefinition("AcceptHeader", SqlDbType.NVarChar, 256),
						new SPColumnDefinition("HttpMethod", SqlDbType.NVarChar, 32)
					};
				}
				return this.m_Columns;
			}
		}

		// Token: 0x17002781 RID: 10113
		// (get) Token: 0x060084D6 RID: 34006 RVA: 0x003B462D File Offset: 0x003B282D
		public override Type UsageEntryType
		{
			get
			{
				return typeof(SPClientServiceRequestUsageEntry);
			}
		}

		// Token: 0x17002782 RID: 10114
		// (get) Token: 0x060084D7 RID: 34007 RVA: 0x003B4639 File Offset: 0x003B2839
		public override string Description
		{
			get
			{
				return SPResource.GetString("SPClientServiceRequestUsageDefinitionDescription", new object[0]);
			}
		}

		// Token: 0x17002783 RID: 10115
		// (get) Token: 0x060084D8 RID: 34008 RVA: 0x003B464B File Offset: 0x003B284B
		public static SPClientServiceRequestUsageDefinition Local
		{
			get
			{
				return SPUsageDefinition.GetLocal<SPClientServiceRequestUsageDefinition>();
			}
		}

		// Token: 0x060084D9 RID: 34009 RVA: 0x003B4652 File Offset: 0x003B2852
		public override SPUsageEntry ParseLogFileEntry(object[] value)
		{
			return new SPClientServiceRequestUsageEntry(value);
		}

		// Token: 0x04004A92 RID: 19090
		private const string ProviderName = "ClientServiceRequestUsage";

		// Token: 0x04004A93 RID: 19091
		private List<SPColumnDefinition> m_Columns;
	}
}
