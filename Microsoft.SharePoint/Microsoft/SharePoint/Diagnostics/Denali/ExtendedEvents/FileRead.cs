using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200290C RID: 10508
	internal sealed class FileRead : SqlDenaliExtendedEvent
	{
		// Token: 0x17007AB7 RID: 31415
		// (get) Token: 0x0601904D RID: 102477 RVA: 0x0092F94F File Offset: 0x0092DB4F
		// (set) Token: 0x0601904E RID: 102478 RVA: 0x0092F957 File Offset: 0x0092DB57
		public SqlserverFileIoMode Mode { get; set; }

		// Token: 0x17007AB8 RID: 31416
		// (get) Token: 0x0601904F RID: 102479 RVA: 0x0092F960 File Offset: 0x0092DB60
		// (set) Token: 0x06019050 RID: 102480 RVA: 0x0092F968 File Offset: 0x0092DB68
		public string FileHandle { get; set; }

		// Token: 0x17007AB9 RID: 31417
		// (get) Token: 0x06019051 RID: 102481 RVA: 0x0092F971 File Offset: 0x0092DB71
		// (set) Token: 0x06019052 RID: 102482 RVA: 0x0092F979 File Offset: 0x0092DB79
		public ulong Offset { get; set; }

		// Token: 0x17007ABA RID: 31418
		// (get) Token: 0x06019053 RID: 102483 RVA: 0x0092F982 File Offset: 0x0092DB82
		// (set) Token: 0x06019054 RID: 102484 RVA: 0x0092F98A File Offset: 0x0092DB8A
		public uint DatabaseId { get; set; }

		// Token: 0x17007ABB RID: 31419
		// (get) Token: 0x06019055 RID: 102485 RVA: 0x0092F993 File Offset: 0x0092DB93
		// (set) Token: 0x06019056 RID: 102486 RVA: 0x0092F99B File Offset: 0x0092DB9B
		public ushort FileId { get; set; }

		// Token: 0x17007ABC RID: 31420
		// (get) Token: 0x06019057 RID: 102487 RVA: 0x0092F9A4 File Offset: 0x0092DBA4
		// (set) Token: 0x06019058 RID: 102488 RVA: 0x0092F9AC File Offset: 0x0092DBAC
		public ushort FilegroupId { get; set; }

		// Token: 0x17007ABD RID: 31421
		// (get) Token: 0x06019059 RID: 102489 RVA: 0x0092F9B5 File Offset: 0x0092DBB5
		// (set) Token: 0x0601905A RID: 102490 RVA: 0x0092F9BD File Offset: 0x0092DBBD
		public ulong Size { get; set; }

		// Token: 0x17007ABE RID: 31422
		// (get) Token: 0x0601905B RID: 102491 RVA: 0x0092F9C6 File Offset: 0x0092DBC6
		// (set) Token: 0x0601905C RID: 102492 RVA: 0x0092F9CE File Offset: 0x0092DBCE
		public string Path { get; set; }

		// Token: 0x17007ABF RID: 31423
		// (get) Token: 0x0601905D RID: 102493 RVA: 0x0092F9D7 File Offset: 0x0092DBD7
		public override string EventName
		{
			get
			{
				return "sqlserver.file_read";
			}
		}

		// Token: 0x0601905E RID: 102494 RVA: 0x0092F9E0 File Offset: 0x0092DBE0
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Mode = (SqlserverFileIoMode)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.FileHandle = value;
				return;
			case 2:
				this.Offset = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.FileId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.FilegroupId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.Size = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 7:
				this.Path = value;
				return;
			default:
				return;
			}
		}
	}
}
