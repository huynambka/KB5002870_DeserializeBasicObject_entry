using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Analytics;

[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2011/09")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class AnalyticsTenantSettingsData
{
	private Guid _rawTenantId;

	private Guid _tenantId;

	private DateTime _lastUpdateTime;

	private int _version;

	private byte[] _eventTypeDefinitions;

	private byte[] _filters;

	private AnalyticsTenantSettingOptions _options;

	[DataMember]
	public Guid TenantId
	{
		get
		{
			return _tenantId;
		}
		internal set
		{
			_tenantId = value;
		}
	}

	internal Guid RawTenantId
	{
		get
		{
			return _rawTenantId;
		}
		set
		{
			_rawTenantId = value;
		}
	}

	[DataMember]
	public DateTime LastUpdateTime
	{
		get
		{
			return _lastUpdateTime;
		}
		internal set
		{
			_lastUpdateTime = value;
		}
	}

	[DataMember]
	public int Version
	{
		get
		{
			return _version;
		}
		internal set
		{
			_version = value;
		}
	}

	[DataMember]
	public byte[] EventTypeDefinitions
	{
		get
		{
			return _eventTypeDefinitions;
		}
		internal set
		{
			_eventTypeDefinitions = value;
		}
	}

	[DataMember]
	public byte[] EventFilters
	{
		get
		{
			return _filters;
		}
		internal set
		{
			_filters = value;
		}
	}

	[DataMember]
	public AnalyticsTenantSettingOptions Options
	{
		get
		{
			return _options;
		}
		internal set
		{
			_options = value;
		}
	}

	public bool IsEmpty()
	{
		return _version == 0;
	}

	internal AnalyticsTenantSettingsData(Guid tenantId)
	{
		_tenantId = tenantId;
	}

	internal AnalyticsTenantSettingsData()
		: this(Guid.Empty)
	{
	}
}
