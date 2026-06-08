using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002826 RID: 10278
	internal sealed class FiletableStoreItemModify : SqlDenaliExtendedEvent
	{
		// Token: 0x17007523 RID: 29987
		// (get) Token: 0x0601843F RID: 99391 RVA: 0x00922BB3 File Offset: 0x00920DB3
		// (set) Token: 0x06018440 RID: 99392 RVA: 0x00922BBB File Offset: 0x00920DBB
		public uint CorrelationProcessId { get; set; }

		// Token: 0x17007524 RID: 29988
		// (get) Token: 0x06018441 RID: 99393 RVA: 0x00922BC4 File Offset: 0x00920DC4
		// (set) Token: 0x06018442 RID: 99394 RVA: 0x00922BCC File Offset: 0x00920DCC
		public uint CorrelationThreadId { get; set; }

		// Token: 0x17007525 RID: 29989
		// (get) Token: 0x06018443 RID: 99395 RVA: 0x00922BD5 File Offset: 0x00920DD5
		// (set) Token: 0x06018444 RID: 99396 RVA: 0x00922BDD File Offset: 0x00920DDD
		public uint CorrelationHandleId { get; set; }

		// Token: 0x17007526 RID: 29990
		// (get) Token: 0x06018445 RID: 99397 RVA: 0x00922BE6 File Offset: 0x00920DE6
		// (set) Token: 0x06018446 RID: 99398 RVA: 0x00922BEE File Offset: 0x00920DEE
		public uint CorrelationIrpId { get; set; }

		// Token: 0x17007527 RID: 29991
		// (get) Token: 0x06018447 RID: 99399 RVA: 0x00922BF7 File Offset: 0x00920DF7
		// (set) Token: 0x06018448 RID: 99400 RVA: 0x00922BFF File Offset: 0x00920DFF
		public uint CorrelationRequestId { get; set; }

		// Token: 0x17007528 RID: 29992
		// (get) Token: 0x06018449 RID: 99401 RVA: 0x00922C08 File Offset: 0x00920E08
		// (set) Token: 0x0601844A RID: 99402 RVA: 0x00922C10 File Offset: 0x00920E10
		public uint FileContext { get; set; }

		// Token: 0x17007529 RID: 29993
		// (get) Token: 0x0601844B RID: 99403 RVA: 0x00922C19 File Offset: 0x00920E19
		// (set) Token: 0x0601844C RID: 99404 RVA: 0x00922C21 File Offset: 0x00920E21
		public ulong Duration { get; set; }

		// Token: 0x1700752A RID: 29994
		// (get) Token: 0x0601844D RID: 99405 RVA: 0x00922C2A File Offset: 0x00920E2A
		// (set) Token: 0x0601844E RID: 99406 RVA: 0x00922C32 File Offset: 0x00920E32
		public DateTime StartTimestamp { get; set; }

		// Token: 0x1700752B RID: 29995
		// (get) Token: 0x0601844F RID: 99407 RVA: 0x00922C3B File Offset: 0x00920E3B
		// (set) Token: 0x06018450 RID: 99408 RVA: 0x00922C43 File Offset: 0x00920E43
		public DateTime EndTimestamp { get; set; }

		// Token: 0x1700752C RID: 29996
		// (get) Token: 0x06018451 RID: 99409 RVA: 0x00922C4C File Offset: 0x00920E4C
		// (set) Token: 0x06018452 RID: 99410 RVA: 0x00922C54 File Offset: 0x00920E54
		public FilestreamFiletableStoreItemModifyType OperationType { get; set; }

		// Token: 0x1700752D RID: 29997
		// (get) Token: 0x06018453 RID: 99411 RVA: 0x00922C5D File Offset: 0x00920E5D
		// (set) Token: 0x06018454 RID: 99412 RVA: 0x00922C65 File Offset: 0x00920E65
		public bool DataChanged { get; set; }

		// Token: 0x1700752E RID: 29998
		// (get) Token: 0x06018455 RID: 99413 RVA: 0x00922C6E File Offset: 0x00920E6E
		// (set) Token: 0x06018456 RID: 99414 RVA: 0x00922C76 File Offset: 0x00920E76
		public DateTime CreationTime { get; set; }

		// Token: 0x1700752F RID: 29999
		// (get) Token: 0x06018457 RID: 99415 RVA: 0x00922C7F File Offset: 0x00920E7F
		// (set) Token: 0x06018458 RID: 99416 RVA: 0x00922C87 File Offset: 0x00920E87
		public DateTime LastWriteTime { get; set; }

		// Token: 0x17007530 RID: 30000
		// (get) Token: 0x06018459 RID: 99417 RVA: 0x00922C90 File Offset: 0x00920E90
		// (set) Token: 0x0601845A RID: 99418 RVA: 0x00922C98 File Offset: 0x00920E98
		public DateTime LastAccessTime { get; set; }

		// Token: 0x17007531 RID: 30001
		// (get) Token: 0x0601845B RID: 99419 RVA: 0x00922CA1 File Offset: 0x00920EA1
		// (set) Token: 0x0601845C RID: 99420 RVA: 0x00922CA9 File Offset: 0x00920EA9
		public DateTime ChangeTime { get; set; }

		// Token: 0x17007532 RID: 30002
		// (get) Token: 0x0601845D RID: 99421 RVA: 0x00922CB2 File Offset: 0x00920EB2
		// (set) Token: 0x0601845E RID: 99422 RVA: 0x00922CBA File Offset: 0x00920EBA
		public uint Attributes { get; set; }

		// Token: 0x17007533 RID: 30003
		// (get) Token: 0x0601845F RID: 99423 RVA: 0x00922CC3 File Offset: 0x00920EC3
		// (set) Token: 0x06018460 RID: 99424 RVA: 0x00922CCB File Offset: 0x00920ECB
		public long EndOfFile { get; set; }

		// Token: 0x17007534 RID: 30004
		// (get) Token: 0x06018461 RID: 99425 RVA: 0x00922CD4 File Offset: 0x00920ED4
		// (set) Token: 0x06018462 RID: 99426 RVA: 0x00922CDC File Offset: 0x00920EDC
		public long AllocationSize { get; set; }

		// Token: 0x17007535 RID: 30005
		// (get) Token: 0x06018463 RID: 99427 RVA: 0x00922CE5 File Offset: 0x00920EE5
		// (set) Token: 0x06018464 RID: 99428 RVA: 0x00922CED File Offset: 0x00920EED
		public DateTime OriginalCreationTime { get; set; }

		// Token: 0x17007536 RID: 30006
		// (get) Token: 0x06018465 RID: 99429 RVA: 0x00922CF6 File Offset: 0x00920EF6
		// (set) Token: 0x06018466 RID: 99430 RVA: 0x00922CFE File Offset: 0x00920EFE
		public DateTime OriginalLastWriteTime { get; set; }

		// Token: 0x17007537 RID: 30007
		// (get) Token: 0x06018467 RID: 99431 RVA: 0x00922D07 File Offset: 0x00920F07
		// (set) Token: 0x06018468 RID: 99432 RVA: 0x00922D0F File Offset: 0x00920F0F
		public DateTime OriginalLastAccessTime { get; set; }

		// Token: 0x17007538 RID: 30008
		// (get) Token: 0x06018469 RID: 99433 RVA: 0x00922D18 File Offset: 0x00920F18
		// (set) Token: 0x0601846A RID: 99434 RVA: 0x00922D20 File Offset: 0x00920F20
		public DateTime OriginalChangeTime { get; set; }

		// Token: 0x17007539 RID: 30009
		// (get) Token: 0x0601846B RID: 99435 RVA: 0x00922D29 File Offset: 0x00920F29
		// (set) Token: 0x0601846C RID: 99436 RVA: 0x00922D31 File Offset: 0x00920F31
		public uint OriginalAttributes { get; set; }

		// Token: 0x1700753A RID: 30010
		// (get) Token: 0x0601846D RID: 99437 RVA: 0x00922D3A File Offset: 0x00920F3A
		// (set) Token: 0x0601846E RID: 99438 RVA: 0x00922D42 File Offset: 0x00920F42
		public long OriginalEndOfFile { get; set; }

		// Token: 0x1700753B RID: 30011
		// (get) Token: 0x0601846F RID: 99439 RVA: 0x00922D4B File Offset: 0x00920F4B
		// (set) Token: 0x06018470 RID: 99440 RVA: 0x00922D53 File Offset: 0x00920F53
		public long OriginalAllocationSize { get; set; }

		// Token: 0x1700753C RID: 30012
		// (get) Token: 0x06018471 RID: 99441 RVA: 0x00922D5C File Offset: 0x00920F5C
		// (set) Token: 0x06018472 RID: 99442 RVA: 0x00922D64 File Offset: 0x00920F64
		public string VolumeDeviceName { get; set; }

		// Token: 0x1700753D RID: 30013
		// (get) Token: 0x06018473 RID: 99443 RVA: 0x00922D6D File Offset: 0x00920F6D
		// (set) Token: 0x06018474 RID: 99444 RVA: 0x00922D75 File Offset: 0x00920F75
		public string RelativePath { get; set; }

		// Token: 0x1700753E RID: 30014
		// (get) Token: 0x06018475 RID: 99445 RVA: 0x00922D7E File Offset: 0x00920F7E
		// (set) Token: 0x06018476 RID: 99446 RVA: 0x00922D86 File Offset: 0x00920F86
		public string OriginalVolumeDeviceName { get; set; }

		// Token: 0x1700753F RID: 30015
		// (get) Token: 0x06018477 RID: 99447 RVA: 0x00922D8F File Offset: 0x00920F8F
		// (set) Token: 0x06018478 RID: 99448 RVA: 0x00922D97 File Offset: 0x00920F97
		public string OriginalRelativePath { get; set; }

		// Token: 0x17007540 RID: 30016
		// (get) Token: 0x06018479 RID: 99449 RVA: 0x00922DA0 File Offset: 0x00920FA0
		// (set) Token: 0x0601847A RID: 99450 RVA: 0x00922DA8 File Offset: 0x00920FA8
		public byte[] ItemContext { get; set; }

		// Token: 0x17007541 RID: 30017
		// (get) Token: 0x0601847B RID: 99451 RVA: 0x00922DB1 File Offset: 0x00920FB1
		public override string EventName
		{
			get
			{
				return "filestream.filetable_store_item_modify";
			}
		}

		// Token: 0x0601847C RID: 99452 RVA: 0x00922DB8 File Offset: 0x00920FB8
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
				this.OperationType = (FilestreamFiletableStoreItemModifyType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 10:
				this.DataChanged = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 11:
				this.CreationTime = Convert.ToDateTime(value, CultureInfo.InvariantCulture);
				return;
			case 12:
				this.LastWriteTime = Convert.ToDateTime(value, CultureInfo.InvariantCulture);
				return;
			case 13:
				this.LastAccessTime = Convert.ToDateTime(value, CultureInfo.InvariantCulture);
				return;
			case 14:
				this.ChangeTime = Convert.ToDateTime(value, CultureInfo.InvariantCulture);
				return;
			case 15:
				this.Attributes = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 16:
				this.EndOfFile = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 17:
				this.AllocationSize = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 18:
				this.OriginalCreationTime = Convert.ToDateTime(value, CultureInfo.InvariantCulture);
				return;
			case 19:
				this.OriginalLastWriteTime = Convert.ToDateTime(value, CultureInfo.InvariantCulture);
				return;
			case 20:
				this.OriginalLastAccessTime = Convert.ToDateTime(value, CultureInfo.InvariantCulture);
				return;
			case 21:
				this.OriginalChangeTime = Convert.ToDateTime(value, CultureInfo.InvariantCulture);
				return;
			case 22:
				this.OriginalAttributes = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 23:
				this.OriginalEndOfFile = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 24:
				this.OriginalAllocationSize = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 25:
				this.VolumeDeviceName = value;
				return;
			case 26:
				this.RelativePath = value;
				return;
			case 27:
				this.OriginalVolumeDeviceName = value;
				return;
			case 28:
				this.OriginalRelativePath = value;
				return;
			case 29:
				this.ItemContext = SqlExtendedEvent.ConvertStringToByteArray(value);
				return;
			default:
				return;
			}
		}
	}
}
