using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002995 RID: 10645
	internal sealed class LockTimeout : SqlDenaliExtendedEvent
	{
		// Token: 0x17007EAA RID: 32426
		// (get) Token: 0x060198BC RID: 104636 RVA: 0x00938A57 File Offset: 0x00936C57
		// (set) Token: 0x060198BD RID: 104637 RVA: 0x00938A5F File Offset: 0x00936C5F
		public SqlserverLockResourceType ResourceType { get; set; }

		// Token: 0x17007EAB RID: 32427
		// (get) Token: 0x060198BE RID: 104638 RVA: 0x00938A68 File Offset: 0x00936C68
		// (set) Token: 0x060198BF RID: 104639 RVA: 0x00938A70 File Offset: 0x00936C70
		public SqlserverLockMode Mode { get; set; }

		// Token: 0x17007EAC RID: 32428
		// (get) Token: 0x060198C0 RID: 104640 RVA: 0x00938A79 File Offset: 0x00936C79
		// (set) Token: 0x060198C1 RID: 104641 RVA: 0x00938A81 File Offset: 0x00936C81
		public SqlserverLockOwnerType OwnerType { get; set; }

		// Token: 0x17007EAD RID: 32429
		// (get) Token: 0x060198C2 RID: 104642 RVA: 0x00938A8A File Offset: 0x00936C8A
		// (set) Token: 0x060198C3 RID: 104643 RVA: 0x00938A92 File Offset: 0x00936C92
		public long TransactionId { get; set; }

		// Token: 0x17007EAE RID: 32430
		// (get) Token: 0x060198C4 RID: 104644 RVA: 0x00938A9B File Offset: 0x00936C9B
		// (set) Token: 0x060198C5 RID: 104645 RVA: 0x00938AA3 File Offset: 0x00936CA3
		public uint DatabaseId { get; set; }

		// Token: 0x17007EAF RID: 32431
		// (get) Token: 0x060198C6 RID: 104646 RVA: 0x00938AAC File Offset: 0x00936CAC
		// (set) Token: 0x060198C7 RID: 104647 RVA: 0x00938AB4 File Offset: 0x00936CB4
		public string LockspaceWorkspaceId { get; set; }

		// Token: 0x17007EB0 RID: 32432
		// (get) Token: 0x060198C8 RID: 104648 RVA: 0x00938ABD File Offset: 0x00936CBD
		// (set) Token: 0x060198C9 RID: 104649 RVA: 0x00938AC5 File Offset: 0x00936CC5
		public uint LockspaceSubId { get; set; }

		// Token: 0x17007EB1 RID: 32433
		// (get) Token: 0x060198CA RID: 104650 RVA: 0x00938ACE File Offset: 0x00936CCE
		// (set) Token: 0x060198CB RID: 104651 RVA: 0x00938AD6 File Offset: 0x00936CD6
		public uint LockspaceNestId { get; set; }

		// Token: 0x17007EB2 RID: 32434
		// (get) Token: 0x060198CC RID: 104652 RVA: 0x00938ADF File Offset: 0x00936CDF
		// (set) Token: 0x060198CD RID: 104653 RVA: 0x00938AE7 File Offset: 0x00936CE7
		public uint Resource0 { get; set; }

		// Token: 0x17007EB3 RID: 32435
		// (get) Token: 0x060198CE RID: 104654 RVA: 0x00938AF0 File Offset: 0x00936CF0
		// (set) Token: 0x060198CF RID: 104655 RVA: 0x00938AF8 File Offset: 0x00936CF8
		public uint Resource1 { get; set; }

		// Token: 0x17007EB4 RID: 32436
		// (get) Token: 0x060198D0 RID: 104656 RVA: 0x00938B01 File Offset: 0x00936D01
		// (set) Token: 0x060198D1 RID: 104657 RVA: 0x00938B09 File Offset: 0x00936D09
		public uint Resource2 { get; set; }

		// Token: 0x17007EB5 RID: 32437
		// (get) Token: 0x060198D2 RID: 104658 RVA: 0x00938B12 File Offset: 0x00936D12
		// (set) Token: 0x060198D3 RID: 104659 RVA: 0x00938B1A File Offset: 0x00936D1A
		public int ObjectId { get; set; }

		// Token: 0x17007EB6 RID: 32438
		// (get) Token: 0x060198D4 RID: 104660 RVA: 0x00938B23 File Offset: 0x00936D23
		// (set) Token: 0x060198D5 RID: 104661 RVA: 0x00938B2B File Offset: 0x00936D2B
		public ulong AssociatedObjectId { get; set; }

		// Token: 0x17007EB7 RID: 32439
		// (get) Token: 0x060198D6 RID: 104662 RVA: 0x00938B34 File Offset: 0x00936D34
		// (set) Token: 0x060198D7 RID: 104663 RVA: 0x00938B3C File Offset: 0x00936D3C
		public ulong Duration { get; set; }

		// Token: 0x17007EB8 RID: 32440
		// (get) Token: 0x060198D8 RID: 104664 RVA: 0x00938B45 File Offset: 0x00936D45
		// (set) Token: 0x060198D9 RID: 104665 RVA: 0x00938B4D File Offset: 0x00936D4D
		public string ResourceDescription { get; set; }

		// Token: 0x17007EB9 RID: 32441
		// (get) Token: 0x060198DA RID: 104666 RVA: 0x00938B56 File Offset: 0x00936D56
		// (set) Token: 0x060198DB RID: 104667 RVA: 0x00938B5E File Offset: 0x00936D5E
		public string DatabaseName { get; set; }

		// Token: 0x17007EBA RID: 32442
		// (get) Token: 0x060198DC RID: 104668 RVA: 0x00938B67 File Offset: 0x00936D67
		public override string EventName
		{
			get
			{
				return "sqlserver.lock_timeout";
			}
		}

		// Token: 0x060198DD RID: 104669 RVA: 0x00938B70 File Offset: 0x00936D70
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
