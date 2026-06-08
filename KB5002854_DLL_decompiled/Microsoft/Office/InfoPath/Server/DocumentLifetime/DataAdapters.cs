using System;
using System.Collections;
using System.Collections.Generic;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal sealed class DataAdapters : IBinarySerializable
{
	private const int SerializationVersion = 1;

	private Dictionary<string, DataAdapter> _items;

	private Document _document;

	internal Dictionary<string, DataAdapter> InstantiatedItems => _items;

	internal int Count => _document.Solution.DataAdapters.Count;

	internal DataAdapter this[string name]
	{
		get
		{
			EnsureDataAdapter(name);
			return _items[name];
		}
	}

	internal DataAdapter this[int i] => this[_document.Solution.DataAdapters[i].Name];

	internal DataAdapters(Document document)
	{
		_items = new Dictionary<string, DataAdapter>(StringComparer.Ordinal);
		_document = document;
	}

	internal DataAdapters(EnhancedBinaryReader reader)
	{
		_items = new Dictionary<string, DataAdapter>(StringComparer.Ordinal);
		if (reader.VersionTable[VersionTableEntryId.DataAdapters] != 1)
		{
			reader.VersionTable.FailDueToUnexpectedVersion(VersionTableEntryId.DataAdapters);
		}
		int num = reader.ReadInt32();
		for (int i = 0; i < num; i++)
		{
			DataAdapter dataAdapter = null;
			dataAdapter = (DataAdapter.AdapterType)reader.ReadByte() switch
			{
				DataAdapter.AdapterType.WebServiceQuery => new DataAdapterWebServiceQuery(reader), 
				DataAdapter.AdapterType.WebServiceSubmit => new DataAdapterWebServiceSubmit(reader), 
				DataAdapter.AdapterType.Email => new DataAdapterEmail(reader), 
				DataAdapter.AdapterType.XmlFile => new DataAdapterXmlFile(reader), 
				DataAdapter.AdapterType.SharePointDAVSubmit => new DataAdapterSharePointDav(reader), 
				DataAdapter.AdapterType.HttpSubmit => new DataAdapterHttpSubmit(reader), 
				DataAdapter.AdapterType.SubmitToHost => new AdapterSubmitToHost(reader), 
				DataAdapter.AdapterType.SharepointListQuery => new DataAdapterSharepointListQuery(reader), 
				DataAdapter.AdapterType.DatabaseQuery => new DataAdapterDatabaseQuery(reader), 
				DataAdapter.AdapterType.ListProvider => CreateDataAdapterListDataProvider(reader), 
				DataAdapter.AdapterType.ListProviderSubmit => CreateDataAdapterListDataProviderSubmit(reader), 
				DataAdapter.AdapterType.BdcSubmit => new DataAdapterBdcSubmit(reader), 
				DataAdapter.AdapterType.BdcQuery => new DataAdapterBdcQuery(reader), 
				_ => throw new InvalidOperationException(), 
			};
			_items.Add(dataAdapter.Name, dataAdapter);
		}
	}

	void IBinarySerializable.Serialize(EnhancedBinaryWriter writer)
	{
		writer.VersionTable[VersionTableEntryId.DataAdapters] = 1;
		int num = 0;
		foreach (DataAdapter value in _items.Values)
		{
			if (value.NeedsSerialization())
			{
				num++;
			}
		}
		writer.Write(num);
		foreach (DataAdapter value2 in _items.Values)
		{
			if (value2.NeedsSerialization())
			{
				writer.Write((byte)value2.Type);
				writer.Write((IBinarySerializable)value2);
			}
		}
	}

	internal void FinishDeserialization(Document document)
	{
		_document = document;
		foreach (KeyValuePair<string, DataAdapter> item in _items)
		{
			item.Value.FinishDeserialization(document);
		}
	}

	internal void EnsureDataAdapter(string name)
	{
		if (_items.ContainsKey(name))
		{
			return;
		}
		Microsoft.Office.InfoPath.Server.SolutionLifetime.DataAdapter dataAdapter = _document.Solution.DataAdapters[name];
		if (dataAdapter != null)
		{
			DataAdapter dataAdapter2 = dataAdapter.CreateSessionAdapter(_document);
			if (!_items.ContainsKey(dataAdapter2.Name))
			{
				_items.Add(dataAdapter2.Name, dataAdapter2);
			}
		}
	}

	public IEnumerator GetEnumerator()
	{
		DataAdapter[] array = new DataAdapter[_document.Solution.DataAdapters.Count];
		for (int i = 0; i < array.Length; i++)
		{
			string name = _document.Solution.DataAdapters[i].Name;
			EnsureDataAdapter(name);
			array[i] = this[name];
		}
		return array.GetEnumerator();
	}

	internal bool Contains(DataAdapter value)
	{
		EnsureDataAdapter(value.Name);
		return _items.ContainsValue(value);
	}

	internal bool ContainsKey(string name)
	{
		return _document.Solution.DataAdapters.ContainsKey(name);
	}

	private static DataAdapter CreateDataAdapterListDataProvider(EnhancedBinaryReader reader)
	{
		return new DataAdapterListDataProvider(reader);
	}

	private static DataAdapter CreateDataAdapterListDataProviderSubmit(EnhancedBinaryReader reader)
	{
		return new DataAdapterListDataProviderSubmit(reader);
	}
}
