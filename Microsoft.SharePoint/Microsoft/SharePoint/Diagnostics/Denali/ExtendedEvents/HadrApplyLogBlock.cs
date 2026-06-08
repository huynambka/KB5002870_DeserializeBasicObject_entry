using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002929 RID: 10537
	internal sealed class HadrApplyLogBlock : SqlDenaliExtendedEvent
	{
		// Token: 0x17007B62 RID: 31586
		// (get) Token: 0x060191C0 RID: 102848 RVA: 0x0093113B File Offset: 0x0092F33B
		// (set) Token: 0x060191C1 RID: 102849 RVA: 0x00931143 File Offset: 0x0092F343
		public ulong LogBlockId { get; set; }

		// Token: 0x17007B63 RID: 31587
		// (get) Token: 0x060191C2 RID: 102850 RVA: 0x0093114C File Offset: 0x0092F34C
		// (set) Token: 0x060191C3 RID: 102851 RVA: 0x00931154 File Offset: 0x0092F354
		public uint LogBlockSize { get; set; }

		// Token: 0x17007B64 RID: 31588
		// (get) Token: 0x060191C4 RID: 102852 RVA: 0x0093115D File Offset: 0x0092F35D
		// (set) Token: 0x060191C5 RID: 102853 RVA: 0x00931165 File Offset: 0x0092F365
		public ulong LogBlockAcknowledgmentSequence { get; set; }

		// Token: 0x17007B65 RID: 31589
		// (get) Token: 0x060191C6 RID: 102854 RVA: 0x0093116E File Offset: 0x0092F36E
		// (set) Token: 0x060191C7 RID: 102855 RVA: 0x00931176 File Offset: 0x0092F376
		public ushort Mode { get; set; }

		// Token: 0x17007B66 RID: 31590
		// (get) Token: 0x060191C8 RID: 102856 RVA: 0x0093117F File Offset: 0x0092F37F
		// (set) Token: 0x060191C9 RID: 102857 RVA: 0x00931187 File Offset: 0x0092F387
		public Guid DatabaseReplicaId { get; set; }

		// Token: 0x17007B67 RID: 31591
		// (get) Token: 0x060191CA RID: 102858 RVA: 0x00931190 File Offset: 0x0092F390
		public override string EventName
		{
			get
			{
				return "sqlserver.hadr_apply_log_block";
			}
		}

		// Token: 0x060191CB RID: 102859 RVA: 0x00931198 File Offset: 0x0092F398
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.LogBlockId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.LogBlockSize = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.LogBlockAcknowledgmentSequence = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.Mode = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.DatabaseReplicaId = Guid.Parse(value);
				return;
			default:
				return;
			}
		}
	}
}
