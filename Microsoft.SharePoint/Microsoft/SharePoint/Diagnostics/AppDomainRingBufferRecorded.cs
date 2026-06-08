using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002AFA RID: 11002
	internal sealed class AppDomainRingBufferRecorded : SqlExtendedEvent
	{
		// Token: 0x1700858F RID: 34191
		// (get) Token: 0x0601A7AC RID: 108460 RVA: 0x009489EE File Offset: 0x00946BEE
		// (set) Token: 0x0601A7AD RID: 108461 RVA: 0x009489F6 File Offset: 0x00946BF6
		public uint Id { get; set; }

		// Token: 0x17008590 RID: 34192
		// (get) Token: 0x0601A7AE RID: 108462 RVA: 0x009489FF File Offset: 0x00946BFF
		// (set) Token: 0x0601A7AF RID: 108463 RVA: 0x00948A07 File Offset: 0x00946C07
		public ulong Timestamp { get; set; }

		// Token: 0x17008591 RID: 34193
		// (get) Token: 0x0601A7B0 RID: 108464 RVA: 0x00948A10 File Offset: 0x00946C10
		// (set) Token: 0x0601A7B1 RID: 108465 RVA: 0x00948A18 File Offset: 0x00946C18
		public long AppDomainAddress { get; set; }

		// Token: 0x17008592 RID: 34194
		// (get) Token: 0x0601A7B2 RID: 108466 RVA: 0x00948A21 File Offset: 0x00946C21
		// (set) Token: 0x0601A7B3 RID: 108467 RVA: 0x00948A29 File Offset: 0x00946C29
		public ushort DatabaseId { get; set; }

		// Token: 0x17008593 RID: 34195
		// (get) Token: 0x0601A7B4 RID: 108468 RVA: 0x00948A32 File Offset: 0x00946C32
		// (set) Token: 0x0601A7B5 RID: 108469 RVA: 0x00948A3A File Offset: 0x00946C3A
		public uint OwnerId { get; set; }

		// Token: 0x17008594 RID: 34196
		// (get) Token: 0x0601A7B6 RID: 108470 RVA: 0x00948A43 File Offset: 0x00946C43
		// (set) Token: 0x0601A7B7 RID: 108471 RVA: 0x00948A4B File Offset: 0x00946C4B
		public int Generation { get; set; }

		// Token: 0x17008595 RID: 34197
		// (get) Token: 0x0601A7B8 RID: 108472 RVA: 0x00948A54 File Offset: 0x00946C54
		// (set) Token: 0x0601A7B9 RID: 108473 RVA: 0x00948A5C File Offset: 0x00946C5C
		public uint References { get; set; }

		// Token: 0x17008596 RID: 34198
		// (get) Token: 0x0601A7BA RID: 108474 RVA: 0x00948A65 File Offset: 0x00946C65
		// (set) Token: 0x0601A7BB RID: 108475 RVA: 0x00948A6D File Offset: 0x00946C6D
		public uint WeakReferences { get; set; }

		// Token: 0x17008597 RID: 34199
		// (get) Token: 0x0601A7BC RID: 108476 RVA: 0x00948A76 File Offset: 0x00946C76
		// (set) Token: 0x0601A7BD RID: 108477 RVA: 0x00948A7E File Offset: 0x00946C7E
		public long TaskAddress { get; set; }

		// Token: 0x17008598 RID: 34200
		// (get) Token: 0x0601A7BE RID: 108478 RVA: 0x00948A87 File Offset: 0x00946C87
		// (set) Token: 0x0601A7BF RID: 108479 RVA: 0x00948A8F File Offset: 0x00946C8F
		public string Action { get; set; }

		// Token: 0x17008599 RID: 34201
		// (get) Token: 0x0601A7C0 RID: 108480 RVA: 0x00948A98 File Offset: 0x00946C98
		// (set) Token: 0x0601A7C1 RID: 108481 RVA: 0x00948AA0 File Offset: 0x00946CA0
		public string Type { get; set; }

		// Token: 0x1700859A RID: 34202
		// (get) Token: 0x0601A7C2 RID: 108482 RVA: 0x00948AA9 File Offset: 0x00946CA9
		// (set) Token: 0x0601A7C3 RID: 108483 RVA: 0x00948AB1 File Offset: 0x00946CB1
		public string State { get; set; }

		// Token: 0x1700859B RID: 34203
		// (get) Token: 0x0601A7C4 RID: 108484 RVA: 0x00948ABA File Offset: 0x00946CBA
		// (set) Token: 0x0601A7C5 RID: 108485 RVA: 0x00948AC2 File Offset: 0x00946CC2
		public long[] CallStack { get; set; }

		// Token: 0x1700859C RID: 34204
		// (get) Token: 0x0601A7C6 RID: 108486 RVA: 0x00948ACB File Offset: 0x00946CCB
		public override string EventName
		{
			get
			{
				return "sqlserver.app_domain_ring_buffer_recorded";
			}
		}

		// Token: 0x0601A7C7 RID: 108487 RVA: 0x00948AD4 File Offset: 0x00946CD4
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Id = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.Timestamp = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.AppDomainAddress = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.DatabaseId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.OwnerId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.Generation = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.References = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 7:
				this.WeakReferences = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 8:
				this.TaskAddress = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 9:
				this.Action = value;
				return;
			case 10:
				this.Type = value;
				return;
			case 11:
				this.State = value;
				return;
			case 12:
				this.CallStack = SqlExtendedEvent.ConvertStringInt64Array(value);
				return;
			default:
				return;
			}
		}
	}
}
