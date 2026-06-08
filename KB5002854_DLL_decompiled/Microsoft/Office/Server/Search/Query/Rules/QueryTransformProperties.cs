using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;

namespace Microsoft.Office.Server.Search.Query.Rules;

[DataContract]
[KnownType("GetExplicitKnownTypes")]
public sealed class QueryTransformProperties : PropertyBag<KeywordQueryProperties>
{
	private static List<string> _ForbiddenToOverrideProperties = new List<string> { "SiteId", "SearchApplicationId", "UrlZone", "Culture" };

	public override object this[string key]
	{
		get
		{
			PropertyBag<KeywordQueryProperties>.ValidateKey(key);
			if (_Properties.ContainsKey(key) && PropertyBag<KeywordQueryProperties>._Getters.ContainsKey(key))
			{
				Func<KeywordQueryProperties, object> func = PropertyBag<KeywordQueryProperties>._Getters[key];
				return func(_owner);
			}
			return _Properties[key];
		}
		set
		{
			ValidateKeyAndValue(key, value);
			InternalSet(key, value);
		}
	}

	public QueryTransformProperties()
		: base(new KeywordQueryProperties())
	{
	}

	public override bool ContainsKey(string key)
	{
		return _Properties.ContainsKey(key);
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
		foreach (KeyValuePair<string, object> property in _Properties)
		{
			yield return property;
		}
	}

	private void ValidateKeyAndValue(string key, object value)
	{
		if (_ForbiddenToOverrideProperties.Contains(key))
		{
			throw new ArgumentException("Property cannot be overriden", "key");
		}
		ValidateValue(value);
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
		return dictionary;
	}

	internal override void InternalSet(string key, object value)
	{
		PropertyBag<KeywordQueryProperties>.ValidateKey(key);
		Action<KeywordQueryProperties, object> value2 = null;
		try
		{
			if (PropertyBag<KeywordQueryProperties>._Setters.TryGetValue(key, out value2))
			{
				value2(_owner, value);
				Func<KeywordQueryProperties, object> func = PropertyBag<KeywordQueryProperties>._Getters[key];
				_Properties[key] = func(_owner);
			}
			else
			{
				_Properties[key] = value;
			}
		}
		catch (InvalidCastException)
		{
			if ((key.Equals("SelectProperties", StringComparison.Ordinal) || key.Equals("HitHighlightedProperties", StringComparison.Ordinal)) && value is object[] && value2 != null)
			{
				object[] source = value as object[];
				StringCollection stringCollection = new StringCollection();
				stringCollection.AddRange(source.Cast<string>().ToArray());
				value2(_owner, stringCollection);
				return;
			}
			throw;
		}
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (KeyValuePair<string, object> property in _Properties)
		{
			stringBuilder.Append("Key:" + property.Key);
			stringBuilder.Append("Value:");
			stringBuilder.Append(property.Value);
		}
		return stringBuilder.ToString();
	}
}
