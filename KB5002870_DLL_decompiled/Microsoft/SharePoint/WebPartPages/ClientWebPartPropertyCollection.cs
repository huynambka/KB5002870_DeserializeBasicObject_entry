using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Drawing.Design;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebPartPages;

[Editor(typeof(CollectionEditor), typeof(UITypeEditor))]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class ClientWebPartPropertyCollection : ICollection<ClientWebPartProperty>, IEnumerable<ClientWebPartProperty>, ICollection, IEnumerable
{
	private Dictionary<string, ClientWebPartProperty> m_properties;

	private ClientWebPart m_clientWebPart;

	public int Count => m_properties.Count;

	public ClientWebPartProperty this[string propertyName] => m_properties[propertyName];

	int ICollection.Count => Count;

	bool ICollection.IsSynchronized => false;

	object ICollection.SyncRoot => false;

	int ICollection<ClientWebPartProperty>.Count => m_properties.Count;

	bool ICollection<ClientWebPartProperty>.IsReadOnly => false;

	internal ClientWebPartPropertyCollection(ClientWebPart ClientWebPart)
	{
		m_properties = new Dictionary<string, ClientWebPartProperty>(StringComparer.Ordinal);
		m_clientWebPart = ClientWebPart;
	}

	public bool TryGetValue(string propertyName, out ClientWebPartProperty property)
	{
		return m_properties.TryGetValue(propertyName, out property);
	}

	public void Add(ClientWebPartProperty item)
	{
		AddProperty(item);
	}

	internal void EnsurePropertiesValid()
	{
		if (m_clientWebPart.ClientWebPartElement == null)
		{
			return;
		}
		List<ClientWebPartProperty> list = null;
		foreach (ClientWebPartProperty value3 in m_properties.Values)
		{
			value3.SetPropertyMetadata(m_clientWebPart, null);
			if (!m_clientWebPart.ClientWebPartElement.PropertiesMetadata.TryGetValue(value3.Name, out var value))
			{
				if (m_clientWebPart.TrackingLoad)
				{
					if (list == null)
					{
						list = new List<ClientWebPartProperty>();
					}
					list.Add(value3);
				}
			}
			else
			{
				value3.SetPropertyMetadata(m_clientWebPart, value);
			}
		}
		foreach (SPClientWebPartElement.ClientWebPartPropertyMetadata value4 in m_clientWebPart.ClientWebPartElement.PropertiesMetadata.Values)
		{
			if (!m_properties.TryGetValue(value4.Name, out var value2))
			{
				value2 = new ClientWebPartProperty();
				value2.Name = value4.Name;
				value2.SetPropertyMetadata(m_clientWebPart, value4);
				m_properties.Add(value4.Name, value2);
			}
		}
		if (list != null)
		{
			foreach (ClientWebPartProperty item in list)
			{
				m_properties.Remove(item.Name);
			}
		}
		foreach (ClientWebPartProperty value5 in m_properties.Values)
		{
			if (value5.PropertyMetadata == null)
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("ClientWebPart_PropertyDoesNotExist", value5.Name, m_clientWebPart.WebPartName));
			}
			if (value5.PropertyMetadata != null)
			{
				value5.TestIfCurrentValueValid();
			}
		}
	}

	internal void AddOrUpdatePropertyInternal(ClientWebPart clientWebPart, string name, string value)
	{
		if (TryGetValue(name, out var property))
		{
			property.Value = value;
			return;
		}
		property = new ClientWebPartProperty(clientWebPart, name, value);
		AddProperty(property);
	}

	private void AddProperty(ClientWebPartProperty item)
	{
		item.SetPropertyMetadata(m_clientWebPart, null);
		if (m_clientWebPart.ClientWebPartElement != null)
		{
			SPClientWebPartElement.ClientWebPartPropertyMetadata value = null;
			m_clientWebPart.ClientWebPartElement.PropertiesMetadata.TryGetValue(item.Name, out value);
			if (value == null)
			{
				if (!m_clientWebPart.TrackingLoad)
				{
					throw new WebPartPageUserException(WebPartPageResource.GetString("ClientWebPart_PropertyDoesNotExist", item.Name, m_clientWebPart.WebPartName));
				}
				return;
			}
			item.SetPropertyMetadata(m_clientWebPart, value);
			item.TestIfCurrentValueValid();
		}
		m_properties[item.Name] = item;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return m_properties.Values.GetEnumerator();
	}

	void ICollection.CopyTo(Array array, int index)
	{
		ICollection values = m_properties.Values;
		values.CopyTo(array, index);
	}

	void ICollection<ClientWebPartProperty>.Add(ClientWebPartProperty item)
	{
		AddProperty(item);
	}

	void ICollection<ClientWebPartProperty>.Clear()
	{
		m_properties.Clear();
	}

	bool ICollection<ClientWebPartProperty>.Contains(ClientWebPartProperty item)
	{
		ClientWebPartProperty value;
		return m_properties.TryGetValue(item.Name, out value);
	}

	void ICollection<ClientWebPartProperty>.CopyTo(ClientWebPartProperty[] array, int arrayIndex)
	{
		m_properties.Values.CopyTo(array, arrayIndex);
	}

	bool ICollection<ClientWebPartProperty>.Remove(ClientWebPartProperty item)
	{
		return m_properties.Remove(item.Name);
	}

	IEnumerator<ClientWebPartProperty> IEnumerable<ClientWebPartProperty>.GetEnumerator()
	{
		return m_properties.Values.GetEnumerator();
	}
}
