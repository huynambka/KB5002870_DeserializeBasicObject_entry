using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200298E RID: 10638
	internal sealed class LockCancel : SqlDenaliExtendedEvent
	{
		// Token: 0x17007E2E RID: 32302
		// (get) Token: 0x060197BD RID: 104381 RVA: 0x0093784F File Offset: 0x00935A4F
		// (set) Token: 0x060197BE RID: 104382 RVA: 0x00937857 File Offset: 0x00935A57
		public SqlserverLockResourceType ResourceType { get; set; }

		// Token: 0x17007E2F RID: 32303
		// (get) Token: 0x060197BF RID: 104383 RVA: 0x00937860 File Offset: 0x00935A60
		// (set) Token: 0x060197C0 RID: 104384 RVA: 0x00937868 File Offset: 0x00935A68
		public SqlserverLockMode Mode { get; set; }

		// Token: 0x17007E30 RID: 32304
		// (get) Token: 0x060197C1 RID: 104385 RVA: 0x00937871 File Offset: 0x00935A71
		// (set) Token: 0x060197C2 RID: 104386 RVA: 0x00937879 File Offset: 0x00935A79
		public SqlserverLockOwnerType OwnerType { get; set; }

		// Token: 0x17007E31 RID: 32305
		// (get) Token: 0x060197C3 RID: 104387 RVA: 0x00937882 File Offset: 0x00935A82
		// (set) Token: 0x060197C4 RID: 104388 RVA: 0x0093788A File Offset: 0x00935A8A
		public long TransactionId { get; set; }

		// Token: 0x17007E32 RID: 32306
		// (get) Token: 0x060197C5 RID: 104389 RVA: 0x00937893 File Offset: 0x00935A93
		// (set) Token: 0x060197C6 RID: 104390 RVA: 0x0093789B File Offset: 0x00935A9B
		public uint DatabaseId { get; set; }

		// Token: 0x17007E33 RID: 32307
		// (get) Token: 0x060197C7 RID: 104391 RVA: 0x009378A4 File Offset: 0x00935AA4
		// (set) Token: 0x060197C8 RID: 104392 RVA: 0x009378AC File Offset: 0x00935AAC
		public string LockspaceWorkspaceId { get; set; }

		// Token: 0x17007E34 RID: 32308
		// (get) Token: 0x060197C9 RID: 104393 RVA: 0x009378B5 File Offset: 0x00935AB5
		// (set) Token: 0x060197CA RID: 104394 RVA: 0x009378BD File Offset: 0x00935ABD
		public uint LockspaceSubId { get; set; }

		// Token: 0x17007E35 RID: 32309
		// (get) Token: 0x060197CB RID: 104395 RVA: 0x009378C6 File Offset: 0x00935AC6
		// (set) Token: 0x060197CC RID: 104396 RVA: 0x009378CE File Offset: 0x00935ACE
		public uint LockspaceNestId { get; set; }

		// Token: 0x17007E36 RID: 32310
		// (get) Token: 0x060197CD RID: 104397 RVA: 0x009378D7 File Offset: 0x00935AD7
		// (set) Token: 0x060197CE RID: 104398 RVA: 0x009378DF File Offset: 0x00935ADF
		public uint Resource0 { get; set; }

		// Token: 0x17007E37 RID: 32311
		// (get) Token: 0x060197CF RID: 104399 RVA: 0x009378E8 File Offset: 0x00935AE8
		// (set) Token: 0x060197D0 RID: 104400 RVA: 0x009378F0 File Offset: 0x00935AF0
		public uint Resource1 { get; set; }

		// Token: 0x17007E38 RID: 32312
		// (get) Token: 0x060197D1 RID: 104401 RVA: 0x009378F9 File Offset: 0x00935AF9
		// (set) Token: 0x060197D2 RID: 104402 RVA: 0x00937901 File Offset: 0x00935B01
		public uint Resource2 { get; set; }

		// Token: 0x17007E39 RID: 32313
		// (get) Token: 0x060197D3 RID: 104403 RVA: 0x0093790A File Offset: 0x00935B0A
		// (set) Token: 0x060197D4 RID: 104404 RVA: 0x00937912 File Offset: 0x00935B12
		public int ObjectId { get; set; }

		// Token: 0x17007E3A RID: 32314
		// (get) Token: 0x060197D5 RID: 104405 RVA: 0x0093791B File Offset: 0x00935B1B
		// (set) Token: 0x060197D6 RID: 104406 RVA: 0x00937923 File Offset: 0x00935B23
		public ulong AssociatedObjectId { get; set; }

		// Token: 0x17007E3B RID: 32315
		// (get) Token: 0x060197D7 RID: 104407 RVA: 0x0093792C File Offset: 0x00935B2C
		// (set) Token: 0x060197D8 RID: 104408 RVA: 0x00937934 File Offset: 0x00935B34
		public ulong Duration { get; set; }

		// Token: 0x17007E3C RID: 32316
		// (get) Token: 0x060197D9 RID: 104409 RVA: 0x0093793D File Offset: 0x00935B3D
		// (set) Token: 0x060197DA RID: 104410 RVA: 0x00937945 File Offset: 0x00935B45
		public string ResourceDescription { get; set; }

		// Token: 0x17007E3D RID: 32317
		// (get) Token: 0x060197DB RID: 104411 RVA: 0x0093794E File Offset: 0x00935B4E
		// (set) Token: 0x060197DC RID: 104412 RVA: 0x00937956 File Offset: 0x00935B56
		public string DatabaseName { get; set; }

		// Token: 0x17007E3E RID: 32318
		// (get) Token: 0x060197DD RID: 104413 RVA: 0x0093795F File Offset: 0x00935B5F
		public override string EventName
		{
			get
			{
				return "sqlserver.lock_cancel";
			}
		}

		// Token: 0x060197DE RID: 104414 RVA: 0x00937968 File Offset: 0x00935B68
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
				this.ObjectId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 12:
				this.AssociatedObjectId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 13:
				this.Duration = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 14:
				this.ResourceDescription = value;
				return;
			case 15:
				this.DatabaseName = value;
				return;
			default:
				return;
			}
		}
	}
}
