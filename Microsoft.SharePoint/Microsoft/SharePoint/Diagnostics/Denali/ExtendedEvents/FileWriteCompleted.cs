using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200290E RID: 10510
	internal sealed class FileWriteCompleted : SqlDenaliExtendedEvent
	{
		// Token: 0x17007ACB RID: 31435
		// (get) Token: 0x06019077 RID: 102519 RVA: 0x0092FC2C File Offset: 0x0092DE2C
		// (set) Token: 0x06019078 RID: 102520 RVA: 0x0092FC34 File Offset: 0x0092DE34
		public SqlserverFileIoMode Mode { get; set; }

		// Token: 0x17007ACC RID: 31436
		// (get) Token: 0x06019079 RID: 102521 RVA: 0x0092FC3D File Offset: 0x0092DE3D
		// (set) Token: 0x0601907A RID: 102522 RVA: 0x0092FC45 File Offset: 0x0092DE45
		public ulong Duration { get; set; }

		// Token: 0x17007ACD RID: 31437
		// (get) Token: 0x0601907B RID: 102523 RVA: 0x0092FC4E File Offset: 0x0092DE4E
		// (set) Token: 0x0601907C RID: 102524 RVA: 0x0092FC56 File Offset: 0x0092DE56
		public string FileHandle { get; set; }

		// Token: 0x17007ACE RID: 31438
		// (get) Token: 0x0601907D RID: 102525 RVA: 0x0092FC5F File Offset: 0x0092DE5F
		// (set) Token: 0x0601907E RID: 102526 RVA: 0x0092FC67 File Offset: 0x0092DE67
		public ulong Offset { get; set; }

		// Token: 0x17007ACF RID: 31439
		// (get) Token: 0x0601907F RID: 102527 RVA: 0x0092FC70 File Offset: 0x0092DE70
		// (set) Token: 0x06019080 RID: 102528 RVA: 0x0092FC78 File Offset: 0x0092DE78
		public uint DatabaseId { get; set; }

		// Token: 0x17007AD0 RID: 31440
		// (get) Token: 0x06019081 RID: 102529 RVA: 0x0092FC81 File Offset: 0x0092DE81
		// (set) Token: 0x06019082 RID: 102530 RVA: 0x0092FC89 File Offset: 0x0092DE89
		public ushort FileId { get; set; }

		// Token: 0x17007AD1 RID: 31441
		// (get) Token: 0x06019083 RID: 102531 RVA: 0x0092FC92 File Offset: 0x0092DE92
		// (set) Token: 0x06019084 RID: 102532 RVA: 0x0092FC9A File Offset: 0x0092DE9A
		public ushort FilegroupId { get; set; }

		// Token: 0x17007AD2 RID: 31442
		// (get) Token: 0x06019085 RID: 102533 RVA: 0x0092FCA3 File Offset: 0x0092DEA3
		// (set) Token: 0x06019086 RID: 102534 RVA: 0x0092FCAB File Offset: 0x0092DEAB
		public ulong Size { get; set; }

		// Token: 0x17007AD3 RID: 31443
		// (get) Token: 0x06019087 RID: 102535 RVA: 0x0092FCB4 File Offset: 0x0092DEB4
		// (set) Token: 0x06019088 RID: 102536 RVA: 0x0092FCBC File Offset: 0x0092DEBC
		public string Path { get; set; }

		// Token: 0x17007AD4 RID: 31444
		// (get) Token: 0x06019089 RID: 102537 RVA: 0x0092FCC5 File Offset: 0x0092DEC5
		public override string EventName
		{
			get
			{
				return "sqlserver.file_write_completed";
			}
		}

		// Token: 0x0601908A RID: 102538 RVA: 0x0092FCCC File Offset: 0x0092DECC
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Mode = (SqlserverFileIoMode)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.Duration = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.FileHandle = value;
				return;
			case 3:
				this.Offset = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.FileId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.FilegroupId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 7:
				this.Size = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 8:
				this.Path = value;
				return;
			default:
				return;
			}
		}
	}
}
