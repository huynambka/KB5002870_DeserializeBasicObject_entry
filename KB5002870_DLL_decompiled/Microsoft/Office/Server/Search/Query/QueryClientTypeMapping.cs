using System;
using System.Data;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query.Throttling;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Query;

[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2008/08")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class QueryClientTypeMapping
{
	[DataMember]
	private int _ClientTypeId;

	[DataMember]
	private string _ClientType;

	[DataMember]
	private QueryThrottlingTier _ThrottlingTier;

	[DataMember]
	private bool _IsRestricted;

	[DataMember]
	private bool _IsSystem;

	[DataMember]
	private SearchObjectOwner _Owner;

	[DataMember]
	private bool _IsStoredInSql;

	[DataMember]
	private DateTime _LastModifiedTime;

	public int ClientTypeId
	{
		get
		{
			return _ClientTypeId;
		}
		internal set
		{
			if (value < 0)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			_ClientTypeId = value;
		}
	}

	public string ClientType
	{
		get
		{
			return _ClientType;
		}
		set
		{
			ThrowIfReadonly(GetType().Name);
			if (string.IsNullOrEmpty(value))
			{
				throw new ArgumentOutOfRangeException("value");
			}
			_ClientType = value;
		}
	}

	public QueryThrottlingTier ThrottlingTier
	{
		get
		{
			return _ThrottlingTier;
		}
		set
		{
			_ThrottlingTier = value;
		}
	}

	public bool IsRestricted => _IsRestricted;

	public bool IsSystem => _IsSystem;

	public SearchObjectOwner Owner => _Owner;

	public DateTime LastModifiedTime
	{
		get
		{
			return _LastModifiedTime;
		}
		internal set
		{
			_LastModifiedTime = value;
		}
	}

	internal bool IsStoredInSql
	{
		get
		{
			return _IsStoredInSql;
		}
		set
		{
			_IsStoredInSql = value;
		}
	}

	public QueryClientTypeMapping(string clientType, QueryThrottlingTier tier, SearchObjectOwner owner)
	{
		if (owner == null)
		{
			throw new ArgumentNullException("owner");
		}
		_ClientTypeId = -1;
		_Owner = owner;
		_IsRestricted = false;
		_IsSystem = false;
		_IsStoredInSql = false;
		_LastModifiedTime = DateTime.MinValue;
		ClientType = clientType;
		ThrottlingTier = tier;
	}

	internal QueryClientTypeMapping(string clientType, QueryThrottlingTier tier, SearchObjectOwner owner, int clientTypeId, bool isSystem, bool isReadOnly)
	{
		if (owner == null)
		{
			throw new ArgumentNullException("owner");
		}
		if (clientTypeId < 0)
		{
			throw new ArgumentOutOfRangeException("clientTypeId");
		}
		if (string.IsNullOrEmpty(clientType))
		{
			throw new ArgumentException("clientType");
		}
		_ClientType = clientType;
		_ThrottlingTier = tier;
		_ClientTypeId = clientTypeId;
		_IsRestricted = isReadOnly;
		_IsSystem = isSystem;
		_LastModifiedTime = DateTime.MinValue;
		_Owner = owner;
		_IsStoredInSql = false;
	}

	internal QueryClientTypeMapping(IDataReader reader, SearchObjectOwner owner)
	{
		_ClientType = (reader.IsDBNull(1) ? string.Empty : reader.GetString(1));
		_ThrottlingTier = (reader.IsDBNull(2) ? QueryThrottlingTier.Bottom : ((QueryThrottlingTier)reader.GetInt32(2)));
		_ClientTypeId = (reader.IsDBNull(0) ? (-1) : reader.GetInt32(0));
		_IsRestricted = !reader.IsDBNull(3) && reader.GetBoolean(3);
		_IsSystem = !reader.IsDBNull(4) && reader.GetBoolean(4);
		_LastModifiedTime = (reader.IsDBNull(5) ? DateTime.UtcNow : reader.GetDateTime(5));
		_Owner = owner;
		_IsStoredInSql = true;
	}

	internal void ThrowIfReadonly(string objectName)
	{
		DataVerification.ThrowIfReadOnly(IsRestricted, objectName);
	}
}
