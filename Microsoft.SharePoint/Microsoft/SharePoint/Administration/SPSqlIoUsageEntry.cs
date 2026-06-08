using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000C41 RID: 3137
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	public sealed class SPSqlIoUsageEntry : SPUsageEntry, ISerializableUsageEntry
	{
		// Token: 0x060086DC RID: 34524 RVA: 0x003BF51C File Offset: 0x003BD71C
		internal SPSqlIoUsageEntry()
		{
		}

		// Token: 0x060086DD RID: 34525 RVA: 0x003BF524 File Offset: 0x003BD724
		internal SPSqlIoUsageEntry(SPKeyValuePairSerializationInfo info)
		{
			info.TryGetValue<string>("DatabaseName", out this.m_Database);
			info.TryGetValue<string>("Table Name", out this.m_Table);
			info.TryGetValue<string>("Caller", out this.m_Caller);
			info.TryGetValue<string>("Agent", out this.m_Agent);
			info.TryGetValue<long>("LogicalReads", out this.m_LogicalReads);
			info.TryGetValue<long>("LogicalLobReads", out this.m_LogicalLobReads);
			info.TryGetValue<long>("PhysicalReads", out this.m_PhysicalReads);
			info.TryGetValue<long>("PhysicalLobReads", out this.m_PhysicalLobReads);
		}

		// Token: 0x060086DE RID: 34526 RVA: 0x003BF5C8 File Offset: 0x003BD7C8
		public SPSqlIoUsageEntry(object[] value)
			: base(value)
		{
			this.m_Database = (string)value[SPUsageEntry.CommonColumnCount];
			this.m_Table = (string)value[SPUsageEntry.CommonColumnCount + 1];
			this.m_Caller = (string)value[SPUsageEntry.CommonColumnCount + 2];
			this.m_Agent = (string)value[SPUsageEntry.CommonColumnCount + 3];
			this.m_LogicalReads = (long)value[SPUsageEntry.CommonColumnCount + 4];
			this.m_LogicalLobReads = (long)value[SPUsageEntry.CommonColumnCount + 5];
			this.m_PhysicalReads = (long)value[SPUsageEntry.CommonColumnCount + 6];
			this.m_PhysicalLobReads = (long)value[SPUsageEntry.CommonColumnCount + 7];
		}

		// Token: 0x17002824 RID: 10276
		// (get) Token: 0x060086DF RID: 34527 RVA: 0x003BF67A File Offset: 0x003BD87A
		public override Type ParentType
		{
			get
			{
				return typeof(SPSqlIoUsageDefinition);
			}
		}

		// Token: 0x17002825 RID: 10277
		// (get) Token: 0x060086E0 RID: 34528 RVA: 0x003BF686 File Offset: 0x003BD886
		// (set) Token: 0x060086E1 RID: 34529 RVA: 0x003BF68E File Offset: 0x003BD88E
		public string Database
		{
			get
			{
				return this.m_Database;
			}
			set
			{
				this.m_Database = value;
			}
		}

		// Token: 0x17002826 RID: 10278
		// (get) Token: 0x060086E2 RID: 34530 RVA: 0x003BF697 File Offset: 0x003BD897
		// (set) Token: 0x060086E3 RID: 34531 RVA: 0x003BF69F File Offset: 0x003BD89F
		public string Table
		{
			get
			{
				return this.m_Table;
			}
			set
			{
				this.m_Table = value;
			}
		}

		// Token: 0x17002827 RID: 10279
		// (get) Token: 0x060086E4 RID: 34532 RVA: 0x003BF6A8 File Offset: 0x003BD8A8
		// (set) Token: 0x060086E5 RID: 34533 RVA: 0x003BF6B0 File Offset: 0x003BD8B0
		public string Caller
		{
			get
			{
				return this.m_Caller;
			}
			set
			{
				this.m_Caller = value;
			}
		}

		// Token: 0x17002828 RID: 10280
		// (get) Token: 0x060086E6 RID: 34534 RVA: 0x003BF6B9 File Offset: 0x003BD8B9
		// (set) Token: 0x060086E7 RID: 34535 RVA: 0x003BF6C1 File Offset: 0x003BD8C1
		public string Agent
		{
			get
			{
				return this.m_Agent;
			}
			set
			{
				this.m_Agent = value;
			}
		}

		// Token: 0x17002829 RID: 10281
		// (get) Token: 0x060086E8 RID: 34536 RVA: 0x003BF6CA File Offset: 0x003BD8CA
		// (set) Token: 0x060086E9 RID: 34537 RVA: 0x003BF6D2 File Offset: 0x003BD8D2
		public long LogicalReads
		{
			get
			{
				return this.m_LogicalReads;
			}
			set
			{
				this.m_LogicalReads = value;
			}
		}

		// Token: 0x1700282A RID: 10282
		// (get) Token: 0x060086EA RID: 34538 RVA: 0x003BF6DB File Offset: 0x003BD8DB
		// (set) Token: 0x060086EB RID: 34539 RVA: 0x003BF6E3 File Offset: 0x003BD8E3
		public long LogicalLobReads
		{
			get
			{
				return this.m_LogicalLobReads;
			}
			set
			{
				this.m_LogicalLobReads = value;
			}
		}

		// Token: 0x1700282B RID: 10283
		// (get) Token: 0x060086EC RID: 34540 RVA: 0x003BF6EC File Offset: 0x003BD8EC
		// (set) Token: 0x060086ED RID: 34541 RVA: 0x003BF6F4 File Offset: 0x003BD8F4
		public long PhysicalReads
		{
			get
			{
				return this.m_PhysicalReads;
			}
			set
			{
				this.m_PhysicalReads = value;
			}
		}

		// Token: 0x1700282C RID: 10284
		// (get) Token: 0x060086EE RID: 34542 RVA: 0x003BF6FD File Offset: 0x003BD8FD
		// (set) Token: 0x060086EF RID: 34543 RVA: 0x003BF705 File Offset: 0x003BD905
		public long PhysicalLobReads
		{
			get
			{
				return this.m_PhysicalLobReads;
			}
			set
			{
				this.m_PhysicalLobReads = value;
			}
		}

		// Token: 0x060086F0 RID: 34544 RVA: 0x003BF710 File Offset: 0x003BD910
		void ISerializableUsageEntry.GetObjectData(SPKeyValuePairSerializationInfo info)
		{
			info.AddValue("DatabaseName", this.m_Database);
			info.AddValue("TableName", this.m_Table);
			info.AddValue("Caller", this.m_Caller);
			info.AddValue("Agent", this.m_Agent);
			info.AddValue("LogicalReads", this.m_LogicalReads);
			info.AddValue("LogicalLobReads", this.m_LogicalLobReads);
			info.AddValue("PhysicalReads", this.m_PhysicalReads);
			info.AddValue("PhysicalLobReads", this.m_PhysicalLobReads);
		}

		// Token: 0x04004BCD RID: 19405
		private string m_Database;

		// Token: 0x04004BCE RID: 19406
		private string m_Table;

		// Token: 0x04004BCF RID: 19407
		private string m_Caller;

		// Token: 0x04004BD0 RID: 19408
		private string m_Agent;

		// Token: 0x04004BD1 RID: 19409
		private long m_LogicalReads;

		// Token: 0x04004BD2 RID: 19410
		private long m_LogicalLobReads;

		// Token: 0x04004BD3 RID: 19411
		private long m_PhysicalReads;

		// Token: 0x04004BD4 RID: 19412
		private long m_PhysicalLobReads;
	}
}
