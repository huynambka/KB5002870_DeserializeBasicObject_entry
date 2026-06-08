using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002942 RID: 10562
	internal sealed class HadrDbManagerRedo : SqlDenaliExtendedEvent
	{
		// Token: 0x17007C0B RID: 31755
		// (get) Token: 0x0601932B RID: 103211 RVA: 0x009328E4 File Offset: 0x00930AE4
		// (set) Token: 0x0601932C RID: 103212 RVA: 0x009328EC File Offset: 0x00930AEC
		public uint DatabaseId { get; set; }

		// Token: 0x17007C0C RID: 31756
		// (get) Token: 0x0601932D RID: 103213 RVA: 0x009328F5 File Offset: 0x00930AF5
		// (set) Token: 0x0601932E RID: 103214 RVA: 0x009328FD File Offset: 0x00930AFD
		public ulong FlushedLog { get; set; }

		// Token: 0x17007C0D RID: 31757
		// (get) Token: 0x0601932F RID: 103215 RVA: 0x00932906 File Offset: 0x00930B06
		// (set) Token: 0x06019330 RID: 103216 RVA: 0x0093290E File Offset: 0x00930B0E
		public ulong EndOfLog { get; set; }

		// Token: 0x17007C0E RID: 31758
		// (get) Token: 0x06019331 RID: 103217 RVA: 0x00932917 File Offset: 0x00930B17
		// (set) Token: 0x06019332 RID: 103218 RVA: 0x0093291F File Offset: 0x00930B1F
		public ulong LogTruncationBlock { get; set; }

		// Token: 0x17007C0F RID: 31759
		// (get) Token: 0x06019333 RID: 103219 RVA: 0x00932928 File Offset: 0x00930B28
		// (set) Token: 0x06019334 RID: 103220 RVA: 0x00932930 File Offset: 0x00930B30
		public ulong HadrTruncationBlock { get; set; }

		// Token: 0x17007C10 RID: 31760
		// (get) Token: 0x06019335 RID: 103221 RVA: 0x00932939 File Offset: 0x00930B39
		// (set) Token: 0x06019336 RID: 103222 RVA: 0x00932941 File Offset: 0x00930B41
		public ulong RedoPoint { get; set; }

		// Token: 0x17007C11 RID: 31761
		// (get) Token: 0x06019337 RID: 103223 RVA: 0x0093294A File Offset: 0x00930B4A
		// (set) Token: 0x06019338 RID: 103224 RVA: 0x00932952 File Offset: 0x00930B52
		public Guid GroupId { get; set; }

		// Token: 0x17007C12 RID: 31762
		// (get) Token: 0x06019339 RID: 103225 RVA: 0x0093295B File Offset: 0x00930B5B
		// (set) Token: 0x0601933A RID: 103226 RVA: 0x00932963 File Offset: 0x00930B63
		public Guid ReplicaId { get; set; }

		// Token: 0x17007C13 RID: 31763
		// (get) Token: 0x0601933B RID: 103227 RVA: 0x0093296C File Offset: 0x00930B6C
		// (set) Token: 0x0601933C RID: 103228 RVA: 0x00932974 File Offset: 0x00930B74
		public Guid AgDatabaseId { get; set; }

		// Token: 0x17007C14 RID: 31764
		// (get) Token: 0x0601933D RID: 103229 RVA: 0x0093297D File Offset: 0x00930B7D
		public override string EventName
		{
			get
			{
				return "sqlserver.hadr_db_manager_redo";
			}
		}

		// Token: 0x0601933E RID: 103230 RVA: 0x00932984 File Offset: 0x00930B84
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.FlushedLog = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.EndOfLog = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.LogTruncationBlock = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.HadrTruncationBlock = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.RedoPoint = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.GroupId = Guid.Parse(value);
				return;
			case 7:
				this.ReplicaId = Guid.Parse(value);
				return;
			case 8:
				this.AgDatabaseId = Guid.Parse(value);
				return;
			default:
				return;
			}
		}
	}
}
