using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200290F RID: 10511
	internal sealed class FileWritten : SqlDenaliExtendedEvent
	{
		// Token: 0x17007AD5 RID: 31445
		// (get) Token: 0x0601908C RID: 102540 RVA: 0x0092FD9B File Offset: 0x0092DF9B
		// (set) Token: 0x0601908D RID: 102541 RVA: 0x0092FDA3 File Offset: 0x0092DFA3
		public SqlserverFileIoMode Mode { get; set; }

		// Token: 0x17007AD6 RID: 31446
		// (get) Token: 0x0601908E RID: 102542 RVA: 0x0092FDAC File Offset: 0x0092DFAC
		// (set) Token: 0x0601908F RID: 102543 RVA: 0x0092FDB4 File Offset: 0x0092DFB4
		public string FileHandle { get; set; }

		// Token: 0x17007AD7 RID: 31447
		// (get) Token: 0x06019090 RID: 102544 RVA: 0x0092FDBD File Offset: 0x0092DFBD
		// (set) Token: 0x06019091 RID: 102545 RVA: 0x0092FDC5 File Offset: 0x0092DFC5
		public ulong Offset { get; set; }

		// Token: 0x17007AD8 RID: 31448
		// (get) Token: 0x06019092 RID: 102546 RVA: 0x0092FDCE File Offset: 0x0092DFCE
		// (set) Token: 0x06019093 RID: 102547 RVA: 0x0092FDD6 File Offset: 0x0092DFD6
		public uint DatabaseId { get; set; }

		// Token: 0x17007AD9 RID: 31449
		// (get) Token: 0x06019094 RID: 102548 RVA: 0x0092FDDF File Offset: 0x0092DFDF
		// (set) Token: 0x06019095 RID: 102549 RVA: 0x0092FDE7 File Offset: 0x0092DFE7
		public ushort FileId { get; set; }

		// Token: 0x17007ADA RID: 31450
		// (get) Token: 0x06019096 RID: 102550 RVA: 0x0092FDF0 File Offset: 0x0092DFF0
		// (set) Token: 0x06019097 RID: 102551 RVA: 0x0092FDF8 File Offset: 0x0092DFF8
		public ushort FilegroupId { get; set; }

		// Token: 0x17007ADB RID: 31451
		// (get) Token: 0x06019098 RID: 102552 RVA: 0x0092FE01 File Offset: 0x0092E001
		// (set) Token: 0x06019099 RID: 102553 RVA: 0x0092FE09 File Offset: 0x0092E009
		public ulong Size { get; set; }

		// Token: 0x17007ADC RID: 31452
		// (get) Token: 0x0601909A RID: 102554 RVA: 0x0092FE12 File Offset: 0x0092E012
		// (set) Token: 0x0601909B RID: 102555 RVA: 0x0092FE1A File Offset: 0x0092E01A
		public string Path { get; set; }

		// Token: 0x17007ADD RID: 31453
		// (get) Token: 0x0601909C RID: 102556 RVA: 0x0092FE23 File Offset: 0x0092E023
		// (set) Token: 0x0601909D RID: 102557 RVA: 0x0092FE2B File Offset: 0x0092E02B
		public byte[] IoData { get; set; }

		// Token: 0x17007ADE RID: 31454
		// (get) Token: 0x0601909E RID: 102558 RVA: 0x0092FE34 File Offset: 0x0092E034
		public override string EventName
		{
			get
			{
				return "sqlserver.file_written";
			}
		}

		// Token: 0x0601909F RID: 102559 RVA: 0x0092FE3C File Offset: 0x0092E03C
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
			case 8:
				this.IoData = SqlExtendedEvent.ConvertStringToByteArray(value);
				return;
			default:
				return;
			}
		}
	}
}
