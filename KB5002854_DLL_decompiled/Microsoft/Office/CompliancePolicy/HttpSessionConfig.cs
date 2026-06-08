using System;
using System.IO;
using System.Net;
using System.Net.Cache;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Security.Principal;

namespace Microsoft.Office.CompliancePolicy;

internal sealed class HttpSessionConfig
{
	private const int MaxETagLengthValue = 64;

	private bool allowAutoRedirect;

	private AuthenticationLevel authenticationLevel;

	private RequestCachePolicy cachePolicy;

	private ICredentials credentials;

	private int defaultMaximumErrorResponseLength;

	private DateTime? ifModifiedSince;

	private TokenImpersonationLevel impersonationLevel;

	private bool keepAlive;

	private int maximumAutomaticRedirections;

	private int maximumResponseHeadersLength;

	private string method;

	private bool pipelined;

	private bool preAuthenticate;

	private Version protocolVersion;

	private IWebProxy proxy;

	private int timeout;

	private bool unsafeAuthenticatedConnectionSharing;

	private string userAgent;

	private long maximumResponseBodyLength;

	private string ifNoneMatch;

	private string ifHeader;

	private ExecutionLog protocolLog;

	private WebHeaderCollection headers;

	private X509CertificateCollection clientCertificates;

	private string contentType;

	private CookieContainer cookieContainer;

	private Stream requestStream;

	private int? rows;

	private string accept;

	private bool? expect100Continue;

	private bool readWebExceptionResponseStream;

	public bool AllowAutoRedirect
	{
		get
		{
			return allowAutoRedirect;
		}
		set
		{
			allowAutoRedirect = value;
		}
	}

	public AuthenticationLevel AuthenticationLevel
	{
		get
		{
			return authenticationLevel;
		}
		set
		{
			authenticationLevel = value;
		}
	}

	public RequestCachePolicy CachePolicy
	{
		get
		{
			return cachePolicy;
		}
		set
		{
			cachePolicy = value;
		}
	}

	public ICredentials Credentials
	{
		get
		{
			return credentials;
		}
		set
		{
			credentials = value;
		}
	}

	public int DefaultMaximumErrorResponseLength
	{
		get
		{
			return defaultMaximumErrorResponseLength;
		}
		set
		{
			ArgumentValidator.ThrowIfOutOfRange("DefaultMaximumErrorResponseLength", value, -1, int.MaxValue);
			defaultMaximumErrorResponseLength = value;
		}
	}

	public DateTime? IfModifiedSince
	{
		get
		{
			return ifModifiedSince;
		}
		set
		{
			ifModifiedSince = value;
		}
	}

	public TokenImpersonationLevel ImpersonationLevel
	{
		get
		{
			return impersonationLevel;
		}
		set
		{
			impersonationLevel = value;
		}
	}

	public bool KeepAlive
	{
		get
		{
			return keepAlive;
		}
		set
		{
			keepAlive = value;
		}
	}

	public int MaximumAutomaticRedirections
	{
		get
		{
			return maximumAutomaticRedirections;
		}
		set
		{
			ArgumentValidator.ThrowIfOutOfRange("MaximumAutomaticRedirections", value, 1, int.MaxValue);
			maximumAutomaticRedirections = value;
		}
	}

	public int MaximumResponseHeadersLength
	{
		get
		{
			return maximumResponseHeadersLength;
		}
		set
		{
			ArgumentValidator.ThrowIfOutOfRange("MaximumResponseHeadersLength", value, -1, int.MaxValue);
			maximumResponseHeadersLength = value;
		}
	}

	public string Method
	{
		get
		{
			return method;
		}
		set
		{
			ArgumentValidator.ThrowIfNull("Method", value);
			ThrowIfMethodNotImplemented(value);
			method = value;
		}
	}

	public bool Pipelined
	{
		get
		{
			return pipelined;
		}
		set
		{
			pipelined = value;
		}
	}

	public bool PreAuthenticate
	{
		get
		{
			return preAuthenticate;
		}
		set
		{
			preAuthenticate = value;
		}
	}

	public Version ProtocolVersion
	{
		get
		{
			return protocolVersion;
		}
		set
		{
			ThrowIfInvalidProtocolVersion("ProtocolVersion", value);
			protocolVersion = value;
		}
	}

	public IWebProxy Proxy
	{
		get
		{
			return proxy;
		}
		set
		{
			ArgumentValidator.ThrowIfNull("Proxy", value);
			proxy = value;
		}
	}

	public int Timeout
	{
		get
		{
			return timeout;
		}
		set
		{
			ArgumentValidator.ThrowIfOutOfRange("Timeout", value, -1, int.MaxValue);
			timeout = value;
		}
	}

	public bool UnsafeAuthenticatedConnectionSharing
	{
		get
		{
			return unsafeAuthenticatedConnectionSharing;
		}
		set
		{
			unsafeAuthenticatedConnectionSharing = value;
		}
	}

	public string UserAgent
	{
		get
		{
			return userAgent;
		}
		set
		{
			userAgent = value;
		}
	}

	public long MaximumResponseBodyLength
	{
		get
		{
			return maximumResponseBodyLength;
		}
		set
		{
			ArgumentValidator.ThrowIfOutOfRange("MaximumResponseBodyLength", value, -1L, long.MaxValue);
			maximumResponseBodyLength = value;
		}
	}

	public string IfNoneMatch
	{
		get
		{
			return ifNoneMatch;
		}
		set
		{
			ifNoneMatch = value;
		}
	}

	public string IfHeader
	{
		get
		{
			return ifHeader;
		}
		set
		{
			ifHeader = value;
		}
	}

	public int MaxETagLength => 64;

	public ExecutionLog ProtocolLog
	{
		get
		{
			return protocolLog;
		}
		set
		{
			protocolLog = value;
		}
	}

	public WebHeaderCollection Headers
	{
		get
		{
			return headers;
		}
		set
		{
			headers = value;
		}
	}

	public X509CertificateCollection ClientCertificates
	{
		get
		{
			return clientCertificates;
		}
		set
		{
			clientCertificates = value;
		}
	}

	public string ContentType
	{
		get
		{
			return contentType;
		}
		set
		{
			contentType = value;
		}
	}

	public CookieContainer CookieContainer
	{
		get
		{
			return cookieContainer;
		}
		set
		{
			cookieContainer = value;
		}
	}

	public Stream RequestStream
	{
		get
		{
			return requestStream;
		}
		set
		{
			requestStream = value;
		}
	}

	public int? Rows
	{
		get
		{
			return rows;
		}
		set
		{
			rows = value;
		}
	}

	public string Accept
	{
		get
		{
			return accept;
		}
		set
		{
			accept = value;
		}
	}

	public bool? Expect100Continue
	{
		get
		{
			return expect100Continue;
		}
		set
		{
			expect100Continue = value;
		}
	}

	public bool ReadWebExceptionResponseStream
	{
		get
		{
			return readWebExceptionResponseStream;
		}
		set
		{
			readWebExceptionResponseStream = value;
		}
	}

	public HttpSessionConfig()
	{
		allowAutoRedirect = true;
		authenticationLevel = AuthenticationLevel.MutualAuthRequested;
		cachePolicy = new HttpRequestCachePolicy(HttpRequestCacheLevel.NoCacheNoStore);
		credentials = CredentialCache.DefaultNetworkCredentials;
		defaultMaximumErrorResponseLength = 64;
		impersonationLevel = TokenImpersonationLevel.None;
		keepAlive = true;
		maximumAutomaticRedirections = 50;
		maximumResponseHeadersLength = 64;
		method = "GET";
		pipelined = true;
		protocolVersion = HttpVersion.Version11;
		proxy = WebRequest.DefaultWebProxy;
		timeout = 100000;
		userAgent = "MicrosoftExchangeServer-HttpClient";
		maximumResponseBodyLength = 6291456L;
		expect100Continue = null;
	}

	public HttpSessionConfig(int timeout)
		: this()
	{
		Timeout = timeout;
	}

	public HttpSessionConfig(IWebProxy proxy, ExecutionLog protocolLog)
		: this()
	{
		Proxy = proxy;
		ProtocolLog = protocolLog;
	}

	private static void ThrowIfInvalidProtocolVersion(string name, Version protocolVersion)
	{
		if (protocolVersion != HttpVersion.Version10 && protocolVersion != HttpVersion.Version11)
		{
			throw new ArgumentException("The HTTP version is set to a value other than 1.0 or 1.1.", name);
		}
	}

	private static void ThrowIfMethodNotImplemented(string method)
	{
		if (!string.Equals(method, "BPROPPATCH", StringComparison.OrdinalIgnoreCase) && !string.Equals(method, "DELETE", StringComparison.OrdinalIgnoreCase) && !string.Equals(method, "GET", StringComparison.OrdinalIgnoreCase) && !string.Equals(method, "HEAD", StringComparison.OrdinalIgnoreCase) && !string.Equals(method, "LOCK", StringComparison.OrdinalIgnoreCase) && !string.Equals(method, "MKCOL", StringComparison.OrdinalIgnoreCase) && !string.Equals(method, "MOVE", StringComparison.OrdinalIgnoreCase) && !string.Equals(method, "POST", StringComparison.OrdinalIgnoreCase) && !string.Equals(method, "PROPFIND", StringComparison.OrdinalIgnoreCase) && !string.Equals(method, "PROPPATCH", StringComparison.OrdinalIgnoreCase) && !string.Equals(method, "PUT", StringComparison.OrdinalIgnoreCase) && !string.Equals(method, "SEARCH", StringComparison.OrdinalIgnoreCase) && !string.Equals(method, "UNLOCK", StringComparison.OrdinalIgnoreCase))
		{
			throw new NotImplementedException("Only BPROPPATCH, DELETE, GET, HEAD, LOCK, MKCOL, MOVE, POST, PROPFIND, PROPPATCH, PUT, SEARCH and UNLOCK request methods are implemented.");
		}
	}
}
