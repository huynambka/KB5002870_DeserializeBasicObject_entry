using System;
using System.Globalization;
using System.Security.Permissions;
using Cobalt.AllMetrics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000BFB RID: 3067
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal sealed class SPFileUsageEntry : SPUsageEntry, ISerializableUsageEntry
	{
		// Token: 0x17002749 RID: 10057
		// (get) Token: 0x06008432 RID: 33842 RVA: 0x003B08B5 File Offset: 0x003AEAB5
		// (set) Token: 0x06008433 RID: 33843 RVA: 0x003B08BD File Offset: 0x003AEABD
		public string ServerRelativeUrl
		{
			get
			{
				return this.m_serverRelUrl;
			}
			set
			{
				this.m_serverRelUrl = value;
			}
		}

		// Token: 0x1700274A RID: 10058
		// (get) Token: 0x06008434 RID: 33844 RVA: 0x003B08C6 File Offset: 0x003AEAC6
		// (set) Token: 0x06008435 RID: 33845 RVA: 0x003B08CE File Offset: 0x003AEACE
		public string OperationType
		{
			get
			{
				return this.m_OperationType;
			}
			set
			{
				this.m_OperationType = value;
			}
		}

		// Token: 0x1700274B RID: 10059
		// (get) Token: 0x06008436 RID: 33846 RVA: 0x003B08D7 File Offset: 0x003AEAD7
		// (set) Token: 0x06008437 RID: 33847 RVA: 0x003B08DF File Offset: 0x003AEADF
		public byte Partition
		{
			get
			{
				return this.m_partition;
			}
			set
			{
				this.m_partition = value;
			}
		}

		// Token: 0x1700274C RID: 10060
		// (get) Token: 0x06008438 RID: 33848 RVA: 0x003B08E8 File Offset: 0x003AEAE8
		// (set) Token: 0x06008439 RID: 33849 RVA: 0x003B08F0 File Offset: 0x003AEAF0
		public string SiteUrl
		{
			get
			{
				return this.m_SiteUrl;
			}
			set
			{
				this.m_SiteUrl = value;
			}
		}

		// Token: 0x1700274D RID: 10061
		// (get) Token: 0x0600843A RID: 33850 RVA: 0x003B08F9 File Offset: 0x003AEAF9
		// (set) Token: 0x0600843B RID: 33851 RVA: 0x003B0901 File Offset: 0x003AEB01
		public Guid WebApplicationId
		{
			get
			{
				return this.m_WebApplicationId;
			}
			set
			{
				this.m_WebApplicationId = value;
			}
		}

		// Token: 0x1700274E RID: 10062
		// (get) Token: 0x0600843C RID: 33852 RVA: 0x003B090A File Offset: 0x003AEB0A
		// (set) Token: 0x0600843D RID: 33853 RVA: 0x003B0949 File Offset: 0x003AEB49
		public GenericFdaShreddingMetrics GenericFdaMetrics
		{
			get
			{
				if (this.m_fdaMetrics == null)
				{
					this.m_fdaMetrics = new GenericFdaShreddingMetrics();
					this.m_fdaMetrics.NewNodesAdded = -1;
					this.m_fdaMetrics.FirstLevelUnitsOfChange = -1;
					this.m_fdaMetrics.TotalUnitsOfChangeCount = -1;
				}
				return this.m_fdaMetrics;
			}
			set
			{
				this.m_fdaMetrics = value;
			}
		}

		// Token: 0x1700274F RID: 10063
		// (get) Token: 0x0600843E RID: 33854 RVA: 0x003B0952 File Offset: 0x003AEB52
		// (set) Token: 0x0600843F RID: 33855 RVA: 0x003B0991 File Offset: 0x003AEB91
		public HostBlobStoreMetrics BlobStoreMetrics
		{
			get
			{
				if (this.m_storeMetrics == null)
				{
					this.m_storeMetrics = new HostBlobStoreMetrics();
					this.m_storeMetrics.WrittenBlobs = -1;
					this.m_storeMetrics.ReadBlobsFound = -1;
					this.m_storeMetrics.Updates = -1;
				}
				return this.m_storeMetrics;
			}
			set
			{
				this.m_storeMetrics = value;
			}
		}

		// Token: 0x06008440 RID: 33856 RVA: 0x003B099A File Offset: 0x003AEB9A
		internal SPFileUsageEntry()
		{
		}

		// Token: 0x06008441 RID: 33857 RVA: 0x003B09A4 File Offset: 0x003AEBA4
		internal SPFileUsageEntry(SPKeyValuePairSerializationInfo info)
			: base(info)
		{
			info.TryGetValue<string>("Url", out this.m_serverRelUrl);
			info.TryGetValue<byte>("Partition", out this.m_partition);
			info.TryGetValue<string>("OperationType", out this.m_OperationType);
			info.TryGetValue<string>("SiteUrl", out this.m_SiteUrl);
			info.TryGetValue<Guid>("WebApplicationId", out this.m_WebApplicationId);
			long num;
			info.TryGetValue<long>("PreviousFileSize", out num);
			this.GenericFdaMetrics.PreviousFileSize = Convert.ToUInt64(num, CultureInfo.InvariantCulture);
			info.TryGetValue<long>("NewFileSize", out num);
			this.GenericFdaMetrics.NewFileSize = Convert.ToUInt64(num, CultureInfo.InvariantCulture);
			info.TryGetValue<long>("ExistingDataMaintained", out num);
			this.GenericFdaMetrics.ExistingDataMaintained = Convert.ToUInt64(num, CultureInfo.InvariantCulture);
			info.TryGetValue<long>("NewDataCopied", out num);
			this.GenericFdaMetrics.NewDataCopied = Convert.ToUInt64(num, CultureInfo.InvariantCulture);
			int num2;
			info.TryGetValue<int>("ExistingSubgraphsMaintained", out num2);
			this.GenericFdaMetrics.ExistingSubgraphsMaintained = num2;
			info.TryGetValue<int>("NewNodesAdded", out num2);
			this.GenericFdaMetrics.NewNodesAdded = num2;
			info.TryGetValue<int>("FirstLevelUnitsOfChange", out num2);
			this.GenericFdaMetrics.FirstLevelUnitsOfChange = num2;
			info.TryGetValue<int>("TotalUnitsOfChangeCount", out num2);
			this.GenericFdaMetrics.TotalUnitsOfChangeCount = num2;
			info.TryGetValue<int>("Roundtrips", out num2);
			this.BlobStoreMetrics.Roundtrips = num2;
			info.TryGetValue<int>("Queries", out num2);
			this.BlobStoreMetrics.Queries = num2;
			info.TryGetValue<int>("ReadBlobsFounds", out num2);
			this.BlobStoreMetrics.ReadBlobsFound = num2;
			info.TryGetValue<int>("ReadBlobsNotFound", out num2);
			this.BlobStoreMetrics.ReadBlobsFound = num2;
			info.TryGetValue<long>("ReadBlobBytes", out num);
			this.BlobStoreMetrics.ReadBlobBytes = Convert.ToUInt64(num, CultureInfo.InvariantCulture);
			info.TryGetValue<long>("EffectiveReadBlobBytes", out num);
			this.BlobStoreMetrics.EffectiveReadBlobBytes = Convert.ToUInt64(num, CultureInfo.InvariantCulture);
			info.TryGetValue<int>("ChangeQueriedBlobs", out num2);
			this.BlobStoreMetrics.ChangeQueriedBlobs = num2;
			info.TryGetValue<long>("ChangeQueriedBlobBytes", out num);
			this.BlobStoreMetrics.ChangeQueriedBlobBytes = Convert.ToUInt64(num, CultureInfo.InvariantCulture);
			info.TryGetValue<int>("Updates", out num2);
			this.BlobStoreMetrics.Updates = num2;
			info.TryGetValue<int>("WrittenBlobs", out num2);
			this.BlobStoreMetrics.WrittenBlobs = num2;
			info.TryGetValue<long>("WrittenBlobBytes", out num);
			this.BlobStoreMetrics.WrittenBlobBytes = Convert.ToUInt64(num, CultureInfo.InvariantCulture);
			info.TryGetValue<long>("EffectiveWrittenBlobBytes", out num);
			this.BlobStoreMetrics.EffectiveWrittenBlobBytes = Convert.ToUInt64(num, CultureInfo.InvariantCulture);
		}

		// Token: 0x06008442 RID: 33858 RVA: 0x003B0CA4 File Offset: 0x003AEEA4
		public SPFileUsageEntry(object[] value)
			: base(value)
		{
			int num = 0;
			this.m_serverRelUrl = (string)value[SPUsageEntry.CommonColumnCount + num++];
			this.m_partition = (byte)value[SPUsageEntry.CommonColumnCount + num++];
			this.m_OperationType = (string)value[SPUsageEntry.CommonColumnCount + num++];
			this.m_SiteUrl = (string)value[SPUsageEntry.CommonColumnCount + num++];
			this.m_WebApplicationId = (Guid)value[SPUsageEntry.CommonColumnCount + num++];
			this.GenericFdaMetrics.PreviousFileSize = Convert.ToUInt64(value[SPUsageEntry.CommonColumnCount + num++], CultureInfo.InvariantCulture);
			this.GenericFdaMetrics.NewFileSize = Convert.ToUInt64(value[SPUsageEntry.CommonColumnCount + num++], CultureInfo.InvariantCulture);
			this.GenericFdaMetrics.ExistingDataMaintained = Convert.ToUInt64(value[SPUsageEntry.CommonColumnCount + num++], CultureInfo.InvariantCulture);
			this.GenericFdaMetrics.NewDataCopied = Convert.ToUInt64(value[SPUsageEntry.CommonColumnCount + num++], CultureInfo.InvariantCulture);
			this.GenericFdaMetrics.ExistingSubgraphsMaintained = (int)value[SPUsageEntry.CommonColumnCount + num++];
			this.GenericFdaMetrics.NewNodesAdded = (int)value[SPUsageEntry.CommonColumnCount + num++];
			this.GenericFdaMetrics.FirstLevelUnitsOfChange = (int)value[SPUsageEntry.CommonColumnCount + num++];
			this.GenericFdaMetrics.TotalUnitsOfChangeCount = (int)value[SPUsageEntry.CommonColumnCount + num++];
			this.BlobStoreMetrics.Roundtrips = (int)value[SPUsageEntry.CommonColumnCount + num++];
			this.BlobStoreMetrics.Queries = (int)value[SPUsageEntry.CommonColumnCount + num++];
			this.BlobStoreMetrics.ReadBlobsFound = (int)value[SPUsageEntry.CommonColumnCount + num++];
			this.BlobStoreMetrics.ReadBlobsNotFound = (int)value[SPUsageEntry.CommonColumnCount + num++];
			this.BlobStoreMetrics.ReadBlobBytes = Convert.ToUInt64(value[SPUsageEntry.CommonColumnCount + num++], CultureInfo.InvariantCulture);
			this.BlobStoreMetrics.EffectiveReadBlobBytes = Convert.ToUInt64(value[SPUsageEntry.CommonColumnCount + num++], CultureInfo.InvariantCulture);
			this.BlobStoreMetrics.ChangeQueriedBlobs = (int)value[SPUsageEntry.CommonColumnCount + num++];
			this.BlobStoreMetrics.ChangeQueriedBlobBytes = Convert.ToUInt64(value[SPUsageEntry.CommonColumnCount + num++], CultureInfo.InvariantCulture);
			this.BlobStoreMetrics.Updates = (int)value[SPUsageEntry.CommonColumnCount + num++];
			this.BlobStoreMetrics.WrittenBlobs = (int)value[SPUsageEntry.CommonColumnCount + num++];
			this.BlobStoreMetrics.WrittenBlobBytes = Convert.ToUInt64(value[SPUsageEntry.CommonColumnCount + num++], CultureInfo.InvariantCulture);
			this.BlobStoreMetrics.EffectiveWrittenBlobBytes = Convert.ToUInt64(value[SPUsageEntry.CommonColumnCount + num++], CultureInfo.InvariantCulture);
		}

		// Token: 0x17002750 RID: 10064
		// (get) Token: 0x06008443 RID: 33859 RVA: 0x003B0FA3 File Offset: 0x003AF1A3
		public override Type ParentType
		{
			get
			{
				return typeof(SPFileUsageDefinition);
			}
		}

		// Token: 0x06008444 RID: 33860 RVA: 0x003B0FB0 File Offset: 0x003AF1B0
		void ISerializableUsageEntry.GetObjectData(SPKeyValuePairSerializationInfo info)
		{
			info.AddValue("Url", this.m_serverRelUrl);
			info.AddValue("Partition", this.m_partition);
			info.AddValue("OperationType", this.m_OperationType);
			info.AddValue("SiteUrl", this.m_SiteUrl);
			info.AddValue("WebApplicationId", this.m_WebApplicationId);
			info.AddValue("PreviousFileSize", this.GenericFdaMetrics.PreviousFileSize);
			info.AddValue("NewFileSize", this.GenericFdaMetrics.NewFileSize);
			info.AddValue("ExistingDataMaintained", this.GenericFdaMetrics.ExistingDataMaintained);
			info.AddValue("NewDataCopied", this.GenericFdaMetrics.NewDataCopied);
			info.AddValue("ExistingSubgraphsMaintained", this.GenericFdaMetrics.ExistingSubgraphsMaintained);
			info.AddValue("NewNodesAdded", this.GenericFdaMetrics.NewNodesAdded);
			info.AddValue("FirstLevelUnitsOfChange", this.GenericFdaMetrics.FirstLevelUnitsOfChange);
			info.AddValue("TotalUnitsOfChangeCount", this.GenericFdaMetrics.TotalUnitsOfChangeCount);
			info.AddValue("Roundtrips", this.BlobStoreMetrics.Roundtrips);
			info.AddValue("Queries", this.BlobStoreMetrics.Queries);
			info.AddValue("ReadBlobsFounds", this.BlobStoreMetrics.ReadBlobsFound);
			info.AddValue("ReadBlobsNotFound", this.BlobStoreMetrics.ReadBlobsNotFound);
			info.AddValue("ReadBlobBytes", this.BlobStoreMetrics.ReadBlobBytes);
			info.AddValue("EffectiveReadBlobBytes", this.BlobStoreMetrics.EffectiveReadBlobBytes);
			info.AddValue("ChangeQueriedBlobs", this.BlobStoreMetrics.ChangeQueriedBlobs);
			info.AddValue("ChangeQueriedBlobBytes", this.BlobStoreMetrics.ChangeQueriedBlobBytes);
			info.AddValue("Updates", this.BlobStoreMetrics.Updates);
			info.AddValue("WrittenBlobs", this.BlobStoreMetrics.WrittenBlobs);
			info.AddValue("WrittenBlobBytes", this.BlobStoreMetrics.WrittenBlobBytes);
			info.AddValue("EffectiveWrittenBlobBytes", this.BlobStoreMetrics.EffectiveWrittenBlobBytes);
		}

		// Token: 0x04004A36 RID: 18998
		private string m_serverRelUrl;

		// Token: 0x04004A37 RID: 18999
		private string m_OperationType;

		// Token: 0x04004A38 RID: 19000
		private byte m_partition;

		// Token: 0x04004A39 RID: 19001
		private string m_SiteUrl;

		// Token: 0x04004A3A RID: 19002
		private Guid m_WebApplicationId;

		// Token: 0x04004A3B RID: 19003
		private GenericFdaShreddingMetrics m_fdaMetrics;

		// Token: 0x04004A3C RID: 19004
		private HostBlobStoreMetrics m_storeMetrics;
	}
}
