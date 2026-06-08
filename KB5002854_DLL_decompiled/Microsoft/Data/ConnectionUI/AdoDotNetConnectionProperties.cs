using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.Common;

namespace Microsoft.Data.ConnectionUI;

public class AdoDotNetConnectionProperties : IDataConnectionProperties, ICustomTypeDescriptor
{
	private string _providerName;

	private DbConnectionStringBuilder _connectionStringBuilder;

	public virtual bool IsExtensible => !_connectionStringBuilder.IsFixedSize;

	public virtual object this[string propertyName]
	{
		get
		{
			if (propertyName == null)
			{
				throw new ArgumentNullException("propertyName");
			}
			object value = null;
			if (!_connectionStringBuilder.TryGetValue(propertyName, out value))
			{
				return null;
			}
			if (_connectionStringBuilder.ShouldSerialize(propertyName))
			{
				return _connectionStringBuilder[propertyName];
			}
			object obj = _connectionStringBuilder[propertyName];
			if (obj != null)
			{
				return obj;
			}
			return DBNull.Value;
		}
		set
		{
			if (propertyName == null)
			{
				throw new ArgumentNullException("propertyName");
			}
			_connectionStringBuilder.Remove(propertyName);
			if (value == DBNull.Value)
			{
				OnPropertyChanged(EventArgs.Empty);
				return;
			}
			object value2 = null;
			_connectionStringBuilder.TryGetValue(propertyName, out value2);
			_connectionStringBuilder[propertyName] = value;
			if (object.Equals(value2, value))
			{
				_connectionStringBuilder.Remove(propertyName);
			}
			OnPropertyChanged(EventArgs.Empty);
		}
	}

	public virtual bool IsComplete => true;

	public DbConnectionStringBuilder ConnectionStringBuilder => _connectionStringBuilder;

	protected virtual PropertyDescriptor DefaultProperty => TypeDescriptor.GetDefaultProperty(_connectionStringBuilder, noCustomTypeDesc: true);

	public event EventHandler PropertyChanged;

	public AdoDotNetConnectionProperties(string providerName)
	{
		_providerName = providerName;
		DbProviderFactory factory = DbProviderFactories.GetFactory(providerName);
		_connectionStringBuilder = factory.CreateConnectionStringBuilder();
		_connectionStringBuilder.BrowsableConnectionString = false;
	}

	public virtual void Reset()
	{
		_connectionStringBuilder.Clear();
		OnPropertyChanged(EventArgs.Empty);
	}

	public virtual void Parse(string s)
	{
		_connectionStringBuilder.ConnectionString = s;
		OnPropertyChanged(EventArgs.Empty);
	}

	public virtual void Add(string propertyName)
	{
		if (!_connectionStringBuilder.ContainsKey(propertyName))
		{
			_connectionStringBuilder.Add(propertyName, string.Empty);
			OnPropertyChanged(EventArgs.Empty);
		}
	}

	public virtual bool Contains(string propertyName)
	{
		return _connectionStringBuilder.ContainsKey(propertyName);
	}

	public virtual void Remove(string propertyName)
	{
		if (_connectionStringBuilder.ContainsKey(propertyName))
		{
			_connectionStringBuilder.Remove(propertyName);
			OnPropertyChanged(EventArgs.Empty);
		}
	}

	public virtual void Reset(string propertyName)
	{
		if (_connectionStringBuilder.ContainsKey(propertyName))
		{
			_connectionStringBuilder.Remove(propertyName);
			OnPropertyChanged(EventArgs.Empty);
		}
	}

	public virtual void Test()
	{
		string text = ToTestString();
		if (text == null || text.Length == 0)
		{
			throw new InvalidOperationException(SR.GetString("AdoDotNetConnectionProperties_NoProperties"));
		}
		DbConnection dbConnection = null;
		DbProviderFactory factory = DbProviderFactories.GetFactory(_providerName);
		dbConnection = factory.CreateConnection();
		try
		{
			dbConnection.ConnectionString = text;
			dbConnection.Open();
			Inspect(dbConnection);
		}
		finally
		{
			dbConnection.Dispose();
		}
	}

	public override string ToString()
	{
		return ToFullString();
	}

	public virtual string ToFullString()
	{
		return _connectionStringBuilder.ConnectionString;
	}

	public virtual string ToDisplayString()
	{
		PropertyDescriptorCollection properties = GetProperties(new Attribute[1] { PasswordPropertyTextAttribute.Yes });
		List<KeyValuePair<string, object>> list = new List<KeyValuePair<string, object>>();
		foreach (PropertyDescriptor item in properties)
		{
			string displayName = item.DisplayName;
			if (ConnectionStringBuilder.ShouldSerialize(displayName))
			{
				list.Add(new KeyValuePair<string, object>(displayName, ConnectionStringBuilder[displayName]));
				ConnectionStringBuilder.Remove(displayName);
			}
		}
		try
		{
			return ConnectionStringBuilder.ConnectionString;
		}
		finally
		{
			foreach (KeyValuePair<string, object> item2 in list)
			{
				if (item2.Value != null)
				{
					ConnectionStringBuilder[item2.Key] = item2.Value;
				}
			}
		}
	}

	protected virtual PropertyDescriptorCollection GetProperties(Attribute[] attributes)
	{
		return TypeDescriptor.GetProperties(_connectionStringBuilder, attributes);
	}

	protected virtual void OnPropertyChanged(EventArgs e)
	{
		if (this.PropertyChanged != null)
		{
			this.PropertyChanged(this, e);
		}
	}

	protected virtual string ToTestString()
	{
		return _connectionStringBuilder.ConnectionString;
	}

	protected virtual void Inspect(DbConnection connection)
	{
	}

	string ICustomTypeDescriptor.GetClassName()
	{
		return TypeDescriptor.GetClassName(_connectionStringBuilder, noCustomTypeDesc: true);
	}

	string ICustomTypeDescriptor.GetComponentName()
	{
		return TypeDescriptor.GetComponentName(_connectionStringBuilder, noCustomTypeDesc: true);
	}

	AttributeCollection ICustomTypeDescriptor.GetAttributes()
	{
		return TypeDescriptor.GetAttributes(_connectionStringBuilder, noCustomTypeDesc: true);
	}

	object ICustomTypeDescriptor.GetEditor(Type editorBaseType)
	{
		return TypeDescriptor.GetEditor(_connectionStringBuilder, editorBaseType, noCustomTypeDesc: true);
	}

	TypeConverter ICustomTypeDescriptor.GetConverter()
	{
		return TypeDescriptor.GetConverter(_connectionStringBuilder, noCustomTypeDesc: true);
	}

	PropertyDescriptor ICustomTypeDescriptor.GetDefaultProperty()
	{
		return DefaultProperty;
	}

	PropertyDescriptorCollection ICustomTypeDescriptor.GetProperties()
	{
		return GetProperties(new Attribute[0]);
	}

	PropertyDescriptorCollection ICustomTypeDescriptor.GetProperties(Attribute[] attributes)
	{
		return GetProperties(attributes);
	}

	EventDescriptor ICustomTypeDescriptor.GetDefaultEvent()
	{
		return TypeDescriptor.GetDefaultEvent(_connectionStringBuilder, noCustomTypeDesc: true);
	}

	EventDescriptorCollection ICustomTypeDescriptor.GetEvents()
	{
		return TypeDescriptor.GetEvents(_connectionStringBuilder, noCustomTypeDesc: true);
	}

	EventDescriptorCollection ICustomTypeDescriptor.GetEvents(Attribute[] attributes)
	{
		return TypeDescriptor.GetEvents(_connectionStringBuilder, attributes, noCustomTypeDesc: true);
	}

	object ICustomTypeDescriptor.GetPropertyOwner(PropertyDescriptor pd)
	{
		return _connectionStringBuilder;
	}
}
