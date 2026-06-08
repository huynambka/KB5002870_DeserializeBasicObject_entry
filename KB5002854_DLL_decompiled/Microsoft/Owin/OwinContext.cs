using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Owin.Security;

namespace Microsoft.Owin;

public class OwinContext : IOwinContext
{
	public virtual IOwinRequest Request { get; private set; }

	public virtual IOwinResponse Response { get; private set; }

	public IAuthenticationManager Authentication => new AuthenticationManager(this);

	public virtual IDictionary<string, object> Environment { get; private set; }

	public virtual TextWriter TraceOutput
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

	public OwinContext()
	{
		IDictionary<string, object> environment = new Dictionary<string, object>(StringComparer.Ordinal)
		{
			["owin.RequestHeaders"] = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase),
			["owin.ResponseHeaders"] = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase)
		};
		Environment = environment;
		Request = new OwinRequest(environment);
		Response = new OwinResponse(environment);
	}

	public OwinContext(IDictionary<string, object> environment)
	{
		if (environment == null)
		{
			throw new ArgumentNullException("environment");
		}
		Environment = environment;
		Request = new OwinRequest(environment);
		Response = new OwinResponse(environment);
	}

	public virtual T Get<T>(string key)
	{
		if (!Environment.TryGetValue(key, out var value))
		{
			return default(T);
		}
		return (T)value;
	}

	public virtual IOwinContext Set<T>(string key, T value)
	{
		Environment[key] = value;
		return this;
	}
}
