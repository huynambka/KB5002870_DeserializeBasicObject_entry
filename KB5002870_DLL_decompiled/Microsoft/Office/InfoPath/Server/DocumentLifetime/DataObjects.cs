using System;
using System.Collections;
using System.Collections.Generic;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Xml;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal sealed class DataObjects : IBinarySerializable
{
	private const int SerializationVersion = 1;

	private Dictionary<string, DataObject> _items;

	private string[] _orderedNames;

	private Document _document;

	internal int Count => _items.Count;

	internal DataObject this[string name] => _items[name];

	internal DataObject this[int i] => this[_orderedNames[i]];

	internal DataObjects(Document document, InfoPathXmlDocument mainXml)
	{
		_items = new Dictionary<string, DataObject>(StringComparer.Ordinal);
		_document = document;
		mainXml.DomChangeTracking.TrackChanges = true;
		DataObject value = new DataObject(document, "", mainXml, (document.Solution.DataAdapters.MainQueryAdapter != null) ? document.Solution.DataAdapters.MainQueryAdapter.Name : "");
		_items.Add("", value);
		EnsureDataObjects();
		_orderedNames = new string[_items.Count];
		int num = 0;
		foreach (DataObject value2 in _items.Values)
		{
			_orderedNames[num] = value2.Name;
			num++;
		}
	}

	internal DataObjects(EnhancedBinaryReader reader, Solution solution)
	{
		if (reader.VersionTable[VersionTableEntryId.DataObjects] != 1)
		{
			reader.VersionTable.FailDueToUnexpectedVersion(VersionTableEntryId.DataObjects);
		}
		_items = new Dictionary<string, DataObject>(StringComparer.Ordinal);
		reader.ReadObjectMap(_items, delegate(EnhancedBinaryReader innerReader, out DataObject newObject)
		{
			newObject = new DataObject(innerReader, solution);
		});
		_orderedNames = reader.ReadStringArray();
	}

	internal void FinishDeserialization(Document document)
	{
		_document = document;
		foreach (KeyValuePair<string, DataObject> item in _items)
		{
			item.Value.FinishDeserialization(document);
		}
	}

	void IBinarySerializable.Serialize(EnhancedBinaryWriter writer)
	{
		writer.VersionTable[VersionTableEntryId.DataObjects] = 1;
		writer.WriteObjectMap(_items);
		writer.WriteArray(_orderedNames);
	}

	public IEnumerator GetEnumerator()
	{
		return _items.Values.GetEnumerator();
	}

	internal bool Contains(DataObject value)
	{
		return _items.ContainsValue(value);
	}

	internal bool ContainsKey(string name)
	{
		return _items.ContainsKey(name);
	}

	internal void EnsureDataObjects()
	{
		foreach (Microsoft.Office.InfoPath.Server.SolutionLifetime.DataObject dataObject3 in _document.Solution.DataObjects)
		{
			DataObject dataObject2 = new DataObject(_document, dataObject3.Name, null, dataObject3.DataAdapterName);
			if (dataObject2.Name.Length > 0)
			{
				_items.Add(dataObject2.Name, dataObject2);
			}
		}
	}

	internal void SetMainXml(InfoPathXmlDocument newXml)
	{
		_items[""].Xml = newXml;
	}
}
