using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Analytics;

[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2011/09")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class AnalyticsTenantSettingsDataBatch
{
	internal const int MaxBatchSize = 1000;

	internal const int MaxLocalBatchSize = 20000;

	private List<AnalyticsTenantSettingsData> _settings;

	private Guid _lastTenantId;

	[DataMember]
	public List<AnalyticsTenantSettingsData> Settings
	{
		get
		{
			return _settings;
		}
		private set
		{
			_settings = value;
		}
	}

	[DataMember]
	public Guid LastTenantId
	{
		get
		{
			return _lastTenantId;
		}
		internal set
		{
			_lastTenantId = value;
		}
	}

	internal AnalyticsTenantSettingsDataBatch(Guid lastTenantId)
	{
		_settings = new List<AnalyticsTenantSettingsData>();
		_lastTenantId = lastTenantId;
	}
}
