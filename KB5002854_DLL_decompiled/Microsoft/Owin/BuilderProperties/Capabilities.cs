using System.Collections.Generic;

namespace Microsoft.Owin.BuilderProperties;

public struct Capabilities
{
	private readonly IDictionary<string, object> _dictionary;

	public IDictionary<string, object> Dictionary => _dictionary;

	public string SendFileVersion
	{
		get
		{
			return Get<string>("sendfile.Version");
		}
		set
		{
			Set("sendfile.Version", value);
		}
	}

	public string WebSocketVersion
	{
		get
		{
			return Get<string>("websocket.Version");
		}
		set
		{
			Set("websocket.Version", value);
		}
	}

	public Capabilities(IDictionary<string, object> dictionary)
	{
		_dictionary = dictionary;
	}

	public static Capabilities Create()
	{
		return new Capabilities(new Dictionary<string, object>());
	}

	public bool Equals(Capabilities other)
	{
		return object.Equals(_dictionary, other._dictionary);
	}

	public override bool Equals(object obj)
	{
		if (obj is Capabilities)
		{
			return Equals((Capabilities)obj);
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

	public static bool operator ==(Capabilities left, Capabilities right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(Capabilities left, Capabilities right)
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

	public Capabilities Set(string key, object value)
	{
		_dictionary[key] = value;
		return this;
	}
}
