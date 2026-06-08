using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002827 RID: 10279
	internal sealed class FiletableStoreItemMoverename : SqlDenaliExtendedEvent
	{
		// Token: 0x17007542 RID: 30018
		// (get) Token: 0x0601847E RID: 99454 RVA: 0x0092303C File Offset: 0x0092123C
		// (set) Token: 0x0601847F RID: 99455 RVA: 0x00923044 File Offset: 0x00921244
		public uint CorrelationProcessId { get; set; }

		// Token: 0x17007543 RID: 30019
		// (get) Token: 0x06018480 RID: 99456 RVA: 0x0092304D File Offset: 0x0092124D
		// (set) Token: 0x06018481 RID: 99457 RVA: 0x00923055 File Offset: 0x00921255
		public uint CorrelationThreadId { get; set; }

		// Token: 0x17007544 RID: 30020
		// (get) Token: 0x06018482 RID: 99458 RVA: 0x0092305E File Offset: 0x0092125E
		// (set) Token: 0x06018483 RID: 99459 RVA: 0x00923066 File Offset: 0x00921266
		public uint CorrelationHandleId { get; set; }

		// Token: 0x17007545 RID: 30021
		// (get) Token: 0x06018484 RID: 99460 RVA: 0x0092306F File Offset: 0x0092126F
		// (set) Token: 0x06018485 RID: 99461 RVA: 0x00923077 File Offset: 0x00921277
		public uint CorrelationIrpId { get; set; }

		// Token: 0x17007546 RID: 30022
		// (get) Token: 0x06018486 RID: 99462 RVA: 0x00923080 File Offset: 0x00921280
		// (set) Token: 0x06018487 RID: 99463 RVA: 0x00923088 File Offset: 0x00921288
		public uint CorrelationRequestId { get; set; }

		// Token: 0x17007547 RID: 30023
		// (get) Token: 0x06018488 RID: 99464 RVA: 0x00923091 File Offset: 0x00921291
		// (set) Token: 0x06018489 RID: 99465 RVA: 0x00923099 File Offset: 0x00921299
		public uint FileContext { get; set; }

		// Token: 0x17007548 RID: 30024
		// (get) Token: 0x0601848A RID: 99466 RVA: 0x009230A2 File Offset: 0x009212A2
		// (set) Token: 0x0601848B RID: 99467 RVA: 0x009230AA File Offset: 0x009212AA
		public ulong Duration { get; set; }

		// Token: 0x17007549 RID: 30025
		// (get) Token: 0x0601848C RID: 99468 RVA: 0x009230B3 File Offset: 0x009212B3
		// (set) Token: 0x0601848D RID: 99469 RVA: 0x009230BB File Offset: 0x009212BB
		public DateTime StartTimestamp { get; set; }

		// Token: 0x1700754A RID: 30026
		// (get) Token: 0x0601848E RID: 99470 RVA: 0x009230C4 File Offset: 0x009212C4
		// (set) Token: 0x0601848F RID: 99471 RVA: 0x009230CC File Offset: 0x009212CC
		public DateTime EndTimestamp { get; set; }

		// Token: 0x1700754B RID: 30027
		// (get) Token: 0x06018490 RID: 99472 RVA: 0x009230D5 File Offset: 0x009212D5
		// (set) Token: 0x06018491 RID: 99473 RVA: 0x009230DD File Offset: 0x009212DD
		public bool RenameOnly { get; set; }

		// Token: 0x1700754C RID: 30028
		// (get) Token: 0x06018492 RID: 99474 RVA: 0x009230E6 File Offset: 0x009212E6
		// (set) Token: 0x06018493 RID: 99475 RVA: 0x009230EE File Offset: 0x009212EE
		public bool ReplaceExisting { get; set; }

		// Token: 0x1700754D RID: 30029
		// (get) Token: 0x06018494 RID: 99476 RVA: 0x009230F7 File Offset: 0x009212F7
		// (set) Token: 0x06018495 RID: 99477 RVA: 0x009230FF File Offset: 0x009212FF
		public string CasePreservedName { get; set; }

		// Token: 0x1700754E RID: 30030
		// (get) Token: 0x06018496 RID: 99478 RVA: 0x00923108 File Offset: 0x00921308
		// (set) Token: 0x06018497 RID: 99479 RVA: 0x00923110 File Offset: 0x00921310
		public byte[] ItemId { get; set; }

		// Token: 0x1700754F RID: 30031
		// (get) Token: 0x06018498 RID: 99480 RVA: 0x00923119 File Offset: 0x00921319
		// (set) Token: 0x06018499 RID: 99481 RVA: 0x00923121 File Offset: 0x00921321
		public string OriginalPath { get; set; }

		// Token: 0x17007550 RID: 30032
		// (get) Token: 0x0601849A RID: 99482 RVA: 0x0092312A File Offset: 0x0092132A
		// (set) Token: 0x0601849B RID: 99483 RVA: 0x00923132 File Offset: 0x00921332
		public byte[] OriginalItemId { get; set; }

		// Token: 0x17007551 RID: 30033
		// (get) Token: 0x0601849C RID: 99484 RVA: 0x0092313B File Offset: 0x0092133B
		public override string EventName
		{
			get
			{
				return "filestream.filetable_store_item_moverename";
			}
		}

		// Token: 0x0601849D RID: 99485 RVA: 0x00923144 File Offset: 0x00921344
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.CorrelationProcessId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.CorrelationThreadId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.CorrelationHandleId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.CorrelationIrpId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.CorrelationRequestId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.FileContext = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.Duration = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 7:
				this.StartTimestamp = Convert.ToDateTime(value, CultureInfo.InvariantCulture);
				return;
			case 8:
				this.EndTimestamp = Convert.ToDateTime(value, CultureInfo.InvariantCulture);
				return;
			case 9:
				this.RenameOnly = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 10:
				this.ReplaceExisting = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 11:
				this.CasePreservedName = value;
				return;
			case 12:
				this.ItemId = SqlExtendedEvent.ConvertStringToByteArray(value);
				return;
			case 13:
				this.OriginalPath = value;
				return;
			case 14:
				this.OriginalItemId = SqlExtendedEvent.ConvertStringToByteArray(value);
				return;
			default:
				return;
			}
		}
	}
}
