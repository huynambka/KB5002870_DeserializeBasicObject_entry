using System.Collections;
using System.Collections.Generic;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal sealed class DataSourceCollectionHost : DataSourceCollection
{
	private DataObjects _dataObjects;

	private Dictionary<DataObject, DataSource> _existingWrappers;

	private DataConnectionCollectionHost _dataAdaptersWrapper;

	public override int Count => _dataObjects.Count;

	public override DataSource this[int index] => WrapObject(_dataObjects[index]);

	public override DataSource this[string name] => WrapObject(_dataObjects[name]);

	internal DataSourceCollectionHost(DataObjects dataObjects, DataConnectionCollectionHost dataAdaptersWrapper)
	{
		_dataObjects = dataObjects;
		_existingWrappers = new Dictionary<DataObject, DataSource>();
		_dataAdaptersWrapper = dataAdaptersWrapper;
	}

	internal DataSource WrapObject(DataObject dataObject)
	{
		if (!_existingWrappers.TryGetValue(dataObject, out var value))
		{
			value = (DataSource)(object)new DataSourceHost(dataObject, _dataAdaptersWrapper);
			_existingWrappers.Add(dataObject, value);
		}
		return value;
	}

	public override IEnumerator GetEnumerator()
	{
		DataSource[] array = (DataSource[])(object)new DataSource[_dataObjects.Count];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = WrapObject(_dataObjects[i]);
		}
		return array.GetEnumerator();
	}
}
