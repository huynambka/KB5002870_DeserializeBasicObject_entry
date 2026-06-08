using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Microsoft.Owin.BuilderProperties;

public struct AppProperties
{
	private readonly IDictionary<string, object> _dictionary;

	public string OwinVersion
	{
		get
		{
			return Get<string>("owin.Version");
		}
		set
		{
			Set("owin.Version", value);
		}
	}

	public Func<IDictionary<string, object>, Task> DefaultApp
	{
		get
		{
			return Get<Func<IDictionary<string, object>, Task>>("builder.DefaultApp");
		}
		set
		{
			Set("builder.DefaultApp", value);
		}
	}

	public Action<Delegate> AddSignatureConversionDelegate
	{
		get
		{
			return Get<Action<Delegate>>("builder.AddSignatureConversion");
		}
		set
		{
			Set("builder.AddSignatureConversion", value);
		}
	}

	public string AppName
	{
		get
		{
			return Get<string>("host.AppName");
		}
		set
		{
			Set("host.AppName", value);
		}
	}

	public TextWriter TraceOutput
	{
		get
		{
			return Get<TextWriter>("host.TraceOutput");
		}
		set
		{
			Set("host.TraceOutput", value);
		}
	}

	public CancellationToken OnAppDisposing
	{
		get
		{
			return Get<CancellationToken>("host.OnAppDisposing");
		}
		set
		{
			Set("host.OnAppDisposing", value);
		}
	}

	public AddressCollection Addresses
	{
		get
		{
			return new AddressCollection(Get<IList<IDictionary<string, object>>>("host.Addresses"));
		}
		set
		{
			Set("host.Addresses", value.List);
		}
	}

	public Capabilities Capabilities
	{
		get
		{
			return new Capabilities(Get<IDictionary<string, object>>("server.Capabilities"));
		}
		set
		{
			Set("server.Capabilities", value.Dictionary);
		}
	}

	public IDictionary<string, object> Dictionary => _dictionary;

	public AppProperties(IDictionary<string, object> dictionary)
	{
		_dictionary = dictionary;
	}

	public bool Equals(AppProperties other)
	{
		return object.Equals(_dictionary, other._dictionary);
	}

	public override bool Equals(object obj)
	{
		if (obj is AppProperties)
		{
			return Equals((AppProperties)obj);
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

	public static bool operator ==(AppProperties left, AppProperties right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(AppProperties left, AppProperties right)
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

	public AppProperties Set(string key, object value)
	{
		_dictionary[key] = value;
		return this;
	}
}
