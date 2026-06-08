using System;
using System.Collections.Generic;
using System.Data;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000C3E RID: 3134
	[Guid("DDA4B9F3-5646-3479-98A5-372594E5E756")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPSqlExceptionsUsageDefinition : SPUsageProvider
	{
		// Token: 0x060086B2 RID: 34482 RVA: 0x003BEF8C File Offset: 0x003BD18C
		public SPSqlExceptionsUsageDefinition()
		{
		}

		// Token: 0x060086B3 RID: 34483 RVA: 0x003BEFB1 File Offset: 0x003BD1B1
		public SPSqlExceptionsUsageDefinition(SPFarm farm)
			: base(farm)
		{
			this.MaxTotalSizeInBytes = 10000000000000L;
		}

		// Token: 0x1700280E RID: 10254
		// (get) Token: 0x060086B4 RID: 34484 RVA: 0x003BEFE6 File Offset: 0x003BD1E6
		public override string TableName
		{
			get
			{
				return "SqlExceptionsData";
			}
		}

		// Token: 0x1700280F RID: 10255
		// (get) Token: 0x060086B5 RID: 34485 RVA: 0x003BEFED File Offset: 0x003BD1ED
		// (set) Token: 0x060086B6 RID: 34486 RVA: 0x003BEFF5 File Offset: 0x003BD1F5
		public bool EnableForSuccessCollection
		{
			get
			{
				return this.m_EnableForSuccessCollection;
			}
			set
			{
				this.m_EnableForSuccessCollection = value;
				this.m_EnableForSuccessCollectionSetTime = DateTime.UtcNow;
			}
		}

		// Token: 0x17002810 RID: 10256
		// (get) Token: 0x060086B7 RID: 34487 RVA: 0x003BF009 File Offset: 0x003BD209
		public DateTime EnableForSuccessCollectionSetTime
		{
			get
			{
				return this.m_EnableForSuccessCollectionSetTime;
			}
		}

		// Token: 0x17002811 RID: 10257
		// (get) Token: 0x060086B8 RID: 34488 RVA: 0x003BF014 File Offset: 0x003BD214
		public override IList<SPColumnDefinition> Columns
		{
			get
			{
				if (this.m_Columns == null)
				{
					this.m_Columns = new List<SPColumnDefinition>
					{
						new SPColumnDefinition("DataSource", SqlDbType.NVarChar, 100),
						new SPColumnDefinition("InitialCatalog", SqlDbType.NVarChar, 100),
						new SPColumnDefinition("UserID", SqlDbType.NVarChar, 100),
						new SPColumnDefinition("ExceptionNumber", SqlDbType.Int),
						new SPColumnDefinition("Count", SqlDbType.Int),
						new SPColumnDefinition("StartTime", SqlDbType.DateTime),
						new SPColumnDefinition("EndTime", SqlDbType.DateTime),
						new SPColumnDefinition("Retried", SqlDbType.Bit),
						new SPColumnDefinition("ProcessName", SqlDbType.NVarChar, 100)
					};
				}
				return this.m_Columns;
			}
		}

		// Token: 0x17002812 RID: 10258
		// (get) Token: 0x060086B9 RID: 34489 RVA: 0x003BF0E4 File Offset: 0x003BD2E4
		public override Type UsageEntryType
		{
			get
			{
				return typeof(SPSqlExceptionsUsageEntry);
			}
		}

		// Token: 0x17002813 RID: 10259
		// (get) Token: 0x060086BA RID: 34490 RVA: 0x003BF0F0 File Offset: 0x003BD2F0
		public override string Description
		{
			get
			{
				return SPResource.GetString("SPSqlExceptionsUsageDefinitionDescription", new object[0]);
			}
		}

		// Token: 0x17002814 RID: 10260
		// (get) Token: 0x060086BB RID: 34491 RVA: 0x003BF102 File Offset: 0x003BD302
		public static SPSqlExceptionsUsageDefinition Local
		{
			get
			{
				if (SPFarm.Local == null || !SPFarm.Local.WasCreated)
				{
					return null;
				}
				return SPUsageDefinition.GetLocal<SPSqlExceptionsUsageDefinition>();
			}
		}

		// Token: 0x060086BC RID: 34492 RVA: 0x003BF124 File Offset: 0x003BD324
		public override SPUsageEntry ParseLogFileEntry(object[] value)
		{
			return new SPSqlExceptionsUsageEntry(value);
		}

		// Token: 0x04004BBD RID: 19389
		private const string ProviderName = "SqlExceptionsData";

		// Token: 0x04004BBE RID: 19390
		[Persisted]
		public int ExceptionThreshold = 500;

		// Token: 0x04004BBF RID: 19391
		[Persisted]
		private bool m_EnableForSuccessCollection = true;

		// Token: 0x04004BC0 RID: 19392
		[Persisted]
		private DateTime m_EnableForSuccessCollectionSetTime = DateTime.MinValue;

		// Token: 0x04004BC1 RID: 19393
		private List<SPColumnDefinition> m_Columns;
	}
}
