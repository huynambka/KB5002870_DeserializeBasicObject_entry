using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Analytics;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal sealed class AnalyticsItemDataEnumerator : IEnumerator<AnalyticsItemData>, IDisposable, IEnumerator
{
	private Guid? _tenantId;

	private Guid? _siteId;

	private AnalyticsItemDataBatch _crtBatch;

	private int _crtBatchIndex;

	private AnalyticsReportingApi _dbApi;

	private int _eventType;

	public AnalyticsItemData Current => _crtBatch.Items[_crtBatchIndex];

	object IEnumerator.Current => ((IEnumerator<AnalyticsItemData>)this).Current;

	internal AnalyticsItemDataEnumerator(AnalyticsReportingApi dbApi, int eventType, Guid tenantId, Guid siteId)
	{
		Initialize(dbApi, eventType, tenantId, siteId);
	}

	internal AnalyticsItemDataEnumerator(AnalyticsReportingApi dbApi, int eventType, Guid tenantId)
	{
		Initialize(dbApi, eventType, tenantId, null);
	}

	internal AnalyticsItemDataEnumerator(AnalyticsReportingApi dbApi, int eventType)
	{
		Initialize(dbApi, eventType, null, null);
	}

	private void Initialize(AnalyticsReportingApi dbApi, int eventType, Guid? tenantId, Guid? siteId)
	{
		_dbApi = dbApi;
		_eventType = eventType;
		_tenantId = tenantId;
		_siteId = siteId;
		Reset();
	}

	void IDisposable.Dispose()
	{
	}

	public bool MoveNext()
	{
		_crtBatchIndex++;
		if (_crtBatch != null && _crtBatchIndex < _crtBatch.Items.Count)
		{
			return true;
		}
		_crtBatch = _dbApi.GetAnalyticsBatchData(_eventType, 1000, (_crtBatch == null) ? GetInitialToken() : _crtBatch.Token);
		_crtBatchIndex = 0;
		return _crtBatchIndex < _crtBatch.Items.Count;
	}

	private ContinuationTokenItemData GetInitialToken()
	{
		if (_tenantId.HasValue && _siteId.HasValue)
		{
			return new ContinuationTokenItemData(_dbApi.PartitionOptions, _tenantId.Value, _siteId.Value);
		}
		if (_tenantId.HasValue)
		{
			return new ContinuationTokenItemData(_dbApi.PartitionOptions, _tenantId.Value);
		}
		return new ContinuationTokenItemData(_dbApi.PartitionOptions);
	}

	public void Reset()
	{
		_crtBatch = null;
		_crtBatchIndex = -1;
	}
}
