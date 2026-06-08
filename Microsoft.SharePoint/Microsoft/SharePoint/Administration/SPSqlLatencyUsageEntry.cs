using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000C44 RID: 3140
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	public sealed class SPSqlLatencyUsageEntry : SPUsageEntry, ISerializableUsageEntry
	{
		// Token: 0x060086FA RID: 34554 RVA: 0x003BFAFD File Offset: 0x003BDCFD
		internal SPSqlLatencyUsageEntry()
		{
		}

		// Token: 0x060086FB RID: 34555 RVA: 0x003BFB08 File Offset: 0x003BDD08
		internal SPSqlLatencyUsageEntry(SPKeyValuePairSerializationInfo info)
		{
			info.TryGetValue<string>("DataSource", out this.m_DataSource);
			info.TryGetValue<string>("InitialCatalog", out this.m_InitialCatalog);
			info.TryGetValue<string>("UserID", out this.m_UserID);
			info.TryGetValue<int>("Count", out this.m_Count);
			info.TryGetValue<DateTime>("StartTime", out this.m_StartTime);
			info.TryGetValue<DateTime>("EndTime", out this.m_EndTime);
			info.TryGetValue<int>("Exceptions", out this.m_Exceptions);
			info.TryGetValue<int>("Percentile50", out this.m_Percentile50);
			info.TryGetValue<int>("Percentile75", out this.m_Percentile75);
			info.TryGetValue<int>("Percentile90", out this.m_Percentile90);
			info.TryGetValue<int>("Percentile95", out this.m_Percentile95);
			info.TryGetValue<int>("Percentile99", out this.m_Percentile99);
			info.TryGetValue<int>("MaxLatency", out this.m_MaxLatency);
			info.TryGetValue<int>("ConnectionExceptions", out this.m_ConnectionExceptions);
			info.TryGetValue<int>("ConnectionPercentile50", out this.m_ConnectionPercentile50);
			info.TryGetValue<int>("ConnectionPercentile75", out this.m_ConnectionPercentile75);
			info.TryGetValue<int>("ConnectionPercentile90", out this.m_ConnectionPercentile90);
			info.TryGetValue<int>("ConnectionPercentile95", out this.m_ConnectionPercentile95);
			info.TryGetValue<int>("ConnectionPercentile99", out this.m_ConnectionPercentile99);
			info.TryGetValue<int>("ConnectionMaxLatency", out this.m_ConnectionMaxLatency);
		}

		// Token: 0x060086FC RID: 34556 RVA: 0x003BFC84 File Offset: 0x003BDE84
		public SPSqlLatencyUsageEntry(object[] value)
			: base(value)
		{
			this.m_DataSource = (string)value[SPUsageEntry.CommonColumnCount];
			this.m_InitialCatalog = (string)value[SPUsageEntry.CommonColumnCount + 1];
			this.m_UserID = (string)value[SPUsageEntry.CommonColumnCount + 2];
			this.m_Count = (int)value[SPUsageEntry.CommonColumnCount + 3];
			this.m_StartTime = (DateTime)value[SPUsageEntry.CommonColumnCount + 4];
			this.m_EndTime = (DateTime)value[SPUsageEntry.CommonColumnCount + 5];
			this.m_Exceptions = (int)value[SPUsageEntry.CommonColumnCount + 6];
			this.m_Percentile50 = (int)value[SPUsageEntry.CommonColumnCount + 7];
			this.m_Percentile75 = (int)value[SPUsageEntry.CommonColumnCount + 8];
			this.m_Percentile90 = (int)value[SPUsageEntry.CommonColumnCount + 9];
			this.m_Percentile95 = (int)value[SPUsageEntry.CommonColumnCount + 10];
			this.m_Percentile99 = (int)value[SPUsageEntry.CommonColumnCount + 11];
			this.m_MaxLatency = (int)value[SPUsageEntry.CommonColumnCount + 12];
			this.m_ConnectionExceptions = (int)value[SPUsageEntry.CommonColumnCount + 13];
			this.m_ConnectionPercentile50 = (int)value[SPUsageEntry.CommonColumnCount + 14];
			this.m_ConnectionPercentile75 = (int)value[SPUsageEntry.CommonColumnCount + 15];
			this.m_ConnectionPercentile90 = (int)value[SPUsageEntry.CommonColumnCount + 16];
			this.m_ConnectionPercentile95 = (int)value[SPUsageEntry.CommonColumnCount + 17];
			this.m_ConnectionPercentile99 = (int)value[SPUsageEntry.CommonColumnCount + 18];
			this.m_ConnectionMaxLatency = (int)value[SPUsageEntry.CommonColumnCount + 19];
		}

		// Token: 0x17002832 RID: 10290
		// (get) Token: 0x060086FD RID: 34557 RVA: 0x003BFE31 File Offset: 0x003BE031
		public override Type ParentType
		{
			get
			{
				return typeof(SPSqlLatencyUsageDefinition);
			}
		}

		// Token: 0x17002833 RID: 10291
		// (get) Token: 0x060086FE RID: 34558 RVA: 0x003BFE3D File Offset: 0x003BE03D
		// (set) Token: 0x060086FF RID: 34559 RVA: 0x003BFE45 File Offset: 0x003BE045
		public string DataSource
		{
			get
			{
				return this.m_DataSource;
			}
			set
			{
				this.m_DataSource = value;
			}
		}

		// Token: 0x17002834 RID: 10292
		// (get) Token: 0x06008700 RID: 34560 RVA: 0x003BFE4E File Offset: 0x003BE04E
		// (set) Token: 0x06008701 RID: 34561 RVA: 0x003BFE56 File Offset: 0x003BE056
		public string InitialCatalog
		{
			get
			{
				return this.m_InitialCatalog;
			}
			set
			{
				this.m_InitialCatalog = value;
			}
		}

		// Token: 0x17002835 RID: 10293
		// (get) Token: 0x06008702 RID: 34562 RVA: 0x003BFE5F File Offset: 0x003BE05F
		// (set) Token: 0x06008703 RID: 34563 RVA: 0x003BFE67 File Offset: 0x003BE067
		public string UserID
		{
			get
			{
				return this.m_UserID;
			}
			set
			{
				this.m_UserID = value;
			}
		}

		// Token: 0x17002836 RID: 10294
		// (get) Token: 0x06008704 RID: 34564 RVA: 0x003BFE70 File Offset: 0x003BE070
		// (set) Token: 0x06008705 RID: 34565 RVA: 0x003BFE78 File Offset: 0x003BE078
		public int Count
		{
			get
			{
				return this.m_Count;
			}
			set
			{
				this.m_Count = value;
			}
		}

		// Token: 0x17002837 RID: 10295
		// (get) Token: 0x06008706 RID: 34566 RVA: 0x003BFE81 File Offset: 0x003BE081
		// (set) Token: 0x06008707 RID: 34567 RVA: 0x003BFE89 File Offset: 0x003BE089
		public DateTime StartTime
		{
			get
			{
				return this.m_StartTime;
			}
			set
			{
				this.m_StartTime = value;
			}
		}

		// Token: 0x17002838 RID: 10296
		// (get) Token: 0x06008708 RID: 34568 RVA: 0x003BFE92 File Offset: 0x003BE092
		// (set) Token: 0x06008709 RID: 34569 RVA: 0x003BFE9A File Offset: 0x003BE09A
		public DateTime EndTime
		{
			get
			{
				return this.m_EndTime;
			}
			set
			{
				this.m_EndTime = value;
			}
		}

		// Token: 0x17002839 RID: 10297
		// (get) Token: 0x0600870A RID: 34570 RVA: 0x003BFEA3 File Offset: 0x003BE0A3
		// (set) Token: 0x0600870B RID: 34571 RVA: 0x003BFEAB File Offset: 0x003BE0AB
		public int Exceptions
		{
			get
			{
				return this.m_Exceptions;
			}
			set
			{
				this.m_Exceptions = value;
			}
		}

		// Token: 0x1700283A RID: 10298
		// (get) Token: 0x0600870C RID: 34572 RVA: 0x003BFEB4 File Offset: 0x003BE0B4
		// (set) Token: 0x0600870D RID: 34573 RVA: 0x003BFEBC File Offset: 0x003BE0BC
		public int Percentile50
		{
			get
			{
				return this.m_Percentile50;
			}
			set
			{
				this.m_Percentile50 = value;
			}
		}

		// Token: 0x1700283B RID: 10299
		// (get) Token: 0x0600870E RID: 34574 RVA: 0x003BFEC5 File Offset: 0x003BE0C5
		// (set) Token: 0x0600870F RID: 34575 RVA: 0x003BFECD File Offset: 0x003BE0CD
		public int Percentile75
		{
			get
			{
				return this.m_Percentile75;
			}
			set
			{
				this.m_Percentile75 = value;
			}
		}

		// Token: 0x1700283C RID: 10300
		// (get) Token: 0x06008710 RID: 34576 RVA: 0x003BFED6 File Offset: 0x003BE0D6
		// (set) Token: 0x06008711 RID: 34577 RVA: 0x003BFEDE File Offset: 0x003BE0DE
		public int Percentile90
		{
			get
			{
				return this.m_Percentile90;
			}
			set
			{
				this.m_Percentile90 = value;
			}
		}

		// Token: 0x1700283D RID: 10301
		// (get) Token: 0x06008712 RID: 34578 RVA: 0x003BFEE7 File Offset: 0x003BE0E7
		// (set) Token: 0x06008713 RID: 34579 RVA: 0x003BFEEF File Offset: 0x003BE0EF
		public int Percentile95
		{
			get
			{
				return this.m_Percentile95;
			}
			set
			{
				this.m_Percentile95 = value;
			}
		}

		// Token: 0x1700283E RID: 10302
		// (get) Token: 0x06008714 RID: 34580 RVA: 0x003BFEF8 File Offset: 0x003BE0F8
		// (set) Token: 0x06008715 RID: 34581 RVA: 0x003BFF00 File Offset: 0x003BE100
		public int Percentile99
		{
			get
			{
				return this.m_Percentile99;
			}
			set
			{
				this.m_Percentile99 = value;
			}
		}

		// Token: 0x1700283F RID: 10303
		// (get) Token: 0x06008716 RID: 34582 RVA: 0x003BFF09 File Offset: 0x003BE109
		// (set) Token: 0x06008717 RID: 34583 RVA: 0x003BFF11 File Offset: 0x003BE111
		public int MaxLatency
		{
			get
			{
				return this.m_MaxLatency;
			}
			set
			{
				this.m_MaxLatency = value;
			}
		}

		// Token: 0x17002840 RID: 10304
		// (get) Token: 0x06008718 RID: 34584 RVA: 0x003BFF1A File Offset: 0x003BE11A
		// (set) Token: 0x06008719 RID: 34585 RVA: 0x003BFF22 File Offset: 0x003BE122
		public int ConnectionExceptions
		{
			get
			{
				return this.m_ConnectionExceptions;
			}
			set
			{
				this.m_ConnectionExceptions = value;
			}
		}

		// Token: 0x17002841 RID: 10305
		// (get) Token: 0x0600871A RID: 34586 RVA: 0x003BFF2B File Offset: 0x003BE12B
		// (set) Token: 0x0600871B RID: 34587 RVA: 0x003BFF33 File Offset: 0x003BE133
		public int ConnectionPercentile50
		{
			get
			{
				return this.m_ConnectionPercentile50;
			}
			set
			{
				this.m_ConnectionPercentile50 = value;
			}
		}

		// Token: 0x17002842 RID: 10306
		// (get) Token: 0x0600871C RID: 34588 RVA: 0x003BFF3C File Offset: 0x003BE13C
		// (set) Token: 0x0600871D RID: 34589 RVA: 0x003BFF44 File Offset: 0x003BE144
		public int ConnectionPercentile75
		{
			get
			{
				return this.m_ConnectionPercentile75;
			}
			set
			{
				this.m_ConnectionPercentile75 = value;
			}
		}

		// Token: 0x17002843 RID: 10307
		// (get) Token: 0x0600871E RID: 34590 RVA: 0x003BFF4D File Offset: 0x003BE14D
		// (set) Token: 0x0600871F RID: 34591 RVA: 0x003BFF55 File Offset: 0x003BE155
		public int ConnectionPercentile90
		{
			get
			{
				return this.m_ConnectionPercentile90;
			}
			set
			{
				this.m_ConnectionPercentile90 = value;
			}
		}

		// Token: 0x17002844 RID: 10308
		// (get) Token: 0x06008720 RID: 34592 RVA: 0x003BFF5E File Offset: 0x003BE15E
		// (set) Token: 0x06008721 RID: 34593 RVA: 0x003BFF66 File Offset: 0x003BE166
		public int ConnectionPercentile95
		{
			get
			{
				return this.m_ConnectionPercentile95;
			}
			set
			{
				this.m_ConnectionPercentile95 = value;
			}
		}

		// Token: 0x17002845 RID: 10309
		// (get) Token: 0x06008722 RID: 34594 RVA: 0x003BFF6F File Offset: 0x003BE16F
		// (set) Token: 0x06008723 RID: 34595 RVA: 0x003BFF77 File Offset: 0x003BE177
		public int ConnectionPercentile99
		{
			get
			{
				return this.m_ConnectionPercentile99;
			}
			set
			{
				this.m_ConnectionPercentile99 = value;
			}
		}

		// Token: 0x17002846 RID: 10310
		// (get) Token: 0x06008724 RID: 34596 RVA: 0x003BFF80 File Offset: 0x003BE180
		// (set) Token: 0x06008725 RID: 34597 RVA: 0x003BFF88 File Offset: 0x003BE188
		public int ConnectionMaxLatency
		{
			get
			{
				return this.m_ConnectionMaxLatency;
			}
			set
			{
				this.m_ConnectionMaxLatency = value;
			}
		}

		// Token: 0x06008726 RID: 34598 RVA: 0x003BFF94 File Offset: 0x003BE194
		void ISerializableUsageEntry.GetObjectData(SPKeyValuePairSerializationInfo info)
		{
			info.AddValue("DataSource", this.m_DataSource);
			info.AddValue("InitialCatalog", this.m_InitialCatalog);
			info.AddValue("UserID", this.m_UserID);
			info.AddValue("Count", this.m_Count);
			info.AddValue("StartTime", this.m_StartTime);
			info.AddValue("EndTime", this.m_EndTime);
			info.AddValue("Exceptions", this.m_Exceptions);
			info.AddValue("Percentile50", this.m_Percentile50);
			info.AddValue("Percentile75", this.m_Percentile75);
			info.AddValue("Percentile90", this.m_Percentile90);
			info.AddValue("Percentile95", this.m_Percentile95);
			info.AddValue("Percentile99", this.m_Percentile99);
			info.AddValue("MaxLatency", this.m_MaxLatency);
			info.AddValue("ConnectionExceptions", this.m_Exceptions);
			info.AddValue("ConnectionPercentile50", this.m_ConnectionPercentile50);
			info.AddValue("ConnectionPercentile75", this.m_ConnectionPercentile75);
			info.AddValue("ConnectionPercentile90", this.m_ConnectionPercentile90);
			info.AddValue("ConnectionPercentile95", this.m_ConnectionPercentile95);
			info.AddValue("ConnectionPercentile99", this.m_ConnectionPercentile99);
			info.AddValue("ConnectionMaxLatency", this.m_MaxLatency);
		}

		// Token: 0x04004BDA RID: 19418
		private string m_DataSource;

		// Token: 0x04004BDB RID: 19419
		private string m_InitialCatalog;

		// Token: 0x04004BDC RID: 19420
		private string m_UserID;

		// Token: 0x04004BDD RID: 19421
		private int m_Count;

		// Token: 0x04004BDE RID: 19422
		private DateTime m_StartTime;

		// Token: 0x04004BDF RID: 19423
		private DateTime m_EndTime;

		// Token: 0x04004BE0 RID: 19424
		private int m_Exceptions;

		// Token: 0x04004BE1 RID: 19425
		private int m_Percentile50;

		// Token: 0x04004BE2 RID: 19426
		private int m_Percentile75;

		// Token: 0x04004BE3 RID: 19427
		private int m_Percentile90;

		// Token: 0x04004BE4 RID: 19428
		private int m_Percentile95;

		// Token: 0x04004BE5 RID: 19429
		private int m_Percentile99;

		// Token: 0x04004BE6 RID: 19430
		private int m_MaxLatency;

		// Token: 0x04004BE7 RID: 19431
		private int m_ConnectionExceptions;

		// Token: 0x04004BE8 RID: 19432
		private int m_ConnectionPercentile50;

		// Token: 0x04004BE9 RID: 19433
		private int m_ConnectionPercentile75;

		// Token: 0x04004BEA RID: 19434
		private int m_ConnectionPercentile90;

		// Token: 0x04004BEB RID: 19435
		private int m_ConnectionPercentile95;

		// Token: 0x04004BEC RID: 19436
		private int m_ConnectionPercentile99;

		// Token: 0x04004BED RID: 19437
		private int m_ConnectionMaxLatency;
	}
}
