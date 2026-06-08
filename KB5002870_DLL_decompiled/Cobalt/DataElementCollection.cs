using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Cobalt.Serialization;
using Cobalt.SerializationElements.DataElementCollection;
using Cobalt.SerializationElements.DataElementElements;

namespace Cobalt;

[Serializable]
public class DataElementCollection : ICollection<DataElement>, IEnumerable<DataElement>, IEnumerable, ICobaltSerializable, ICloneable
{
	public delegate void DataElementsAdded(IEnumerable<DataElement> dataElements);

	public const uint AllGroupsId = uint.MaxValue;

	public static readonly DataElementCollection Empty = new DataElementCollection(isReadOnly: true);

	private readonly Dictionary<DataElementId, DataElement> _dataElements;

	private readonly bool _isReadOnly;

	private Dictionary<DataElement, List<uint>> _dataElementGroupIds;

	private bool _trackingGroupIds;

	public DataElement this[DataElementId dataElementId]
	{
		get
		{
			if (TryGetDataElement(dataElementId, out var dataElement))
			{
				return dataElement;
			}
			Log.WriteTag(36828322u, ComponentId.CellStorage, Log.Level.Error, "Data element {0} not found", dataElementId.Value.AsExtendedGuid);
			throw new ErrorExceptionTag(23659921u, ErrorValue.ReferencedDataElementNotFound);
		}
	}

	public ulong TotalObjectDataSize => TheCollection.Aggregate(0uL, (ulong x, DataElement y) => checked(x + y.TotalObjectDataSize));

	public bool TrackingGroupIds
	{
		get
		{
			return _trackingGroupIds;
		}
		set
		{
			_trackingGroupIds = value;
			if (_trackingGroupIds && _dataElementGroupIds == null)
			{
				_dataElementGroupIds = new Dictionary<DataElement, List<uint>>();
			}
		}
	}

	public DataElementsAdded OnDataElementsAdded { get; set; }

	public uint CurrentGroupId { get; set; }

	public int Count => TheCollection.Count;

	public bool IsReadOnly => _isReadOnly;

	private ICollection<DataElement> TheCollection => _dataElements.Values;

	public DataElementCollection(bool isReadOnly = false)
	{
		_isReadOnly = isReadOnly;
		_dataElements = new Dictionary<DataElementId, DataElement>();
		CurrentGroupId = uint.MaxValue;
		_trackingGroupIds = false;
	}

	public DataElementCollection(IEnumerable<DataElement> dataElements)
		: this()
	{
		AddDataElements(dataElements);
	}

	public DataElementCollection(params DataElement[] dataElements)
		: this()
	{
		AddDataElements(dataElements);
	}

	public bool Contains(DataElementId dataElementId)
	{
		return _dataElements.ContainsKey(dataElementId);
	}

	public virtual bool TryGetDataElement(DataElementId dataElementId, out DataElement dataElement)
	{
		if (dataElementId == DataElementId.Nil)
		{
			dataElement = null;
			return true;
		}
		return _dataElements.TryGetValue(dataElementId, out dataElement);
	}

	public virtual bool TryGetDataElement(DataElementGraphNodeId dataElementGraphNodeId, out DataElement dataElement)
	{
		if (!dataElementGraphNodeId.IsDataElementId)
		{
			dataElement = null;
			return false;
		}
		return _dataElements.TryGetValue(dataElementGraphNodeId.AsDataElementId, out dataElement);
	}

	public bool TryGetDataElement<TDataElement>(DataElementId dataElementId, out TDataElement dataElement, bool falseIfWrongType = false) where TDataElement : DataElement
	{
		if (!TryGetDataElement(dataElementId, out var dataElement2))
		{
			dataElement = null;
			return false;
		}
		if (dataElement2 == null)
		{
			dataElement = null;
			return true;
		}
		if (!(dataElement2 is TDataElement))
		{
			dataElement = null;
			if (falseIfWrongType)
			{
				return false;
			}
			Log.WriteTag(36828320u, ComponentId.CellStorage, Log.Level.Error, "Data element {0} not found", dataElementId.Value.AsExtendedGuid);
			throw new ErrorExceptionTag(23659919u, ErrorValue.ReferencedDataElementNotFound);
		}
		dataElement = (TDataElement)dataElement2;
		return true;
	}

	public bool TryGetDataElement<TDataElement>(DataElementGraphNodeId id, out TDataElement dataElement, bool falseIfWrongType = false) where TDataElement : DataElement
	{
		return TryGetDataElement<TDataElement>(id.AsDataElementId, out dataElement, falseIfWrongType);
	}

	public TDataElement GetDataElement<TDataElement>(DataElementId dataElementId, bool nullIfNotFound = false, bool nullIfWrongType = false) where TDataElement : DataElement
	{
		if (!TryGetDataElement<TDataElement>(dataElementId, out var dataElement, nullIfWrongType))
		{
			if (nullIfNotFound || nullIfWrongType)
			{
				return null;
			}
			Log.WriteTag(36828321u, ComponentId.CellStorage, Log.Level.Error, "Data element {0} not found", dataElementId.Value.AsExtendedGuid);
			throw new ErrorExceptionTag(23659920u, ErrorValue.ReferencedDataElementNotFound);
		}
		return dataElement;
	}

	public TDataElement GetDataElement<TDataElement>(DataElementGraphNodeId id, bool nullIfNotFound = false, bool nullIfWrongType = false) where TDataElement : DataElement
	{
		return GetDataElement<TDataElement>(id.AsDataElementId, nullIfNotFound, nullIfWrongType);
	}

	public void AddDataElement(DataElement dataElement, bool callDelegates = true)
	{
		if (IsReadOnly)
		{
			throw new InvalidOperationException("Readonly DataElementCollection");
		}
		if (dataElement == null)
		{
			return;
		}
		if (_trackingGroupIds)
		{
			if (!_dataElementGroupIds.ContainsKey(dataElement))
			{
				_dataElementGroupIds.Add(dataElement, new List<uint>());
			}
			if (!_dataElementGroupIds[dataElement].Contains(CurrentGroupId))
			{
				_dataElementGroupIds[dataElement].Add(CurrentGroupId);
			}
		}
		if (OnTryGetDataElementForAdd(dataElement.Id, out var dataElement2))
		{
			bool flag = false;
			if (dataElement is ObjectGroup objectGroup)
			{
				if (!(dataElement2 is ObjectGroup objectGroup2))
				{
					Log.WriteTag(23659922u, ComponentId.CellStorage, Log.Level.Error, "DataElementImmutabilityViolation: DE of type {0}, conflicts with DE of type {1}", dataElement.Type, dataElement2.Type);
					throw new ErrorExceptionTag(23659923u, ErrorValue.DataElementImmutabilityViolation);
				}
				flag = objectGroup2.IsIncomplete && !objectGroup.IsIncomplete;
			}
			if (!flag)
			{
				return;
			}
		}
		_dataElements[dataElement.Id] = dataElement;
		OnAfterAddDataElement(dataElement);
		if (callDelegates && OnDataElementsAdded != null)
		{
			OnDataElementsAdded(new DataElement[1] { dataElement });
		}
	}

	public void AddDataElements(IEnumerable<DataElement> dataElements)
	{
		if (dataElements == null)
		{
			return;
		}
		bool flag = false;
		foreach (DataElement dataElement in dataElements)
		{
			flag = true;
			AddDataElement(dataElement, callDelegates: false);
		}
		if (OnDataElementsAdded != null && flag)
		{
			OnDataElementsAdded(dataElements);
		}
	}

	public void AddDataElements(params DataElement[] dataElements)
	{
		foreach (DataElement dataElement in dataElements)
		{
			AddDataElement(dataElement);
		}
	}

	public void ReplaceDataElement(DataElement dataElement)
	{
		if (!_dataElements.TryGetValue(dataElement.Id, out var value))
		{
			throw new InvalidOperationException("The specified data element must already exist in the collection");
		}
		if (value.SerialNumber != dataElement.SerialNumber)
		{
			throw new InvalidOperationException("The specified data element must have the same serial number");
		}
		_dataElements[dataElement.Id] = dataElement;
	}

	public void ReplaceDataElements(IEnumerable<DataElement> dataElements)
	{
		foreach (DataElement dataElement in dataElements)
		{
			ReplaceDataElement(dataElement);
		}
	}

	public bool DataElementIsTaggedWithGroupId(DataElement dataElement, uint groupId)
	{
		if (!_trackingGroupIds)
		{
			return true;
		}
		if (!_dataElementGroupIds.TryGetValue(dataElement, out var value))
		{
			throw new ArgumentException("DataElement does not exist in this data element collection");
		}
		if (!value.Contains(groupId))
		{
			return value.Contains(uint.MaxValue);
		}
		return true;
	}

	public void Add(DataElement dataElement)
	{
		AddDataElement(dataElement);
	}

	public void Clear()
	{
		throw new NotSupportedException();
	}

	public bool Contains(DataElement dataElement)
	{
		return Contains(dataElement.Id);
	}

	public void CopyTo(DataElement[] array, int arrayIndex)
	{
		if (array == null)
		{
			throw new ArgumentNullException();
		}
		if (arrayIndex < 0)
		{
			throw new ArgumentOutOfRangeException();
		}
		if (array.Rank != 1)
		{
			throw new ArgumentException();
		}
		if (arrayIndex >= array.Length)
		{
			throw new ArgumentException();
		}
		checked
		{
			if (TheCollection.Count + arrayIndex > array.Length)
			{
				throw new ArgumentException();
			}
			int num = arrayIndex;
			using IEnumerator<DataElement> enumerator = GetEnumerator();
			while (enumerator.MoveNext())
			{
				DataElement current = enumerator.Current;
				array[num] = current;
				num++;
			}
		}
	}

	public bool Remove(DataElement item)
	{
		throw new NotSupportedException();
	}

	public IEnumerator<DataElement> GetEnumerator()
	{
		return TheCollection.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return TheCollection.GetEnumerator();
	}

	public static DataElementCollection Deserialize(SerializationReader reader)
	{
		DataElementCollection dataElementCollection = new DataElementCollection();
		DataElementCollectionElement dataElementCollectionElement = DataElementCollectionElement.Deserialize(reader);
		foreach (SerializationElement child in dataElementCollectionElement.Children)
		{
			if (!(child is DataElementsElement))
			{
				continue;
			}
			foreach (SerializationElement child2 in child.Children)
			{
				if (child2 is DataElementSerializationElement)
				{
					dataElementCollection.Add(DataElement.DeserializeDataElement((DataElementSerializationElement)child2, excludedStateOk: true));
				}
			}
		}
		return dataElementCollection;
	}

	public void Serialize(SerializationWriter writer, int idOfRootElement, int scope = 0)
	{
		DataElementCollectionElement element = new DataElementCollectionElement();
		writer.WriteStart(element, idOfRootElement);
		DataElementsElement element2 = new DataElementsElement();
		writer.WriteStart(element2, 1);
		using (IEnumerator<DataElement> enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				DataElement current = enumerator.Current;
				current.Serialize(writer, enableLocalIdCompression: true);
			}
		}
		writer.WriteEnd(element2);
		writer.WriteEnd(element);
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	public object Clone()
	{
		DataElementCollection dataElementCollection = new DataElementCollection(_isReadOnly);
		dataElementCollection._trackingGroupIds = _trackingGroupIds;
		DataElementCollection dataElementCollection2 = dataElementCollection;
		if (_dataElementGroupIds != null)
		{
			dataElementCollection2._dataElementGroupIds = new Dictionary<DataElement, List<uint>>(_dataElementGroupIds);
		}
		dataElementCollection2.AddDataElements(this);
		return dataElementCollection2;
	}

	public override bool Equals(object right)
	{
		if (right == null)
		{
			return false;
		}
		if (object.ReferenceEquals(this, right))
		{
			return true;
		}
		if (!(right is DataElementCollection))
		{
			return false;
		}
		DataElementCollection dataElementCollection = right as DataElementCollection;
		foreach (DataElement item in TheCollection)
		{
			if (!dataElementCollection.Contains(item))
			{
				return false;
			}
		}
		foreach (DataElement item2 in dataElementCollection)
		{
			if (!Contains(item2))
			{
				return false;
			}
		}
		return true;
	}

	protected virtual bool OnTryGetDataElementForAdd(DataElementId dataElementId, out DataElement dataElement)
	{
		return TryGetDataElement(dataElementId, out dataElement);
	}

	protected virtual void OnAfterAddDataElement(DataElement dataElement)
	{
	}

	protected void AddAssembledFragment(DataElement dataElement)
	{
		_dataElements[dataElement.Id] = dataElement;
	}

	protected void RemoveFragment(DataElementId id)
	{
		_dataElements.Remove(id);
	}
}
