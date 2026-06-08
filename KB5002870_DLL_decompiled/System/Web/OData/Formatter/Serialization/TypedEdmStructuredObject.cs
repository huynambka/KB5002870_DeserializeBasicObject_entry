using System.Collections.Concurrent;
using System.Reflection;
using System.Web.Http.Internal;
using Microsoft.OData.Edm;

namespace System.Web.OData.Formatter.Serialization;

internal abstract class TypedEdmStructuredObject : IEdmStructuredObject, IEdmObject
{
	private static readonly ConcurrentDictionary<Tuple<string, Type>, Func<object, object>> _propertyGetterCache = new ConcurrentDictionary<Tuple<string, Type>, Func<object, object>>();

	private IEdmStructuredTypeReference _edmType;

	private Type _type;

	public object Instance { get; private set; }

	public IEdmModel Model { get; private set; }

	protected TypedEdmStructuredObject(object instance, IEdmStructuredTypeReference edmType, IEdmModel edmModel)
	{
		Instance = instance;
		_edmType = edmType;
		_type = instance?.GetType();
		Model = edmModel;
	}

	public IEdmTypeReference GetEdmType()
	{
		return (IEdmTypeReference)(object)_edmType;
	}

	public bool TryGetPropertyValue(string propertyName, out object value)
	{
		if (Instance == null)
		{
			value = null;
			return false;
		}
		Func<object, object> orCreatePropertyGetter = GetOrCreatePropertyGetter(_type, propertyName, _edmType, Model);
		if (orCreatePropertyGetter == null)
		{
			value = null;
			return false;
		}
		value = orCreatePropertyGetter(Instance);
		return true;
	}

	internal static Func<object, object> GetOrCreatePropertyGetter(Type type, string propertyName, IEdmStructuredTypeReference edmType, IEdmModel model)
	{
		Tuple<string, Type> key = Tuple.Create(propertyName, type);
		if (!_propertyGetterCache.TryGetValue(key, out var value))
		{
			IEdmProperty val = ExtensionMethods.FindProperty(edmType, propertyName);
			if (val != null && model != null)
			{
				propertyName = EdmLibHelpers.GetClrPropertyName(val, model) ?? propertyName;
			}
			value = CreatePropertyGetter(type, propertyName);
			_propertyGetterCache[key] = value;
		}
		return value;
	}

	private static Func<object, object> CreatePropertyGetter(Type type, string propertyName)
	{
		PropertyInfo property = type.GetProperty(propertyName);
		if (property == null)
		{
			return null;
		}
		PropertyHelper propertyHelper = new PropertyHelper(property);
		return propertyHelper.GetValue;
	}
}
