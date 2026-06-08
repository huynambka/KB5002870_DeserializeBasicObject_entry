using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002991 RID: 10641
	internal sealed class LockEscalation : SqlDenaliExtendedEvent
	{
		// Token: 0x17007E64 RID: 32356
		// (get) Token: 0x0601982C RID: 104492 RVA: 0x0093802B File Offset: 0x0093622B
		// (set) Token: 0x0601982D RID: 104493 RVA: 0x00938033 File Offset: 0x00936233
		public SqlserverLockResourceType ResourceType { get; set; }

		// Token: 0x17007E65 RID: 32357
		// (get) Token: 0x0601982E RID: 104494 RVA: 0x0093803C File Offset: 0x0093623C
		// (set) Token: 0x0601982F RID: 104495 RVA: 0x00938044 File Offset: 0x00936244
		public SqlserverLockMode Mode { get; set; }

		// Token: 0x17007E66 RID: 32358
		// (get) Token: 0x06019830 RID: 104496 RVA: 0x0093804D File Offset: 0x0093624D
		// (set) Token: 0x06019831 RID: 104497 RVA: 0x00938055 File Offset: 0x00936255
		public SqlserverLockOwnerType OwnerType { get; set; }

		// Token: 0x17007E67 RID: 32359
		// (get) Token: 0x06019832 RID: 104498 RVA: 0x0093805E File Offset: 0x0093625E
		// (set) Token: 0x06019833 RID: 104499 RVA: 0x00938066 File Offset: 0x00936266
		public long TransactionId { get; set; }

		// Token: 0x17007E68 RID: 32360
		// (get) Token: 0x06019834 RID: 104500 RVA: 0x0093806F File Offset: 0x0093626F
		// (set) Token: 0x06019835 RID: 104501 RVA: 0x00938077 File Offset: 0x00936277
		public uint DatabaseId { get; set; }

		// Token: 0x17007E69 RID: 32361
		// (get) Token: 0x06019836 RID: 104502 RVA: 0x00938080 File Offset: 0x00936280
		// (set) Token: 0x06019837 RID: 104503 RVA: 0x00938088 File Offset: 0x00936288
		public string LockspaceWorkspaceId { get; set; }

		// Token: 0x17007E6A RID: 32362
		// (get) Token: 0x06019838 RID: 104504 RVA: 0x00938091 File Offset: 0x00936291
		// (set) Token: 0x06019839 RID: 104505 RVA: 0x00938099 File Offset: 0x00936299
		public uint LockspaceSubId { get; set; }

		// Token: 0x17007E6B RID: 32363
		// (get) Token: 0x0601983A RID: 104506 RVA: 0x009380A2 File Offset: 0x009362A2
		// (set) Token: 0x0601983B RID: 104507 RVA: 0x009380AA File Offset: 0x009362AA
		public uint LockspaceNestId { get; set; }

		// Token: 0x17007E6C RID: 32364
		// (get) Token: 0x0601983C RID: 104508 RVA: 0x009380B3 File Offset: 0x009362B3
		// (set) Token: 0x0601983D RID: 104509 RVA: 0x009380BB File Offset: 0x009362BB
		public uint Resource0 { get; set; }

		// Token: 0x17007E6D RID: 32365
		// (get) Token: 0x0601983E RID: 104510 RVA: 0x009380C4 File Offset: 0x009362C4
		// (set) Token: 0x0601983F RID: 104511 RVA: 0x009380CC File Offset: 0x009362CC
		public uint Resource1 { get; set; }

		// Token: 0x17007E6E RID: 32366
		// (get) Token: 0x06019840 RID: 104512 RVA: 0x009380D5 File Offset: 0x009362D5
		// (set) Token: 0x06019841 RID: 104513 RVA: 0x009380DD File Offset: 0x009362DD
		public uint Resource2 { get; set; }

		// Token: 0x17007E6F RID: 32367
		// (get) Token: 0x06019842 RID: 104514 RVA: 0x009380E6 File Offset: 0x009362E6
		// (set) Token: 0x06019843 RID: 104515 RVA: 0x009380EE File Offset: 0x009362EE
		public SqlserverLockEscalationCause EscalationCause { get; set; }

		// Token: 0x17007E70 RID: 32368
		// (get) Token: 0x06019844 RID: 104516 RVA: 0x009380F7 File Offset: 0x009362F7
		// (set) Token: 0x06019845 RID: 104517 RVA: 0x009380FF File Offset: 0x009362FF
		public int ObjectId { get; set; }

		// Token: 0x17007E71 RID: 32369
		// (get) Token: 0x06019846 RID: 104518 RVA: 0x00938108 File Offset: 0x00936308
		// (set) Token: 0x06019847 RID: 104519 RVA: 0x00938110 File Offset: 0x00936310
		public ulong HobtId { get; set; }

		// Token: 0x17007E72 RID: 32370
		// (get) Token: 0x06019848 RID: 104520 RVA: 0x00938119 File Offset: 0x00936319
		// (set) Token: 0x06019849 RID: 104521 RVA: 0x00938121 File Offset: 0x00936321
		public uint EscalatedLockCount { get; set; }

		// Token: 0x17007E73 RID: 32371
		// (get) Token: 0x0601984A RID: 104522 RVA: 0x0093812A File Offset: 0x0093632A
		// (set) Token: 0x0601984B RID: 104523 RVA: 0x00938132 File Offset: 0x00936332
		public uint HobtLockCount { get; set; }

		// Token: 0x17007E74 RID: 32372
		// (get) Token: 0x0601984C RID: 104524 RVA: 0x0093813B File Offset: 0x0093633B
		// (set) Token: 0x0601984D RID: 104525 RVA: 0x00938143 File Offset: 0x00936343
		public string Statement { get; set; }

		// Token: 0x17007E75 RID: 32373
		// (get) Token: 0x0601984E RID: 104526 RVA: 0x0093814C File Offset: 0x0093634C
		// (set) Token: 0x0601984F RID: 104527 RVA: 0x00938154 File Offset: 0x00936354
		public string DatabaseName { get; set; }

		// Token: 0x17007E76 RID: 32374
		// (get) Token: 0x06019850 RID: 104528 RVA: 0x0093815D File Offset: 0x0093635D
		public override string EventName
		{
			get
			{
				return "sqlserver.lock_escalation";
			}
		}

		// Token: 0x06019851 RID: 104529 RVA: 0x00938164 File Offset: 0x00936364
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.ResourceType = (SqlserverLockResourceType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.Mode = (SqlserverLockMode)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.OwnerType = (SqlserverLockOwnerType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.TransactionId = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.LockspaceWorkspaceId = value;
				return;
			case 6:
				this.LockspaceSubId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 7:
				this.LockspaceNestId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 8:
				this.Resource0 = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 9:
				this.Resource1 = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 10:
				this.Resource2 = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 11:
				this.EscalationCause = (SqlserverLockEscalationCause)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 12:
				this.ObjectId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 13:
				this.HobtId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 14:
				this.EscalatedLockCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 15:
				this.HobtLockCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 16:
				this.Statement = value;
				return;
			case 17:
				this.DatabaseName = value;
				return;
			default:
				return;
			}
		}
	}
}
