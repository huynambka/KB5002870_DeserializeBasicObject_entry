using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Cobalt.BlobStorage;

namespace Microsoft.SharePoint.FileStore
{
	// Token: 0x0200114A RID: 4426
	internal class PartitionDefinition
	{
		// Token: 0x0600B17B RID: 45435 RVA: 0x00479A2C File Offset: 0x00477C2C
		public PartitionDefinition(Guid id, byte sqlId, bool supportsMsu, bool isAllocPartition, bool writeDirectToAzure, bool deleteOnContentUpdate, PartitionDefinition multiSessionPartition = null, TimeSpan? lifeTime = null)
		{
			this.Id = id;
			this.SqlId = sqlId;
			this.SupportsMultiSessionUpdates = supportsMsu;
			this.IsAllocPartition = isAllocPartition;
			this.WriteDirectToAzure = writeDirectToAzure;
			this.DeleteOnContentUpdate = deleteOnContentUpdate;
			this.MultiSessionPartition = multiSessionPartition;
			this.LifeTime = lifeTime;
		}

		// Token: 0x17003547 RID: 13639
		// (get) Token: 0x0600B17C RID: 45436 RVA: 0x00479A7C File Offset: 0x00477C7C
		// (set) Token: 0x0600B17D RID: 45437 RVA: 0x00479A84 File Offset: 0x00477C84
		public Guid Id { get; private set; }

		// Token: 0x17003548 RID: 13640
		// (get) Token: 0x0600B17E RID: 45438 RVA: 0x00479A8D File Offset: 0x00477C8D
		// (set) Token: 0x0600B17F RID: 45439 RVA: 0x00479A95 File Offset: 0x00477C95
		public byte SqlId { get; private set; }

		// Token: 0x17003549 RID: 13641
		// (get) Token: 0x0600B180 RID: 45440 RVA: 0x00479A9E File Offset: 0x00477C9E
		// (set) Token: 0x0600B181 RID: 45441 RVA: 0x00479AA6 File Offset: 0x00477CA6
		public bool SupportsMultiSessionUpdates { get; private set; }

		// Token: 0x1700354A RID: 13642
		// (get) Token: 0x0600B182 RID: 45442 RVA: 0x00479AAF File Offset: 0x00477CAF
		// (set) Token: 0x0600B183 RID: 45443 RVA: 0x00479AB7 File Offset: 0x00477CB7
		public PartitionDefinition MultiSessionPartition { get; private set; }

		// Token: 0x0600B184 RID: 45444 RVA: 0x00479AC0 File Offset: 0x00477CC0
		public PartitionDefinition GetPartitionForTransactionContext(TransactionContext transactionContext)
		{
			if (this.IsAllocPartition)
			{
				throw new InvalidOperationException("Not valid on an alloc partition (use the primary!)");
			}
			if (transactionContext != TransactionContext.MultiSession)
			{
				return this;
			}
			if (this.MultiSessionPartition == null)
			{
				throw new NotSupportedException("Partition does not support multi-session updates");
			}
			return this.MultiSessionPartition;
		}

		// Token: 0x1700354B RID: 13643
		// (get) Token: 0x0600B185 RID: 45445 RVA: 0x00479AF4 File Offset: 0x00477CF4
		// (set) Token: 0x0600B186 RID: 45446 RVA: 0x00479AFC File Offset: 0x00477CFC
		public bool IsAllocPartition { get; private set; }

		// Token: 0x1700354C RID: 13644
		// (get) Token: 0x0600B187 RID: 45447 RVA: 0x00479B05 File Offset: 0x00477D05
		// (set) Token: 0x0600B188 RID: 45448 RVA: 0x00479B0D File Offset: 0x00477D0D
		public bool DeleteOnContentUpdate { get; private set; }

		// Token: 0x1700354D RID: 13645
		// (get) Token: 0x0600B189 RID: 45449 RVA: 0x00479B16 File Offset: 0x00477D16
		// (set) Token: 0x0600B18A RID: 45450 RVA: 0x00479B1E File Offset: 0x00477D1E
		public bool WriteDirectToAzure { get; private set; }

		// Token: 0x1700354E RID: 13646
		// (get) Token: 0x0600B18B RID: 45451 RVA: 0x00479B27 File Offset: 0x00477D27
		// (set) Token: 0x0600B18C RID: 45452 RVA: 0x00479B2F File Offset: 0x00477D2F
		public TimeSpan? LifeTime { get; private set; }

		// Token: 0x1700354F RID: 13647
		// (get) Token: 0x0600B18D RID: 45453 RVA: 0x00479B38 File Offset: 0x00477D38
		public DateTime? Expiration
		{
			get
			{
				if (this.LifeTime == null)
				{
					return null;
				}
				return new DateTime?(DateTime.UtcNow + this.LifeTime.Value);
			}
		}

		// Token: 0x0600B18E RID: 45454 RVA: 0x00479B7C File Offset: 0x00477D7C
		public static PartitionDefinition Get(Guid id)
		{
			PartitionDefinition partitionDefinition;
			if (!PartitionDefinition.IdToPartitionDefinitions.TryGetValue(id, out partitionDefinition))
			{
				return null;
			}
			return partitionDefinition;
		}

		// Token: 0x0600B18F RID: 45455 RVA: 0x00479B9C File Offset: 0x00477D9C
		public static PartitionDefinition Get(string id)
		{
			Guid guid;
			if (!Guid.TryParse(id.ToLowerInvariant(), out guid))
			{
				return null;
			}
			return PartitionDefinition.Get(guid);
		}

		// Token: 0x0600B190 RID: 45456 RVA: 0x00479BC0 File Offset: 0x00477DC0
		public static PartitionDefinition Get(byte sqlId)
		{
			PartitionDefinition partitionDefinition;
			if (!PartitionDefinition.SqlIdToPartitionDefinitions.TryGetValue(sqlId, out partitionDefinition))
			{
				return null;
			}
			return partitionDefinition;
		}

		// Token: 0x17003550 RID: 13648
		// (get) Token: 0x0600B191 RID: 45457 RVA: 0x00479BE7 File Offset: 0x00477DE7
		public static IEnumerable<PartitionDefinition> PartitionsToDeleteOnContentUpdate
		{
			get
			{
				return PartitionDefinition.IdToPartitionDefinitions.Values.Where<PartitionDefinition>((PartitionDefinition x) => x.DeleteOnContentUpdate);
			}
		}

		// Token: 0x0600B192 RID: 45458 RVA: 0x00479C18 File Offset: 0x00477E18
		static PartitionDefinition()
		{
			foreach (FieldInfo fieldInfo in typeof(PartitionDefinition).GetFields(BindingFlags.Static | BindingFlags.Public))
			{
				if (!(fieldInfo.FieldType != typeof(PartitionDefinition)))
				{
					PartitionDefinition partitionDefinition = (PartitionDefinition)fieldInfo.GetValue(null);
					PartitionDefinition.IdToPartitionDefinitions.Add(partitionDefinition.Id, partitionDefinition);
					PartitionDefinition.SqlIdToPartitionDefinitions.Add(partitionDefinition.SqlId, partitionDefinition);
				}
			}
		}

		// Token: 0x04006596 RID: 26006
		public static readonly PartitionDefinition ContentAlloc = new PartitionDefinition(new Guid("39a3cbc1-a262-4d44-97e7-6331b8814b43"), 251, false, true, true, false, null, new TimeSpan?(new TimeSpan(1, 0, 0, 0)));

		// Token: 0x04006597 RID: 26007
		public static readonly PartitionDefinition Content = new PartitionDefinition(new Guid("00000000-0000-0000-0000-000000000000"), 0, true, false, true, false, PartitionDefinition.ContentAlloc, null);

		// Token: 0x04006598 RID: 26008
		public static readonly PartitionDefinition CoauthMetadata = new PartitionDefinition(new Guid("383adc0b-e66e-4438-95e6-e39ef9720122"), 1, false, false, false, false, null, null);

		// Token: 0x04006599 RID: 26009
		public static readonly PartitionDefinition EditorsTable = new PartitionDefinition(new Guid("7808f4dd-2385-49d6-b7ce-37aca5e43602"), 2, false, false, false, false, null, new TimeSpan?(new TimeSpan(14, 0, 0, 0)));

		// Token: 0x0400659A RID: 26010
		public static readonly PartitionDefinition RefCountBlob = new PartitionDefinition(new Guid("2a965d98-08e7-41f2-ab64-9f17c2c3c497"), 3, false, false, false, false, null, new TimeSpan?(new TimeSpan(14, 0, 0, 0)));

		// Token: 0x0400659B RID: 26011
		public static readonly PartitionDefinition WacConvertedDocument = new PartitionDefinition(new Guid("4ec1ef13-0b47-4707-9376-3f0f10d0228d"), 4, false, false, true, false, null, new TimeSpan?(new TimeSpan(7, 0, 0, 0)));

		// Token: 0x0400659C RID: 26012
		public static readonly PartitionDefinition WacUpdates = new PartitionDefinition(new Guid("bbd4e3c0-21b4-463d-9279-9c5a9406aa8f"), 5, false, false, true, false, null, new TimeSpan?(new TimeSpan(7, 0, 0, 0)));

		// Token: 0x0400659D RID: 26013
		public static readonly PartitionDefinition VersioningBlob = new PartitionDefinition(new Guid("134ab3f4-cdcb-4260-925a-0d02e3d25c88"), 6, false, false, false, false, null, null);

		// Token: 0x0400659E RID: 26014
		public static readonly PartitionDefinition Bits = new PartitionDefinition(new Guid("e6b00f77-89a8-408b-945e-fbced4666893"), 7, false, false, true, true, null, new TimeSpan?(new TimeSpan(1, 0, 0, 0)));

		// Token: 0x0400659F RID: 26015
		public static readonly PartitionDefinition DocVizPreview = new PartitionDefinition(new Guid("74508fd7-9820-49b3-9c40-d4047c957104"), 247, false, false, true, true, null, new TimeSpan?(new TimeSpan(60, 0, 0, 0)));

		// Token: 0x040065A0 RID: 26016
		public static readonly PartitionDefinition PreviewAlloc = new PartitionDefinition(new Guid("44eb099e-a584-47b1-8f95-9f2b45def5d1"), 246, false, true, true, true, null, new TimeSpan?(new TimeSpan(1, 0, 0, 0)));

		// Token: 0x040065A1 RID: 26017
		public static readonly PartitionDefinition Preview = new PartitionDefinition(new Guid("d2c27836-a007-460b-9187-63c9d0b840c0"), 248, true, false, true, true, PartitionDefinition.PreviewAlloc, new TimeSpan?(new TimeSpan(60, 0, 0, 0)));

		// Token: 0x040065A2 RID: 26018
		public static readonly PartitionDefinition DeprecatedPreview = new PartitionDefinition(new Guid("59810f93-a905-49af-b797-d33e1b058dd0"), 249, false, false, true, true, null, new TimeSpan?(new TimeSpan(0, 1, 0, 0)));

		// Token: 0x040065A3 RID: 26019
		public static readonly PartitionDefinition Telemetry = new PartitionDefinition(new Guid("ba5122ac-1ba0-4515-b29c-8d1909f0650f"), 254, false, false, true, false, null, new TimeSpan?(new TimeSpan(14, 0, 0, 0)));

		// Token: 0x040065A4 RID: 26020
		public static readonly PartitionDefinition Mrt = new PartitionDefinition(new Guid("74589eb4-8ff2-495F-8977-7b60aa1c50d2"), byte.MaxValue, false, false, true, true, null, new TimeSpan?(new TimeSpan(1, 0, 0, 0)));

		// Token: 0x040065A5 RID: 26021
		public static readonly PartitionDefinition DurableStreamMetadata = new PartitionDefinition(new Guid("6bf3db55-3570-4fab-9e87-0ddab3d487e9"), 240, false, false, true, false, null, null);

		// Token: 0x040065A6 RID: 26022
		public static readonly PartitionDefinition CoauthSignallingData = new PartitionDefinition(new Guid("eee02c85-4373-4aec-8ea4-15c040eca092"), 243, false, false, true, false, null, new TimeSpan?(new TimeSpan(14, 0, 0, 0)));

		// Token: 0x040065A7 RID: 26023
		private static readonly Dictionary<Guid, PartitionDefinition> IdToPartitionDefinitions = new Dictionary<Guid, PartitionDefinition>();

		// Token: 0x040065A8 RID: 26024
		private static readonly Dictionary<byte, PartitionDefinition> SqlIdToPartitionDefinitions = new Dictionary<byte, PartitionDefinition>();
	}
}
