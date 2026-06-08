using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Analytics;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class AnalyticsDataPendingDelete
{
	private Guid _siteId;

	internal Guid _rawTenantId;

	internal Guid _tenantId;

	private AnalyticsDeleteScopes _deleteScope;

	private int _eventType;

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

	public Guid RawTenantId
	{
		get
		{
			return _rawTenantId;
		}
		internal set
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

	public AnalyticsDeleteScopes DeleteScope
	{
		get
		{
			return _deleteScope;
		}
		internal set
		{
			_deleteScope = value;
		}
	}

	public int EventType
	{
		get
		{
			return _eventType;
		}
		internal set
		{
			_eventType = value;
		}
	}

	internal AnalyticsDataPendingDelete()
	{
	}
}
