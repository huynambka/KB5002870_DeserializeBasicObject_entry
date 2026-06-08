using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000C3F RID: 3135
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[Serializable]
	public sealed class SPSqlExceptionsUsageEntry : SPUsageEntry, ISerializableUsageEntry
	{
		// Token: 0x060086BD RID: 34493 RVA: 0x003BF12C File Offset: 0x003BD32C
		internal SPSqlExceptionsUsageEntry()
		{
		}

		// Token: 0x060086BE RID: 34494 RVA: 0x003BF134 File Offset: 0x003BD334
		internal SPSqlExceptionsUsageEntry(SPKeyValuePairSerializationInfo info)
		{
			info.TryGetValue<string>("DataSource", out this.m_DataSource);
			info.TryGetValue<string>("InitialCatalog", out this.m_InitialCatalog);
			info.TryGetValue<string>("UserID", out this.m_UserID);
			info.TryGetValue<int>("ExceptionNumber", out this.m_ExceptionNumber);
			info.TryGetValue<int>("Count", out this.m_Count);
			info.TryGetValue<DateTime>("StartTime", out this.m_StartTime);
			info.TryGetValue<DateTime>("EndTime", out this.m_EndTime);
			info.TryGetValue<bool>("Retried", out this.m_Retried);
			info.TryGetValue<string>("ProcessName", out this.m_ProcessName);
		}

		// Token: 0x060086BF RID: 34495 RVA: 0x003BF1EC File Offset: 0x003BD3EC
		public SPSqlExceptionsUsageEntry(object[] value)
			: base(value)
		{
			this.m_DataSource = (string)value[SPUsageEntry.CommonColumnCount];
			this.m_InitialCatalog = (string)value[SPUsageEntry.CommonColumnCount + 1];
			this.m_UserID = (string)value[SPUsageEntry.CommonColumnCount + 2];
			this.m_ExceptionNumber = (int)value[SPUsageEntry.CommonColumnCount + 3];
			this.m_Count = (int)value[SPUsageEntry.CommonColumnCount + 4];
			this.m_StartTime = (DateTime)value[SPUsageEntry.CommonColumnCount + 5];
			this.m_EndTime = (DateTime)value[SPUsageEntry.CommonColumnCount + 6];
			this.m_Retried = (bool)value[SPUsageEntry.CommonColumnCount + 7];
			this.m_ProcessName = (string)value[SPUsageEntry.CommonColumnCount + 8];
		}

		// Token: 0x17002815 RID: 10261
		// (get) Token: 0x060086C0 RID: 34496 RVA: 0x003BF2B2 File Offset: 0x003BD4B2
		public override Type ParentType
		{
			get
			{
				return typeof(SPSqlExceptionsUsageDefinition);
			}
		}

		// Token: 0x17002816 RID: 10262
		// (get) Token: 0x060086C1 RID: 34497 RVA: 0x003BF2BE File Offset: 0x003BD4BE
		// (set) Token: 0x060086C2 RID: 34498 RVA: 0x003BF2C6 File Offset: 0x003BD4C6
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

		// Token: 0x17002817 RID: 10263
		// (get) Token: 0x060086C3 RID: 34499 RVA: 0x003BF2CF File Offset: 0x003BD4CF
		// (set) Token: 0x060086C4 RID: 34500 RVA: 0x003BF2D7 File Offset: 0x003BD4D7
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

		// Token: 0x17002818 RID: 10264
		// (get) Token: 0x060086C5 RID: 34501 RVA: 0x003BF2E0 File Offset: 0x003BD4E0
		// (set) Token: 0x060086C6 RID: 34502 RVA: 0x003BF2E8 File Offset: 0x003BD4E8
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

		// Token: 0x17002819 RID: 10265
		// (get) Token: 0x060086C7 RID: 34503 RVA: 0x003BF2F1 File Offset: 0x003BD4F1
		// (set) Token: 0x060086C8 RID: 34504 RVA: 0x003BF2F9 File Offset: 0x003BD4F9
		public int ExceptionNumber
		{
			get
			{
				return this.m_ExceptionNumber;
			}
			set
			{
				this.m_ExceptionNumber = value;
			}
		}

		// Token: 0x1700281A RID: 10266
		// (get) Token: 0x060086C9 RID: 34505 RVA: 0x003BF302 File Offset: 0x003BD502
		// (set) Token: 0x060086CA RID: 34506 RVA: 0x003BF30A File Offset: 0x003BD50A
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

		// Token: 0x1700281B RID: 10267
		// (get) Token: 0x060086CB RID: 34507 RVA: 0x003BF313 File Offset: 0x003BD513
		// (set) Token: 0x060086CC RID: 34508 RVA: 0x003BF31B File Offset: 0x003BD51B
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

		// Token: 0x1700281C RID: 10268
		// (get) Token: 0x060086CD RID: 34509 RVA: 0x003BF324 File Offset: 0x003BD524
		// (set) Token: 0x060086CE RID: 34510 RVA: 0x003BF32C File Offset: 0x003BD52C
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

		// Token: 0x1700281D RID: 10269
		// (get) Token: 0x060086CF RID: 34511 RVA: 0x003BF335 File Offset: 0x003BD535
		// (set) Token: 0x060086D0 RID: 34512 RVA: 0x003BF33D File Offset: 0x003BD53D
		public bool Retried
		{
			get
			{
				return this.m_Retried;
			}
			set
			{
				this.m_Retried = value;
			}
		}

		// Token: 0x1700281E RID: 10270
		// (get) Token: 0x060086D1 RID: 34513 RVA: 0x003BF346 File Offset: 0x003BD546
		// (set) Token: 0x060086D2 RID: 34514 RVA: 0x003BF34E File Offset: 0x003BD54E
		public string ProcessName
		{
			get
			{
				return this.m_ProcessName;
			}
			set
			{
				this.m_ProcessName = value;
			}
		}

		// Token: 0x060086D3 RID: 34515 RVA: 0x003BF358 File Offset: 0x003BD558
		void ISerializableUsageEntry.GetObjectData(SPKeyValuePairSerializationInfo info)
		{
			info.AddValue("DataSource", this.m_DataSource);
			info.AddValue("InitialCatalog", this.m_InitialCatalog);
			info.AddValue("UserID", this.m_UserID);
			info.AddValue("ExceptionNumber", this.m_ExceptionNumber);
			info.AddValue("Count", this.m_Count);
			info.AddValue("StartTime", this.m_StartTime);
			info.AddValue("EndTime", this.m_EndTime);
			info.AddValue("Retried", this.m_Retried);
			info.AddValue("ProcessName", this.m_ProcessName);
		}

		// Token: 0x04004BC2 RID: 19394
		private string m_DataSource;

		// Token: 0x04004BC3 RID: 19395
		private string m_InitialCatalog;

		// Token: 0x04004BC4 RID: 19396
		private string m_UserID;

		// Token: 0x04004BC5 RID: 19397
		private int m_ExceptionNumber;

		// Token: 0x04004BC6 RID: 19398
		private int m_Count;

		// Token: 0x04004BC7 RID: 19399
		private DateTime m_StartTime;

		// Token: 0x04004BC8 RID: 19400
		private DateTime m_EndTime;

		// Token: 0x04004BC9 RID: 19401
		private bool m_Retried;

		// Token: 0x04004BCA RID: 19402
		private string m_ProcessName;
	}
}
