using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Runtime.Serialization;
using System.Xml;
using Microsoft.Office.SecureStoreService.Server;

namespace Microsoft.Office.Server.Search.Query;

public abstract class PropertyBag : IPropertyCollection, IEnumerable<KeyValuePair<string, object>>, IEnumerable
{
	private static readonly List<Type> WcfDefaultKnownTypes = new List<Type>
	{
		typeof(DateTime),
		typeof(string),
		typeof(Guid),
		typeof(XmlElement)
	};

	private static readonly List<Type> ExplicitKnownTypes = new List<Type>
	{
		typeof(CultureInfo),
		typeof(Dictionary<string, string>),
		typeof(List<string>),
		typeof(StringCollection),
		typeof(QueryAuthenticationType),
		typeof(KeywordInclusion),
		typeof(AlertInfo),
		typeof(ResubmitFlag),
		typeof(SimilarType),
		typeof(SpellcheckMode),
		typeof(ResultType),
		typeof(QueryHint),
		typeof(SearchProvider),
		typeof(QueryPersonalizationData),
		typeof(SortCollection),
		typeof(ReorderingRuleCollection),
		typeof(List<Guid>),
		typeof(SerializableSecureStoreCredentialCollection)
	};

	protected Dictionary<string, object> _Properties = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);

	public abstract object this[string key] { get; set; }

	internal Dictionary<string, object> InternalStorage => _Properties;

	public abstract bool ContainsKey(string key);

	public abstract bool TryGetValue(string key, out object value);

	public abstract IEnumerator<KeyValuePair<string, object>> GetEnumerator();

	IEnumerator IEnumerable.GetEnumerator()
	{
		return ((IEnumerable<KeyValuePair<string, object>>)this).GetEnumerator();
	}

	public bool IsSupported(Type type)
	{
		if (!type.IsPrimitive && !type.IsEnum && !WcfDefaultKnownTypes.Contains(type))
		{
			return ExplicitKnownTypes.Contains(type);
		}
		return true;
	}

	internal abstract void SetOnBag(string key, object value);

	internal abstract object GetFromBag(string key);

	internal abstract IDictionary<string, object> GetDictionaryForSerialization();

	internal abstract void InternalSet(string key, object value);

	internal abstract IEnumerable<KeyValuePair<string, object>> GetPropertiesUnrestricted();

	internal abstract void SetPropertyUnrestricted(string key, object value);

	internal static List<Type> GetExplicitKnownTypes()
	{
		return ExplicitKnownTypes;
	}

	internal static IEnumerable<Type> GetNonPrimitiveSupportedTypes()
	{
		return WcfDefaultKnownTypes.Concat(ExplicitKnownTypes);
	}
}
[DataContract]
[KnownType("GetExplicitKnownTypes")]
public class PropertyBag<T> : PropertyBag
{
	private static Dictionary<string, Action<T, object>> _setters;

	private static Dictionary<string, Func<T, object>> _getters;

	private static Dictionary<string, Func<T, object>> _gettersForSerialization;

	private static Dictionary<string, Func<T, object>> _allGetters;

	private static Dictionary<string, Action<T, object>> _allSetters;

	private static List<string> _forbiddenSetters;

	protected T _owner;

	public override object this[string key]
	{
		get
		{
			ValidateKey(key);
			if (_Getters.TryGetValue(key, out var value))
			{
				return value(_owner);
			}
			return _Properties[key];
		}
		set
		{
			if (_ForbiddenSetters.Contains(key))
			{
				throw new FieldAccessException(key + " is not accessible because its setter is protected or private.");
			}
			ValidateValue(value);
			InternalSet(key, value);
		}
	}

	protected static Dictionary<string, Action<T, object>> _Setters => _setters;

	protected static Dictionary<string, Func<T, object>> _Getters => _getters;

	protected static Dictionary<string, Func<T, object>> _GettersForSerialization => _gettersForSerialization;

	protected static Dictionary<string, Func<T, object>> _AllGetters => _allGetters;

	protected static Dictionary<string, Action<T, object>> _AllSetters => _allSetters;

	protected static List<string> _ForbiddenSetters => _forbiddenSetters;

	internal PropertyBag(T owner)
	{
		_owner = owner;
	}

	public override bool ContainsKey(string key)
	{
		if (!_Properties.ContainsKey(key))
		{
			return _Getters.ContainsKey(key);
		}
		return true;
	}

	public override bool TryGetValue(string key, out object value)
	{
		if (ContainsKey(key))
		{
			value = this[key];
			return true;
		}
		value = null;
		return false;
	}

	public override IEnumerator<KeyValuePair<string, object>> GetEnumerator()
	{
		foreach (KeyValuePair<string, object> pair in _Properties)
		{
			Dictionary<string, Func<T, object>> getters = _Getters;
			KeyValuePair<string, object> keyValuePair = pair;
			if (!getters.ContainsKey(keyValuePair.Key))
			{
				yield return pair;
			}
		}
		foreach (KeyValuePair<string, Func<T, object>> getter in _Getters)
		{
			KeyValuePair<string, Func<T, object>> keyValuePair2 = getter;
			string key = keyValuePair2.Key;
			KeyValuePair<string, Func<T, object>> keyValuePair3 = getter;
			yield return new KeyValuePair<string, object>(key, keyValuePair3.Value(_owner));
		}
	}

	public bool Remove(string key)
	{
		return _Properties.Remove(key);
	}

	protected static void ValidateKey(string key)
	{
		if (string.IsNullOrEmpty(key))
		{
			throw new ArgumentException("key is null or empty", "key");
		}
	}

	protected void ValidateValue(object value)
	{
		if (value != null && !IsSupported(value.GetType()))
		{
			throw new ArgumentException(string.Concat("value is of a unsupported Type ", value.GetType(), ". The supported types are the primitive ones plus ", string.Join(", ", from type in PropertyBag.GetNonPrimitiveSupportedTypes()
				select type.ToString()), "."), "value");
		}
	}

	internal override void SetOnBag(string key, object value)
	{
		ValidateKey(key);
		_Properties[key] = value;
	}

	internal override object GetFromBag(string key)
	{
		ValidateKey(key);
		return _Properties[key];
	}

	internal override IDictionary<string, object> GetDictionaryForSerialization()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		foreach (KeyValuePair<string, object> property in _Properties)
		{
			if (!dictionary.ContainsKey(property.Key))
			{
				dictionary.Add(property.Key, property.Value);
			}
		}
		foreach (KeyValuePair<string, Func<T, object>> item in _GettersForSerialization)
		{
			if (!dictionary.ContainsKey(item.Key))
			{
				dictionary.Add(item.Key, item.Value(_owner));
			}
		}
		return dictionary;
	}

	internal bool IsReadOnlyProperty(string key)
	{
		Action<T, object> value2;
		if (_Getters.TryGetValue(key, out var _))
		{
			return !_Setters.TryGetValue(key, out value2);
		}
		return false;
	}

	internal override void InternalSet(string key, object value)
	{
		ValidateKey(key);
		if (_Setters.TryGetValue(key, out var value2))
		{
			value2(_owner, value);
			return;
		}
		if (_Getters.TryGetValue(key, out var _))
		{
			throw new FieldAccessException($"Property '{key}' has a public getter but not setter");
		}
		_Properties[key] = value;
	}

	internal override IEnumerable<KeyValuePair<string, object>> GetPropertiesUnrestricted()
	{
		foreach (KeyValuePair<string, object> pair in _Properties)
		{
			Dictionary<string, Func<T, object>> allGetters = _AllGetters;
			KeyValuePair<string, object> keyValuePair = pair;
			if (!allGetters.ContainsKey(keyValuePair.Key))
			{
				yield return pair;
			}
		}
		foreach (KeyValuePair<string, Func<T, object>> getter in _AllGetters)
		{
			Dictionary<string, Action<T, object>> allSetters = _AllSetters;
			KeyValuePair<string, Func<T, object>> keyValuePair2 = getter;
			if (allSetters.ContainsKey(keyValuePair2.Key))
			{
				KeyValuePair<string, Func<T, object>> keyValuePair3 = getter;
				string key = keyValuePair3.Key;
				KeyValuePair<string, Func<T, object>> keyValuePair4 = getter;
				yield return new KeyValuePair<string, object>(key, keyValuePair4.Value(_owner));
			}
		}
	}

	internal override void SetPropertyUnrestricted(string key, object value)
	{
		ValidateKey(key);
		if (_AllSetters.TryGetValue(key, out var value2))
		{
			if (_AllGetters.ContainsKey(key))
			{
				value2(_owner, value);
			}
		}
		else
		{
			_Properties[key] = value;
		}
	}

	static PropertyBag()
	{
		_setters = new Dictionary<string, Action<T, object>>(StringComparer.OrdinalIgnoreCase);
		_getters = new Dictionary<string, Func<T, object>>(StringComparer.OrdinalIgnoreCase);
		_gettersForSerialization = new Dictionary<string, Func<T, object>>(StringComparer.OrdinalIgnoreCase);
		_allGetters = new Dictionary<string, Func<T, object>>(StringComparer.OrdinalIgnoreCase);
		_allSetters = new Dictionary<string, Action<T, object>>(StringComparer.OrdinalIgnoreCase);
		_forbiddenSetters = new List<string>();
		BuildGetterSetterDictionaries(_Getters, _Setters, _GettersForSerialization, _ForbiddenSetters, _AllGetters, _AllSetters);
	}

	internal static void BuildGetterSetterDictionaries(Dictionary<string, Func<T, object>> getters, Dictionary<string, Action<T, object>> setters, Dictionary<string, Func<T, object>> gettersForSerialization, List<string> forbiddenSetters, Dictionary<string, Func<T, object>> allGetters, Dictionary<string, Action<T, object>> allSetters)
	{
		PropertyInfo[] properties = typeof(T).GetProperties(BindingFlags.Instance | BindingFlags.Public);
		foreach (PropertyInfo propertyInfo in properties)
		{
			Func<T, object> func = MakeGetterDelegate(propertyInfo, includePrivate: true);
			if (func != null)
			{
				allGetters.Add(propertyInfo.Name, func);
			}
			Action<T, object> action = MakeSetterDelegate(propertyInfo, includePrivate: true);
			if (action != null)
			{
				allSetters.Add(propertyInfo.Name, action);
			}
			if (!ShouldIgnoreProperty(propertyInfo))
			{
				func = MakeGetterDelegate(propertyInfo);
				if (func != null)
				{
					getters.Add(propertyInfo.Name, func);
				}
				if (ShouldSerialize(propertyInfo))
				{
					gettersForSerialization.Add(propertyInfo.Name, func);
				}
				action = MakeSetterDelegate(propertyInfo);
				if (action != null)
				{
					setters.Add(propertyInfo.Name, action);
				}
				MethodInfo setMethod = propertyInfo.GetSetMethod(nonPublic: true);
				if (setMethod != null && (setMethod.IsPrivate || setMethod.IsFamily))
				{
					forbiddenSetters.Add(propertyInfo.Name);
				}
			}
		}
		PropertyInfo[] properties2 = typeof(T).GetProperties(BindingFlags.Instance | BindingFlags.NonPublic);
		foreach (PropertyInfo propertyInfo2 in properties2)
		{
			Func<T, object> func2 = MakeGetterDelegate(propertyInfo2, includePrivate: true);
			if (func2 != null)
			{
				allGetters.Add(propertyInfo2.Name, func2);
			}
			Action<T, object> action2 = MakeSetterDelegate(propertyInfo2, includePrivate: true);
			if (action2 != null)
			{
				allSetters.Add(propertyInfo2.Name, action2);
			}
			MethodInfo setMethod2 = propertyInfo2.GetSetMethod(nonPublic: true);
			if (setMethod2 != null)
			{
				forbiddenSetters.Add(propertyInfo2.Name);
			}
		}
	}

	private static bool ShouldIgnoreProperty(PropertyInfo property)
	{
		return Attribute.IsDefined(property, typeof(PropertyBagIgnoredAttribute));
	}

	private static bool ShouldSerialize(PropertyInfo property)
	{
		return Attribute.IsDefined(property, typeof(PropertyBagDataMemberAttribute));
	}

	private static Action<T, object> MakeSetterDelegate(PropertyInfo property, bool includePrivate = false)
	{
		MethodInfo setMethod = property.GetSetMethod(nonPublic: true);
		if (setMethod != null && (includePrivate || !setMethod.IsPrivate) && setMethod.GetParameters().Length == 1)
		{
			ParameterExpression parameterExpression = Expression.Parameter(typeof(T));
			ParameterExpression parameterExpression2 = Expression.Parameter(typeof(object));
			MethodCallExpression body = Expression.Call(parameterExpression, setMethod, Expression.Convert(parameterExpression2, property.PropertyType));
			return Expression.Lambda<Action<T, object>>(body, new ParameterExpression[2] { parameterExpression, parameterExpression2 }).Compile();
		}
		return null;
	}

	private static Func<T, object> MakeGetterDelegate(PropertyInfo property, bool includePrivate = false)
	{
		MethodInfo getMethod = property.GetGetMethod(nonPublic: true);
		if (getMethod != null && (includePrivate || !getMethod.IsPrivate) && getMethod.GetParameters().Length == 0)
		{
			ParameterExpression parameterExpression = Expression.Parameter(typeof(T));
			UnaryExpression body = Expression.Convert(Expression.Call(parameterExpression, getMethod), typeof(object));
			return Expression.Lambda<Func<T, object>>(body, new ParameterExpression[1] { parameterExpression }).Compile();
		}
		return null;
	}
}
