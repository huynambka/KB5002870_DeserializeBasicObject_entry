using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.SharedService
{
	// Token: 0x02003741 RID: 14145
	[DataContract(Name = "CacheInvalidationRecordStruct", Namespace = "Microsoft.SharePoint.BusinessData")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class CacheInvalidationRecordStruct
	{
		// Token: 0x06020B92 RID: 134034 RVA: 0x00B5A6F2 File Offset: 0x00B588F2
		internal CacheInvalidationRecordStruct()
		{
		}

		// Token: 0x06020B93 RID: 134035 RVA: 0x00B5A6FA File Offset: 0x00B588FA
		public CacheInvalidationRecordStruct(long cacheLine, int counter, DateTime timestamp, Guid partitionId)
		{
			this.CacheLine = cacheLine;
			this.Counter = counter;
			this.Timestamp = timestamp;
			this.PartitionId = partitionId;
		}

		// Token: 0x1700A6BF RID: 42687
		// (get) Token: 0x06020B94 RID: 134036 RVA: 0x00B5A71F File Offset: 0x00B5891F
		// (set) Token: 0x06020B95 RID: 134037 RVA: 0x00B5A727 File Offset: 0x00B58927
		public long CacheLine
		{
			get
			{
				return this.cacheLine;
			}
			set
			{
				this.cacheLine = value;
			}
		}

		// Token: 0x1700A6C0 RID: 42688
		// (get) Token: 0x06020B96 RID: 134038 RVA: 0x00B5A730 File Offset: 0x00B58930
		// (set) Token: 0x06020B97 RID: 134039 RVA: 0x00B5A738 File Offset: 0x00B58938
		public int Counter
		{
			get
			{
				return this.counter;
			}
			set
			{
				this.counter = value;
			}
		}

		// Token: 0x1700A6C1 RID: 42689
		// (get) Token: 0x06020B98 RID: 134040 RVA: 0x00B5A741 File Offset: 0x00B58941
		// (set) Token: 0x06020B99 RID: 134041 RVA: 0x00B5A749 File Offset: 0x00B58949
		public Guid PartitionId
		{
			get
			{
				return this.partitionId;
			}
			set
			{
				this.partitionId = value;
			}
		}

		// Token: 0x1700A6C2 RID: 42690
		// (get) Token: 0x06020B9A RID: 134042 RVA: 0x00B5A752 File Offset: 0x00B58952
		// (set) Token: 0x06020B9B RID: 134043 RVA: 0x00B5A75A File Offset: 0x00B5895A
		public DateTime Timestamp
		{
			get
			{
				return this.timestamp;
			}
			set
			{
				this.timestamp = value;
			}
		}

		// Token: 0x0401AA78 RID: 109176
		[DataMember]
		private long cacheLine;

		// Token: 0x0401AA79 RID: 109177
		[DataMember]
		private int counter;

		// Token: 0x0401AA7A RID: 109178
		[DataMember]
		private Guid partitionId;

		// Token: 0x0401AA7B RID: 109179
		[DataMember]
		private DateTime timestamp;
	}
}
