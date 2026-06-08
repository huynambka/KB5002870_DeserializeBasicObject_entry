using System.Collections.Generic;

namespace Microsoft.AnalysisServices.BackEnd;

internal sealed class MajorObjectUpdateOptimizer
{
	private MajorObjectUpdateEntryCollection updateList;

	private List<MajorObjectEntry> deleteList;

	private List<ModelObjectRenameEntry> renameList;

	public MajorObjectUpdateOptimizer()
	{
		updateList = new MajorObjectUpdateEntryCollection();
		deleteList = new List<MajorObjectEntry>();
		renameList = new List<ModelObjectRenameEntry>();
	}

	public void AddUpdateEntry(MajorObject majorObject, UpdateOptions updateOptions)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		if (majorObject == null)
		{
			return;
		}
		MajorObjectEntry majorObjectEntry = new MajorObjectEntry(majorObject);
		foreach (MajorObjectEntry delete in deleteList)
		{
			if (delete.Equals(majorObjectEntry) || delete.Contains(majorObjectEntry))
			{
				return;
			}
		}
		MajorObjectUpdateEntry item = new MajorObjectUpdateEntry(majorObjectEntry, updateOptions);
		updateList.Add(item);
	}

	public void AddDeleteEntry(MajorObject majorObject)
	{
		if (majorObject == null)
		{
			return;
		}
		MajorObjectEntry majorObjectEntry = new MajorObjectEntry(majorObject);
		if (deleteList.Contains(majorObjectEntry))
		{
			return;
		}
		bool flag = false;
		for (int num = deleteList.Count - 1; num >= 0; num--)
		{
			if (majorObjectEntry.Contains(deleteList[num]))
			{
				deleteList.RemoveAt(num);
				flag = true;
			}
		}
		if (flag)
		{
			deleteList.Add(majorObjectEntry);
		}
		else
		{
			foreach (MajorObjectEntry delete in deleteList)
			{
				if (delete.Contains(majorObjectEntry))
				{
					return;
				}
			}
			deleteList.Add(majorObjectEntry);
		}
		List<MajorObjectUpdateEntry> list = new List<MajorObjectUpdateEntry>();
		foreach (MajorObjectUpdateEntry update in updateList)
		{
			if (majorObjectEntry.Equals(update.MajorObjectEntry) || majorObjectEntry.Contains(update.MajorObjectEntry))
			{
				list.Add(update);
			}
		}
		foreach (MajorObjectUpdateEntry item in list)
		{
			updateList.Remove(item);
		}
	}

	public void AddTableRenameEntry(Dimension dimension, string newName, FixUpExpressions fixupExpressions)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		if (deleteList.Count != 0)
		{
			MajorObjectEntry majorObjectEntry = new MajorObjectEntry((MajorObject)(object)dimension);
			foreach (MajorObjectEntry delete in deleteList)
			{
				if (delete.Equals(majorObjectEntry) || delete.Contains(majorObjectEntry))
				{
					return;
				}
			}
		}
		renameList.Add(new ModelObjectRenameTableEntry(dimension, newName, fixupExpressions));
	}

	public void AddTableScriptMeasureRenameEntry(Dimension dimension, string scriptMeasureName, string newScriptMeasureName, FixUpExpressions fixupExpressions)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		renameList.Add(new ModelObjectRenameTableScriptMeasureEntry(dimension, scriptMeasureName, newScriptMeasureName, fixupExpressions));
	}

	public void AddColumnRenameEntry(DimensionAttribute dimensionAttribute, string newName, FixUpExpressions fixupExpressions)
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		if (deleteList.Count != 0)
		{
			MajorObjectEntry majorObjectEntry = new MajorObjectEntry((MajorObject)(object)dimensionAttribute.Parent);
			foreach (MajorObjectEntry delete in deleteList)
			{
				if (delete.Equals(majorObjectEntry) || delete.Contains(majorObjectEntry))
				{
					return;
				}
			}
		}
		renameList.Add(new ModelObjectRenameColumnEntry(dimensionAttribute, newName, fixupExpressions));
	}

	public void CommitUpdates()
	{
		updateList.DoUpdate();
		foreach (MajorObjectEntry delete in deleteList)
		{
			delete.DoDelete();
		}
		foreach (ModelObjectRenameEntry rename in renameList)
		{
			rename.DoRename();
		}
		ClearUpdateEntries();
	}

	public void ClearUpdateEntries()
	{
		updateList.Clear();
		deleteList.Clear();
		renameList.Clear();
	}
}
