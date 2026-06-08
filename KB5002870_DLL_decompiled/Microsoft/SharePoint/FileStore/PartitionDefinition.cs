using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Cobalt.BlobStorage;

namespace Microsoft.SharePoint.FileStore;

internal class PartitionDefinition
{
	public static readonly PartitionDefinition ContentAlloc;

	public static readonly PartitionDefinition Content;

	public static readonly PartitionDefinition CoauthMetadata;

	public static readonly PartitionDefinition EditorsTable;

	public static readonly PartitionDefinition RefCountBlob;

	public static readonly PartitionDefinition WacConvertedDocument;

	public static readonly PartitionDefinition WacUpdates;

	public static readonly PartitionDefinition VersioningBlob;

	public static readonly PartitionDefinition Bits;

	public static readonly PartitionDefinition DocVizPreview;

	public static readonly PartitionDefinition PreviewAlloc;

	public static readonly PartitionDefinition Preview;

	public static readonly PartitionDefinition DeprecatedPreview;

	public static readonly PartitionDefinition Telemetry;

	public static readonly PartitionDefinition Mrt;

	public static readonly PartitionDefinition DurableStreamMetadata;

	public static readonly PartitionDefinition CoauthSignallingData;

	private static readonly Dictionary<Guid, PartitionDefinition> IdToPartitionDefinitions;

	private static readonly Dictionary<byte, PartitionDefinition> SqlIdToPartitionDefinitions;

	public Guid Id { get; private set; }

	public byte SqlId { get; private set; }

	public bool SupportsMultiSessionUpdates { get; private set; }

	public PartitionDefinition MultiSessionPartition { get; private set; }

	public bool IsAllocPartition { get; private set; }

	public bool DeleteOnContentUpdate { get; private set; }

	public bool WriteDirectToAzure { get; private set; }

	public TimeSpan? LifeTime { get; private set; }

	public DateTime? Expiration
	{
		get
		{
			if (!LifeTime.HasValue)
			{
				return null;
			}
			return DateTime.UtcNow + LifeTime.Value;
		}
	}

	public static IEnumerable<PartitionDefinition> PartitionsToDeleteOnContentUpdate => IdToPartitionDefinitions.Values.Where((PartitionDefinition x) => x.DeleteOnContentUpdate);

	public PartitionDefinition(Guid id, byte sqlId, bool supportsMsu, bool isAllocPartition, bool writeDirectToAzure, bool deleteOnContentUpdate, PartitionDefinition multiSessionPartition = null, TimeSpan? lifeTime = null)
	{
		Id = id;
		SqlId = sqlId;
		SupportsMultiSessionUpdates = supportsMsu;
		IsAllocPartition = isAllocPartition;
		WriteDirectToAzure = writeDirectToAzure;
		DeleteOnContentUpdate = deleteOnContentUpdate;
		MultiSessionPartition = multiSessionPartition;
		LifeTime = lifeTime;
	}

	public PartitionDefinition GetPartitionForTransactionContext(TransactionContext transactionContext)
	{
		if (IsAllocPartition)
		{
			throw new InvalidOperationException("Not valid on an alloc partition (use the primary!)");
		}
		if (transactionContext != TransactionContext.MultiSession)
		{
			return this;
		}
		if (MultiSessionPartition == null)
		{
			throw new NotSupportedException("Partition does not support multi-session updates");
		}
		return MultiSessionPartition;
	}

	public static PartitionDefinition Get(Guid id)
	{
		if (!IdToPartitionDefinitions.TryGetValue(id, out var value))
		{
			return null;
		}
		return value;
	}

	public static PartitionDefinition Get(string id)
	{
		if (!Guid.TryParse(id.ToLowerInvariant(), out var result))
		{
			return null;
		}
		return Get(result);
	}

	public static PartitionDefinition Get(byte sqlId)
	{
		if (!SqlIdToPartitionDefinitions.TryGetValue(sqlId, out var value))
		{
			return null;
		}
		return value;
	}

	static PartitionDefinition()
	{
		ContentAlloc = new PartitionDefinition(new Guid("39a3cbc1-a262-4d44-97e7-6331b8814b43"), 251, supportsMsu: false, isAllocPartition: true, writeDirectToAzure: true, deleteOnContentUpdate: false, null, new TimeSpan(1, 0, 0, 0));
		Content = new PartitionDefinition(new Guid("00000000-0000-0000-0000-000000000000"), 0, supportsMsu: true, isAllocPartition: false, writeDirectToAzure: true, deleteOnContentUpdate: false, ContentAlloc);
		CoauthMetadata = new PartitionDefinition(new Guid("383adc0b-e66e-4438-95e6-e39ef9720122"), 1, supportsMsu: false, isAllocPartition: false, writeDirectToAzure: false, deleteOnContentUpdate: false);
		EditorsTable = new PartitionDefinition(new Guid("7808f4dd-2385-49d6-b7ce-37aca5e43602"), 2, supportsMsu: false, isAllocPartition: false, writeDirectToAzure: false, deleteOnContentUpdate: false, null, new TimeSpan(14, 0, 0, 0));
		RefCountBlob = new PartitionDefinition(new Guid("2a965d98-08e7-41f2-ab64-9f17c2c3c497"), 3, supportsMsu: false, isAllocPartition: false, writeDirectToAzure: false, deleteOnContentUpdate: false, null, new TimeSpan(14, 0, 0, 0));
		WacConvertedDocument = new PartitionDefinition(new Guid("4ec1ef13-0b47-4707-9376-3f0f10d0228d"), 4, supportsMsu: false, isAllocPartition: false, writeDirectToAzure: true, deleteOnContentUpdate: false, null, new TimeSpan(7, 0, 0, 0));
		WacUpdates = new PartitionDefinition(new Guid("bbd4e3c0-21b4-463d-9279-9c5a9406aa8f"), 5, supportsMsu: false, isAllocPartition: false, writeDirectToAzure: true, deleteOnContentUpdate: false, null, new TimeSpan(7, 0, 0, 0));
		VersioningBlob = new PartitionDefinition(new Guid("134ab3f4-cdcb-4260-925a-0d02e3d25c88"), 6, supportsMsu: false, isAllocPartition: false, writeDirectToAzure: false, deleteOnContentUpdate: false);
		Bits = new PartitionDefinition(new Guid("e6b00f77-89a8-408b-945e-fbced4666893"), 7, supportsMsu: false, isAllocPartition: false, writeDirectToAzure: true, deleteOnContentUpdate: true, null, new TimeSpan(1, 0, 0, 0));
		DocVizPreview = new PartitionDefinition(new Guid("74508fd7-9820-49b3-9c40-d4047c957104"), 247, supportsMsu: false, isAllocPartition: false, writeDirectToAzure: true, deleteOnContentUpdate: true, null, new TimeSpan(60, 0, 0, 0));
		PreviewAlloc = new PartitionDefinition(new Guid("44eb099e-a584-47b1-8f95-9f2b45def5d1"), 246, supportsMsu: false, isAllocPartition: true, writeDirectToAzure: true, deleteOnContentUpdate: true, null, new TimeSpan(1, 0, 0, 0));
		Preview = new PartitionDefinition(new Guid("d2c27836-a007-460b-9187-63c9d0b840c0"), 248, supportsMsu: true, isAllocPartition: false, writeDirectToAzure: true, deleteOnContentUpdate: true, PreviewAlloc, new TimeSpan(60, 0, 0, 0));
		DeprecatedPreview = new PartitionDefinition(new Guid("59810f93-a905-49af-b797-d33e1b058dd0"), 249, supportsMsu: false, isAllocPartition: false, writeDirectToAzure: true, deleteOnContentUpdate: true, null, new TimeSpan(0, 1, 0, 0));
		Telemetry = new PartitionDefinition(new Guid("ba5122ac-1ba0-4515-b29c-8d1909f0650f"), 254, supportsMsu: false, isAllocPartition: false, writeDirectToAzure: true, deleteOnContentUpdate: false, null, new TimeSpan(14, 0, 0, 0));
		Mrt = new PartitionDefinition(new Guid("74589eb4-8ff2-495F-8977-7b60aa1c50d2"), byte.MaxValue, supportsMsu: false, isAllocPartition: false, writeDirectToAzure: true, deleteOnContentUpdate: true, null, new TimeSpan(1, 0, 0, 0));
		DurableStreamMetadata = new PartitionDefinition(new Guid("6bf3db55-3570-4fab-9e87-0ddab3d487e9"), 240, supportsMsu: false, isAllocPartition: false, writeDirectToAzure: true, deleteOnContentUpdate: false);
		CoauthSignallingData = new PartitionDefinition(new Guid("eee02c85-4373-4aec-8ea4-15c040eca092"), 243, supportsMsu: false, isAllocPartition: false, writeDirectToAzure: true, deleteOnContentUpdate: false, null, new TimeSpan(14, 0, 0, 0));
		IdToPartitionDefinitions = new Dictionary<Guid, PartitionDefinition>();
		SqlIdToPartitionDefinitions = new Dictionary<byte, PartitionDefinition>();
		FieldInfo[] fields = typeof(PartitionDefinition).GetFields(BindingFlags.Static | BindingFlags.Public);
		foreach (FieldInfo fieldInfo in fields)
		{
			if (!(fieldInfo.FieldType != typeof(PartitionDefinition)))
			{
				PartitionDefinition partitionDefinition = (PartitionDefinition)fieldInfo.GetValue(null);
				IdToPartitionDefinitions.Add(partitionDefinition.Id, partitionDefinition);
				SqlIdToPartitionDefinitions.Add(partitionDefinition.SqlId, partitionDefinition);
			}
		}
	}
}
