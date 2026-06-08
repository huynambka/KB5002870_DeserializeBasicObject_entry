using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002993 RID: 10643
	internal sealed class LockRedoUnblocked : SqlDenaliExtendedEvent
	{
		// Token: 0x17007E88 RID: 32392
		// (get) Token: 0x06019876 RID: 104566 RVA: 0x00938567 File Offset: 0x00936767
		// (set) Token: 0x06019877 RID: 104567 RVA: 0x0093856F File Offset: 0x0093676F
		public SqlserverLockResourceType ResourceType { get; set; }

		// Token: 0x17007E89 RID: 32393
		// (get) Token: 0x06019878 RID: 104568 RVA: 0x00938578 File Offset: 0x00936778
		// (set) Token: 0x06019879 RID: 104569 RVA: 0x00938580 File Offset: 0x00936780
		public SqlserverLockMode Mode { get; set; }

		// Token: 0x17007E8A RID: 32394
		// (get) Token: 0x0601987A RID: 104570 RVA: 0x00938589 File Offset: 0x00936789
		// (set) Token: 0x0601987B RID: 104571 RVA: 0x00938591 File Offset: 0x00936791
		public SqlserverLockOwnerType OwnerType { get; set; }

		// Token: 0x17007E8B RID: 32395
		// (get) Token: 0x0601987C RID: 104572 RVA: 0x0093859A File Offset: 0x0093679A
		// (set) Token: 0x0601987D RID: 104573 RVA: 0x009385A2 File Offset: 0x009367A2
		public long TransactionId { get; set; }

		// Token: 0x17007E8C RID: 32396
		// (get) Token: 0x0601987E RID: 104574 RVA: 0x009385AB File Offset: 0x009367AB
		// (set) Token: 0x0601987F RID: 104575 RVA: 0x009385B3 File Offset: 0x009367B3
		public uint DatabaseId { get; set; }

		// Token: 0x17007E8D RID: 32397
		// (get) Token: 0x06019880 RID: 104576 RVA: 0x009385BC File Offset: 0x009367BC
		// (set) Token: 0x06019881 RID: 104577 RVA: 0x009385C4 File Offset: 0x009367C4
		public string LockspaceWorkspaceId { get; set; }

		// Token: 0x17007E8E RID: 32398
		// (get) Token: 0x06019882 RID: 104578 RVA: 0x009385CD File Offset: 0x009367CD
		// (set) Token: 0x06019883 RID: 104579 RVA: 0x009385D5 File Offset: 0x009367D5
		public uint LockspaceSubId { get; set; }

		// Token: 0x17007E8F RID: 32399
		// (get) Token: 0x06019884 RID: 104580 RVA: 0x009385DE File Offset: 0x009367DE
		// (set) Token: 0x06019885 RID: 104581 RVA: 0x009385E6 File Offset: 0x009367E6
		public uint LockspaceNestId { get; set; }

		// Token: 0x17007E90 RID: 32400
		// (get) Token: 0x06019886 RID: 104582 RVA: 0x009385EF File Offset: 0x009367EF
		// (set) Token: 0x06019887 RID: 104583 RVA: 0x009385F7 File Offset: 0x009367F7
		public uint Resource0 { get; set; }

		// Token: 0x17007E91 RID: 32401
		// (get) Token: 0x06019888 RID: 104584 RVA: 0x00938600 File Offset: 0x00936800
		// (set) Token: 0x06019889 RID: 104585 RVA: 0x00938608 File Offset: 0x00936808
		public uint Resource1 { get; set; }

		// Token: 0x17007E92 RID: 32402
		// (get) Token: 0x0601988A RID: 104586 RVA: 0x00938611 File Offset: 0x00936811
		// (set) Token: 0x0601988B RID: 104587 RVA: 0x00938619 File Offset: 0x00936819
		public uint Resource2 { get; set; }

		// Token: 0x17007E93 RID: 32403
		// (get) Token: 0x0601988C RID: 104588 RVA: 0x00938622 File Offset: 0x00936822
		// (set) Token: 0x0601988D RID: 104589 RVA: 0x0093862A File Offset: 0x0093682A
		public int ObjectId { get; set; }

		// Token: 0x17007E94 RID: 32404
		// (get) Token: 0x0601988E RID: 104590 RVA: 0x00938633 File Offset: 0x00936833
		// (set) Token: 0x0601988F RID: 104591 RVA: 0x0093863B File Offset: 0x0093683B
		public ulong AssociatedObjectId { get; set; }

		// Token: 0x17007E95 RID: 32405
		// (get) Token: 0x06019890 RID: 104592 RVA: 0x00938644 File Offset: 0x00936844
		// (set) Token: 0x06019891 RID: 104593 RVA: 0x0093864C File Offset: 0x0093684C
		public ulong Duration { get; set; }

		// Token: 0x17007E96 RID: 32406
		// (get) Token: 0x06019892 RID: 104594 RVA: 0x00938655 File Offset: 0x00936855
		// (set) Token: 0x06019893 RID: 104595 RVA: 0x0093865D File Offset: 0x0093685D
		public string ResourceDescription { get; set; }

		// Token: 0x17007E97 RID: 32407
		// (get) Token: 0x06019894 RID: 104596 RVA: 0x00938666 File Offset: 0x00936866
		// (set) Token: 0x06019895 RID: 104597 RVA: 0x0093866E File Offset: 0x0093686E
		public string DatabaseName { get; set; }

		// Token: 0x17007E98 RID: 32408
		// (get) Token: 0x06019896 RID: 104598 RVA: 0x00938677 File Offset: 0x00936877
		public override string EventName
		{
			get
			{
				return "sqlserver.lock_redo_unblocked";
			}
		}

		// Token: 0x06019897 RID: 104599 RVA: 0x00938680 File Offset: 0x00936880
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
