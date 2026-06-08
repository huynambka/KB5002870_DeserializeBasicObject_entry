using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002ADB RID: 10971
	internal sealed class MemoryUtilizationEffectCallbackExecuted : SqlExtendedEvent
	{
		// Token: 0x170084A7 RID: 33959
		// (get) Token: 0x0601A5BD RID: 107965 RVA: 0x00946738 File Offset: 0x00944938
		// (set) Token: 0x0601A5BE RID: 107966 RVA: 0x00946740 File Offset: 0x00944940
		public SqlosEventOpcode Opcode { get; set; }

		// Token: 0x170084A8 RID: 33960
		// (get) Token: 0x0601A5BF RID: 107967 RVA: 0x00946749 File Offset: 0x00944949
		// (set) Token: 0x0601A5C0 RID: 107968 RVA: 0x00946751 File Offset: 0x00944951
		public ulong WorkingSet { get; set; }

		// Token: 0x170084A9 RID: 33961
		// (get) Token: 0x0601A5C1 RID: 107969 RVA: 0x0094675A File Offset: 0x0094495A
		// (set) Token: 0x0601A5C2 RID: 107970 RVA: 0x00946762 File Offset: 0x00944962
		public ulong Commited { get; set; }

		// Token: 0x170084AA RID: 33962
		// (get) Token: 0x0601A5C3 RID: 107971 RVA: 0x0094676B File Offset: 0x0094496B
		// (set) Token: 0x0601A5C4 RID: 107972 RVA: 0x00946773 File Offset: 0x00944973
		public uint Utilization { get; set; }

		// Token: 0x170084AB RID: 33963
		// (get) Token: 0x0601A5C5 RID: 107973 RVA: 0x0094677C File Offset: 0x0094497C
		// (set) Token: 0x0601A5C6 RID: 107974 RVA: 0x00946784 File Offset: 0x00944984
		public SqlosEffectType Effect { get; set; }

		// Token: 0x170084AC RID: 33964
		// (get) Token: 0x0601A5C7 RID: 107975 RVA: 0x0094678D File Offset: 0x0094498D
		// (set) Token: 0x0601A5C8 RID: 107976 RVA: 0x00946795 File Offset: 0x00944995
		public uint EffectDuration { get; set; }

		// Token: 0x170084AD RID: 33965
		// (get) Token: 0x0601A5C9 RID: 107977 RVA: 0x0094679E File Offset: 0x0094499E
		// (set) Token: 0x0601A5CA RID: 107978 RVA: 0x009467A6 File Offset: 0x009449A6
		public byte EffectState { get; set; }

		// Token: 0x170084AE RID: 33966
		// (get) Token: 0x0601A5CB RID: 107979 RVA: 0x009467AF File Offset: 0x009449AF
		// (set) Token: 0x0601A5CC RID: 107980 RVA: 0x009467B7 File Offset: 0x009449B7
		public bool EffectReversedIndicator { get; set; }

		// Token: 0x170084AF RID: 33967
		// (get) Token: 0x0601A5CD RID: 107981 RVA: 0x009467C0 File Offset: 0x009449C0
		public override string EventName
		{
			get
			{
				return "sqlos.memory_utilization_effect_callback_executed";
			}
		}

		// Token: 0x0601A5CE RID: 107982 RVA: 0x009467C8 File Offset: 0x009449C8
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
