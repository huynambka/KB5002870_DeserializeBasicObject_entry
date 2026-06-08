using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002829 RID: 10281
	internal sealed class FiletableStoreTableOperation : SqlDenaliExtendedEvent
	{
		// Token: 0x1700755A RID: 30042
		// (get) Token: 0x060184B0 RID: 99504 RVA: 0x009233B4 File Offset: 0x009215B4
		// (set) Token: 0x060184B1 RID: 99505 RVA: 0x009233BC File Offset: 0x009215BC
		public ulong Duration { get; set; }

		// Token: 0x1700755B RID: 30043
		// (get) Token: 0x060184B2 RID: 99506 RVA: 0x009233C5 File Offset: 0x009215C5
		// (set) Token: 0x060184B3 RID: 99507 RVA: 0x009233CD File Offset: 0x009215CD
		public DateTime StartTimestamp { get; set; }

		// Token: 0x1700755C RID: 30044
		// (get) Token: 0x060184B4 RID: 99508 RVA: 0x009233D6 File Offset: 0x009215D6
		// (set) Token: 0x060184B5 RID: 99509 RVA: 0x009233DE File Offset: 0x009215DE
		public DateTime EndTimestamp { get; set; }

		// Token: 0x1700755D RID: 30045
		// (get) Token: 0x060184B6 RID: 99510 RVA: 0x009233E7 File Offset: 0x009215E7
		// (set) Token: 0x060184B7 RID: 99511 RVA: 0x009233EF File Offset: 0x009215EF
		public FilestreamFiletableStoreTableOperationType OperationType { get; set; }

		// Token: 0x1700755E RID: 30046
		// (get) Token: 0x060184B8 RID: 99512 RVA: 0x009233F8 File Offset: 0x009215F8
		// (set) Token: 0x060184B9 RID: 99513 RVA: 0x00923400 File Offset: 0x00921600
		public FilestreamFiletableStorePhase OperationPhase { get; set; }

		// Token: 0x1700755F RID: 30047
		// (get) Token: 0x060184BA RID: 99514 RVA: 0x00923409 File Offset: 0x00921609
		// (set) Token: 0x060184BB RID: 99515 RVA: 0x00923411 File Offset: 0x00921611
		public uint DatabaseId { get; set; }

		// Token: 0x17007560 RID: 30048
		// (get) Token: 0x060184BC RID: 99516 RVA: 0x0092341A File Offset: 0x0092161A
		// (set) Token: 0x060184BD RID: 99517 RVA: 0x00923422 File Offset: 0x00921622
		public uint TableId { get; set; }

		// Token: 0x17007561 RID: 30049
		// (get) Token: 0x060184BE RID: 99518 RVA: 0x0092342B File Offset: 0x0092162B
		// (set) Token: 0x060184BF RID: 99519 RVA: 0x00923433 File Offset: 0x00921633
		public short FiletableVersion { get; set; }

		// Token: 0x17007562 RID: 30050
		// (get) Token: 0x060184C0 RID: 99520 RVA: 0x0092343C File Offset: 0x0092163C
		// (set) Token: 0x060184C1 RID: 99521 RVA: 0x00923444 File Offset: 0x00921644
		public bool IsEnabled { get; set; }

		// Token: 0x17007563 RID: 30051
		// (get) Token: 0x060184C2 RID: 99522 RVA: 0x0092344D File Offset: 0x0092164D
		// (set) Token: 0x060184C3 RID: 99523 RVA: 0x00923455 File Offset: 0x00921655
		public uint FilenameCollation { get; set; }

		// Token: 0x17007564 RID: 30052
		// (get) Token: 0x060184C4 RID: 99524 RVA: 0x0092345E File Offset: 0x0092165E
		// (set) Token: 0x060184C5 RID: 99525 RVA: 0x00923466 File Offset: 0x00921666
		public DateTime CreationTime { get; set; }

		// Token: 0x17007565 RID: 30053
		// (get) Token: 0x060184C6 RID: 99526 RVA: 0x0092346F File Offset: 0x0092166F
		// (set) Token: 0x060184C7 RID: 99527 RVA: 0x00923477 File Offset: 0x00921677
		public DateTime LastWriteTime { get; set; }

		// Token: 0x17007566 RID: 30054
		// (get) Token: 0x060184C8 RID: 99528 RVA: 0x00923480 File Offset: 0x00921680
		// (set) Token: 0x060184C9 RID: 99529 RVA: 0x00923488 File Offset: 0x00921688
		public string TableDirectoryName { get; set; }

		// Token: 0x17007567 RID: 30055
		// (get) Token: 0x060184CA RID: 99530 RVA: 0x00923491 File Offset: 0x00921691
		public override string EventName
		{
			get
			{
				return "filestream.filetable_store_table_operation";
			}
		}

		// Token: 0x060184CB RID: 99531 RVA: 0x00923498 File Offset: 0x00921698
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Duration = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.StartTimestamp = Convert.ToDateTime(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.EndTimestamp = Convert.ToDateTime(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.OperationType = (FilestreamFiletableStoreTableOperationType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.OperationPhase = (FilestreamFiletableStorePhase)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.TableId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 7:
				this.FiletableVersion = Convert.ToInt16(value, CultureInfo.InvariantCulture);
				return;
			case 8:
				this.IsEnabled = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 9:
				this.FilenameCollation = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 10:
				this.CreationTime = Convert.ToDateTime(value, CultureInfo.InvariantCulture);
				return;
			case 11:
				this.LastWriteTime = Convert.ToDateTime(value, CultureInfo.InvariantCulture);
				return;
			case 12:
				this.TableDirectoryName = value;
				return;
			default:
				return;
			}
		}
	}
}
