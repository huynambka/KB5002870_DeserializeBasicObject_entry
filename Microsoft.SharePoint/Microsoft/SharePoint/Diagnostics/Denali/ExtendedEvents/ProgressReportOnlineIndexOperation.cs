using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020029E5 RID: 10725
	internal sealed class ProgressReportOnlineIndexOperation : SqlDenaliExtendedEvent
	{
		// Token: 0x170080C6 RID: 32966
		// (get) Token: 0x06019D44 RID: 105796 RVA: 0x0093D8DB File Offset: 0x0093BADB
		// (set) Token: 0x06019D45 RID: 105797 RVA: 0x0093D8E3 File Offset: 0x0093BAE3
		public SqlserverOnlineIndexBuildStage BuildStage { get; set; }

		// Token: 0x170080C7 RID: 32967
		// (get) Token: 0x06019D46 RID: 105798 RVA: 0x0093D8EC File Offset: 0x0093BAEC
		// (set) Token: 0x06019D47 RID: 105799 RVA: 0x0093D8F4 File Offset: 0x0093BAF4
		public uint DatabaseId { get; set; }

		// Token: 0x170080C8 RID: 32968
		// (get) Token: 0x06019D48 RID: 105800 RVA: 0x0093D8FD File Offset: 0x0093BAFD
		// (set) Token: 0x06019D49 RID: 105801 RVA: 0x0093D905 File Offset: 0x0093BB05
		public int ObjectId { get; set; }

		// Token: 0x170080C9 RID: 32969
		// (get) Token: 0x06019D4A RID: 105802 RVA: 0x0093D90E File Offset: 0x0093BB0E
		// (set) Token: 0x06019D4B RID: 105803 RVA: 0x0093D916 File Offset: 0x0093BB16
		public uint IndexId { get; set; }

		// Token: 0x170080CA RID: 32970
		// (get) Token: 0x06019D4C RID: 105804 RVA: 0x0093D91F File Offset: 0x0093BB1F
		// (set) Token: 0x06019D4D RID: 105805 RVA: 0x0093D927 File Offset: 0x0093BB27
		public ulong Duration { get; set; }

		// Token: 0x170080CB RID: 32971
		// (get) Token: 0x06019D4E RID: 105806 RVA: 0x0093D930 File Offset: 0x0093BB30
		// (set) Token: 0x06019D4F RID: 105807 RVA: 0x0093D938 File Offset: 0x0093BB38
		public ulong RowsInserted { get; set; }

		// Token: 0x170080CC RID: 32972
		// (get) Token: 0x06019D50 RID: 105808 RVA: 0x0093D941 File Offset: 0x0093BB41
		// (set) Token: 0x06019D51 RID: 105809 RVA: 0x0093D949 File Offset: 0x0093BB49
		public ulong ParallelProcessThreadId { get; set; }

		// Token: 0x170080CD RID: 32973
		// (get) Token: 0x06019D52 RID: 105810 RVA: 0x0093D952 File Offset: 0x0093BB52
		// (set) Token: 0x06019D53 RID: 105811 RVA: 0x0093D95A File Offset: 0x0093BB5A
		public string IndexName { get; set; }

		// Token: 0x170080CE RID: 32974
		// (get) Token: 0x06019D54 RID: 105812 RVA: 0x0093D963 File Offset: 0x0093BB63
		// (set) Token: 0x06019D55 RID: 105813 RVA: 0x0093D96B File Offset: 0x0093BB6B
		public string ObjectName { get; set; }

		// Token: 0x170080CF RID: 32975
		// (get) Token: 0x06019D56 RID: 105814 RVA: 0x0093D974 File Offset: 0x0093BB74
		// (set) Token: 0x06019D57 RID: 105815 RVA: 0x0093D97C File Offset: 0x0093BB7C
		public string DatabaseName { get; set; }

		// Token: 0x170080D0 RID: 32976
		// (get) Token: 0x06019D58 RID: 105816 RVA: 0x0093D985 File Offset: 0x0093BB85
		public override string EventName
		{
			get
			{
				return "sqlserver.progress_report_online_index_operation";
			}
		}

		// Token: 0x06019D59 RID: 105817 RVA: 0x0093D98C File Offset: 0x0093BB8C
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.BuildStage = (SqlserverOnlineIndexBuildStage)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.ObjectId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.IndexId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.Duration = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.RowsInserted = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.ParallelProcessThreadId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 7:
				this.IndexName = value;
				return;
			case 8:
				this.ObjectName = value;
				return;
			case 9:
				this.DatabaseName = value;
				return;
			default:
				return;
			}
		}
	}
}
