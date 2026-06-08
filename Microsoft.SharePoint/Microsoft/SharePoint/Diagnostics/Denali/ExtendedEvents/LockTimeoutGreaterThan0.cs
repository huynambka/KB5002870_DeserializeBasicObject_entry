using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002996 RID: 10646
	internal sealed class LockTimeoutGreaterThan0 : SqlDenaliExtendedEvent
	{
		// Token: 0x17007EBB RID: 32443
		// (get) Token: 0x060198DF RID: 104671 RVA: 0x00938CCF File Offset: 0x00936ECF
		// (set) Token: 0x060198E0 RID: 104672 RVA: 0x00938CD7 File Offset: 0x00936ED7
		public SqlserverLockResourceType ResourceType { get; set; }

		// Token: 0x17007EBC RID: 32444
		// (get) Token: 0x060198E1 RID: 104673 RVA: 0x00938CE0 File Offset: 0x00936EE0
		// (set) Token: 0x060198E2 RID: 104674 RVA: 0x00938CE8 File Offset: 0x00936EE8
		public SqlserverLockMode Mode { get; set; }

		// Token: 0x17007EBD RID: 32445
		// (get) Token: 0x060198E3 RID: 104675 RVA: 0x00938CF1 File Offset: 0x00936EF1
		// (set) Token: 0x060198E4 RID: 104676 RVA: 0x00938CF9 File Offset: 0x00936EF9
		public SqlserverLockOwnerType OwnerType { get; set; }

		// Token: 0x17007EBE RID: 32446
		// (get) Token: 0x060198E5 RID: 104677 RVA: 0x00938D02 File Offset: 0x00936F02
		// (set) Token: 0x060198E6 RID: 104678 RVA: 0x00938D0A File Offset: 0x00936F0A
		public long TransactionId { get; set; }

		// Token: 0x17007EBF RID: 32447
		// (get) Token: 0x060198E7 RID: 104679 RVA: 0x00938D13 File Offset: 0x00936F13
		// (set) Token: 0x060198E8 RID: 104680 RVA: 0x00938D1B File Offset: 0x00936F1B
		public uint DatabaseId { get; set; }

		// Token: 0x17007EC0 RID: 32448
		// (get) Token: 0x060198E9 RID: 104681 RVA: 0x00938D24 File Offset: 0x00936F24
		// (set) Token: 0x060198EA RID: 104682 RVA: 0x00938D2C File Offset: 0x00936F2C
		public string LockspaceWorkspaceId { get; set; }

		// Token: 0x17007EC1 RID: 32449
		// (get) Token: 0x060198EB RID: 104683 RVA: 0x00938D35 File Offset: 0x00936F35
		// (set) Token: 0x060198EC RID: 104684 RVA: 0x00938D3D File Offset: 0x00936F3D
		public uint LockspaceSubId { get; set; }

		// Token: 0x17007EC2 RID: 32450
		// (get) Token: 0x060198ED RID: 104685 RVA: 0x00938D46 File Offset: 0x00936F46
		// (set) Token: 0x060198EE RID: 104686 RVA: 0x00938D4E File Offset: 0x00936F4E
		public uint LockspaceNestId { get; set; }

		// Token: 0x17007EC3 RID: 32451
		// (get) Token: 0x060198EF RID: 104687 RVA: 0x00938D57 File Offset: 0x00936F57
		// (set) Token: 0x060198F0 RID: 104688 RVA: 0x00938D5F File Offset: 0x00936F5F
		public uint Resource0 { get; set; }

		// Token: 0x17007EC4 RID: 32452
		// (get) Token: 0x060198F1 RID: 104689 RVA: 0x00938D68 File Offset: 0x00936F68
		// (set) Token: 0x060198F2 RID: 104690 RVA: 0x00938D70 File Offset: 0x00936F70
		public uint Resource1 { get; set; }

		// Token: 0x17007EC5 RID: 32453
		// (get) Token: 0x060198F3 RID: 104691 RVA: 0x00938D79 File Offset: 0x00936F79
		// (set) Token: 0x060198F4 RID: 104692 RVA: 0x00938D81 File Offset: 0x00936F81
		public uint Resource2 { get; set; }

		// Token: 0x17007EC6 RID: 32454
		// (get) Token: 0x060198F5 RID: 104693 RVA: 0x00938D8A File Offset: 0x00936F8A
		// (set) Token: 0x060198F6 RID: 104694 RVA: 0x00938D92 File Offset: 0x00936F92
		public int ObjectId { get; set; }

		// Token: 0x17007EC7 RID: 32455
		// (get) Token: 0x060198F7 RID: 104695 RVA: 0x00938D9B File Offset: 0x00936F9B
		// (set) Token: 0x060198F8 RID: 104696 RVA: 0x00938DA3 File Offset: 0x00936FA3
		public ulong AssociatedObjectId { get; set; }

		// Token: 0x17007EC8 RID: 32456
		// (get) Token: 0x060198F9 RID: 104697 RVA: 0x00938DAC File Offset: 0x00936FAC
		// (set) Token: 0x060198FA RID: 104698 RVA: 0x00938DB4 File Offset: 0x00936FB4
		public ulong Duration { get; set; }

		// Token: 0x17007EC9 RID: 32457
		// (get) Token: 0x060198FB RID: 104699 RVA: 0x00938DBD File Offset: 0x00936FBD
		// (set) Token: 0x060198FC RID: 104700 RVA: 0x00938DC5 File Offset: 0x00936FC5
		public string ResourceDescription { get; set; }

		// Token: 0x17007ECA RID: 32458
		// (get) Token: 0x060198FD RID: 104701 RVA: 0x00938DCE File Offset: 0x00936FCE
		// (set) Token: 0x060198FE RID: 104702 RVA: 0x00938DD6 File Offset: 0x00936FD6
		public string DatabaseName { get; set; }

		// Token: 0x17007ECB RID: 32459
		// (get) Token: 0x060198FF RID: 104703 RVA: 0x00938DDF File Offset: 0x00936FDF
		public override string EventName
		{
			get
			{
				return "sqlserver.lock_timeout_greater_than_0";
			}
		}

		// Token: 0x06019900 RID: 104704 RVA: 0x00938DE8 File Offset: 0x00936FE8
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
