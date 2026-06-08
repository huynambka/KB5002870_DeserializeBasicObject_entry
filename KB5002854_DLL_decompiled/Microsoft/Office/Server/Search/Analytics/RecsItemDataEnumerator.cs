using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Analytics;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal sealed class RecsItemDataEnumerator : IEnumerator<RecsItemData>, IDisposable, IEnumerator
{
	private RecsItemDataBatch _crtBatch;

	private int _crtBatchIndex;

	private AnalyticsReportingApi _dbApi;

	public RecsItemData Current => _crtBatch.Items[_crtBatchIndex];

	object IEnumerator.Current => ((IEnumerator<RecsItemData>)this).Current;

	internal RecsItemDataEnumerator(AnalyticsReportingApi dbApi)
	{
		_dbApi = dbApi;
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
		_crtBatch = _dbApi.GetRecsBatchData(1000, (_crtBatch == null) ? GetInitialToken() : _crtBatch.Token);
		_crtBatchIndex = 0;
		return _crtBatchIndex < _crtBatch.Items.Count;
	}

	private ContinuationTokenItemData GetInitialToken()
	{
		return new ContinuationTokenItemData(_dbApi.PartitionOptions);
	}

	public void Reset()
	{
		_crtBatch = null;
		_crtBatchIndex = -1;
	}
}
