using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.SharedService;

[DataContract(Name = "CacheInvalidationRecordStruct", Namespace = "Microsoft.SharePoint.BusinessData")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class CacheInvalidationRecordStruct
{
	[DataMember]
	private long cacheLine;

	[DataMember]
	private int counter;

	[DataMember]
	private Guid partitionId;

	[DataMember]
	private DateTime timestamp;

	public long CacheLine
	{
		get
		{
			return cacheLine;
		}
		set
		{
			cacheLine = value;
		}
	}

	public int Counter
	{
		get
		{
			return counter;
		}
		set
		{
			counter = value;
		}
	}

	public Guid PartitionId
	{
		get
		{
			return partitionId;
		}
		set
		{
			partitionId = value;
		}
	}

	public DateTime Timestamp
	{
		get
		{
			return timestamp;
		}
		set
		{
			timestamp = value;
		}
	}

	internal CacheInvalidationRecordStruct()
	{
	}

	public CacheInvalidationRecordStruct(long cacheLine, int counter, DateTime timestamp, Guid partitionId)
	{
		CacheLine = cacheLine;
		Counter = counter;
		Timestamp = timestamp;
		PartitionId = partitionId;
	}
}
