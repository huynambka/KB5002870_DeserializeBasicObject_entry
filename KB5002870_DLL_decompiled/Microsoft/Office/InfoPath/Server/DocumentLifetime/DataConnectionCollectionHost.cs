using System;
using System.Collections;
using System.Collections.Generic;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal sealed class DataConnectionCollectionHost : DataConnectionCollection
{
	private DataAdapters _dataAdapters;

	private Dictionary<DataAdapter, DataConnection> _existingWrappers;

	private int _indexOfHttpSubmit;

	private string _nameOfHttpSubmit;

	public override int Count
	{
		get
		{
			if (_indexOfHttpSubmit == -1)
			{
				return _dataAdapters.Count;
			}
			return _dataAdapters.Count - 1;
		}
	}

	public override DataConnection this[int index]
	{
		get
		{
			DataConnection dataAdapterWrapper = null;
			Document mainDocument = ((XmlFormHost)(object)Document.XmlForm).MainDocument;
			OMSecurityContext.ExecuteOMCall(mainDocument.Solution, SecurityLevel.Domain, delegate
			{
				dataAdapterWrapper = WrapAdapter(_dataAdapters[(_indexOfHttpSubmit != -1 && index >= _indexOfHttpSubmit) ? (index + 1) : index]);
			});
			return dataAdapterWrapper;
		}
	}

	public override DataConnection this[string name]
	{
		get
		{
			DataConnection dataAdapterWrapper = null;
			Document mainDocument = ((XmlFormHost)(object)Document.XmlForm).MainDocument;
			OMSecurityContext.ExecuteOMCall(mainDocument.Solution, SecurityLevel.Domain, delegate
			{
				if (_nameOfHttpSubmit != null && _nameOfHttpSubmit == name)
				{
					throw new KeyNotFoundException();
				}
				dataAdapterWrapper = WrapAdapter(_dataAdapters[name]);
			});
			return dataAdapterWrapper;
		}
	}

	internal DataConnectionCollectionHost(DataAdapters dataAdapters)
	{
		_dataAdapters = dataAdapters;
		_existingWrappers = new Dictionary<DataAdapter, DataConnection>();
		_indexOfHttpSubmit = -1;
		for (int i = 0; i < _dataAdapters.Count; i++)
		{
			if (_dataAdapters[i] is DataAdapterHttpSubmit)
			{
				_indexOfHttpSubmit = i;
				_nameOfHttpSubmit = (string.IsNullOrEmpty(_dataAdapters[i].Name) ? string.Empty : _dataAdapters[i].Name);
				break;
			}
		}
	}

	internal DataConnection WrapAdapter(DataAdapter dataAdapter)
	{
		if (_existingWrappers.TryGetValue(dataAdapter, out var value))
		{
			return value;
		}
		if (dataAdapter.GetType().Equals(typeof(DataAdapterWebServiceQuery)) || dataAdapter.GetType().Equals(typeof(DataAdapterWebServiceSubmit)))
		{
			value = (DataConnection)(object)new WebServiceConnectionHost(dataAdapter);
		}
		else if (dataAdapter.GetType().Equals(typeof(DataAdapterEmail)))
		{
			value = (DataConnection)(object)new EmailSubmitConnectionHost(dataAdapter);
		}
		else if (dataAdapter.GetType().Equals(typeof(DataAdapterDatabaseQuery)))
		{
			value = (DataConnection)(object)new AdoQueryConnectionHost(dataAdapter);
		}
		else if (dataAdapter.GetType().Equals(typeof(DataAdapterXmlFile)))
		{
			value = (DataConnection)(object)new FileQueryConnectionHost(dataAdapter);
		}
		else if (dataAdapter.GetType().Equals(typeof(DataAdapterSharepointListQuery)))
		{
			value = (DataConnection)(object)new SharepointListQueryConnectionHost(dataAdapter);
		}
		else if (dataAdapter.GetType().Equals(typeof(DataAdapterSharePointDav)))
		{
			value = (DataConnection)(object)new FileSubmitConnectionHost(dataAdapter);
		}
		else if (dataAdapter.GetType().Equals(typeof(AdapterSubmitToHost)))
		{
			value = (DataConnection)(object)new SubmitToHostConnectionHost((AdapterSubmitToHost)dataAdapter);
		}
		else if (dataAdapter.GetType().Name.Equals("DataAdapterListDataProvider", StringComparison.OrdinalIgnoreCase))
		{
			value = (DataConnection)(object)new DataAdapterListDataProviderHost(dataAdapter);
		}
		else if (dataAdapter.GetType().Name.Equals("DataAdapterListDataProviderSubmit", StringComparison.OrdinalIgnoreCase))
		{
			value = (DataConnection)(object)new DataAdapterListDataProviderSubmitHost(dataAdapter);
		}
		else if (dataAdapter.GetType().Equals(typeof(DataAdapterBdcQuery)))
		{
			value = (DataConnection)(object)new DataAdapterBdcQueryHost(dataAdapter);
		}
		else
		{
			if (!dataAdapter.GetType().Equals(typeof(DataAdapterBdcSubmit)))
			{
				throw new InvalidCastException();
			}
			value = (DataConnection)(object)new DataAdapterBdcSubmitHost(dataAdapter);
		}
		_existingWrappers.Add(dataAdapter, value);
		return value;
	}

	public override IEnumerator GetEnumerator()
	{
		List<DataConnection> list = new List<DataConnection>(_dataAdapters.Count);
		for (int i = 0; i < _dataAdapters.Count; i++)
		{
			DataAdapter dataAdapter = _dataAdapters[i];
			if (!(dataAdapter is DataAdapterHttpSubmit))
			{
				list.Add(WrapAdapter(dataAdapter));
			}
		}
		return list.ToArray().GetEnumerator();
	}
}
