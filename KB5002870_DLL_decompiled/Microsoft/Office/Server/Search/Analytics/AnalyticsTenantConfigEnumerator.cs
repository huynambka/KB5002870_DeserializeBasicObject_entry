using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Analytics;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal sealed class AnalyticsTenantConfigEnumerator : IEnumerator<AnalyticsTenantConfig>, IEnumerator<KeyValuePair<Guid, AnalyticsTenantConfig>>, IDisposable, IEnumerator
{
	private AnalyticsTenantConfigCollection _configCollection;

	private IEnumerator _enumerator;

	AnalyticsTenantConfig IEnumerator<AnalyticsTenantConfig>.Current
	{
		get
		{
			Guid key = ((KeyValuePair<Guid, AnalyticsTenantSettingsData>)_enumerator.Current).Key;
			return _configCollection.GetAnalyticsTenantConfig(key);
		}
	}

	object IEnumerator.Current => ((IEnumerator<AnalyticsTenantConfig>)this).Current;

	KeyValuePair<Guid, AnalyticsTenantConfig> IEnumerator<KeyValuePair<Guid, AnalyticsTenantConfig>>.Current
	{
		get
		{
			AnalyticsTenantConfig current = ((IEnumerator<AnalyticsTenantConfig>)this).Current;
			return new KeyValuePair<Guid, AnalyticsTenantConfig>(current.TenantId, current);
		}
	}

	internal AnalyticsTenantConfigEnumerator(AnalyticsTenantConfigCollection configCollection)
	{
		_configCollection = configCollection;
		_enumerator = configCollection._tenantSettingsCollection.GetEnumerator();
	}

	void IDisposable.Dispose()
	{
	}

	public bool MoveNext()
	{
		return _enumerator.MoveNext();
	}

	public void Reset()
	{
		_enumerator.Reset();
	}
}
