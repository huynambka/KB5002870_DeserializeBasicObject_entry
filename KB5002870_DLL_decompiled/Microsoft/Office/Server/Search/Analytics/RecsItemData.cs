using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Analytics;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class RecsItemData
{
	private Guid _siteId;

	private Guid _rawTenantId;

	internal Guid _tenantId;

	private string _itemId;

	private DateTime _lastProcessingTime;

	private byte[] _recsData;

	public Guid SiteId
	{
		get
		{
			return _siteId;
		}
		internal set
		{
			_siteId = value;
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

	public string ItemId
	{
		get
		{
			return _itemId;
		}
		internal set
		{
			_itemId = value;
		}
	}

	public DateTime LastProcessingTime
	{
		get
		{
			return _lastProcessingTime;
		}
		internal set
		{
			_lastProcessingTime = value;
		}
	}

	public byte[] RecsData
	{
		get
		{
			return _recsData;
		}
		internal set
		{
			_recsData = value;
		}
	}

	internal RecsItemData()
	{
	}
}
