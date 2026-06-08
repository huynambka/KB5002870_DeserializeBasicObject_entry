using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Reflection;
using System.Web.Http;
using System.Web.OData.Formatter;
using System.Web.OData.Properties;

namespace System.Web.OData;

[NonValidatingParameterBinding]
public abstract class Delta : DynamicObject, IDelta
{
	public abstract void Clear();

	public abstract bool TrySetPropertyValue(string name, object value);

	public abstract bool TryGetPropertyValue(string name, out object value);

	public abstract bool TryGetPropertyType(string name, out Type type);

	public override bool TrySetMember(SetMemberBinder binder, object value)
	{
		if (binder == null)
		{
			throw Error.ArgumentNull("binder");
		}
		return TrySetPropertyValue(binder.Name, value);
	}

	public override bool TryGetMember(GetMemberBinder binder, out object result)
	{
		if (binder == null)
		{
			throw Error.ArgumentNull("binder");
		}
		return TryGetPropertyValue(binder.Name, out result);
	}

	public abstract IEnumerable<string> GetChangedPropertyNames();

	public abstract IEnumerable<string> GetUnchangedPropertyNames();
}
[NonValidatingParameterBinding]
public class Delta<TStructuralType> : TypedDelta, IDelta where TStructuralType : class
{
	private static ConcurrentDictionary<Type, Dictionary<string, PropertyAccessor<TStructuralType>>> _propertyCache = new ConcurrentDictionary<Type, Dictionary<string, PropertyAccessor<TStructuralType>>>();

	private Dictionary<string, PropertyAccessor<TStructuralType>> _allProperties;

	private HashSet<string> _updatableProperties;

	private HashSet<string> _changedProperties;

	private TStructuralType _instance;

	private Type _entityType;

	private PropertyInfo _dynamicDictionaryPropertyinfo;

	private HashSet<string> _changedDynamicProperties;

	private IDictionary<string, object> _dynamicDictionaryCache;

	public override Type EntityType => _entityType;

	public override Type ExpectedClrType => typeof(TStructuralType);

	public Delta()
		: this(typeof(TStructuralType))
	{
	}

	public Delta(Type structuralType)
		: this(structuralType, (IEnumerable<string>)null)
	{
	}

	public Delta(Type structuralType, IEnumerable<string> updatableProperties)
		: this(structuralType, updatableProperties, (PropertyInfo)null)
	{
	}

	public Delta(Type structuralType, IEnumerable<string> updatableProperties, PropertyInfo dynamicDictionaryPropertyInfo)
	{
		_dynamicDictionaryPropertyinfo = dynamicDictionaryPropertyInfo;
		Reset(structuralType);
		InitializeProperties(updatableProperties);
	}

	public override void Clear()
	{
		Reset(_entityType);
	}

	public override bool TrySetPropertyValue(string name, object value)
	{
		if (name == null)
		{
			throw Error.ArgumentNull("name");
		}
		if (_dynamicDictionaryPropertyinfo != null && (name == _dynamicDictionaryPropertyinfo.Name || !_allProperties.ContainsKey(name)))
		{
			if (_dynamicDictionaryCache == null)
			{
				_dynamicDictionaryCache = GetDynamicPropertyDictionary(_dynamicDictionaryPropertyinfo, _instance, create: true);
			}
			_dynamicDictionaryCache[name] = value;
			_changedDynamicProperties.Add(name);
			return true;
		}
		if (!_updatableProperties.Contains(name))
		{
			return false;
		}
		PropertyAccessor<TStructuralType> propertyAccessor = _allProperties[name];
		if (value == null && !EdmLibHelpers.IsNullable(propertyAccessor.Property.PropertyType))
		{
			return false;
		}
		Type propertyType = propertyAccessor.Property.PropertyType;
		if (value != null && !propertyType.IsCollection() && !propertyType.IsAssignableFrom(value.GetType()))
		{
			return false;
		}
		propertyAccessor.SetValue(_instance, value);
		_changedProperties.Add(name);
		return true;
	}

	public override bool TryGetPropertyValue(string name, out object value)
	{
		if (name == null)
		{
			throw Error.ArgumentNull("name");
		}
		if (_dynamicDictionaryPropertyinfo != null)
		{
			if (_dynamicDictionaryCache == null)
			{
				_dynamicDictionaryCache = GetDynamicPropertyDictionary(_dynamicDictionaryPropertyinfo, _instance, create: false);
			}
			if (_dynamicDictionaryCache != null && _dynamicDictionaryCache.TryGetValue(name, out value))
			{
				return true;
			}
		}
		if (_allProperties.TryGetValue(name, out var value2))
		{
			value = value2.GetValue(_instance);
			return true;
		}
		value = null;
		return false;
	}

	public override bool TryGetPropertyType(string name, out Type type)
	{
		if (name == null)
		{
			throw Error.ArgumentNull("name");
		}
		if (_dynamicDictionaryPropertyinfo != null)
		{
			if (_dynamicDictionaryCache == null)
			{
				_dynamicDictionaryCache = GetDynamicPropertyDictionary(_dynamicDictionaryPropertyinfo, _instance, create: false);
			}
			if (_dynamicDictionaryCache != null && _dynamicDictionaryCache.TryGetValue(name, out var value))
			{
				if (value == null)
				{
					type = null;
					return false;
				}
				type = value.GetType();
				return true;
			}
		}
		if (_allProperties.TryGetValue(name, out var value2))
		{
			type = value2.Property.PropertyType;
			return true;
		}
		type = null;
		return false;
	}

	public TStructuralType GetInstance()
	{
		return _instance;
	}

	public override IEnumerable<string> GetChangedPropertyNames()
	{
		return _changedProperties;
	}

	public override IEnumerable<string> GetUnchangedPropertyNames()
	{
		return _updatableProperties.Except(GetChangedPropertyNames());
	}

	public void CopyChangedValues(TStructuralType original)
	{
		if (original == null)
		{
			throw Error.ArgumentNull("original");
		}
		if (!_entityType.IsAssignableFrom(original.GetType()))
		{
			throw Error.Argument("original", SRResources.DeltaTypeMismatch, _entityType, original.GetType());
		}
		PropertyAccessor<TStructuralType>[] array = (from s in GetChangedPropertyNames()
			select _allProperties[s]).ToArray();
		PropertyAccessor<TStructuralType>[] array2 = array;
		foreach (PropertyAccessor<TStructuralType> propertyAccessor in array2)
		{
			propertyAccessor.Copy(_instance, original);
		}
		CopyChangedDynamicValues(original);
	}

	private void CopyChangedDynamicValues(TStructuralType targetEntity)
	{
		if (_dynamicDictionaryPropertyinfo == null)
		{
			return;
		}
		if (_dynamicDictionaryCache == null)
		{
			_dynamicDictionaryCache = GetDynamicPropertyDictionary(_dynamicDictionaryPropertyinfo, _instance, create: false);
		}
		IDictionary<string, object> dynamicDictionaryCache = _dynamicDictionaryCache;
		if (dynamicDictionaryCache == null)
		{
			return;
		}
		IDictionary<string, object> dynamicPropertyDictionary = GetDynamicPropertyDictionary(_dynamicDictionaryPropertyinfo, targetEntity, create: false);
		IDictionary<string, object> dictionary = ((dynamicPropertyDictionary != null) ? new Dictionary<string, object>(dynamicPropertyDictionary) : new Dictionary<string, object>());
		foreach (string changedDynamicProperty in _changedDynamicProperties)
		{
			object obj = dynamicDictionaryCache[changedDynamicProperty];
			if (obj == null)
			{
				dictionary.Remove(changedDynamicProperty);
			}
			else
			{
				dictionary[changedDynamicProperty] = obj;
			}
		}
		CopyDynamicPropertyDictionary(dictionary, dynamicPropertyDictionary, _dynamicDictionaryPropertyinfo, targetEntity);
	}

	public void CopyUnchangedValues(TStructuralType original)
	{
		if (original == null)
		{
			throw Error.ArgumentNull("original");
		}
		if (!_entityType.IsInstanceOfType(original))
		{
			throw Error.Argument("original", SRResources.DeltaTypeMismatch, _entityType, original.GetType());
		}
		IEnumerable<PropertyAccessor<TStructuralType>> enumerable = from s in GetUnchangedPropertyNames()
			select _allProperties[s];
		foreach (PropertyAccessor<TStructuralType> item in enumerable)
		{
			item.Copy(_instance, original);
		}
		CopyUnchangedDynamicValues(original);
	}

	private void CopyUnchangedDynamicValues(TStructuralType targetEntity)
	{
		if (_dynamicDictionaryPropertyinfo == null)
		{
			return;
		}
		if (_dynamicDictionaryCache == null)
		{
			_dynamicDictionaryCache = GetDynamicPropertyDictionary(_dynamicDictionaryPropertyinfo, _instance, create: false);
		}
		IDictionary<string, object> dynamicPropertyDictionary = GetDynamicPropertyDictionary(_dynamicDictionaryPropertyinfo, targetEntity, create: false);
		if (_dynamicDictionaryCache == null)
		{
			dynamicPropertyDictionary?.Clear();
			return;
		}
		IDictionary<string, object> dictionary = ((dynamicPropertyDictionary != null) ? new Dictionary<string, object>(dynamicPropertyDictionary) : new Dictionary<string, object>());
		List<string> list = dictionary.Keys.Except(_changedDynamicProperties).ToList();
		foreach (string item in list)
		{
			dictionary.Remove(item);
		}
		CopyDynamicPropertyDictionary(dictionary, dynamicPropertyDictionary, _dynamicDictionaryPropertyinfo, targetEntity);
	}

	public void Patch(TStructuralType original)
	{
		CopyChangedValues(original);
	}

	public void Put(TStructuralType original)
	{
		CopyChangedValues(original);
		CopyUnchangedValues(original);
	}

	private void Reset(Type structuralType)
	{
		if (structuralType == null)
		{
			throw Error.ArgumentNull("structuralType");
		}
		if (!typeof(TStructuralType).IsAssignableFrom(structuralType))
		{
			throw Error.InvalidOperation(SRResources.DeltaEntityTypeNotAssignable, structuralType, typeof(TStructuralType));
		}
		_instance = Activator.CreateInstance(structuralType) as TStructuralType;
		_changedProperties = new HashSet<string>();
		_entityType = structuralType;
		_changedDynamicProperties = new HashSet<string>();
		_dynamicDictionaryCache = null;
	}

	private void InitializeProperties(IEnumerable<string> updatableProperties)
	{
		_allProperties = _propertyCache.GetOrAdd(_entityType, (Type backingType) => (from p in backingType.GetProperties(BindingFlags.Instance | BindingFlags.Public)
			where (p.GetSetMethod() != null || p.PropertyType.IsCollection()) && p.GetGetMethod() != null
			select p).Select((Func<PropertyInfo, PropertyAccessor<TStructuralType>>)((PropertyInfo p) => new FastPropertyAccessor<TStructuralType>(p))).ToDictionary((PropertyAccessor<TStructuralType> p) => p.Property.Name));
		if (updatableProperties != null)
		{
			_updatableProperties = new HashSet<string>(updatableProperties);
			_updatableProperties.IntersectWith(_allProperties.Keys);
		}
		else
		{
			_updatableProperties = new HashSet<string>(_allProperties.Keys);
		}
		if (_dynamicDictionaryPropertyinfo != null)
		{
			_updatableProperties.Remove(_dynamicDictionaryPropertyinfo.Name);
		}
	}

	private static void CopyDynamicPropertyDictionary(IDictionary<string, object> source, IDictionary<string, object> dest, PropertyInfo dynamicPropertyInfo, TStructuralType targetEntity)
	{
		if (source.Count == 0)
		{
			dest?.Clear();
			return;
		}
		if (dest == null)
		{
			dest = GetDynamicPropertyDictionary(dynamicPropertyInfo, targetEntity, create: true);
		}
		else
		{
			dest.Clear();
		}
		foreach (KeyValuePair<string, object> item in source)
		{
			dest.Add(item);
		}
	}

	private static IDictionary<string, object> GetDynamicPropertyDictionary(PropertyInfo propertyInfo, TStructuralType entity, bool create)
	{
		if (propertyInfo == null)
		{
			throw Error.ArgumentNull("propertyInfo");
		}
		if (entity == null)
		{
			throw Error.ArgumentNull("entity");
		}
		object value = propertyInfo.GetValue(entity);
		if (value != null)
		{
			return (IDictionary<string, object>)value;
		}
		if (create)
		{
			if (!propertyInfo.CanWrite)
			{
				throw Error.InvalidOperation(SRResources.CannotSetDynamicPropertyDictionary, propertyInfo.Name, entity.GetType().FullName);
			}
			IDictionary<string, object> dictionary = new Dictionary<string, object>();
			propertyInfo.SetValue(entity, dictionary);
			return dictionary;
		}
		return null;
	}
}
