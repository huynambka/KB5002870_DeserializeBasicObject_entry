using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Owin.Infrastructure;

namespace Microsoft.Owin;

public class OwinResponse : IOwinResponse
{
	public virtual IDictionary<string, object> Environment { get; private set; }

	public virtual IOwinContext Context => new OwinContext(Environment);

	public virtual int StatusCode
	{
		get
		{
			return Get("owin.ResponseStatusCode", 200);
		}
		set
		{
			Set("owin.ResponseStatusCode", value);
		}
	}

	public virtual string ReasonPhrase
	{
		get
		{
			return Get<string>("owin.ResponseReasonPhrase");
		}
		set
		{
			Set("owin.ResponseReasonPhrase", value);
		}
	}

	public virtual string Protocol
	{
		get
		{
			return Get<string>("owin.ResponseProtocol");
		}
		set
		{
			Set("owin.ResponseProtocol", value);
		}
	}

	public virtual IHeaderDictionary Headers => new HeaderDictionary(RawHeaders);

	private IDictionary<string, string[]> RawHeaders => Get<IDictionary<string, string[]>>("owin.ResponseHeaders");

	public virtual ResponseCookieCollection Cookies => new ResponseCookieCollection(Headers);

	public virtual long? ContentLength
	{
		get
		{
			if (long.TryParse(OwinHelpers.GetHeader(RawHeaders, "Content-Length"), out var result))
			{
				return result;
			}
			return null;
		}
		set
		{
			if (value.HasValue)
			{
				OwinHelpers.SetHeader(RawHeaders, "Content-Length", value.Value.ToString(CultureInfo.InvariantCulture));
			}
			else
			{
				RawHeaders.Remove("Content-Length");
			}
		}
	}

	public virtual string ContentType
	{
		get
		{
			return OwinHelpers.GetHeader(RawHeaders, "Content-Type");
		}
		set
		{
			OwinHelpers.SetHeader(RawHeaders, "Content-Type", value);
		}
	}

	public virtual DateTimeOffset? Expires
	{
		get
		{
			if (DateTimeOffset.TryParse(OwinHelpers.GetHeader(RawHeaders, "Expires"), CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var result))
			{
				return result;
			}
			return null;
		}
		set
		{
			if (value.HasValue)
			{
				OwinHelpers.SetHeader(RawHeaders, "Expires", value.Value.ToString("r", CultureInfo.InvariantCulture));
			}
			else
			{
				RawHeaders.Remove("Expires");
			}
		}
	}

	public virtual string ETag
	{
		get
		{
			return OwinHelpers.GetHeader(RawHeaders, "ETag");
		}
		set
		{
			OwinHelpers.SetHeader(RawHeaders, "ETag", value);
		}
	}

	public virtual Stream Body
	{
		get
		{
			return Get<Stream>("owin.ResponseBody");
		}
		set
		{
			Set("owin.ResponseBody", value);
		}
	}

	public OwinResponse()
	{
		Environment = new Dictionary<string, object>(StringComparer.Ordinal)
		{
			["owin.RequestHeaders"] = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase),
			["owin.ResponseHeaders"] = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase)
		};
	}

	public OwinResponse(IDictionary<string, object> environment)
	{
		if (environment == null)
		{
			throw new ArgumentNullException("environment");
		}
		Environment = environment;
	}

	public virtual void OnSendingHeaders(Action<object> callback, object state)
	{
		Action<Action<object>, object> action = Get<Action<Action<object>, object>>("server.OnSendingHeaders");
		if (action == null)
		{
			throw new NotSupportedException(Resources.Exception_MissingOnSendingHeaders);
		}
		action(callback, state);
	}

	public virtual void Redirect(string location)
	{
		StatusCode = 302;
		OwinHelpers.SetHeader(RawHeaders, "Location", location);
	}

	public virtual void Write(string text)
	{
		Write(Encoding.UTF8.GetBytes(text));
	}

	public virtual void Write(byte[] data)
	{
		Write(data, 0, (data != null) ? data.Length : 0);
	}

	public virtual void Write(byte[] data, int offset, int count)
	{
		Body.Write(data, offset, count);
	}

	public virtual Task WriteAsync(string text)
	{
		return WriteAsync(text, CancellationToken.None);
	}

	public virtual Task WriteAsync(string text, CancellationToken token)
	{
		return WriteAsync(Encoding.UTF8.GetBytes(text), token);
	}

	public virtual Task WriteAsync(byte[] data)
	{
		return WriteAsync(data, CancellationToken.None);
	}

	public virtual Task WriteAsync(byte[] data, CancellationToken token)
	{
		return WriteAsync(data, 0, (data != null) ? data.Length : 0, token);
	}

	public virtual Task WriteAsync(byte[] data, int offset, int count, CancellationToken token)
	{
		return Body.WriteAsync(data, offset, count, token);
	}

	public virtual T Get<T>(string key)
	{
		return Get(key, default(T));
	}

	private T Get<T>(string key, T fallback)
	{
		if (!Environment.TryGetValue(key, out var value))
		{
			return fallback;
		}
		return (T)value;
	}

	public virtual IOwinResponse Set<T>(string key, T value)
	{
		Environment[key] = value;
		return this;
	}
}
