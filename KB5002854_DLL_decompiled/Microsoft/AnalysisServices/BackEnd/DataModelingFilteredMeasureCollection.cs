using System.Collections;
using System.Collections.Generic;

namespace Microsoft.AnalysisServices.BackEnd;

public class DataModelingFilteredMeasureCollection : DataModelingFilteredCollection<DataModelingMeasure, IDataModelingMeasureCollection>, IDataModelingMeasureCollection, IDataModelingObjectCollection<DataModelingMeasure>, ICollection<DataModelingMeasure>, IEnumerable<DataModelingMeasure>, IEnumerable
{
	public DataModelingMeasure this[string name] => base.Source[name];

	public DataModelingSandbox Sandbox => base.Source.Sandbox;

	public DataModelingMeasure this[int index] => base.Filtered[index];

	public int Count => base.Filtered.Count;

	public bool IsReadOnly => base.Source.IsReadOnly;

	internal DataModelingFilteredMeasureCollection(IDataModelingMeasureCollection source)
		: base(source.Sandbox.Filter, source)
	{
	}

	protected override bool IsValid(IDataModelingCompatibilityObject obj)
	{
		DataModelingMeasure dataModelingMeasure = (DataModelingMeasure)obj;
		bool flag = base.IsValid(dataModelingMeasure);
		if (flag)
		{
			DataModelingTable obj2 = base.Source.Sandbox.Tables[dataModelingMeasure.Table];
			flag = base.IsValid(obj2);
			if (flag && dataModelingMeasure is DataModelingImplicitMeasure)
			{
				DataModelingImplicitMeasure dataModelingImplicitMeasure = (DataModelingImplicitMeasure)dataModelingMeasure;
				DataModelingColumn obj3 = dataModelingImplicitMeasure.AggregatedColumn.Resolve(base.Source.Sandbox);
				flag = base.IsValid(obj3);
			}
		}
		return flag;
	}

	public void CopyExplicitMeasures(IDataModelingMeasureCollection srcMeasures, Dictionary<string, string> tableMap, List<string> skippedMeasures)
	{
		base.Source.CopyExplicitMeasures(srcMeasures, tableMap, skippedMeasures);
	}

	public int UpdateTableName(string oldName, string newName)
	{
		return ExecuteAndReset(() => base.Source.UpdateTableName(oldName, newName));
	}

	public void DeleteMeasuresInTable(string tableName)
	{
		ExecuteAndReset(delegate
		{
			base.Source.DeleteMeasuresInTable(tableName);
		});
	}

	public object GetDefaultScript(bool createIfNotFound)
	{
		return ExecuteAndReset(() => base.Source.GetDefaultScript(createIfNotFound), takeLock: false);
	}

	public IEnumerable<string> GetAllExistingNames()
	{
		return base.Source.GetAllExistingNames();
	}

	public DataModelingImplicitMeasure GetImplicitMeasure(string tableName, string columnName, DAXAggregation aggregation)
	{
		return base.Source.GetImplicitMeasure(tableName, columnName, aggregation);
	}

	public bool Contains(string name)
	{
		return base.Source.Contains(name);
	}

	public bool TryGetObject(string name, out DataModelingMeasure dataModelingObject)
	{
		return base.Source.TryGetObject(name, out dataModelingObject);
	}

	public bool Remove(string name)
	{
		return ExecuteAndReset(() => base.Source.Remove(name));
	}

	public void SuspendUpdate()
	{
		base.Source.SuspendUpdate();
	}

	public void ResumeUpdate()
	{
		base.Source.ResumeUpdate();
	}

	public void ResumeUpdate(SandboxUpdateOptions updateOptions)
	{
		base.Source.ResumeUpdate(updateOptions);
	}

	public void UpdateNowOrLater()
	{
		base.Source.UpdateNowOrLater();
	}

	public void Add(DataModelingMeasure measure)
	{
		ExecuteAndReset(delegate
		{
			base.Source.Add(measure);
		});
	}

	public void Clear()
	{
		ExecuteAndReset(delegate
		{
			base.Source.Clear();
		});
	}

	public bool Contains(DataModelingMeasure measure)
	{
		return base.Source.Contains(measure);
	}

	public void CopyTo(DataModelingMeasure[] array, int index)
	{
		base.Filtered.CopyTo(array, index);
	}

	public bool Remove(DataModelingMeasure measure)
	{
		return ExecuteAndReset(() => base.Source.Remove(measure));
	}

	public IEnumerator<DataModelingMeasure> GetEnumerator()
	{
		return base.Filtered.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return base.Filtered.GetEnumerator();
	}
}
