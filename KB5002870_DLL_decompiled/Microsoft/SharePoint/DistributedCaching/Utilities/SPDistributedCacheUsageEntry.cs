using System;
using System.Security.Permissions;
using Cil;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.DistributedCaching.Utilities;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPDistributedCacheUsageEntry : SPUsageEntry, ISerializableUsageEntry
{
	private string m_distributedCacheName;

	private string m_distributedCacheApiName;

	private long m_distributedCacheApiDuration;

	private long m_distributedCacheMisses;

	private long m_distributedCacheObjectSize;

	private long m_distributedCacheHits;

	private long m_distributedCacheFailures;

	private long m_distributedCacheObjectsRequested;

	private string m_distributedCacheFailedRequestEndPoint;

	public override Type ParentType => typeof(SPDistributedCacheCallUsageProvider);

	public string DistributedCacheName
	{
		get
		{
			return m_distributedCacheName;
		}
		set
		{
			m_distributedCacheName = value;
		}
	}

	public string DistributedCacheApiName
	{
		get
		{
			return m_distributedCacheApiName;
		}
		set
		{
			m_distributedCacheApiName = value;
		}
	}

	public long DistributedCacheApiDuration
	{
		get
		{
			return m_distributedCacheApiDuration;
		}
		set
		{
			m_distributedCacheApiDuration = value;
		}
	}

	public long DistributedCacheObjectSize
	{
		get
		{
			return m_distributedCacheObjectSize;
		}
		set
		{
			m_distributedCacheObjectSize = value;
		}
	}

	public long DistributedCacheMisses
	{
		get
		{
			return m_distributedCacheMisses;
		}
		set
		{
			m_distributedCacheMisses = value;
		}
	}

	public long DistributedCacheHits
	{
		get
		{
			return m_distributedCacheHits;
		}
		set
		{
			m_distributedCacheHits = value;
		}
	}

	public long DistributedCacheFailures
	{
		get
		{
			return m_distributedCacheFailures;
		}
		set
		{
			m_distributedCacheFailures = value;
		}
	}

	public long DistributedCacheObjectsRequested
	{
		get
		{
			return m_distributedCacheObjectsRequested;
		}
		set
		{
			m_distributedCacheObjectsRequested = value;
		}
	}

	[LoggingField(LogProperty = true)]
	internal string DistributedCacheFailedRequestEndPoint
	{
		get
		{
			return m_distributedCacheFailedRequestEndPoint;
		}
		set
		{
			m_distributedCacheFailedRequestEndPoint = value;
		}
	}

	internal SPDistributedCacheUsageEntry()
	{
	}

	internal SPDistributedCacheUsageEntry(SPKeyValuePairSerializationInfo info)
		: base(info)
	{
		info.TryGetValue<string>("DistributedCacheName", out m_distributedCacheName);
		info.TryGetValue<string>("DistributedCacheApiName", out m_distributedCacheApiName);
		info.TryGetValue<long>("DistributedCacheApiDuration", out m_distributedCacheApiDuration);
		info.TryGetValue<long>("DistributedCacheObjectSize", out m_distributedCacheObjectSize);
		info.TryGetValue<long>("DistributedCacheMisses", out m_distributedCacheMisses);
		info.TryGetValue<long>("DistributedCacheHits", out m_distributedCacheHits);
		info.TryGetValue<long>("DistributedCacheFailures", out m_distributedCacheFailures);
		info.TryGetValue<long>("DistributedCacheObjectsRequested", out m_distributedCacheObjectsRequested);
		info.TryGetValue<string>("DistributedCacheFailedRequestEndPoint", out m_distributedCacheFailedRequestEndPoint);
	}

	public SPDistributedCacheUsageEntry(object[] value)
		: base(value)
	{
		m_distributedCacheName = (string)value[SPUsageEntry.CommonColumnCount];
		m_distributedCacheApiName = (string)value[SPUsageEntry.CommonColumnCount + 1];
		m_distributedCacheApiDuration = (long)value[SPUsageEntry.CommonColumnCount + 2];
		m_distributedCacheObjectSize = (long)value[SPUsageEntry.CommonColumnCount + 3];
		m_distributedCacheMisses = (long)value[SPUsageEntry.CommonColumnCount + 4];
		m_distributedCacheHits = (long)value[SPUsageEntry.CommonColumnCount + 5];
		m_distributedCacheFailures = (long)value[SPUsageEntry.CommonColumnCount + 6];
		m_distributedCacheObjectsRequested = (long)value[SPUsageEntry.CommonColumnCount + 7];
		m_distributedCacheFailedRequestEndPoint = (string)value[SPUsageEntry.CommonColumnCount + 8];
	}

	void ISerializableUsageEntry.GetObjectData(SPKeyValuePairSerializationInfo info)
	{
		info.AddValue("DistributedCacheName", m_distributedCacheName);
		info.AddValue("DistributedCacheApiName", m_distributedCacheApiName);
		info.AddValue("DistributedCacheApiDuration", m_distributedCacheApiDuration);
		info.AddValue("DistributedCacheObjectSize", m_distributedCacheObjectSize);
		info.AddValue("DistributedCacheMisses", m_distributedCacheMisses);
		info.AddValue("DistributedCacheHits", m_distributedCacheHits);
		info.AddValue("DistributedCacheFailures", m_distributedCacheFailures);
		info.AddValue("DistributedCacheObjectsRequested", m_distributedCacheObjectsRequested);
		info.AddValue("DistributedCacheFailedRequestEndPoint", m_distributedCacheFailedRequestEndPoint);
	}
}
