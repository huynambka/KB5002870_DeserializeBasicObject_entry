using System;
using System.Collections;
using System.Data;

namespace Microsoft.AnalysisServices.AdomdClient;

public sealed class PropertyCollection : ICollection, IEnumerable
{
	public struct Enumerator : IEnumerator
	{
		private int currentIndex;

		private PropertyCollection properties;

		public Property Current
		{
			get
			{
				try
				{
					return properties[currentIndex];
				}
				catch (ArgumentException)
				{
					throw new InvalidOperationException();
				}
			}
		}

		object IEnumerator.Current => Current;

		internal Enumerator(PropertyCollection properties)
		{
			this.properties = properties;
			currentIndex = -1;
		}

		public bool MoveNext()
		{
			if (++currentIndex >= properties.Count)
			{
				return false;
			}
			return true;
		}

		public void Reset()
		{
			currentIndex = -1;
		}
	}

	private const int standardMetadataOffset = 1;

	private const string propertiesColumnsHash = "PropertiesColumnsHash";

	private DataRow propertyRow;

	private Property[] propInternal;

	private object parentObject;

	private int propertiesOffset;

	private Hashtable namesHash;

	public Property this[int index]
	{
		get
		{
			if (index < 0 || index >= Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			return GetProperty(index);
		}
	}

	public Property this[string name]
	{
		get
		{
			Property property = Find(name);
			if (null == property)
			{
				throw new ArgumentException(SR.Property_PropertyNotFound(name), "name");
			}
			return property;
		}
	}

	public bool IsSynchronized => false;

	public object SyncRoot => propInternal.SyncRoot;

	public int Count => propInternal.Length;

	internal PropertyCollection(DataRow propertyRow, object parent)
		: this(propertyRow, parent, 1)
	{
	}

	internal PropertyCollection(DataRow propertyRow, object parent, int propertiesOffset)
	{
		this.propertyRow = propertyRow;
		this.propertiesOffset = propertiesOffset;
		int num;
		if (propertyRow == null || propertyRow.Table == null)
		{
			num = 0;
			namesHash = new Hashtable();
		}
		else
		{
			num = Math.Max(propertyRow.Table.Columns.Count - this.propertiesOffset, 0);
			if (propertyRow.Table.ExtendedProperties["PropertiesColumnsHash"] is Hashtable)
			{
				namesHash = propertyRow.Table.ExtendedProperties["PropertiesColumnsHash"] as Hashtable;
			}
			else
			{
				namesHash = GetNamesHash(propertyRow.Table);
				propertyRow.Table.ExtendedProperties["PropertiesColumnsHash"] = namesHash;
			}
		}
		propInternal = new Property[num];
		parentObject = parent;
	}

	public Property Find(string name)
	{
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		if (propertyRow == null || propertyRow.Table == null)
		{
			return null;
		}
		int propertyColumnIndex = GetPropertyColumnIndex(name);
		if (propertyColumnIndex == -1)
		{
			return null;
		}
		return GetProperty(propertyColumnIndex - propertiesOffset);
	}

	public void CopyTo(Property[] array, int index)
	{
		((ICollection)this).CopyTo((Array)array, index);
	}

	void ICollection.CopyTo(Array array, int index)
	{
		propInternal.CopyTo(array, index);
	}

	public Enumerator GetEnumerator()
	{
		return new Enumerator(this);
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	private Property GetProperty(int index)
	{
		if (propInternal[index] == null)
		{
			propInternal[index] = new Property(propertyRow, index + propertiesOffset, parentObject);
		}
		return propInternal[index];
	}

	private static Hashtable GetNamesHash(DataTable table)
	{
		Hashtable hashtable = new Hashtable();
		if (table == null)
		{
			return hashtable;
		}
		AdomdUtils.FillNamesHashTable(table, hashtable);
		return hashtable;
	}

	private int GetPropertyColumnIndex(string propName)
	{
		if (namesHash[propName] is int num)
		{
			if (num < propertiesOffset)
			{
				num = -1;
			}
			return num;
		}
		return -1;
	}
}
