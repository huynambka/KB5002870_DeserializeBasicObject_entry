using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002910 RID: 10512
	internal sealed class FileWrittenToReplica : SqlDenaliExtendedEvent
	{
		// Token: 0x17007ADF RID: 31455
		// (get) Token: 0x060190A1 RID: 102561 RVA: 0x0092FF06 File Offset: 0x0092E106
		// (set) Token: 0x060190A2 RID: 102562 RVA: 0x0092FF0E File Offset: 0x0092E10E
		public SqlserverFileIoMode Mode { get; set; }

		// Token: 0x17007AE0 RID: 31456
		// (get) Token: 0x060190A3 RID: 102563 RVA: 0x0092FF17 File Offset: 0x0092E117
		// (set) Token: 0x060190A4 RID: 102564 RVA: 0x0092FF1F File Offset: 0x0092E11F
		public string FileHandle { get; set; }

		// Token: 0x17007AE1 RID: 31457
		// (get) Token: 0x060190A5 RID: 102565 RVA: 0x0092FF28 File Offset: 0x0092E128
		// (set) Token: 0x060190A6 RID: 102566 RVA: 0x0092FF30 File Offset: 0x0092E130
		public ulong Offset { get; set; }

		// Token: 0x17007AE2 RID: 31458
		// (get) Token: 0x060190A7 RID: 102567 RVA: 0x0092FF39 File Offset: 0x0092E139
		// (set) Token: 0x060190A8 RID: 102568 RVA: 0x0092FF41 File Offset: 0x0092E141
		public ushort DatabaseId { get; set; }

		// Token: 0x17007AE3 RID: 31459
		// (get) Token: 0x060190A9 RID: 102569 RVA: 0x0092FF4A File Offset: 0x0092E14A
		// (set) Token: 0x060190AA RID: 102570 RVA: 0x0092FF52 File Offset: 0x0092E152
		public ushort FileId { get; set; }

		// Token: 0x17007AE4 RID: 31460
		// (get) Token: 0x060190AB RID: 102571 RVA: 0x0092FF5B File Offset: 0x0092E15B
		// (set) Token: 0x060190AC RID: 102572 RVA: 0x0092FF63 File Offset: 0x0092E163
		public ushort FilegroupId { get; set; }

		// Token: 0x17007AE5 RID: 31461
		// (get) Token: 0x060190AD RID: 102573 RVA: 0x0092FF6C File Offset: 0x0092E16C
		// (set) Token: 0x060190AE RID: 102574 RVA: 0x0092FF74 File Offset: 0x0092E174
		public ulong Size { get; set; }

		// Token: 0x17007AE6 RID: 31462
		// (get) Token: 0x060190AF RID: 102575 RVA: 0x0092FF7D File Offset: 0x0092E17D
		// (set) Token: 0x060190B0 RID: 102576 RVA: 0x0092FF85 File Offset: 0x0092E185
		public string Path { get; set; }

		// Token: 0x17007AE7 RID: 31463
		// (get) Token: 0x060190B1 RID: 102577 RVA: 0x0092FF8E File Offset: 0x0092E18E
		// (set) Token: 0x060190B2 RID: 102578 RVA: 0x0092FF96 File Offset: 0x0092E196
		public byte[] IoData { get; set; }

		// Token: 0x17007AE8 RID: 31464
		// (get) Token: 0x060190B3 RID: 102579 RVA: 0x0092FF9F File Offset: 0x0092E19F
		public override string EventName
		{
			get
			{
				return "sqlserver.file_written_to_replica";
			}
		}

		// Token: 0x060190B4 RID: 102580 RVA: 0x0092FFA8 File Offset: 0x0092E1A8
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
				this.DatabaseId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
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
			case 8:
				this.IoData = SqlExtendedEvent.ConvertStringToByteArray(value);
				return;
			default:
				return;
			}
		}
	}
}
