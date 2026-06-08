using System;
using System.Data;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x020019CF RID: 6607
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public abstract class SPDiagnosticsEntry
	{
		// Token: 0x1700528E RID: 21134
		// (get) Token: 0x06010A69 RID: 68201 RVA: 0x0066380C File Offset: 0x00661A0C
		public Guid ParitionId
		{
			get
			{
				return this.m_PartitionId;
			}
		}

		// Token: 0x1700528F RID: 21135
		// (get) Token: 0x06010A6A RID: 68202 RVA: 0x00663814 File Offset: 0x00661A14
		public Guid RowId
		{
			get
			{
				return this.m_RowId;
			}
		}

		// Token: 0x17005290 RID: 21136
		// (get) Token: 0x06010A6B RID: 68203 RVA: 0x0066381C File Offset: 0x00661A1C
		public DateTime LogTime
		{
			get
			{
				return this.m_LogTime;
			}
		}

		// Token: 0x17005291 RID: 21137
		// (get) Token: 0x06010A6C RID: 68204 RVA: 0x00663824 File Offset: 0x00661A24
		public string MachineName
		{
			get
			{
				return this.m_MachineName;
			}
		}

		// Token: 0x06010A6D RID: 68205 RVA: 0x0066382C File Offset: 0x00661A2C
		internal SPDiagnosticsEntry(SPKeyValuePairSerializationInfo info)
		{
			info.TryGetValue<Guid>("PartitionId", out this.m_PartitionId);
			info.TryGetValue<Guid>("RowId", out this.m_RowId);
			info.TryGetValue<DateTime>("LogTime", out this.m_LogTime);
			info.TryGetValue<string>("MachineName", out this.m_MachineName);
		}

		// Token: 0x06010A6E RID: 68206 RVA: 0x00663888 File Offset: 0x00661A88
		internal static SPKeyValuePairSerializationInfo GetKeyValuePairFromDataRecord(IDataRecord dataRecord)
		{
			SPKeyValuePairSerializationInfo spkeyValuePairSerializationInfo = new SPKeyValuePairSerializationInfo();
			for (int i = 0; i < dataRecord.FieldCount; i++)
			{
				spkeyValuePairSerializationInfo.AddValue(dataRecord.GetName(i), dataRecord.GetValue(i));
			}
			return spkeyValuePairSerializationInfo;
		}

		// Token: 0x0400AA73 RID: 43635
		protected Guid m_PartitionId;

		// Token: 0x0400AA74 RID: 43636
		protected Guid m_RowId;

		// Token: 0x0400AA75 RID: 43637
		protected DateTime m_LogTime;

		// Token: 0x0400AA76 RID: 43638
		protected string m_MachineName;
	}
}
