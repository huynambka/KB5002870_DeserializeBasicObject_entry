using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002849 RID: 10313
	internal sealed class MemoryUtilizationEffectCallbackExecuted : SqlDenaliExtendedEvent
	{
		// Token: 0x1700764D RID: 30285
		// (get) Token: 0x060186B6 RID: 100022 RVA: 0x0092565A File Offset: 0x0092385A
		// (set) Token: 0x060186B7 RID: 100023 RVA: 0x00925662 File Offset: 0x00923862
		public SqlosEventOpcode Opcode { get; set; }

		// Token: 0x1700764E RID: 30286
		// (get) Token: 0x060186B8 RID: 100024 RVA: 0x0092566B File Offset: 0x0092386B
		// (set) Token: 0x060186B9 RID: 100025 RVA: 0x00925673 File Offset: 0x00923873
		public ulong WorkingSet { get; set; }

		// Token: 0x1700764F RID: 30287
		// (get) Token: 0x060186BA RID: 100026 RVA: 0x0092567C File Offset: 0x0092387C
		// (set) Token: 0x060186BB RID: 100027 RVA: 0x00925684 File Offset: 0x00923884
		public ulong Commited { get; set; }

		// Token: 0x17007650 RID: 30288
		// (get) Token: 0x060186BC RID: 100028 RVA: 0x0092568D File Offset: 0x0092388D
		// (set) Token: 0x060186BD RID: 100029 RVA: 0x00925695 File Offset: 0x00923895
		public uint Utilization { get; set; }

		// Token: 0x17007651 RID: 30289
		// (get) Token: 0x060186BE RID: 100030 RVA: 0x0092569E File Offset: 0x0092389E
		// (set) Token: 0x060186BF RID: 100031 RVA: 0x009256A6 File Offset: 0x009238A6
		public SqlosEffectType Effect { get; set; }

		// Token: 0x17007652 RID: 30290
		// (get) Token: 0x060186C0 RID: 100032 RVA: 0x009256AF File Offset: 0x009238AF
		// (set) Token: 0x060186C1 RID: 100033 RVA: 0x009256B7 File Offset: 0x009238B7
		public uint EffectDuration { get; set; }

		// Token: 0x17007653 RID: 30291
		// (get) Token: 0x060186C2 RID: 100034 RVA: 0x009256C0 File Offset: 0x009238C0
		// (set) Token: 0x060186C3 RID: 100035 RVA: 0x009256C8 File Offset: 0x009238C8
		public byte EffectState { get; set; }

		// Token: 0x17007654 RID: 30292
		// (get) Token: 0x060186C4 RID: 100036 RVA: 0x009256D1 File Offset: 0x009238D1
		// (set) Token: 0x060186C5 RID: 100037 RVA: 0x009256D9 File Offset: 0x009238D9
		public bool EffectReversedIndicator { get; set; }

		// Token: 0x17007655 RID: 30293
		// (get) Token: 0x060186C6 RID: 100038 RVA: 0x009256E2 File Offset: 0x009238E2
		public override string EventName
		{
			get
			{
				return "sqlos.memory_utilization_effect_callback_executed";
			}
		}

		// Token: 0x060186C7 RID: 100039 RVA: 0x009256EC File Offset: 0x009238EC
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Opcode = (SqlosEventOpcode)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.WorkingSet = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.Commited = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.Utilization = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.Effect = (SqlosEffectType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.EffectDuration = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.EffectState = Convert.ToByte(value, CultureInfo.InvariantCulture);
				return;
			case 7:
				this.EffectReversedIndicator = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
