using System;
using System.Collections.Generic;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

namespace Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility;

[Serializable]
internal class DBChangeBatch
{
	private bool _transactional;

	private List<object> _data = new List<object>();

	internal int Count => _data.Count;

	public void AddRow(Row row, bool transactional)
	{
		_transactional = _transactional || transactional;
		_data.Add(row);
	}

	public void AddItem(SProcCommand item, bool transactional)
	{
		_transactional = _transactional || transactional;
		_data.Add(item);
	}

	public void RunBatch(ChunkSerializer serializer)
	{
		foreach (object datum in _data)
		{
			if (datum is Row)
			{
				serializer.ProcessRow((Row)datum);
				continue;
			}
			if (datum is SProcCommand)
			{
				serializer.ProcessSPCommand((SProcCommand)datum, _transactional);
				continue;
			}
			throw new ArgumentException("unknown type in batch : " + datum.GetType());
		}
		serializer.FlushDBChangesBatch();
		_data.Clear();
	}
}
