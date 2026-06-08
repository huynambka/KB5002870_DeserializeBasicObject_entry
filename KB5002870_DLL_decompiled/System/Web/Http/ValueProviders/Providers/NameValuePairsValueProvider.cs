using System.Collections.Generic;
using System.Globalization;

namespace System.Web.Http.ValueProviders.Providers;

public class NameValuePairsValueProvider : IEnumerableValueProvider, IValueProvider
{
	private readonly CultureInfo _culture;

	private PrefixContainer _prefixContainer;

	private Dictionary<string, object> _values;

	private readonly Lazy<Dictionary<string, object>> _lazyValues;

	internal CultureInfo Culture => _culture;

	private PrefixContainer PrefixContainer
	{
		get
		{
			if (_prefixContainer == null)
			{
				_prefixContainer = new PrefixContainer(Values.Keys);
			}
			return _prefixContainer;
		}
	}

	private Dictionary<string, object> Values
	{
		get
		{
			if (_values == null)
			{
				_values = _lazyValues.Value;
			}
			return _values;
		}
	}

	public NameValuePairsValueProvider(IEnumerable<KeyValuePair<string, string>> values, CultureInfo culture)
	{
		if (values == null)
		{
			throw Error.ArgumentNull("values");
		}
		_values = InitializeValues(values);
		_culture = culture;
	}

	public NameValuePairsValueProvider(Func<IEnumerable<KeyValuePair<string, string>>> valuesFactory, CultureInfo culture)
	{
		if (valuesFactory == null)
		{
			throw Error.ArgumentNull("valuesFactory");
		}
		_lazyValues = new Lazy<Dictionary<string, object>>(() => InitializeValues(valuesFactory()), isThreadSafe: true);
		_culture = culture;
	}

	public NameValuePairsValueProvider(IDictionary<string, object> values, CultureInfo culture)
	{
		if (values == null)
		{
			throw Error.ArgumentNull("values");
		}
		_values = InitializeValues(values);
		_culture = culture;
	}

	private static Dictionary<string, object> InitializeValues<T>(IEnumerable<KeyValuePair<string, T>> nameValuePairs) where T : class
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
		if (nameValuePairs is KeyValuePair<string, string>[] array && array.Length == 0)
		{
			return dictionary;
		}
		if (nameValuePairs is Dictionary<string, object> { Count: 0 })
		{
			return dictionary;
		}
		foreach (KeyValuePair<string, T> nameValuePair in nameValuePairs)
		{
			string key = nameValuePair.Key;
			if (dictionary.TryGetValue(key, out var value))
			{
				if (!(value is List<T> list))
				{
					dictionary[key] = new List<T>
					{
						value as T,
						nameValuePair.Value
					};
				}
				else
				{
					list.Add(nameValuePair.Value);
				}
			}
			else
			{
				dictionary[key] = nameValuePair.Value;
			}
		}
		return dictionary;
	}

	public virtual bool ContainsPrefix(string prefix)
	{
		return PrefixContainer.ContainsPrefix(prefix);
	}

	public virtual IDictionary<string, string> GetKeysFromPrefix(string prefix)
	{
		if (prefix == null)
		{
			throw Error.ArgumentNull("prefix");
		}
		return PrefixContainer.GetKeysFromPrefix(prefix);
	}

	public virtual ValueProviderResult GetValue(string key)
	{
		if (key == null)
		{
			throw Error.ArgumentNull("key");
		}
		if (Values.TryGetValue(key, out var value))
		{
			return new ValueProviderResult(value, GetAttemptedValue(value), _culture);
		}
		return null;
	}

	private static string GetAttemptedValue(object value)
	{
		if (!(value is List<string> values))
		{
			return value as string;
		}
		return string.Join(",", values);
	}
}
