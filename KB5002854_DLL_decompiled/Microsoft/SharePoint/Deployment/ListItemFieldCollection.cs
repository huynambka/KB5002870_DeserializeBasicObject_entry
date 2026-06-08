using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Deployment;

internal class ListItemFieldCollection : IEnumerable, ISerializationSurrogate
{
	private Guid m_ListId;

	private List<ListItemField> m_List;

	private int m_Rows;

	public Guid ListId => m_ListId;

	public int TotalRows => m_Rows;

	public List<ListItemField> Fields => m_List;

	public ListItemFieldCollection()
	{
	}

	public ListItemFieldCollection(Guid listId)
	{
		m_ListId = listId;
		m_List = new List<ListItemField>();
	}

	public void Add(ListItemField field)
	{
		m_List.Add(field);
		int num = field.Row + 1;
		if (num > m_Rows)
		{
			m_Rows = num;
		}
	}

	public IEnumerator GetEnumerator()
	{
		return m_List.GetEnumerator();
	}

	public object SetObjectData(object obj, SerializationInfo info, StreamingContext context, ISurrogateSelector selector)
	{
		throw new NotImplementedException();
	}

	public void GetObjectData(object obj, SerializationInfo info, StreamingContext context)
	{
		if (obj == null)
		{
			throw new ArgumentNullException("obj");
		}
		if (context.Context == null)
		{
			throw new ArgumentNullException("context");
		}
		if (!(obj is ListItemFieldValue listItemFieldValue))
		{
			throw new InvalidOperationException();
		}
		info.AddValue("Name", listItemFieldValue.Name);
		if (!string.IsNullOrEmpty(listItemFieldValue.Value))
		{
			info.AddValue("Value", listItemFieldValue.Value);
		}
		if (listItemFieldValue.HasSqlColumnName2)
		{
			info.AddValue("Value2", listItemFieldValue.Value2);
		}
		if (listItemFieldValue.Id != Guid.Empty)
		{
			info.AddValue("FieldId", listItemFieldValue.Id);
		}
	}
}
