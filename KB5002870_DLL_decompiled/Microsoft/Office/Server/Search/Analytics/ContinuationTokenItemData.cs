using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Analytics;

[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2011/01")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ContinuationTokenItemData
{
	internal enum Scope
	{
		Global,
		Tenant,
		Site
	}

	private byte[] _startPartitionId;

	private byte[] _endPartitionId;

	private int _itemHash;

	private Scope _scopeType;

	[DataMember]
	internal byte[] StartPartitionId
	{
		get
		{
			return _startPartitionId;
		}
		set
		{
			_startPartitionId = value;
		}
	}

	[DataMember]
	internal byte[] EndPartitionId
	{
		get
		{
			return _endPartitionId;
		}
		private set
		{
			_endPartitionId = value;
		}
	}

	[DataMember]
	internal int ItemHash
	{
		get
		{
			return _itemHash;
		}
		set
		{
			_itemHash = value;
		}
	}

	[DataMember]
	internal Scope ScopeType
	{
		get
		{
			return _scopeType;
		}
		private set
		{
			_scopeType = value;
		}
	}

	internal ContinuationTokenItemData(SPPartitionOptions partitionOptions, Guid tenantId, Guid siteId)
		: this(partitionOptions, Scope.Site, tenantId, siteId, 0)
	{
	}

	internal ContinuationTokenItemData(SPPartitionOptions partitionOptions, Guid tenantId)
		: this(partitionOptions, Scope.Tenant, tenantId, Guid.Empty, 0)
	{
	}

	internal ContinuationTokenItemData(SPPartitionOptions partitionOptions)
		: this(partitionOptions, Scope.Global, Guid.Empty, Guid.Empty, 0)
	{
	}

	internal ContinuationTokenItemData(SPPartitionOptions partitionOptions, Scope scopeType, Guid tenantId, Guid siteId, int itemHash)
	{
		_scopeType = scopeType;
		GetRangePartitionKeys(partitionOptions, scopeType, tenantId, siteId, out _startPartitionId, out _endPartitionId);
		_itemHash = itemHash;
	}

	internal ContinuationTokenItemData(ContinuationTokenItemData existingToken)
	{
		if (existingToken == null)
		{
			throw new ArgumentNullException("existingToken");
		}
		_scopeType = existingToken.ScopeType;
		_startPartitionId = existingToken.StartPartitionId;
		_endPartitionId = existingToken.EndPartitionId;
		_itemHash = existingToken.ItemHash;
	}

	internal static void GetRangePartitionKeys(SPPartitionOptions partitionOptions, Scope scopeType, Guid tenantId, Guid siteId, out byte[] startPartitionKey, out byte[] endPartitionKey)
	{
		switch (scopeType)
		{
		case Scope.Site:
			startPartitionKey = SearchAnalyticsReportingDatabase.GenerateCompositeKey(partitionOptions, tenantId, siteId);
			endPartitionKey = startPartitionKey;
			break;
		case Scope.Tenant:
			startPartitionKey = SearchAnalyticsReportingDatabase.GenerateCompositeKey(partitionOptions, tenantId, siteId);
			endPartitionKey = SearchAnalyticsReportingDatabase.GenerateCompositeKey(partitionOptions, tenantId, AnalyticsReportingApi.MaxGuid);
			break;
		case Scope.Global:
			startPartitionKey = SearchAnalyticsReportingDatabase.GenerateRawCompositeKey(tenantId, siteId);
			endPartitionKey = SearchAnalyticsReportingDatabase.GenerateRawCompositeKey(AnalyticsReportingApi.MaxGuid, AnalyticsReportingApi.MaxGuid);
			break;
		default:
			throw new NotSupportedException();
		}
	}
}
