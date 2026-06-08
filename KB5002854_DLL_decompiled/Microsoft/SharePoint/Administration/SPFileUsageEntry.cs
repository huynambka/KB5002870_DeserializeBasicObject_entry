using System;
using System.Globalization;
using System.Security.Permissions;
using Cobalt.AllMetrics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPFileUsageEntry : SPUsageEntry, ISerializableUsageEntry
{
	private string m_serverRelUrl;

	private string m_OperationType;

	private byte m_partition;

	private string m_SiteUrl;

	private Guid m_WebApplicationId;

	private GenericFdaShreddingMetrics m_fdaMetrics;

	private HostBlobStoreMetrics m_storeMetrics;

	public string ServerRelativeUrl
	{
		get
		{
			return m_serverRelUrl;
		}
		set
		{
			m_serverRelUrl = value;
		}
	}

	public string OperationType
	{
		get
		{
			return m_OperationType;
		}
		set
		{
			m_OperationType = value;
		}
	}

	public byte Partition
	{
		get
		{
			return m_partition;
		}
		set
		{
			m_partition = value;
		}
	}

	public string SiteUrl
	{
		get
		{
			return m_SiteUrl;
		}
		set
		{
			m_SiteUrl = value;
		}
	}

	public Guid WebApplicationId
	{
		get
		{
			return m_WebApplicationId;
		}
		set
		{
			m_WebApplicationId = value;
		}
	}

	public GenericFdaShreddingMetrics GenericFdaMetrics
	{
		get
		{
			if (m_fdaMetrics == null)
			{
				m_fdaMetrics = new GenericFdaShreddingMetrics();
				m_fdaMetrics.NewNodesAdded = -1;
				m_fdaMetrics.FirstLevelUnitsOfChange = -1;
				m_fdaMetrics.TotalUnitsOfChangeCount = -1;
			}
			return m_fdaMetrics;
		}
		set
		{
			m_fdaMetrics = value;
		}
	}

	public HostBlobStoreMetrics BlobStoreMetrics
	{
		get
		{
			if (m_storeMetrics == null)
			{
				m_storeMetrics = new HostBlobStoreMetrics();
				m_storeMetrics.WrittenBlobs = -1;
				m_storeMetrics.ReadBlobsFound = -1;
				m_storeMetrics.Updates = -1;
			}
			return m_storeMetrics;
		}
		set
		{
			m_storeMetrics = value;
		}
	}

	public override Type ParentType => typeof(SPFileUsageDefinition);

	internal SPFileUsageEntry()
	{
	}

	internal SPFileUsageEntry(SPKeyValuePairSerializationInfo info)
		: base(info)
	{
		info.TryGetValue<string>("Url", out m_serverRelUrl);
		info.TryGetValue<byte>("Partition", out m_partition);
		info.TryGetValue<string>("OperationType", out m_OperationType);
		info.TryGetValue<string>("SiteUrl", out m_SiteUrl);
		info.TryGetValue<Guid>("WebApplicationId", out m_WebApplicationId);
		info.TryGetValue<long>("PreviousFileSize", out var value);
		GenericFdaMetrics.PreviousFileSize = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
		info.TryGetValue<long>("NewFileSize", out value);
		GenericFdaMetrics.NewFileSize = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
		info.TryGetValue<long>("ExistingDataMaintained", out value);
		GenericFdaMetrics.ExistingDataMaintained = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
		info.TryGetValue<long>("NewDataCopied", out value);
		GenericFdaMetrics.NewDataCopied = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
		info.TryGetValue<int>("ExistingSubgraphsMaintained", out var value2);
		GenericFdaMetrics.ExistingSubgraphsMaintained = value2;
		info.TryGetValue<int>("NewNodesAdded", out value2);
		GenericFdaMetrics.NewNodesAdded = value2;
		info.TryGetValue<int>("FirstLevelUnitsOfChange", out value2);
		GenericFdaMetrics.FirstLevelUnitsOfChange = value2;
		info.TryGetValue<int>("TotalUnitsOfChangeCount", out value2);
		GenericFdaMetrics.TotalUnitsOfChangeCount = value2;
		info.TryGetValue<int>("Roundtrips", out value2);
		BlobStoreMetrics.Roundtrips = value2;
		info.TryGetValue<int>("Queries", out value2);
		BlobStoreMetrics.Queries = value2;
		info.TryGetValue<int>("ReadBlobsFounds", out value2);
		BlobStoreMetrics.ReadBlobsFound = value2;
		info.TryGetValue<int>("ReadBlobsNotFound", out value2);
		BlobStoreMetrics.ReadBlobsFound = value2;
		info.TryGetValue<long>("ReadBlobBytes", out value);
		BlobStoreMetrics.ReadBlobBytes = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
		info.TryGetValue<long>("EffectiveReadBlobBytes", out value);
		BlobStoreMetrics.EffectiveReadBlobBytes = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
		info.TryGetValue<int>("ChangeQueriedBlobs", out value2);
		BlobStoreMetrics.ChangeQueriedBlobs = value2;
		info.TryGetValue<long>("ChangeQueriedBlobBytes", out value);
		BlobStoreMetrics.ChangeQueriedBlobBytes = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
		info.TryGetValue<int>("Updates", out value2);
		BlobStoreMetrics.Updates = value2;
		info.TryGetValue<int>("WrittenBlobs", out value2);
		BlobStoreMetrics.WrittenBlobs = value2;
		info.TryGetValue<long>("WrittenBlobBytes", out value);
		BlobStoreMetrics.WrittenBlobBytes = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
		info.TryGetValue<long>("EffectiveWrittenBlobBytes", out value);
		BlobStoreMetrics.EffectiveWrittenBlobBytes = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
	}

	public SPFileUsageEntry(object[] value)
		: base(value)
	{
		int num = 0;
		m_serverRelUrl = (string)value[SPUsageEntry.CommonColumnCount + num++];
		m_partition = (byte)value[SPUsageEntry.CommonColumnCount + num++];
		m_OperationType = (string)value[SPUsageEntry.CommonColumnCount + num++];
		m_SiteUrl = (string)value[SPUsageEntry.CommonColumnCount + num++];
		m_WebApplicationId = (Guid)value[SPUsageEntry.CommonColumnCount + num++];
		GenericFdaMetrics.PreviousFileSize = Convert.ToUInt64(value[SPUsageEntry.CommonColumnCount + num++], CultureInfo.InvariantCulture);
		GenericFdaMetrics.NewFileSize = Convert.ToUInt64(value[SPUsageEntry.CommonColumnCount + num++], CultureInfo.InvariantCulture);
		GenericFdaMetrics.ExistingDataMaintained = Convert.ToUInt64(value[SPUsageEntry.CommonColumnCount + num++], CultureInfo.InvariantCulture);
		GenericFdaMetrics.NewDataCopied = Convert.ToUInt64(value[SPUsageEntry.CommonColumnCount + num++], CultureInfo.InvariantCulture);
		GenericFdaMetrics.ExistingSubgraphsMaintained = (int)value[SPUsageEntry.CommonColumnCount + num++];
		GenericFdaMetrics.NewNodesAdded = (int)value[SPUsageEntry.CommonColumnCount + num++];
		GenericFdaMetrics.FirstLevelUnitsOfChange = (int)value[SPUsageEntry.CommonColumnCount + num++];
		GenericFdaMetrics.TotalUnitsOfChangeCount = (int)value[SPUsageEntry.CommonColumnCount + num++];
		BlobStoreMetrics.Roundtrips = (int)value[SPUsageEntry.CommonColumnCount + num++];
		BlobStoreMetrics.Queries = (int)value[SPUsageEntry.CommonColumnCount + num++];
		BlobStoreMetrics.ReadBlobsFound = (int)value[SPUsageEntry.CommonColumnCount + num++];
		BlobStoreMetrics.ReadBlobsNotFound = (int)value[SPUsageEntry.CommonColumnCount + num++];
		BlobStoreMetrics.ReadBlobBytes = Convert.ToUInt64(value[SPUsageEntry.CommonColumnCount + num++], CultureInfo.InvariantCulture);
		BlobStoreMetrics.EffectiveReadBlobBytes = Convert.ToUInt64(value[SPUsageEntry.CommonColumnCount + num++], CultureInfo.InvariantCulture);
		BlobStoreMetrics.ChangeQueriedBlobs = (int)value[SPUsageEntry.CommonColumnCount + num++];
		BlobStoreMetrics.ChangeQueriedBlobBytes = Convert.ToUInt64(value[SPUsageEntry.CommonColumnCount + num++], CultureInfo.InvariantCulture);
		BlobStoreMetrics.Updates = (int)value[SPUsageEntry.CommonColumnCount + num++];
		BlobStoreMetrics.WrittenBlobs = (int)value[SPUsageEntry.CommonColumnCount + num++];
		BlobStoreMetrics.WrittenBlobBytes = Convert.ToUInt64(value[SPUsageEntry.CommonColumnCount + num++], CultureInfo.InvariantCulture);
		BlobStoreMetrics.EffectiveWrittenBlobBytes = Convert.ToUInt64(value[SPUsageEntry.CommonColumnCount + num++], CultureInfo.InvariantCulture);
	}

	void ISerializableUsageEntry.GetObjectData(SPKeyValuePairSerializationInfo info)
	{
		info.AddValue("Url", m_serverRelUrl);
		info.AddValue("Partition", m_partition);
		info.AddValue("OperationType", m_OperationType);
		info.AddValue("SiteUrl", m_SiteUrl);
		info.AddValue("WebApplicationId", m_WebApplicationId);
		info.AddValue("PreviousFileSize", GenericFdaMetrics.PreviousFileSize);
		info.AddValue("NewFileSize", GenericFdaMetrics.NewFileSize);
		info.AddValue("ExistingDataMaintained", GenericFdaMetrics.ExistingDataMaintained);
		info.AddValue("NewDataCopied", GenericFdaMetrics.NewDataCopied);
		info.AddValue("ExistingSubgraphsMaintained", GenericFdaMetrics.ExistingSubgraphsMaintained);
		info.AddValue("NewNodesAdded", GenericFdaMetrics.NewNodesAdded);
		info.AddValue("FirstLevelUnitsOfChange", GenericFdaMetrics.FirstLevelUnitsOfChange);
		info.AddValue("TotalUnitsOfChangeCount", GenericFdaMetrics.TotalUnitsOfChangeCount);
		info.AddValue("Roundtrips", BlobStoreMetrics.Roundtrips);
		info.AddValue("Queries", BlobStoreMetrics.Queries);
		info.AddValue("ReadBlobsFounds", BlobStoreMetrics.ReadBlobsFound);
		info.AddValue("ReadBlobsNotFound", BlobStoreMetrics.ReadBlobsNotFound);
		info.AddValue("ReadBlobBytes", BlobStoreMetrics.ReadBlobBytes);
		info.AddValue("EffectiveReadBlobBytes", BlobStoreMetrics.EffectiveReadBlobBytes);
		info.AddValue("ChangeQueriedBlobs", BlobStoreMetrics.ChangeQueriedBlobs);
		info.AddValue("ChangeQueriedBlobBytes", BlobStoreMetrics.ChangeQueriedBlobBytes);
		info.AddValue("Updates", BlobStoreMetrics.Updates);
		info.AddValue("WrittenBlobs", BlobStoreMetrics.WrittenBlobs);
		info.AddValue("WrittenBlobBytes", BlobStoreMetrics.WrittenBlobBytes);
		info.AddValue("EffectiveWrittenBlobBytes", BlobStoreMetrics.EffectiveWrittenBlobBytes);
	}
}
