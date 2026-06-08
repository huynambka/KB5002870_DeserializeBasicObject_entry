using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000690 RID: 1680
	internal sealed class SPAppStatisticsProvider : SPUsageProvider
	{
		// Token: 0x06004242 RID: 16962 RVA: 0x0020ED2C File Offset: 0x0020CF2C
		public SPAppStatisticsProvider()
		{
			this.columns = new Lazy<List<SPColumnDefinition>>(new Func<List<SPColumnDefinition>>(SPAppStatisticsProvider.GetColumns));
		}

		// Token: 0x06004243 RID: 16963 RVA: 0x0020ED4B File Offset: 0x0020CF4B
		public SPAppStatisticsProvider(SPFarm farm)
			: base(farm)
		{
			this.columns = new Lazy<List<SPColumnDefinition>>(new Func<List<SPColumnDefinition>>(SPAppStatisticsProvider.GetColumns));
		}

		// Token: 0x17001240 RID: 4672
		// (get) Token: 0x06004244 RID: 16964 RVA: 0x0020ED6B File Offset: 0x0020CF6B
		public override string TableName
		{
			get
			{
				return "AppStatistics";
			}
		}

		// Token: 0x17001241 RID: 4673
		// (get) Token: 0x06004245 RID: 16965 RVA: 0x0020ED72 File Offset: 0x0020CF72
		public override IList<SPColumnDefinition> Columns
		{
			get
			{
				return this.columns.Value;
			}
		}

		// Token: 0x17001242 RID: 4674
		// (get) Token: 0x06004246 RID: 16966 RVA: 0x0020ED7F File Offset: 0x0020CF7F
		public override string Description
		{
			get
			{
				return SPResource.GetString("SPAppStatisticsProviderDescription", new object[0]);
			}
		}

		// Token: 0x17001243 RID: 4675
		// (get) Token: 0x06004247 RID: 16967 RVA: 0x0020ED91 File Offset: 0x0020CF91
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("SPAppStatisticsProviderTitle", new object[0]);
			}
		}

		// Token: 0x17001244 RID: 4676
		// (get) Token: 0x06004248 RID: 16968 RVA: 0x0020EDA3 File Offset: 0x0020CFA3
		public override Type UsageEntryType
		{
			get
			{
				return typeof(SPAppStatisticsEntry);
			}
		}

		// Token: 0x17001245 RID: 4677
		// (get) Token: 0x06004249 RID: 16969 RVA: 0x0020EDAF File Offset: 0x0020CFAF
		public static SPAppStatisticsProvider Local
		{
			get
			{
				return SPUsageDefinition.GetLocal<SPAppStatisticsProvider>();
			}
		}

		// Token: 0x0600424A RID: 16970 RVA: 0x0020EDB8 File Offset: 0x0020CFB8
		private static List<SPColumnDefinition> GetColumns()
		{
			return new List<SPColumnDefinition>
			{
				new SPColumnDefinition("SubscriptionId", SqlDbType.VarBinary, 16),
				new SPColumnDefinition("DatabaseId", SqlDbType.NVarChar, 128),
				new SPColumnDefinition("InstanceId", SqlDbType.UniqueIdentifier),
				new SPColumnDefinition("ServerId", SqlDbType.NVarChar, 128),
				new SPColumnDefinition("PackageSource", SqlDbType.TinyInt),
				new SPColumnDefinition("AppTemplateId", SqlDbType.Int),
				new SPColumnDefinition("Url", SqlDbType.NVarChar, 260),
				new SPColumnDefinition("ServerName", SqlDbType.NVarChar, 128),
				new SPColumnDefinition("WebId", SqlDbType.UniqueIdentifier),
				new SPColumnDefinition("LastAccessedDate", SqlDbType.DateTime),
				new SPColumnDefinition("StorageState", SqlDbType.NVarChar, 32),
				new SPColumnDefinition("Status", SqlDbType.NVarChar, 32),
				new SPColumnDefinition("CreationTime", SqlDbType.DateTime),
				new SPColumnDefinition("InError", SqlDbType.Bit),
				new SPColumnDefinition("SiteId", SqlDbType.UniqueIdentifier),
				new SPColumnDefinition("HostHeader", SqlDbType.NVarChar, 260),
				new SPColumnDefinition("AppTitle", SqlDbType.NVarChar, 255)
			};
		}

		// Token: 0x0600424B RID: 16971 RVA: 0x0020EF20 File Offset: 0x0020D120
		public void WriteUsageEntry(Dictionary<string, object> properties)
		{
			SPUsageManager local = SPUsageManager.Local;
			if (local != null)
			{
				List<object> values = this.GetValues(properties);
				SPAppStatisticsEntry spappStatisticsEntry = new SPAppStatisticsEntry(values);
				if (!local.LogUsage(spappStatisticsEntry))
				{
					ULS.SendTraceTag(2404608U, ULSCatBase.msoulscat_Unknown, ULSTraceLevel.Verbose, "SPAppStatisticsProvider: Writing usage log failed.");
				}
			}
		}

		// Token: 0x0600424C RID: 16972 RVA: 0x0020EF6C File Offset: 0x0020D16C
		private List<object> GetValues(Dictionary<string, object> properties)
		{
			List<object> list = new List<object>(this.Columns.Count);
			for (int i = 0; i < this.Columns.Count; i++)
			{
				object obj;
				properties.TryGetValue(this.Columns[i].Name, out obj);
				list.Add(obj);
			}
			return list;
		}

		// Token: 0x0600424D RID: 16973 RVA: 0x0020EFC5 File Offset: 0x0020D1C5
		public override SPUsageEntry ParseLogFileEntry(object[] values)
		{
			return new SPAppStatisticsEntry(values);
		}

		// Token: 0x04002A79 RID: 10873
		private const string UsageTableName = "AppStatistics";

		// Token: 0x04002A7A RID: 10874
		private readonly Lazy<List<SPColumnDefinition>> columns;
	}
}
