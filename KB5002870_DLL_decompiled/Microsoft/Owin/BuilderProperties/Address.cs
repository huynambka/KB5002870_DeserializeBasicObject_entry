using System.Collections.Generic;

namespace Microsoft.Owin.BuilderProperties;

public struct Address
{
	private readonly IDictionary<string, object> _dictionary;

	public IDictionary<string, object> Dictionary => _dictionary;

	public string Scheme
	{
		get
		{
			return Get<string>("scheme");
		}
		set
		{
			Set("scheme", value);
		}
	}

	public string Host
	{
		get
		{
			return Get<string>("host");
		}
		set
		{
			Set("host", value);
		}
	}

	public string Port
	{
		get
		{
			return Get<string>("port");
		}
		set
		{
			Set("port", value);
		}
	}

	public string Path
	{
		get
		{
			return Get<string>("path");
		}
		set
		{
			Set("path", value);
		}
	}

	public Address(IDictionary<string, object> dictionary)
	{
		_dictionary = dictionary;
	}

	public Address(string scheme, string host, string port, string path)
		: this(new Dictionary<string, object>())
	{
		Scheme = scheme;
		Host = host;
		Port = port;
		Path = path;
	}

	public static Address Create()
	{
		return new Address(new Dictionary<string, object>());
	}

	public bool Equals(Address other)
	{
		return object.Equals(_dictionary, other._dictionary);
	}

	public override bool Equals(object obj)
	{
		if (obj is Address)
		{
			return Equals((Address)obj);
		}
		return false;
	}

	public override int GetHashCode()
	{
		if (_dictionary == null)
		{
			return 0;
		}
		return _dictionary.GetHashCode();
	}

	public static bool operator ==(Address left, Address right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(Address left, Address right)
	{
		return !left.Equals(right);
	}

	public T Get<T>(string key)
	{
		if (!_dictionary.TryGetValue(key, out var value))
		{
			return default(T);
		}
		return (T)value;
	}

	public Address Set(string key, object value)
	{
		_dictionary[key] = value;
		return this;
	}
}
