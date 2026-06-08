using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200290D RID: 10509
	internal sealed class FileReadCompleted : SqlDenaliExtendedEvent
	{
		// Token: 0x17007AC0 RID: 31424
		// (get) Token: 0x06019060 RID: 102496 RVA: 0x0092FA99 File Offset: 0x0092DC99
		// (set) Token: 0x06019061 RID: 102497 RVA: 0x0092FAA1 File Offset: 0x0092DCA1
		public SqlserverFileIoMode Mode { get; set; }

		// Token: 0x17007AC1 RID: 31425
		// (get) Token: 0x06019062 RID: 102498 RVA: 0x0092FAAA File Offset: 0x0092DCAA
		// (set) Token: 0x06019063 RID: 102499 RVA: 0x0092FAB2 File Offset: 0x0092DCB2
		public ulong Duration { get; set; }

		// Token: 0x17007AC2 RID: 31426
		// (get) Token: 0x06019064 RID: 102500 RVA: 0x0092FABB File Offset: 0x0092DCBB
		// (set) Token: 0x06019065 RID: 102501 RVA: 0x0092FAC3 File Offset: 0x0092DCC3
		public string FileHandle { get; set; }

		// Token: 0x17007AC3 RID: 31427
		// (get) Token: 0x06019066 RID: 102502 RVA: 0x0092FACC File Offset: 0x0092DCCC
		// (set) Token: 0x06019067 RID: 102503 RVA: 0x0092FAD4 File Offset: 0x0092DCD4
		public ulong Offset { get; set; }

		// Token: 0x17007AC4 RID: 31428
		// (get) Token: 0x06019068 RID: 102504 RVA: 0x0092FADD File Offset: 0x0092DCDD
		// (set) Token: 0x06019069 RID: 102505 RVA: 0x0092FAE5 File Offset: 0x0092DCE5
		public uint DatabaseId { get; set; }

		// Token: 0x17007AC5 RID: 31429
		// (get) Token: 0x0601906A RID: 102506 RVA: 0x0092FAEE File Offset: 0x0092DCEE
		// (set) Token: 0x0601906B RID: 102507 RVA: 0x0092FAF6 File Offset: 0x0092DCF6
		public ushort FileId { get; set; }

		// Token: 0x17007AC6 RID: 31430
		// (get) Token: 0x0601906C RID: 102508 RVA: 0x0092FAFF File Offset: 0x0092DCFF
		// (set) Token: 0x0601906D RID: 102509 RVA: 0x0092FB07 File Offset: 0x0092DD07
		public ushort FilegroupId { get; set; }

		// Token: 0x17007AC7 RID: 31431
		// (get) Token: 0x0601906E RID: 102510 RVA: 0x0092FB10 File Offset: 0x0092DD10
		// (set) Token: 0x0601906F RID: 102511 RVA: 0x0092FB18 File Offset: 0x0092DD18
		public ulong Size { get; set; }

		// Token: 0x17007AC8 RID: 31432
		// (get) Token: 0x06019070 RID: 102512 RVA: 0x0092FB21 File Offset: 0x0092DD21
		// (set) Token: 0x06019071 RID: 102513 RVA: 0x0092FB29 File Offset: 0x0092DD29
		public string Path { get; set; }

		// Token: 0x17007AC9 RID: 31433
		// (get) Token: 0x06019072 RID: 102514 RVA: 0x0092FB32 File Offset: 0x0092DD32
		// (set) Token: 0x06019073 RID: 102515 RVA: 0x0092FB3A File Offset: 0x0092DD3A
		public byte[] IoData { get; set; }

		// Token: 0x17007ACA RID: 31434
		// (get) Token: 0x06019074 RID: 102516 RVA: 0x0092FB43 File Offset: 0x0092DD43
		public override string EventName
		{
			get
			{
				return "sqlserver.file_read_completed";
			}
		}

		// Token: 0x06019075 RID: 102517 RVA: 0x0092FB4C File Offset: 0x0092DD4C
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
			case 9:
				this.IoData = SqlExtendedEvent.ConvertStringToByteArray(value);
				return;
			default:
				return;
			}
		}
	}
}
