using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[DataContract]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SPEntityResultTable
{
	private List<Dictionary<string, string>> m_rowValues;

	private int m_Count;

	private bool m_IsLeafNode;

	[DataMember]
	internal bool IsLeafNode
	{
		get
		{
			return m_IsLeafNode;
		}
		set
		{
			m_IsLeafNode = value;
		}
	}

	[DataMember]
	internal int Count
	{
		get
		{
			return m_Count;
		}
		set
		{
			m_Count = value;
		}
	}

	[DataMember]
	internal List<Dictionary<string, string>> ResultTable
	{
		get
		{
			return m_rowValues;
		}
		set
		{
			m_rowValues = value;
		}
	}

	internal SPEntityResultTable()
	{
		m_rowValues = new List<Dictionary<string, string>>();
	}

	internal void AddRow(PickerEntity entity)
	{
		if (entity == null)
		{
			throw new ArgumentNullException("entity", "entity must not be null");
		}
		if (string.IsNullOrEmpty(entity.Key))
		{
			throw new ArgumentException(null, "entity");
		}
		AddRowInternal(entity);
	}

	internal void AddRows(IEnumerable<PickerEntity> entities)
	{
		if (entities == null)
		{
			throw new ArgumentNullException("entities");
		}
		foreach (PickerEntity entity in entities)
		{
			AddRowInternal(entity);
		}
	}

	private void AddRowInternal(PickerEntity entity)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("Ek", SPEncode.HtmlEncode(entity.Key));
		dictionary.Add("DspT", SPEncode.HtmlEncode(entity.DisplayText));
		dictionary.Add("Dscrp", SPEncode.HtmlEncode(entity.Description));
		dictionary.Add("Rt", SPEncode.HtmlEncode(entity.EntityGroupName) + ": " + SPEncode.HtmlEncode(entity.ProviderDisplayName));
		Hashtable entityData = entity.EntityData;
		if (entityData != null && entityData.Count != 0)
		{
			DictionaryEntry[] array = new DictionaryEntry[entityData.Count];
			entityData.CopyTo(array, 0);
			for (int i = 0; i < array.Length; i++)
			{
				dictionary.Add(array[i].Key.ToString(), SPEncode.HtmlEncode(Convert.ToString(array[i].Value, CultureInfo.InvariantCulture)));
			}
		}
		m_rowValues.Add(dictionary);
		m_Count++;
	}
}
