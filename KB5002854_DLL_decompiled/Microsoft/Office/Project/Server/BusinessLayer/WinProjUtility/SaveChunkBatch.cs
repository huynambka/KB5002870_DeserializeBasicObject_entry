using System;
using System.Collections.Generic;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility;

[Serializable]
internal class SaveChunkBatch
{
	private List<DBChangeBatch> _data = new List<DBChangeBatch>();

	private List<byte[]> _customFieldContainerData;

	private short _dataFormatVersion;

	private string _winprojBuildNumber;

	internal List<byte[]> CustomFieldContainers => _customFieldContainerData;

	internal short DataFormatVersion => _dataFormatVersion;

	internal string WinprojBuildNumber => _winprojBuildNumber;

	private DBChangeBatch LastItem()
	{
		if (_data.Count == 0)
		{
			_data.Add(new DBChangeBatch());
		}
		return _data[_data.Count - 1];
	}

	public void AddRow(Row row, bool transactional = false)
	{
		LastItem().AddRow(row, transactional);
	}

	public void AddItem(SProcCommand item, bool transactional = false)
	{
		LastItem().AddItem(item, transactional);
	}

	public void StartNewBatch()
	{
		if (_data.Count <= 0 || LastItem().Count != 0)
		{
			_data.Add(new DBChangeBatch());
		}
	}

	public void AddCustomFieldContainerData(byte[] data, short dataFormatVersion, string winprojBuildNumber)
	{
		if (_customFieldContainerData == null)
		{
			_customFieldContainerData = new List<byte[]>();
		}
		_customFieldContainerData.Add(data);
		_dataFormatVersion = dataFormatVersion;
		_winprojBuildNumber = winprojBuildNumber;
	}

	public void RunBatch(WinProjTraceContext wpTraceContext, DataStoreEnum store, Guid projGuid)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected O, but got Unknown
		ChunkSerializer chunkSerializer = new ChunkSerializer(wpTraceContext, store, projGuid);
		SPMonitoredScope val = new SPMonitoredScope("running savedChunk batch");
		try
		{
			foreach (DBChangeBatch datum in _data)
			{
				datum.RunBatch(chunkSerializer);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		SPMonitoredScope val2 = new SPMonitoredScope("flushing TVP changes");
		try
		{
			chunkSerializer.FlushTVPChanges();
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
	}
}
