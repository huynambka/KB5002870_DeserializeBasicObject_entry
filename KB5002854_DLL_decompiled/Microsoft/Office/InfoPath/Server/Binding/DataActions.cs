using System.Collections.Generic;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.Binding;

internal class DataActions
{
	private List<DataAction>[] _dataActions;

	internal DataActions()
	{
		_dataActions = new List<DataAction>[7];
		for (int i = 0; i < _dataActions.Length; i++)
		{
			_dataActions[i] = new List<DataAction>();
		}
	}

	internal void Add(DataActionType type, DataAction dataAction)
	{
		_dataActions[(int)type].Add(dataAction);
	}

	internal void WriteActions(ScriptWriter writer)
	{
		int num = 0;
		List<DataAction>[] dataActions = _dataActions;
		foreach (List<DataAction> list in dataActions)
		{
			writer.WriteStartArray();
			foreach (DataAction item in list)
			{
				item.WriteToScript(writer);
			}
			writer.WriteEndArray();
			num++;
		}
	}
}
