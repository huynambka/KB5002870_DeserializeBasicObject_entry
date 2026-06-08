using System;
using System.Collections.Specialized;
using System.Globalization;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards.Analytics;

[Serializable]
public class Axis : IXmlSerializable
{
	public enum SortType
	{
		Off,
		ByIndex,
		ByTuple
	}

	private const string xmlTagType = "Type";

	private const string xmlTagFilterEmpty = "FilterEmpty";

	private const string xmlTagMemberSets = "MemberSets";

	private const string xmlTagPropertyList = "PropertyList";

	private const string xmlTagSortMode = "SortMode";

	private const string xmlTagSortIndex = "SortIndex";

	private const string xmlTagSortTuple = "SortTuple";

	private const string xmlTagSortDescending = "SortDescending";

	private const string xmlTagSortPreservePeerGroups = "SortPreservePeerGroups";

	private QueryState.AxisType axisType;

	private bool filterEmpty;

	private StringCollection propertyList = new StringCollection();

	private SerializableDictionary memberSets = new SerializableDictionary();

	private SortType sortMode;

	private int sortIndex;

	[NonSerialized]
	private Tuple sortTuple;

	private bool sortDescending;

	private bool sortPreservePeerGroups;

	public QueryState.AxisType AxisType
	{
		get
		{
			return axisType;
		}
		set
		{
			axisType = value;
		}
	}

	public bool FilterEmpty
	{
		get
		{
			return filterEmpty;
		}
		set
		{
			filterEmpty = value;
		}
	}

	public int DimensionPropertyCount => propertyList.Count;

	public int HierarchyCount => memberSets.Count;

	public SortType SortMode => sortMode;

	public int SortIndex => sortIndex;

	public Tuple SortTuple => sortTuple;

	public bool SortDescending => sortDescending;

	public bool SortPreservePeerGroups
	{
		get
		{
			return sortPreservePeerGroups;
		}
		set
		{
			sortPreservePeerGroups = value;
		}
	}

	public Axis()
	{
	}

	public Axis(QueryState.AxisType axisEnum)
	{
		AxisType = axisEnum;
	}

	public void SetDimensionProperty(string propName)
	{
		if (string.IsNullOrEmpty(propName))
		{
			throw new ArgumentNullException("propName");
		}
		propertyList.Add(propName);
	}

	public void RemoveDimensionProperty(string propName)
	{
		if (string.IsNullOrEmpty(propName))
		{
			throw new ArgumentNullException("propName");
		}
		propertyList.Remove(propName);
	}

	public bool IsDimensionPropertySet(string propName)
	{
		if (string.IsNullOrEmpty(propName))
		{
			throw new ArgumentNullException("propName");
		}
		return propertyList.Contains(propName);
	}

	public string GetDimensionProperty(int index)
	{
		if (index < 0 || index >= DimensionPropertyCount)
		{
			throw new ArgumentOutOfRangeException("index");
		}
		return propertyList[index];
	}

	public void ClearDimensionProperties()
	{
		propertyList.Clear();
	}

	public void Hierarchies(string[] hierarchies, int startIndex)
	{
		if (hierarchies == null)
		{
			throw new ArgumentNullException("hierarchies");
		}
		if (startIndex < 0 || startIndex > hierarchies.Length)
		{
			throw new ArgumentOutOfRangeException("startIndex");
		}
		memberSets.CopyTo(hierarchies, startIndex);
	}

	public string GetHierarchy(int index)
	{
		if (index < 0 || index >= memberSets.Count)
		{
			throw new ArgumentOutOfRangeException("index");
		}
		string[] array = new string[memberSets.Count];
		memberSets.CopyTo(array, 0);
		return array[index];
	}

	public int GetCrossJoinIndex(string hierarchyName)
	{
		if (string.IsNullOrEmpty(hierarchyName))
		{
			throw new ArgumentNullException("hierarchyName");
		}
		return IndexOfHierarchy(hierarchyName);
	}

	public MemberSet RemoveHierarchy(string hierarchyName)
	{
		if (string.IsNullOrEmpty(hierarchyName))
		{
			throw new ArgumentNullException("hierarchyName");
		}
		MemberSet result = (MemberSet)memberSets[hierarchyName];
		memberSets.Remove(hierarchyName);
		return result;
	}

	public void AddMemberSet(MemberSet set)
	{
		InsertMemberSet(set, -1);
	}

	public void InsertMemberSet(MemberSet set, int index)
	{
		if (set == null)
		{
			throw new ArgumentNullException("set");
		}
		if (string.IsNullOrEmpty(set.HierarchyName))
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Helper.GetString("QueryState_NullHierarchy", Helper.GetCurrentUICulture())));
		}
		if (index < 0 || index >= HierarchyCount)
		{
			index = HierarchyCount;
		}
		if (!memberSets.Contains(set.HierarchyName))
		{
			memberSets.Insert(index, set.HierarchyName, set);
		}
		else
		{
			memberSets[set.HierarchyName] = set;
		}
	}

	public MemberSet GetMemberSet(string hierarchyName)
	{
		if (string.IsNullOrEmpty(hierarchyName))
		{
			throw new ArgumentNullException("hierarchyName");
		}
		return memberSets[hierarchyName] as MemberSet;
	}

	public void Sort(int index, bool descending, bool preservePeerGroups)
	{
		if (index < 0)
		{
			throw new ArgumentOutOfRangeException("index");
		}
		sortMode = SortType.ByIndex;
		sortIndex = index;
		sortDescending = descending;
		sortPreservePeerGroups = preservePeerGroups;
	}

	public void Sort(Tuple tuple, bool descending, bool preservePeerGroups)
	{
		if (tuple == null)
		{
			throw new ArgumentNullException("tuple");
		}
		sortMode = SortType.ByTuple;
		sortTuple = tuple;
		sortDescending = descending;
		sortPreservePeerGroups = preservePeerGroups;
	}

	public void SortOff()
	{
		sortMode = SortType.Off;
	}

	protected virtual void CopyFrom(Axis element)
	{
		AxisType = element.AxisType;
		FilterEmpty = element.FilterEmpty;
		StringEnumerator enumerator = element.propertyList.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				string current = enumerator.Current;
				propertyList.Add(current);
			}
		}
		finally
		{
			if (enumerator is IDisposable disposable)
			{
				disposable.Dispose();
			}
		}
		foreach (object key in element.memberSets.Keys)
		{
			MemberSet memberSet = (MemberSet)element.memberSets[key];
			memberSets.Add(key, memberSet?.Clone());
		}
		sortMode = element.SortMode;
		sortIndex = element.SortIndex;
		sortTuple = ((element.SortTuple != null) ? ((Tuple)element.SortTuple.Clone()) : null);
		sortDescending = element.SortDescending;
		SortPreservePeerGroups = element.SortPreservePeerGroups;
	}

	public virtual object Clone()
	{
		Axis axis = new Axis();
		axis.CopyFrom(this);
		return axis;
	}

	private int IndexOfHierarchy(string hierarchyName)
	{
		string[] array = new string[memberSets.Count];
		memberSets.CopyTo(array, 0);
		if (memberSets.Contains(hierarchyName))
		{
			for (int i = 0; i < memberSets.Count; i++)
			{
				if (array[i] == hierarchyName)
				{
					return i;
				}
			}
		}
		return -1;
	}

	public XmlSchema GetSchema()
	{
		return null;
	}

	public void ReadXml(XmlReader reader)
	{
		if (reader == null)
		{
			throw new ArgumentNullException("reader");
		}
		bool isEmptyElement = reader.IsEmptyElement;
		reader.Read();
		if (isEmptyElement)
		{
			return;
		}
		while (reader.NodeType != XmlNodeType.EndElement)
		{
			switch (reader.Name)
			{
			case "Type":
				reader.ReadStartElement(reader.Name);
				reader.ReadStartElement("AxisType");
				AxisType = (QueryState.AxisType)Enum.Parse(typeof(QueryState.AxisType), reader.ReadContentAsString());
				reader.ReadEndElement();
				reader.ReadEndElement();
				break;
			case "FilterEmpty":
				reader.ReadStartElement(reader.Name);
				reader.ReadStartElement("boolean");
				FilterEmpty = reader.ReadContentAsBoolean();
				reader.ReadEndElement();
				reader.ReadEndElement();
				break;
			case "MemberSets":
			{
				reader.ReadStartElement(reader.Name);
				XmlSerializer xmlSerializer = new XmlSerializer(typeof(SerializableDictionary));
				memberSets = (SerializableDictionary)xmlSerializer.Deserialize(reader);
				reader.ReadEndElement();
				break;
			}
			case "PropertyList":
			{
				reader.ReadStartElement(reader.Name);
				XmlSerializer xmlSerializer = new XmlSerializer(typeof(StringCollection));
				propertyList = (StringCollection)xmlSerializer.Deserialize(reader);
				reader.ReadEndElement();
				break;
			}
			case "SortMode":
				reader.ReadStartElement(reader.Name);
				reader.ReadStartElement("SortType");
				sortMode = (SortType)Enum.Parse(typeof(SortType), reader.ReadContentAsString());
				reader.ReadEndElement();
				reader.ReadEndElement();
				break;
			case "SortIndex":
				reader.ReadStartElement(reader.Name);
				reader.ReadStartElement("int");
				sortIndex = reader.ReadContentAsInt();
				reader.ReadEndElement();
				reader.ReadEndElement();
				break;
			case "SortTuple":
				reader.ReadStartElement(reader.Name);
				if (reader.IsEmptyElement && reader.GetAttribute("xsi:nil").Equals("true", StringComparison.OrdinalIgnoreCase))
				{
					reader.Read();
				}
				else
				{
					XmlSerializer xmlSerializer = new XmlSerializer(typeof(Tuple));
					sortTuple = (Tuple)xmlSerializer.Deserialize(reader);
				}
				reader.ReadEndElement();
				break;
			case "SortDescending":
				reader.ReadStartElement(reader.Name);
				reader.ReadStartElement("boolean");
				sortDescending = reader.ReadContentAsBoolean();
				reader.ReadEndElement();
				reader.ReadEndElement();
				break;
			case "SortPreservePeerGroups":
				reader.ReadStartElement(reader.Name);
				reader.ReadStartElement("boolean");
				sortPreservePeerGroups = reader.ReadContentAsBoolean();
				reader.ReadEndElement();
				reader.ReadEndElement();
				break;
			default:
				reader.Skip();
				break;
			}
		}
		reader.ReadEndElement();
	}

	public void WriteXml(XmlWriter writer)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		writer.WriteStartElement("Type");
		XmlSerializer xmlSerializer = new XmlSerializer(typeof(QueryState.AxisType));
		xmlSerializer.Serialize(writer, AxisType);
		writer.WriteEndElement();
		writer.WriteStartElement("FilterEmpty");
		xmlSerializer = new XmlSerializer(typeof(bool));
		xmlSerializer.Serialize(writer, FilterEmpty);
		writer.WriteEndElement();
		writer.WriteStartElement("MemberSets");
		xmlSerializer = new XmlSerializer(typeof(SerializableDictionary));
		xmlSerializer.Serialize(writer, memberSets);
		writer.WriteEndElement();
		writer.WriteStartElement("PropertyList");
		xmlSerializer = new XmlSerializer(typeof(StringCollection));
		xmlSerializer.Serialize(writer, propertyList);
		writer.WriteEndElement();
		writer.WriteStartElement("SortMode");
		xmlSerializer = new XmlSerializer(typeof(SortType));
		xmlSerializer.Serialize(writer, SortMode);
		writer.WriteEndElement();
		writer.WriteStartElement("SortIndex");
		xmlSerializer = new XmlSerializer(typeof(int));
		xmlSerializer.Serialize(writer, SortIndex);
		writer.WriteEndElement();
		writer.WriteStartElement("SortTuple");
		xmlSerializer = new XmlSerializer(typeof(Tuple));
		xmlSerializer.Serialize(writer, SortTuple);
		writer.WriteEndElement();
		writer.WriteStartElement("SortDescending");
		xmlSerializer = new XmlSerializer(typeof(bool));
		xmlSerializer.Serialize(writer, SortDescending);
		writer.WriteEndElement();
		writer.WriteStartElement("SortPreservePeerGroups");
		xmlSerializer = new XmlSerializer(typeof(bool));
		xmlSerializer.Serialize(writer, SortPreservePeerGroups);
		writer.WriteEndElement();
	}
}
