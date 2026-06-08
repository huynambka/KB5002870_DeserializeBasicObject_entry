using System;
using System.Collections;
using System.Collections.Generic;
using System.Web.UI.WebControls.WebParts;

namespace Microsoft.SharePoint.WebPartPages;

internal class BinaryWebPartSerializerWriter : IBinaryWebPartDatabaseSerializedData
{
	private class PropertyData
	{
		internal string Name { get; set; }

		internal object Value { get; set; }

		internal string[] Links { get; set; }

		internal PropertyData(string name, object value, ArrayList links)
		{
			Name = name;
			Value = value;
			if (links != null && links.Count > 0)
			{
				Links = (string[])links.ToArray(typeof(string));
			}
		}
	}

	private const int PersonalizedSharedDictionaryKey = 0;

	private const int PersonalizedUserDictionaryKey = 1;

	private const int NonPersonalizedSharedDictionaryKey = 2;

	private const int NonPersonalizedUserDictionaryKey = 3;

	private const int IPersonalizableSharedDictionaryKey = 4;

	private const int IPersonalizableUserDictionaryKey = 5;

	private const int AttachedPropertySharedDictionaryKey = 6;

	private const int AttachedPropertyUserDictionaryKey = 7;

	private const int MaxDictionaryKey = 7;

	private SerializationMode m_serializationMode;

	private List<PropertyData>[] m_propertyDictionary;

	private SPSerializationBinderBase m_serializationBinder;

	private bool m_sharedSerializedDataCreated;

	private bool m_userSerializedDataCreated;

	private byte[] m_sharedData;

	private byte[] m_userData;

	private string[] m_links;

	internal SPSerializationBinderBase SerializationBinder => m_serializationBinder;

	internal BinaryWebPartSerializerWriter(SPSerializationBinderBase binder, SerializationMode serializationMode)
	{
		if (binder == null)
		{
			throw new ArgumentNullException("binder");
		}
		m_serializationBinder = binder;
		m_serializationMode = serializationMode;
		m_propertyDictionary = new List<PropertyData>[8];
	}

	internal void AddPersonalizedProperty(string propName, object propValue, PersonalizationScope scope, ArrayList links)
	{
		PropertyData propData = new PropertyData(propName, propValue, links);
		int dictionaryKey = ((PersonalizationScope.Shared != scope) ? 1 : 0);
		AddPropertyData(dictionaryKey, propData);
	}

	internal void AddNonPersonalizedProperty(string propName, object propValue, PersonalizationScope scope, ArrayList links)
	{
		PropertyData propData = new PropertyData(propName, propValue, links);
		int dictionaryKey = ((PersonalizationScope.Shared == scope) ? 2 : 3);
		AddPropertyData(dictionaryKey, propData);
	}

	internal void AddIPersonalizableProperty(string propName, object propValue, PersonalizationScope scope)
	{
		PropertyData propData = new PropertyData(propName, propValue, null);
		int dictionaryKey = ((PersonalizationScope.Shared == scope) ? 4 : 5);
		AddPropertyData(dictionaryKey, propData);
	}

	internal void AddAttachedProperty(string propName, object propValue, PersonalizationScope scope, ArrayList links)
	{
		PropertyData propData = new PropertyData(propName, propValue, links);
		int dictionaryKey = ((PersonalizationScope.Shared == scope) ? 6 : 7);
		AddPropertyData(dictionaryKey, propData);
	}

	private void AddPropertyData(int dictionaryKey, PropertyData propData)
	{
		if (m_propertyDictionary[dictionaryKey] == null)
		{
			m_propertyDictionary[dictionaryKey] = new List<PropertyData>();
		}
		m_propertyDictionary[dictionaryKey].Add(propData);
	}

	byte[] IBinaryWebPartDatabaseSerializedData.GetUserData()
	{
		EnsureSerializedUserDataIsCreated();
		return m_userData;
	}

	byte[] IBinaryWebPartDatabaseSerializedData.GetSharedData()
	{
		if (SerializationMode.UserAndShared != m_serializationMode)
		{
			throw new InvalidOperationException();
		}
		EnsureSerializedSharedDataIsCreated();
		return m_sharedData;
	}

	string[] IBinaryWebPartDatabaseSerializedData.GetSharedDataLinks()
	{
		if (SerializationMode.UserAndShared != m_serializationMode)
		{
			throw new InvalidOperationException();
		}
		EnsureSerializedSharedDataIsCreated();
		return m_links;
	}

	private void EnsureSerializedUserDataIsCreated()
	{
		if (!m_userSerializedDataCreated)
		{
			m_userData = Serialize(PersonalizationScope.User, out var _);
			m_userSerializedDataCreated = true;
		}
	}

	private void EnsureSerializedSharedDataIsCreated()
	{
		if (!m_sharedSerializedDataCreated)
		{
			m_sharedData = Serialize(PersonalizationScope.Shared, out m_links);
			m_sharedSerializedDataCreated = true;
		}
	}

	private byte[] Serialize(PersonalizationScope scope, out string[] links)
	{
		links = null;
		ArrayList arrayList = new ArrayList(100);
		arrayList.Add(2);
		arrayList.Add(3);
		arrayList.Add(0);
		int num = 0;
		ArrayList arrayList2 = new ArrayList(15);
		ArrayList arrayList3 = new ArrayList(15);
		if (PersonalizationScope.Shared == scope)
		{
			arrayList2.Add((short)4);
			arrayList2.Add(0);
		}
		int num2 = ((PersonalizationScope.Shared == scope) ? 2 : 3);
		List<PropertyData> properties = m_propertyDictionary[num2];
		num += WriteSegment(BinaryWebPartSerializer.SegmentType.NonPersonalizableProperties, properties, arrayList, arrayList2, arrayList3, tokenizeNames: true);
		num2 = ((PersonalizationScope.Shared != scope) ? 1 : 0);
		properties = m_propertyDictionary[num2];
		num += WriteSegment(BinaryWebPartSerializer.SegmentType.PersonalizableProperties, properties, arrayList, arrayList2, arrayList3, tokenizeNames: true);
		num2 = ((PersonalizationScope.Shared == scope) ? 6 : 7);
		properties = m_propertyDictionary[num2];
		num += WriteSegment(BinaryWebPartSerializer.SegmentType.AttachedProperties, properties, arrayList, arrayList2, arrayList3, tokenizeNames: true);
		num2 = ((PersonalizationScope.Shared == scope) ? 4 : 5);
		properties = m_propertyDictionary[num2];
		num += WriteSegment(BinaryWebPartSerializer.SegmentType.IPersonalizableProperties, properties, arrayList, arrayList2, arrayList3, tokenizeNames: false);
		if (arrayList3 != null && arrayList3.Count > 0 && PersonalizationScope.Shared == scope)
		{
			num++;
			int num3 = arrayList2.Count - 2;
			arrayList2[1] = num3;
			int count = arrayList2.Count;
			for (int i = 0; i < num3; i++)
			{
				arrayList2[2 + i] = (int)arrayList2[2 + i] + count;
			}
			arrayList.InsertRange(3, arrayList2);
		}
		if (num <= 0)
		{
			return null;
		}
		arrayList[2] = num;
		byte[] result = Utility.SerializeArrayList(m_serializationBinder, arrayList);
		if (arrayList3 != null && arrayList3.Count > 0)
		{
			links = (string[])arrayList3.ToArray(typeof(string));
		}
		return result;
	}

	private int WriteSegment(BinaryWebPartSerializer.SegmentType segmentType, List<PropertyData> properties, ArrayList propertiesToSerialize, ArrayList linkMap, ArrayList links, bool tokenizeNames)
	{
		int num = 0;
		if (properties != null && properties.Count > 0)
		{
			propertiesToSerialize.Add((short)segmentType);
			int index = propertiesToSerialize.Add(0);
			num++;
			int num2 = 0;
			foreach (PropertyData property in properties)
			{
				object value = (tokenizeNames ? BinaryWebPartSerialization.TokenizeString(property.Name) : property.Name);
				propertiesToSerialize.Add(value);
				int num3 = propertiesToSerialize.Add(property.Value);
				num2 += 2;
				if (property.Links != null && property.Links.Length > 0)
				{
					string[] links2 = property.Links;
					foreach (string value2 in links2)
					{
						links.Add(value2);
					}
					linkMap.Add(num3);
				}
			}
			propertiesToSerialize[index] = num2;
		}
		return num;
	}
}
