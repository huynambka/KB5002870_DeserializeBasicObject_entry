using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Globalization;

namespace Microsoft.AnalysisServices.AdomdClient;

public sealed class AdomdParameterCollection : MarshalByRefObject, IDataParameterCollection, IList, ICollection, IEnumerable
{
	private AdomdCommand parent;

	private ArrayList items;

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public int Count => items.Count;

	bool ICollection.IsSynchronized => false;

	object ICollection.SyncRoot => this;

	bool IList.IsFixedSize => false;

	bool IList.IsReadOnly => false;

	object IList.this[int index]
	{
		get
		{
			return this[index];
		}
		set
		{
			ValidateType(value);
			this[index] = (AdomdParameter)value;
		}
	}

	object IDataParameterCollection.this[string index]
	{
		get
		{
			if (index == null)
			{
				throw new ArgumentNullException("index");
			}
			int num = items.IndexOf(index);
			if (-1 == num)
			{
				throw new ArgumentException(SR.Indexer_ObjectNotFound(index), "key");
			}
			return items[num];
		}
		set
		{
			ValidateType(value);
			int index2 = items.IndexOf(index);
			this[index2] = (AdomdParameter)value;
		}
	}

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public AdomdParameter this[int index]
	{
		get
		{
			RangeCheck(index);
			return (AdomdParameter)items[index];
		}
		set
		{
			RangeCheck(index);
			Replace(index, value);
		}
	}

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public AdomdParameter this[string parameterName]
	{
		get
		{
			AdomdParameter adomdParameter = Find(parameterName);
			if (adomdParameter == null)
			{
				throw new ArgumentException(SR.Indexer_ObjectNotFound(parameterName), "parameterName");
			}
			return adomdParameter;
		}
		set
		{
			int index = RangeCheck(parameterName);
			Replace(index, value);
		}
	}

	private Type ItemType => typeof(AdomdParameter);

	internal AdomdParameterCollection(AdomdCommand parent)
	{
		this.parent = parent;
		items = new ArrayList();
	}

	int IList.Add(object value)
	{
		Add((AdomdParameter)value);
		return Count - 1;
	}

	public void Clear()
	{
		int count = items.Count;
		for (int i = 0; i < count; i++)
		{
			((AdomdParameter)items[i]).Parent = null;
		}
		items.Clear();
	}

	bool IList.Contains(object value)
	{
		return Contains((AdomdParameter)value);
	}

	public bool Contains(string value)
	{
		return -1 != IndexOf(value);
	}

	public bool Contains(AdomdParameter value)
	{
		return -1 != IndexOf(value);
	}

	int IList.IndexOf(object value)
	{
		return IndexOf((AdomdParameter)value);
	}

	public int IndexOf(AdomdParameter value)
	{
		return items.IndexOf(value);
	}

	public void Insert(int index, AdomdParameter value)
	{
		Validate(-1, value);
		value.Parent = this;
		items.Insert(index, value);
	}

	void IList.Insert(int index, object value)
	{
		ValidateType(value);
		Insert(index, (AdomdParameter)value);
	}

	public void Remove(AdomdParameter value)
	{
		int num = IndexOf(value);
		if (-1 != num)
		{
			RemoveIndex(num);
			return;
		}
		throw new ArgumentException(SR.Property_DoesNotExist, "value");
	}

	void IList.Remove(object value)
	{
		ValidateType(value);
		Remove((AdomdParameter)value);
	}

	public void RemoveAt(int index)
	{
		RangeCheck(index);
		RemoveIndex(index);
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return items.GetEnumerator();
	}

	public int IndexOf(string parameterName)
	{
		int count = items.Count;
		for (int i = 0; i < count; i++)
		{
			if (parameterName == ((AdomdParameter)items[i]).ParameterName)
			{
				return i;
			}
		}
		return -1;
	}

	public void RemoveAt(string parameterName)
	{
		int index = RangeCheck(parameterName);
		RemoveIndex(index);
	}

	public void CopyTo(AdomdParameter[] array, int index)
	{
		items.CopyTo(array, index);
	}

	void ICollection.CopyTo(Array array, int index)
	{
		items.CopyTo(array, index);
	}

	public AdomdParameter Add(AdomdParameter value)
	{
		Validate(-1, value);
		value.Parent = this;
		items.Add(value);
		return value;
	}

	public AdomdParameter Add(string parameterName, object value)
	{
		return Add(new AdomdParameter(parameterName, value));
	}

	public AdomdParameter Find(string parameterName)
	{
		if (parameterName == null)
		{
			throw new ArgumentNullException("parameterName");
		}
		int num = IndexOf(parameterName);
		if (num < 0)
		{
			return null;
		}
		return (AdomdParameter)items[num];
	}

	private void RangeCheck(int index)
	{
		if (index < 0 || Count <= index)
		{
			throw new ArgumentOutOfRangeException("index");
		}
	}

	private int RangeCheck(string parameterName)
	{
		int num = IndexOf(parameterName);
		if (num < 0)
		{
			throw new ArgumentOutOfRangeException("parameterName");
		}
		return num;
	}

	private void Replace(int index, AdomdParameter newValue)
	{
		Validate(index, newValue);
		((AdomdParameter)items[index]).Parent = null;
		newValue.Parent = this;
		items[index] = newValue;
	}

	internal void Validate(int index, AdomdParameter value)
	{
		if (value == null)
		{
			throw new ArgumentNullException("value");
		}
		if (value.Parent != null)
		{
			if (this != value.Parent)
			{
				throw new ArgumentException(SR.Parameter_Parent_Mismatch, "value");
			}
			if (index != IndexOf(value.ParameterName))
			{
				throw new ArgumentException(SR.Parameter_Already_Exists(value.ParameterName), "value");
			}
		}
		string text = value.ParameterName;
		if (text.Length == 0)
		{
			index = 1;
			int num = 0;
			while (index < int.MaxValue && num != -1)
			{
				text = "Parameter" + index.ToString(CultureInfo.InvariantCulture);
				num = IndexOf(text);
				index++;
			}
			if (-1 != num)
			{
				text = "Parameter" + Guid.NewGuid().ToString();
			}
			value.ParameterName = text;
		}
	}

	private void ValidateType(object value)
	{
		if (value == null)
		{
			throw new ArgumentNullException("value");
		}
		if (!ItemType.IsInstanceOfType(value))
		{
			throw new ArgumentException(SR.Parameter_Value_Wrong_Type, "value");
		}
	}

	private void RemoveIndex(int index)
	{
		((AdomdParameter)items[index]).Parent = null;
		items.RemoveAt(index);
	}
}
