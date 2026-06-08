using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B99 RID: 2969
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[Serializable]
	internal sealed class SPDatabaseMaintenanceJobUsageEntry : SPUsageEntry, ISerializableUsageEntry
	{
		// Token: 0x06007E0C RID: 32268 RVA: 0x003981CE File Offset: 0x003963CE
		internal SPDatabaseMaintenanceJobUsageEntry()
		{
		}

		// Token: 0x06007E0D RID: 32269 RVA: 0x00398210 File Offset: 0x00396410
		internal SPDatabaseMaintenanceJobUsageEntry(SPKeyValuePairSerializationInfo info)
			: base(info)
		{
			info.TryGetValue<string>("DatabaseName", out this.databaseName);
			info.TryGetValue<DateTime>("StartTime", out this.startTime);
			info.TryGetValue<DateTime>("EndTime", out this.endTime);
			info.TryGetValue<long>("Duration", out this.duration);
			info.TryGetValue<string>("ErrorMessage", out this.errorMessage);
			info.TryGetValue<bool>("Success", out this.success);
			info.TryGetValue<string>("JobName", out this.jobName);
			info.TryGetValue<bool>("IsSqlAzure", out this.isSqlAzure);
		}

		// Token: 0x06007E0E RID: 32270 RVA: 0x003982EC File Offset: 0x003964EC
		public SPDatabaseMaintenanceJobUsageEntry(object[] data)
			: base(data)
		{
			int num = 0;
			this.databaseName = (string)data[SPUsageEntry.CommonColumnCount + num++];
			this.startTime = (DateTime)data[SPUsageEntry.CommonColumnCount + num++];
			this.endTime = (DateTime)data[SPUsageEntry.CommonColumnCount + num++];
			this.duration = (long)data[SPUsageEntry.CommonColumnCount + num++];
			this.errorMessage = (string)data[SPUsageEntry.CommonColumnCount + num++];
			this.success = (bool)data[SPUsageEntry.CommonColumnCount + num++];
			this.jobName = (string)data[SPUsageEntry.CommonColumnCount + num++];
			this.isSqlAzure = (bool)data[SPUsageEntry.CommonColumnCount + num++];
		}

		// Token: 0x170024B9 RID: 9401
		// (get) Token: 0x06007E0F RID: 32271 RVA: 0x003983F9 File Offset: 0x003965F9
		public override Type ParentType
		{
			get
			{
				return typeof(SPDatabaseMaintenanceJobUsageProvider);
			}
		}

		// Token: 0x170024BA RID: 9402
		// (get) Token: 0x06007E10 RID: 32272 RVA: 0x00398405 File Offset: 0x00396605
		// (set) Token: 0x06007E11 RID: 32273 RVA: 0x0039840D File Offset: 0x0039660D
		public string DatabaseName
		{
			get
			{
				return this.databaseName;
			}
			set
			{
				if (value == null)
				{
					ULS.SendTraceTag(19760209U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "The Database is null.");
					throw new ArgumentNullException("value");
				}
				this.databaseName = value;
			}
		}

		// Token: 0x170024BB RID: 9403
		// (get) Token: 0x06007E12 RID: 32274 RVA: 0x0039843A File Offset: 0x0039663A
		// (set) Token: 0x06007E13 RID: 32275 RVA: 0x00398442 File Offset: 0x00396642
		public DateTime StartTime
		{
			get
			{
				return this.startTime;
			}
			set
			{
				this.startTime = value;
			}
		}

		// Token: 0x170024BC RID: 9404
		// (get) Token: 0x06007E14 RID: 32276 RVA: 0x0039844B File Offset: 0x0039664B
		// (set) Token: 0x06007E15 RID: 32277 RVA: 0x00398453 File Offset: 0x00396653
		public DateTime EndTime
		{
			get
			{
				return this.endTime;
			}
			set
			{
				this.endTime = value;
			}
		}

		// Token: 0x170024BD RID: 9405
		// (get) Token: 0x06007E16 RID: 32278 RVA: 0x0039845C File Offset: 0x0039665C
		// (set) Token: 0x06007E17 RID: 32279 RVA: 0x00398464 File Offset: 0x00396664
		public long Duration
		{
			get
			{
				return this.duration;
			}
			set
			{
				this.duration = value;
			}
		}

		// Token: 0x170024BE RID: 9406
		// (get) Token: 0x06007E18 RID: 32280 RVA: 0x0039846D File Offset: 0x0039666D
		// (set) Token: 0x06007E19 RID: 32281 RVA: 0x00398475 File Offset: 0x00396675
		public string ErrorMessage
		{
			get
			{
				return this.errorMessage;
			}
			set
			{
				if (value == null)
				{
					ULS.SendTraceTag(19760212U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "The errorMessage is null.");
					throw new ArgumentNullException("value");
				}
				this.errorMessage = value;
			}
		}

		// Token: 0x170024BF RID: 9407
		// (get) Token: 0x06007E1A RID: 32282 RVA: 0x003984A2 File Offset: 0x003966A2
		// (set) Token: 0x06007E1B RID: 32283 RVA: 0x003984AA File Offset: 0x003966AA
		public bool Success
		{
			get
			{
				return this.success;
			}
			set
			{
				this.success = value;
			}
		}

		// Token: 0x170024C0 RID: 9408
		// (get) Token: 0x06007E1C RID: 32284 RVA: 0x003984B3 File Offset: 0x003966B3
		// (set) Token: 0x06007E1D RID: 32285 RVA: 0x003984BB File Offset: 0x003966BB
		public string JobName
		{
			get
			{
				return this.jobName;
			}
			set
			{
				if (value == null)
				{
					ULS.SendTraceTag(19760213U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "The JobName is null.");
					throw new ArgumentNullException("value");
				}
				this.jobName = value;
			}
		}

		// Token: 0x170024C1 RID: 9409
		// (get) Token: 0x06007E1E RID: 32286 RVA: 0x003984E8 File Offset: 0x003966E8
		// (set) Token: 0x06007E1F RID: 32287 RVA: 0x003984F0 File Offset: 0x003966F0
		public bool IsSqlAzure
		{
			get
			{
				return this.isSqlAzure;
			}
			set
			{
				this.isSqlAzure = value;
			}
		}

		// Token: 0x06007E20 RID: 32288 RVA: 0x003984FC File Offset: 0x003966FC
		void ISerializableUsageEntry.GetObjectData(SPKeyValuePairSerializationInfo info)
		{
			info.AddValue("DatabaseName", this.databaseName);
			info.AddValue("StartTime", this.startTime);
			info.AddValue("EndTime", this.endTime);
			info.AddValue("Duration", this.duration);
			info.AddValue("ErrorMessage", this.errorMessage);
			info.AddValue("Success", this.success);
			info.AddValue("JobName", this.jobName);
			info.AddValue("IsSqlAzure", this.isSqlAzure);
		}

		// Token: 0x040046C6 RID: 18118
		private string databaseName = string.Empty;

		// Token: 0x040046C7 RID: 18119
		private DateTime startTime = DateTime.MinValue;

		// Token: 0x040046C8 RID: 18120
		private DateTime endTime = DateTime.MinValue;

		// Token: 0x040046C9 RID: 18121
		private long duration;

		// Token: 0x040046CA RID: 18122
		private string errorMessage = string.Empty;

		// Token: 0x040046CB RID: 18123
		private bool success;

		// Token: 0x040046CC RID: 18124
		private string jobName = string.Empty;

		// Token: 0x040046CD RID: 18125
		private bool isSqlAzure;
	}
}
