using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Security.Principal;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Web.Routing;
using Microsoft.Owin.Host.SystemWeb.IntegratedPipeline;

namespace Microsoft.Owin.Host.SystemWeb.CallEnvironment;

[GeneratedCode("TextTemplatingFileGenerator", "")]
internal sealed class AspNetDictionary : IDictionary<string, object>, ICollection<KeyValuePair<string, object>>, IEnumerable<KeyValuePair<string, object>>, IEnumerable
{
	internal interface IPropertySource
	{
		CancellationToken GetCallCancelled();

		string GetRequestProtocol();

		string GetRequestScheme();

		string GetRequestQueryString();

		Stream GetRequestBody();

		string GetRequestId();

		bool TryGetDisableRequestBuffering(ref Action value);

		int GetResponseStatusCode();

		void SetResponseStatusCode(int value);

		string GetResponseReasonPhrase();

		void SetResponseReasonPhrase(string value);

		Stream GetResponseBody();

		Action GetDisableResponseBuffering();

		bool TryGetHostAppMode(ref string value);

		CancellationToken GetOnAppDisposing();

		IPrincipal GetServerUser();

		void SetServerUser(IPrincipal value);

		string GetServerRemoteIpAddress();

		string GetServerRemotePort();

		string GetServerLocalIpAddress();

		string GetServerLocalPort();

		bool GetServerIsLocal();

		bool TryGetClientCert(ref X509Certificate value);

		bool TryGetLoadClientCert(ref Func<Task> value);

		Func<string, long, long?, CancellationToken, Task> GetSendFileAsync();

		bool TryGetWebSocketAccept(ref Action<IDictionary<string, object>, Func<IDictionary<string, object>, Task>> value);
	}

	private static readonly IDictionary<string, object> WeakNilEnvironment = new NilDictionary();

	private readonly IPropertySource _propertySource;

	private IDictionary<string, object> _extra = WeakNilEnvironment;

	private uint _flag0 = 4267294358u;

	private uint _flag1 = 3u;

	private uint _initFlag0 = 4267294358u;

	private uint _initFlag1 = 3u;

	private string _OwinVersion;

	private CancellationToken _CallCancelled;

	private string _RequestProtocol;

	private string _RequestMethod;

	private string _RequestScheme;

	private string _RequestPathBase;

	private string _RequestPath;

	private string _RequestQueryString;

	private IDictionary<string, string[]> _RequestHeaders;

	private Stream _RequestBody;

	private string _RequestId;

	private Action _DisableRequestBuffering;

	private IDictionary<string, string[]> _ResponseHeaders;

	private Stream _ResponseBody;

	private Action _DisableResponseBuffering;

	private TextWriter _HostTraceOutput;

	private string _HostAppName;

	private string _HostAppMode;

	private CancellationToken _OnAppDisposing;

	private Action _DisableResponseCompression;

	private Action<Action<object>, object> _OnSendingHeaders;

	private IDictionary<string, object> _ServerCapabilities;

	private string _ServerRemoteIpAddress;

	private string _ServerRemotePort;

	private string _ServerLocalIpAddress;

	private string _ServerLocalPort;

	private bool _ServerIsLocal;

	private X509Certificate _ClientCert;

	private Func<Task> _LoadClientCert;

	private Func<string, long, long?, CancellationToken, Task> _SendFileAsync;

	private Action<IDictionary<string, object>, Func<IDictionary<string, object>, Task>> _WebSocketAccept;

	private IntegratedPipelineContext _IntegratedPipelineContext;

	private string _IntegratedPipelineStage;

	private RequestContext _RequestContext;

	private HttpContextBase _HttpContextBase;

	internal IDictionary<string, object> Extra => _extra;

	private IDictionary<string, object> StrongExtra
	{
		get
		{
			if (_extra == WeakNilEnvironment)
			{
				Interlocked.CompareExchange(ref _extra, new Dictionary<string, object>(), WeakNilEnvironment);
			}
			return _extra;
		}
	}

	object IDictionary<string, object>.this[string key]
	{
		get
		{
			if (!PropertiesTryGetValue(key, out var value))
			{
				return Extra[key];
			}
			return value;
		}
		set
		{
			if (!PropertiesTrySetValue(key, value))
			{
				StrongExtra[key] = value;
			}
		}
	}

	ICollection<string> IDictionary<string, object>.Keys => PropertiesKeys().Concat(Extra.Keys).ToArray();

	ICollection<object> IDictionary<string, object>.Values => PropertiesValues().Concat(Extra.Values).ToArray();

	int ICollection<KeyValuePair<string, object>>.Count => PropertiesKeys().Count() + Extra.Count;

	bool ICollection<KeyValuePair<string, object>>.IsReadOnly => false;

	internal string OwinVersion
	{
		get
		{
			return _OwinVersion;
		}
		set
		{
			_flag0 |= 1u;
			_OwinVersion = value;
		}
	}

	internal CancellationToken CallCancelled
	{
		get
		{
			if ((_initFlag0 & 2) != 0)
			{
				_CallCancelled = _propertySource.GetCallCancelled();
				_initFlag0 &= 4294967293u;
			}
			return _CallCancelled;
		}
		set
		{
			_initFlag0 &= 4294967293u;
			_flag0 |= 2u;
			_CallCancelled = value;
		}
	}

	internal string RequestProtocol
	{
		get
		{
			if ((_initFlag0 & 4) != 0)
			{
				_RequestProtocol = _propertySource.GetRequestProtocol();
				_initFlag0 &= 4294967291u;
			}
			return _RequestProtocol;
		}
		set
		{
			_initFlag0 &= 4294967291u;
			_flag0 |= 4u;
			_RequestProtocol = value;
		}
	}

	internal string RequestMethod
	{
		get
		{
			return _RequestMethod;
		}
		set
		{
			_flag0 |= 8u;
			_RequestMethod = value;
		}
	}

	internal string RequestScheme
	{
		get
		{
			if ((_initFlag0 & 0x10) != 0)
			{
				_RequestScheme = _propertySource.GetRequestScheme();
				_initFlag0 &= 4294967279u;
			}
			return _RequestScheme;
		}
		set
		{
			_initFlag0 &= 4294967279u;
			_flag0 |= 16u;
			_RequestScheme = value;
		}
	}

	internal string RequestPathBase
	{
		get
		{
			return _RequestPathBase;
		}
		set
		{
			_flag0 |= 32u;
			_RequestPathBase = value;
		}
	}

	internal string RequestPath
	{
		get
		{
			return _RequestPath;
		}
		set
		{
			_flag0 |= 64u;
			_RequestPath = value;
		}
	}

	internal string RequestQueryString
	{
		get
		{
			if ((_initFlag0 & 0x80) != 0)
			{
				_RequestQueryString = _propertySource.GetRequestQueryString();
				_initFlag0 &= 4294967167u;
			}
			return _RequestQueryString;
		}
		set
		{
			_initFlag0 &= 4294967167u;
			_flag0 |= 128u;
			_RequestQueryString = value;
		}
	}

	internal IDictionary<string, string[]> RequestHeaders
	{
		get
		{
			return _RequestHeaders;
		}
		set
		{
			_flag0 |= 256u;
			_RequestHeaders = value;
		}
	}

	internal Stream RequestBody
	{
		get
		{
			if ((_initFlag0 & 0x200) != 0)
			{
				_RequestBody = _propertySource.GetRequestBody();
				_initFlag0 &= 4294966783u;
			}
			return _RequestBody;
		}
		set
		{
			_initFlag0 &= 4294966783u;
			_flag0 |= 512u;
			_RequestBody = value;
		}
	}

	internal string RequestId
	{
		get
		{
			if ((_initFlag0 & 0x400) != 0)
			{
				_RequestId = _propertySource.GetRequestId();
				_initFlag0 &= 4294966271u;
			}
			return _RequestId;
		}
		set
		{
			_initFlag0 &= 4294966271u;
			_flag0 |= 1024u;
			_RequestId = value;
		}
	}

	internal Action DisableRequestBuffering
	{
		get
		{
			if ((_initFlag0 & 0x800) != 0)
			{
				InitPropertyDisableRequestBuffering();
			}
			return _DisableRequestBuffering;
		}
		set
		{
			_initFlag0 &= 4294965247u;
			_flag0 |= 2048u;
			_DisableRequestBuffering = value;
		}
	}

	internal int ResponseStatusCode
	{
		get
		{
			return _propertySource.GetResponseStatusCode();
		}
		set
		{
			_propertySource.SetResponseStatusCode(value);
		}
	}

	internal string ResponseReasonPhrase
	{
		get
		{
			return _propertySource.GetResponseReasonPhrase();
		}
		set
		{
			_propertySource.SetResponseReasonPhrase(value);
		}
	}

	internal IDictionary<string, string[]> ResponseHeaders
	{
		get
		{
			return _ResponseHeaders;
		}
		set
		{
			_flag0 |= 16384u;
			_ResponseHeaders = value;
		}
	}

	internal Stream ResponseBody
	{
		get
		{
			if ((_initFlag0 & 0x8000) != 0)
			{
				_ResponseBody = _propertySource.GetResponseBody();
				_initFlag0 &= 4294934527u;
			}
			return _ResponseBody;
		}
		set
		{
			_initFlag0 &= 4294934527u;
			_flag0 |= 32768u;
			_ResponseBody = value;
		}
	}

	internal Action DisableResponseBuffering
	{
		get
		{
			if ((_initFlag0 & 0x10000) != 0)
			{
				_DisableResponseBuffering = _propertySource.GetDisableResponseBuffering();
				_initFlag0 &= 4294901759u;
			}
			return _DisableResponseBuffering;
		}
		set
		{
			_initFlag0 &= 4294901759u;
			_flag0 |= 65536u;
			_DisableResponseBuffering = value;
		}
	}

	internal TextWriter HostTraceOutput
	{
		get
		{
			return _HostTraceOutput;
		}
		set
		{
			_flag0 |= 131072u;
			_HostTraceOutput = value;
		}
	}

	internal string HostAppName
	{
		get
		{
			return _HostAppName;
		}
		set
		{
			_flag0 |= 262144u;
			_HostAppName = value;
		}
	}

	internal string HostAppMode
	{
		get
		{
			if ((_initFlag0 & 0x80000) != 0)
			{
				InitPropertyHostAppMode();
			}
			return _HostAppMode;
		}
		set
		{
			_initFlag0 &= 4294443007u;
			_flag0 |= 524288u;
			_HostAppMode = value;
		}
	}

	internal CancellationToken OnAppDisposing
	{
		get
		{
			if ((_initFlag0 & 0x100000) != 0)
			{
				_OnAppDisposing = _propertySource.GetOnAppDisposing();
				_initFlag0 &= 4293918719u;
			}
			return _OnAppDisposing;
		}
		set
		{
			_initFlag0 &= 4293918719u;
			_flag0 |= 1048576u;
			_OnAppDisposing = value;
		}
	}

	internal Action DisableResponseCompression
	{
		get
		{
			return _DisableResponseCompression;
		}
		set
		{
			_flag0 |= 2097152u;
			_DisableResponseCompression = value;
		}
	}

	internal IPrincipal ServerUser
	{
		get
		{
			return _propertySource.GetServerUser();
		}
		set
		{
			_propertySource.SetServerUser(value);
		}
	}

	internal Action<Action<object>, object> OnSendingHeaders
	{
		get
		{
			return _OnSendingHeaders;
		}
		set
		{
			_flag0 |= 8388608u;
			_OnSendingHeaders = value;
		}
	}

	internal IDictionary<string, object> ServerCapabilities
	{
		get
		{
			return _ServerCapabilities;
		}
		set
		{
			_flag0 |= 16777216u;
			_ServerCapabilities = value;
		}
	}

	internal string ServerRemoteIpAddress
	{
		get
		{
			if ((_initFlag0 & 0x2000000) != 0)
			{
				_ServerRemoteIpAddress = _propertySource.GetServerRemoteIpAddress();
				_initFlag0 &= 4261412863u;
			}
			return _ServerRemoteIpAddress;
		}
		set
		{
			_initFlag0 &= 4261412863u;
			_flag0 |= 33554432u;
			_ServerRemoteIpAddress = value;
		}
	}

	internal string ServerRemotePort
	{
		get
		{
			if ((_initFlag0 & 0x4000000) != 0)
			{
				_ServerRemotePort = _propertySource.GetServerRemotePort();
				_initFlag0 &= 4227858431u;
			}
			return _ServerRemotePort;
		}
		set
		{
			_initFlag0 &= 4227858431u;
			_flag0 |= 67108864u;
			_ServerRemotePort = value;
		}
	}

	internal string ServerLocalIpAddress
	{
		get
		{
			if ((_initFlag0 & 0x8000000) != 0)
			{
				_ServerLocalIpAddress = _propertySource.GetServerLocalIpAddress();
				_initFlag0 &= 4160749567u;
			}
			return _ServerLocalIpAddress;
		}
		set
		{
			_initFlag0 &= 4160749567u;
			_flag0 |= 134217728u;
			_ServerLocalIpAddress = value;
		}
	}

	internal string ServerLocalPort
	{
		get
		{
			if ((_initFlag0 & 0x10000000) != 0)
			{
				_ServerLocalPort = _propertySource.GetServerLocalPort();
				_initFlag0 &= 4026531839u;
			}
			return _ServerLocalPort;
		}
		set
		{
			_initFlag0 &= 4026531839u;
			_flag0 |= 268435456u;
			_ServerLocalPort = value;
		}
	}

	internal bool ServerIsLocal
	{
		get
		{
			if ((_initFlag0 & 0x20000000) != 0)
			{
				_ServerIsLocal = _propertySource.GetServerIsLocal();
				_initFlag0 &= 3758096383u;
			}
			return _ServerIsLocal;
		}
		set
		{
			_initFlag0 &= 3758096383u;
			_flag0 |= 536870912u;
			_ServerIsLocal = value;
		}
	}

	internal X509Certificate ClientCert
	{
		get
		{
			if ((_initFlag0 & 0x40000000) != 0)
			{
				InitPropertyClientCert();
			}
			return _ClientCert;
		}
		set
		{
			_initFlag0 &= 3221225471u;
			_flag0 |= 1073741824u;
			_ClientCert = value;
		}
	}

	internal Func<Task> LoadClientCert
	{
		get
		{
			if ((_initFlag0 & 0x80000000u) != 0)
			{
				InitPropertyLoadClientCert();
			}
			return _LoadClientCert;
		}
		set
		{
			_initFlag0 &= 2147483647u;
			_flag0 |= 2147483648u;
			_LoadClientCert = value;
		}
	}

	internal Func<string, long, long?, CancellationToken, Task> SendFileAsync
	{
		get
		{
			if ((_initFlag1 & 1) != 0)
			{
				_SendFileAsync = _propertySource.GetSendFileAsync();
				_initFlag1 &= 4294967294u;
			}
			return _SendFileAsync;
		}
		set
		{
			_initFlag1 &= 4294967294u;
			_flag1 |= 1u;
			_SendFileAsync = value;
		}
	}

	internal Action<IDictionary<string, object>, Func<IDictionary<string, object>, Task>> WebSocketAccept
	{
		get
		{
			if ((_initFlag1 & 2) != 0)
			{
				InitPropertyWebSocketAccept();
			}
			return _WebSocketAccept;
		}
		set
		{
			_initFlag1 &= 4294967293u;
			_flag1 |= 2u;
			_WebSocketAccept = value;
		}
	}

	internal IntegratedPipelineContext IntegratedPipelineContext
	{
		get
		{
			return _IntegratedPipelineContext;
		}
		set
		{
			_flag1 |= 4u;
			_IntegratedPipelineContext = value;
		}
	}

	internal string IntegratedPipelineStage
	{
		get
		{
			return _IntegratedPipelineStage;
		}
		set
		{
			_flag1 |= 8u;
			_IntegratedPipelineStage = value;
		}
	}

	internal RequestContext RequestContext
	{
		get
		{
			return _RequestContext;
		}
		set
		{
			_flag1 |= 16u;
			_RequestContext = value;
		}
	}

	internal HttpContextBase HttpContextBase
	{
		get
		{
			return _HttpContextBase;
		}
		set
		{
			_flag1 |= 32u;
			_HttpContextBase = value;
		}
	}

	internal AspNetDictionary(IPropertySource propertySource)
	{
		_propertySource = propertySource;
	}

	void IDictionary<string, object>.Add(string key, object value)
	{
		if (!PropertiesTrySetValue(key, value))
		{
			StrongExtra.Add(key, value);
		}
	}

	bool IDictionary<string, object>.ContainsKey(string key)
	{
		if (!PropertiesContainsKey(key))
		{
			return Extra.ContainsKey(key);
		}
		return true;
	}

	bool IDictionary<string, object>.Remove(string key)
	{
		if (!PropertiesTryRemove(key))
		{
			return Extra.Remove(key);
		}
		return true;
	}

	public bool TryGetValue(string key, out object value)
	{
		if (!PropertiesTryGetValue(key, out value))
		{
			return Extra.TryGetValue(key, out value);
		}
		return true;
	}

	void ICollection<KeyValuePair<string, object>>.Add(KeyValuePair<string, object> item)
	{
		((IDictionary<string, object>)this).Add(item.Key, item.Value);
	}

	void ICollection<KeyValuePair<string, object>>.Clear()
	{
		foreach (string item in PropertiesKeys())
		{
			PropertiesTryRemove(item);
		}
		Extra.Clear();
	}

	bool ICollection<KeyValuePair<string, object>>.Contains(KeyValuePair<string, object> item)
	{
		if (((IDictionary<string, object>)this).TryGetValue(item.Key, out object value))
		{
			return object.Equals(value, item.Value);
		}
		return false;
	}

	void ICollection<KeyValuePair<string, object>>.CopyTo(KeyValuePair<string, object>[] array, int arrayIndex)
	{
		PropertiesEnumerable().Concat(Extra).ToArray().CopyTo(array, arrayIndex);
	}

	bool ICollection<KeyValuePair<string, object>>.Remove(KeyValuePair<string, object> item)
	{
		if (((ICollection<KeyValuePair<string, object>>)this).Contains(item))
		{
			return ((IDictionary<string, object>)this).Remove(item.Key);
		}
		return false;
	}

	IEnumerator<KeyValuePair<string, object>> IEnumerable<KeyValuePair<string, object>>.GetEnumerator()
	{
		return PropertiesEnumerable().Concat(Extra).GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return ((IEnumerable<KeyValuePair<string, object>>)this).GetEnumerator();
	}

	private bool InitPropertyDisableRequestBuffering()
	{
		if (!_propertySource.TryGetDisableRequestBuffering(ref _DisableRequestBuffering))
		{
			_flag0 &= 4294965247u;
			_initFlag0 &= 4294965247u;
			return false;
		}
		_initFlag0 &= 4294965247u;
		return true;
	}

	private bool InitPropertyHostAppMode()
	{
		if (!_propertySource.TryGetHostAppMode(ref _HostAppMode))
		{
			_flag0 &= 4294443007u;
			_initFlag0 &= 4294443007u;
			return false;
		}
		_initFlag0 &= 4294443007u;
		return true;
	}

	private bool InitPropertyClientCert()
	{
		if (!_propertySource.TryGetClientCert(ref _ClientCert))
		{
			_flag0 &= 3221225471u;
			_initFlag0 &= 3221225471u;
			return false;
		}
		_initFlag0 &= 3221225471u;
		return true;
	}

	private bool InitPropertyLoadClientCert()
	{
		if (!_propertySource.TryGetLoadClientCert(ref _LoadClientCert))
		{
			_flag0 &= 2147483647u;
			_initFlag0 &= 2147483647u;
			return false;
		}
		_initFlag0 &= 2147483647u;
		return true;
	}

	private bool InitPropertyWebSocketAccept()
	{
		if (!_propertySource.TryGetWebSocketAccept(ref _WebSocketAccept))
		{
			_flag1 &= 4294967293u;
			_initFlag1 &= 4294967293u;
			return false;
		}
		_initFlag1 &= 4294967293u;
		return true;
	}

	private bool PropertiesContainsKey(string key)
	{
		switch (key.Length)
		{
		case 12:
			if ((_flag0 & 1) != 0 && string.Equals(key, "owin.Version", StringComparison.Ordinal))
			{
				return true;
			}
			if ((_flag0 & 0x40000) != 0 && string.Equals(key, "host.AppName", StringComparison.Ordinal))
			{
				return true;
			}
			if ((_flag0 & 0x80000) != 0 && string.Equals(key, "host.AppMode", StringComparison.Ordinal) && ((_initFlag0 & 0x80000) == 0 || InitPropertyHostAppMode()))
			{
				return true;
			}
			break;
		case 18:
			if ((_flag0 & 2) != 0 && string.Equals(key, "owin.CallCancelled", StringComparison.Ordinal))
			{
				return true;
			}
			if ((_flag0 & 8) != 0 && string.Equals(key, "owin.RequestMethod", StringComparison.Ordinal))
			{
				return true;
			}
			if ((_flag0 & 0x10) != 0 && string.Equals(key, "owin.RequestScheme", StringComparison.Ordinal))
			{
				return true;
			}
			if ((_flag1 & 1) != 0 && string.Equals(key, "sendfile.SendAsync", StringComparison.Ordinal))
			{
				return true;
			}
			break;
		case 20:
			if ((_flag0 & 4) != 0 && string.Equals(key, "owin.RequestProtocol", StringComparison.Ordinal))
			{
				return true;
			}
			if ((_flag0 & 0x20) != 0 && string.Equals(key, "owin.RequestPathBase", StringComparison.Ordinal))
			{
				return true;
			}
			if ((_flag0 & 0x4000) != 0 && string.Equals(key, "owin.ResponseHeaders", StringComparison.Ordinal))
			{
				return true;
			}
			break;
		case 16:
			if ((_flag0 & 0x40) != 0 && string.Equals(key, "owin.RequestPath", StringComparison.Ordinal))
			{
				return true;
			}
			if ((_flag0 & 0x200) != 0 && string.Equals(key, "owin.RequestBody", StringComparison.Ordinal))
			{
				return true;
			}
			if ((_flag0 & 0x20000) != 0 && string.Equals(key, "host.TraceOutput", StringComparison.Ordinal))
			{
				return true;
			}
			if ((_flag0 & 0x10000000) != 0 && string.Equals(key, "server.LocalPort", StringComparison.Ordinal))
			{
				return true;
			}
			if ((_flag1 & 2) != 0 && string.Equals(key, "websocket.Accept", StringComparison.Ordinal) && ((_initFlag1 & 2) == 0 || InitPropertyWebSocketAccept()))
			{
				return true;
			}
			break;
		case 23:
			if ((_flag0 & 0x80) != 0 && string.Equals(key, "owin.RequestQueryString", StringComparison.Ordinal))
			{
				return true;
			}
			if ((_flag0 & 0x1000) != 0 && string.Equals(key, "owin.ResponseStatusCode", StringComparison.Ordinal))
			{
				return true;
			}
			if ((_flag0 & 0x800000) != 0 && string.Equals(key, "server.OnSendingHeaders", StringComparison.Ordinal))
			{
				return true;
			}
			if ((_flag0 & 0x80000000u) != 0 && string.Equals(key, "ssl.LoadClientCertAsync", StringComparison.Ordinal) && ((_initFlag0 & 0x80000000u) == 0 || InitPropertyLoadClientCert()))
			{
				return true;
			}
			break;
		case 19:
			if ((_flag0 & 0x100) != 0 && string.Equals(key, "owin.RequestHeaders", StringComparison.Ordinal))
			{
				return true;
			}
			if ((_flag0 & 0x100000) != 0 && string.Equals(key, "host.OnAppDisposing", StringComparison.Ordinal))
			{
				return true;
			}
			if ((_flag0 & 0x1000000) != 0 && string.Equals(key, "server.Capabilities", StringComparison.Ordinal))
			{
				return true;
			}
			break;
		case 14:
			if ((_flag0 & 0x400) != 0 && string.Equals(key, "owin.RequestId", StringComparison.Ordinal))
			{
				return true;
			}
			if ((_flag0 & 0x20000000) != 0 && string.Equals(key, "server.IsLocal", StringComparison.Ordinal))
			{
				return true;
			}
			break;
		case 30:
			if ((_flag0 & 0x800) != 0 && string.Equals(key, "server.DisableRequestBuffering", StringComparison.Ordinal) && ((_initFlag0 & 0x800) == 0 || InitPropertyDisableRequestBuffering()))
			{
				return true;
			}
			break;
		case 25:
			if ((_flag0 & 0x2000) != 0 && string.Equals(key, "owin.ResponseReasonPhrase", StringComparison.Ordinal))
			{
				return true;
			}
			break;
		case 17:
			if ((_flag0 & 0x8000) != 0 && string.Equals(key, "owin.ResponseBody", StringComparison.Ordinal))
			{
				return true;
			}
			if ((_flag0 & 0x4000000) != 0 && string.Equals(key, "server.RemotePort", StringComparison.Ordinal))
			{
				return true;
			}
			break;
		case 31:
			if ((_flag0 & 0x10000) != 0 && string.Equals(key, "server.DisableResponseBuffering", StringComparison.Ordinal))
			{
				return true;
			}
			if ((_flag1 & 8) != 0 && string.Equals(key, "integratedpipeline.CurrentStage", StringComparison.Ordinal))
			{
				return true;
			}
			break;
		case 36:
			if ((_flag0 & 0x200000) != 0 && string.Equals(key, "systemweb.DisableResponseCompression", StringComparison.Ordinal))
			{
				return true;
			}
			break;
		case 11:
			if ((_flag0 & 0x400000) != 0 && string.Equals(key, "server.User", StringComparison.Ordinal))
			{
				return true;
			}
			break;
		case 22:
			if ((_flag0 & 0x2000000) != 0 && string.Equals(key, "server.RemoteIpAddress", StringComparison.Ordinal))
			{
				return true;
			}
			break;
		case 21:
			if ((_flag0 & 0x8000000) != 0 && string.Equals(key, "server.LocalIpAddress", StringComparison.Ordinal))
			{
				return true;
			}
			if ((_flag0 & 0x40000000) != 0 && string.Equals(key, "ssl.ClientCertificate", StringComparison.Ordinal) && ((_initFlag0 & 0x40000000) == 0 || InitPropertyClientCert()))
			{
				return true;
			}
			break;
		case 26:
			if ((_flag1 & 4) != 0 && string.Equals(key, "integratedpipeline.Context", StringComparison.Ordinal))
			{
				return true;
			}
			if ((_flag1 & 0x20) != 0 && string.Equals(key, "System.Web.HttpContextBase", StringComparison.Ordinal))
			{
				return true;
			}
			break;
		case 33:
			if ((_flag1 & 0x10) != 0 && string.Equals(key, "System.Web.Routing.RequestContext", StringComparison.Ordinal))
			{
				return true;
			}
			break;
		}
		return false;
	}

	private bool PropertiesTryGetValue(string key, out object value)
	{
		switch (key.Length)
		{
		case 12:
			if ((_flag0 & 1) != 0 && string.Equals(key, "owin.Version", StringComparison.Ordinal))
			{
				value = OwinVersion;
				return true;
			}
			if ((_flag0 & 0x40000) != 0 && string.Equals(key, "host.AppName", StringComparison.Ordinal))
			{
				value = HostAppName;
				return true;
			}
			if ((_flag0 & 0x80000) != 0 && string.Equals(key, "host.AppMode", StringComparison.Ordinal))
			{
				value = HostAppMode;
				if ((_flag0 & 0x80000) == 0)
				{
					value = null;
					return false;
				}
				return true;
			}
			break;
		case 18:
			if ((_flag0 & 2) != 0 && string.Equals(key, "owin.CallCancelled", StringComparison.Ordinal))
			{
				value = CallCancelled;
				return true;
			}
			if ((_flag0 & 8) != 0 && string.Equals(key, "owin.RequestMethod", StringComparison.Ordinal))
			{
				value = RequestMethod;
				return true;
			}
			if ((_flag0 & 0x10) != 0 && string.Equals(key, "owin.RequestScheme", StringComparison.Ordinal))
			{
				value = RequestScheme;
				return true;
			}
			if ((_flag1 & 1) != 0 && string.Equals(key, "sendfile.SendAsync", StringComparison.Ordinal))
			{
				value = SendFileAsync;
				return true;
			}
			break;
		case 20:
			if ((_flag0 & 4) != 0 && string.Equals(key, "owin.RequestProtocol", StringComparison.Ordinal))
			{
				value = RequestProtocol;
				return true;
			}
			if ((_flag0 & 0x20) != 0 && string.Equals(key, "owin.RequestPathBase", StringComparison.Ordinal))
			{
				value = RequestPathBase;
				return true;
			}
			if ((_flag0 & 0x4000) != 0 && string.Equals(key, "owin.ResponseHeaders", StringComparison.Ordinal))
			{
				value = ResponseHeaders;
				return true;
			}
			break;
		case 16:
			if ((_flag0 & 0x40) != 0 && string.Equals(key, "owin.RequestPath", StringComparison.Ordinal))
			{
				value = RequestPath;
				return true;
			}
			if ((_flag0 & 0x200) != 0 && string.Equals(key, "owin.RequestBody", StringComparison.Ordinal))
			{
				value = RequestBody;
				return true;
			}
			if ((_flag0 & 0x20000) != 0 && string.Equals(key, "host.TraceOutput", StringComparison.Ordinal))
			{
				value = HostTraceOutput;
				return true;
			}
			if ((_flag0 & 0x10000000) != 0 && string.Equals(key, "server.LocalPort", StringComparison.Ordinal))
			{
				value = ServerLocalPort;
				return true;
			}
			if ((_flag1 & 2) != 0 && string.Equals(key, "websocket.Accept", StringComparison.Ordinal))
			{
				value = WebSocketAccept;
				if ((_flag1 & 2) == 0)
				{
					value = null;
					return false;
				}
				return true;
			}
			break;
		case 23:
			if ((_flag0 & 0x80) != 0 && string.Equals(key, "owin.RequestQueryString", StringComparison.Ordinal))
			{
				value = RequestQueryString;
				return true;
			}
			if ((_flag0 & 0x1000) != 0 && string.Equals(key, "owin.ResponseStatusCode", StringComparison.Ordinal))
			{
				value = ResponseStatusCode;
				return true;
			}
			if ((_flag0 & 0x800000) != 0 && string.Equals(key, "server.OnSendingHeaders", StringComparison.Ordinal))
			{
				value = OnSendingHeaders;
				return true;
			}
			if ((_flag0 & 0x80000000u) != 0 && string.Equals(key, "ssl.LoadClientCertAsync", StringComparison.Ordinal))
			{
				value = LoadClientCert;
				if ((_flag0 & 0x80000000u) == 0)
				{
					value = null;
					return false;
				}
				return true;
			}
			break;
		case 19:
			if ((_flag0 & 0x100) != 0 && string.Equals(key, "owin.RequestHeaders", StringComparison.Ordinal))
			{
				value = RequestHeaders;
				return true;
			}
			if ((_flag0 & 0x100000) != 0 && string.Equals(key, "host.OnAppDisposing", StringComparison.Ordinal))
			{
				value = OnAppDisposing;
				return true;
			}
			if ((_flag0 & 0x1000000) != 0 && string.Equals(key, "server.Capabilities", StringComparison.Ordinal))
			{
				value = ServerCapabilities;
				return true;
			}
			break;
		case 14:
			if ((_flag0 & 0x400) != 0 && string.Equals(key, "owin.RequestId", StringComparison.Ordinal))
			{
				value = RequestId;
				return true;
			}
			if ((_flag0 & 0x20000000) != 0 && string.Equals(key, "server.IsLocal", StringComparison.Ordinal))
			{
				value = ServerIsLocal;
				return true;
			}
			break;
		case 30:
			if ((_flag0 & 0x800) != 0 && string.Equals(key, "server.DisableRequestBuffering", StringComparison.Ordinal))
			{
				value = DisableRequestBuffering;
				if ((_flag0 & 0x800) == 0)
				{
					value = null;
					return false;
				}
				return true;
			}
			break;
		case 25:
			if ((_flag0 & 0x2000) != 0 && string.Equals(key, "owin.ResponseReasonPhrase", StringComparison.Ordinal))
			{
				value = ResponseReasonPhrase;
				return true;
			}
			break;
		case 17:
			if ((_flag0 & 0x8000) != 0 && string.Equals(key, "owin.ResponseBody", StringComparison.Ordinal))
			{
				value = ResponseBody;
				return true;
			}
			if ((_flag0 & 0x4000000) != 0 && string.Equals(key, "server.RemotePort", StringComparison.Ordinal))
			{
				value = ServerRemotePort;
				return true;
			}
			break;
		case 31:
			if ((_flag0 & 0x10000) != 0 && string.Equals(key, "server.DisableResponseBuffering", StringComparison.Ordinal))
			{
				value = DisableResponseBuffering;
				return true;
			}
			if ((_flag1 & 8) != 0 && string.Equals(key, "integratedpipeline.CurrentStage", StringComparison.Ordinal))
			{
				value = IntegratedPipelineStage;
				return true;
			}
			break;
		case 36:
			if ((_flag0 & 0x200000) != 0 && string.Equals(key, "systemweb.DisableResponseCompression", StringComparison.Ordinal))
			{
				value = DisableResponseCompression;
				return true;
			}
			break;
		case 11:
			if ((_flag0 & 0x400000) != 0 && string.Equals(key, "server.User", StringComparison.Ordinal))
			{
				value = ServerUser;
				return true;
			}
			break;
		case 22:
			if ((_flag0 & 0x2000000) != 0 && string.Equals(key, "server.RemoteIpAddress", StringComparison.Ordinal))
			{
				value = ServerRemoteIpAddress;
				return true;
			}
			break;
		case 21:
			if ((_flag0 & 0x8000000) != 0 && string.Equals(key, "server.LocalIpAddress", StringComparison.Ordinal))
			{
				value = ServerLocalIpAddress;
				return true;
			}
			if ((_flag0 & 0x40000000) != 0 && string.Equals(key, "ssl.ClientCertificate", StringComparison.Ordinal))
			{
				value = ClientCert;
				if ((_flag0 & 0x40000000) == 0)
				{
					value = null;
					return false;
				}
				return true;
			}
			break;
		case 26:
			if ((_flag1 & 4) != 0 && string.Equals(key, "integratedpipeline.Context", StringComparison.Ordinal))
			{
				value = IntegratedPipelineContext;
				return true;
			}
			if ((_flag1 & 0x20) != 0 && string.Equals(key, "System.Web.HttpContextBase", StringComparison.Ordinal))
			{
				value = HttpContextBase;
				return true;
			}
			break;
		case 33:
			if ((_flag1 & 0x10) != 0 && string.Equals(key, "System.Web.Routing.RequestContext", StringComparison.Ordinal))
			{
				value = RequestContext;
				return true;
			}
			break;
		}
		value = null;
		return false;
	}

	private bool PropertiesTrySetValue(string key, object value)
	{
		switch (key.Length)
		{
		case 12:
			if (string.Equals(key, "owin.Version", StringComparison.Ordinal))
			{
				OwinVersion = (string)value;
				return true;
			}
			if (string.Equals(key, "host.AppName", StringComparison.Ordinal))
			{
				HostAppName = (string)value;
				return true;
			}
			if (string.Equals(key, "host.AppMode", StringComparison.Ordinal))
			{
				HostAppMode = (string)value;
				return true;
			}
			break;
		case 18:
			if (string.Equals(key, "owin.CallCancelled", StringComparison.Ordinal))
			{
				CallCancelled = (CancellationToken)value;
				return true;
			}
			if (string.Equals(key, "owin.RequestMethod", StringComparison.Ordinal))
			{
				RequestMethod = (string)value;
				return true;
			}
			if (string.Equals(key, "owin.RequestScheme", StringComparison.Ordinal))
			{
				RequestScheme = (string)value;
				return true;
			}
			if (string.Equals(key, "sendfile.SendAsync", StringComparison.Ordinal))
			{
				SendFileAsync = (Func<string, long, long?, CancellationToken, Task>)value;
				return true;
			}
			break;
		case 20:
			if (string.Equals(key, "owin.RequestProtocol", StringComparison.Ordinal))
			{
				RequestProtocol = (string)value;
				return true;
			}
			if (string.Equals(key, "owin.RequestPathBase", StringComparison.Ordinal))
			{
				RequestPathBase = (string)value;
				return true;
			}
			if (string.Equals(key, "owin.ResponseHeaders", StringComparison.Ordinal))
			{
				ResponseHeaders = (IDictionary<string, string[]>)value;
				return true;
			}
			break;
		case 16:
			if (string.Equals(key, "owin.RequestPath", StringComparison.Ordinal))
			{
				RequestPath = (string)value;
				return true;
			}
			if (string.Equals(key, "owin.RequestBody", StringComparison.Ordinal))
			{
				RequestBody = (Stream)value;
				return true;
			}
			if (string.Equals(key, "host.TraceOutput", StringComparison.Ordinal))
			{
				HostTraceOutput = (TextWriter)value;
				return true;
			}
			if (string.Equals(key, "server.LocalPort", StringComparison.Ordinal))
			{
				ServerLocalPort = (string)value;
				return true;
			}
			if (string.Equals(key, "websocket.Accept", StringComparison.Ordinal))
			{
				WebSocketAccept = (Action<IDictionary<string, object>, Func<IDictionary<string, object>, Task>>)value;
				return true;
			}
			break;
		case 23:
			if (string.Equals(key, "owin.RequestQueryString", StringComparison.Ordinal))
			{
				RequestQueryString = (string)value;
				return true;
			}
			if (string.Equals(key, "owin.ResponseStatusCode", StringComparison.Ordinal))
			{
				ResponseStatusCode = (int)value;
				return true;
			}
			if (string.Equals(key, "server.OnSendingHeaders", StringComparison.Ordinal))
			{
				OnSendingHeaders = (Action<Action<object>, object>)value;
				return true;
			}
			if (string.Equals(key, "ssl.LoadClientCertAsync", StringComparison.Ordinal))
			{
				LoadClientCert = (Func<Task>)value;
				return true;
			}
			break;
		case 19:
			if (string.Equals(key, "owin.RequestHeaders", StringComparison.Ordinal))
			{
				RequestHeaders = (IDictionary<string, string[]>)value;
				return true;
			}
			if (string.Equals(key, "host.OnAppDisposing", StringComparison.Ordinal))
			{
				OnAppDisposing = (CancellationToken)value;
				return true;
			}
			if (string.Equals(key, "server.Capabilities", StringComparison.Ordinal))
			{
				ServerCapabilities = (IDictionary<string, object>)value;
				return true;
			}
			break;
		case 14:
			if (string.Equals(key, "owin.RequestId", StringComparison.Ordinal))
			{
				RequestId = (string)value;
				return true;
			}
			if (string.Equals(key, "server.IsLocal", StringComparison.Ordinal))
			{
				ServerIsLocal = (bool)value;
				return true;
			}
			break;
		case 30:
			if (string.Equals(key, "server.DisableRequestBuffering", StringComparison.Ordinal))
			{
				DisableRequestBuffering = (Action)value;
				return true;
			}
			break;
		case 25:
			if (string.Equals(key, "owin.ResponseReasonPhrase", StringComparison.Ordinal))
			{
				ResponseReasonPhrase = (string)value;
				return true;
			}
			break;
		case 17:
			if (string.Equals(key, "owin.ResponseBody", StringComparison.Ordinal))
			{
				ResponseBody = (Stream)value;
				return true;
			}
			if (string.Equals(key, "server.RemotePort", StringComparison.Ordinal))
			{
				ServerRemotePort = (string)value;
				return true;
			}
			break;
		case 31:
			if (string.Equals(key, "server.DisableResponseBuffering", StringComparison.Ordinal))
			{
				DisableResponseBuffering = (Action)value;
				return true;
			}
			if (string.Equals(key, "integratedpipeline.CurrentStage", StringComparison.Ordinal))
			{
				IntegratedPipelineStage = (string)value;
				return true;
			}
			break;
		case 36:
			if (string.Equals(key, "systemweb.DisableResponseCompression", StringComparison.Ordinal))
			{
				DisableResponseCompression = (Action)value;
				return true;
			}
			break;
		case 11:
			if (string.Equals(key, "server.User", StringComparison.Ordinal))
			{
				ServerUser = (IPrincipal)value;
				return true;
			}
			break;
		case 22:
			if (string.Equals(key, "server.RemoteIpAddress", StringComparison.Ordinal))
			{
				ServerRemoteIpAddress = (string)value;
				return true;
			}
			break;
		case 21:
			if (string.Equals(key, "server.LocalIpAddress", StringComparison.Ordinal))
			{
				ServerLocalIpAddress = (string)value;
				return true;
			}
			if (string.Equals(key, "ssl.ClientCertificate", StringComparison.Ordinal))
			{
				ClientCert = (X509Certificate)value;
				return true;
			}
			break;
		case 26:
			if (string.Equals(key, "integratedpipeline.Context", StringComparison.Ordinal))
			{
				IntegratedPipelineContext = (IntegratedPipelineContext)value;
				return true;
			}
			if (string.Equals(key, "System.Web.HttpContextBase", StringComparison.Ordinal))
			{
				HttpContextBase = (HttpContextBase)value;
				return true;
			}
			break;
		case 33:
			if (string.Equals(key, "System.Web.Routing.RequestContext", StringComparison.Ordinal))
			{
				RequestContext = (RequestContext)value;
				return true;
			}
			break;
		}
		return false;
	}

	private bool PropertiesTryRemove(string key)
	{
		switch (key.Length)
		{
		case 12:
			if ((_flag0 & 1) != 0 && string.Equals(key, "owin.Version", StringComparison.Ordinal))
			{
				_flag0 &= 4294967294u;
				_OwinVersion = null;
				return true;
			}
			if ((_flag0 & 0x40000) != 0 && string.Equals(key, "host.AppName", StringComparison.Ordinal))
			{
				_flag0 &= 4294705151u;
				_HostAppName = null;
				return true;
			}
			if ((_flag0 & 0x80000) != 0 && string.Equals(key, "host.AppMode", StringComparison.Ordinal))
			{
				_initFlag0 &= 4294443007u;
				_flag0 &= 4294443007u;
				_HostAppMode = null;
				return true;
			}
			break;
		case 18:
			if ((_flag0 & 2) != 0 && string.Equals(key, "owin.CallCancelled", StringComparison.Ordinal))
			{
				_initFlag0 &= 4294967293u;
				_flag0 &= 4294967293u;
				_CallCancelled = default(CancellationToken);
				return true;
			}
			if ((_flag0 & 8) != 0 && string.Equals(key, "owin.RequestMethod", StringComparison.Ordinal))
			{
				_flag0 &= 4294967287u;
				_RequestMethod = null;
				return true;
			}
			if ((_flag0 & 0x10) != 0 && string.Equals(key, "owin.RequestScheme", StringComparison.Ordinal))
			{
				_initFlag0 &= 4294967279u;
				_flag0 &= 4294967279u;
				_RequestScheme = null;
				return true;
			}
			if ((_flag1 & 1) != 0 && string.Equals(key, "sendfile.SendAsync", StringComparison.Ordinal))
			{
				_initFlag1 &= 4294967294u;
				_flag1 &= 4294967294u;
				_SendFileAsync = null;
				return true;
			}
			break;
		case 20:
			if ((_flag0 & 4) != 0 && string.Equals(key, "owin.RequestProtocol", StringComparison.Ordinal))
			{
				_initFlag0 &= 4294967291u;
				_flag0 &= 4294967291u;
				_RequestProtocol = null;
				return true;
			}
			if ((_flag0 & 0x20) != 0 && string.Equals(key, "owin.RequestPathBase", StringComparison.Ordinal))
			{
				_flag0 &= 4294967263u;
				_RequestPathBase = null;
				return true;
			}
			if ((_flag0 & 0x4000) != 0 && string.Equals(key, "owin.ResponseHeaders", StringComparison.Ordinal))
			{
				_flag0 &= 4294950911u;
				_ResponseHeaders = null;
				return true;
			}
			break;
		case 16:
			if ((_flag0 & 0x40) != 0 && string.Equals(key, "owin.RequestPath", StringComparison.Ordinal))
			{
				_flag0 &= 4294967231u;
				_RequestPath = null;
				return true;
			}
			if ((_flag0 & 0x200) != 0 && string.Equals(key, "owin.RequestBody", StringComparison.Ordinal))
			{
				_initFlag0 &= 4294966783u;
				_flag0 &= 4294966783u;
				_RequestBody = null;
				return true;
			}
			if ((_flag0 & 0x20000) != 0 && string.Equals(key, "host.TraceOutput", StringComparison.Ordinal))
			{
				_flag0 &= 4294836223u;
				_HostTraceOutput = null;
				return true;
			}
			if ((_flag0 & 0x10000000) != 0 && string.Equals(key, "server.LocalPort", StringComparison.Ordinal))
			{
				_initFlag0 &= 4026531839u;
				_flag0 &= 4026531839u;
				_ServerLocalPort = null;
				return true;
			}
			if ((_flag1 & 2) != 0 && string.Equals(key, "websocket.Accept", StringComparison.Ordinal))
			{
				_initFlag1 &= 4294967293u;
				_flag1 &= 4294967293u;
				_WebSocketAccept = null;
				return true;
			}
			break;
		case 23:
			if ((_flag0 & 0x80) != 0 && string.Equals(key, "owin.RequestQueryString", StringComparison.Ordinal))
			{
				_initFlag0 &= 4294967167u;
				_flag0 &= 4294967167u;
				_RequestQueryString = null;
				return true;
			}
			if ((_flag0 & 0x1000) != 0 && string.Equals(key, "owin.ResponseStatusCode", StringComparison.Ordinal))
			{
				return true;
			}
			if ((_flag0 & 0x800000) != 0 && string.Equals(key, "server.OnSendingHeaders", StringComparison.Ordinal))
			{
				_flag0 &= 4286578687u;
				_OnSendingHeaders = null;
				return true;
			}
			if ((_flag0 & 0x80000000u) != 0 && string.Equals(key, "ssl.LoadClientCertAsync", StringComparison.Ordinal))
			{
				_initFlag0 &= 2147483647u;
				_flag0 &= 2147483647u;
				_LoadClientCert = null;
				return true;
			}
			break;
		case 19:
			if ((_flag0 & 0x100) != 0 && string.Equals(key, "owin.RequestHeaders", StringComparison.Ordinal))
			{
				_flag0 &= 4294967039u;
				_RequestHeaders = null;
				return true;
			}
			if ((_flag0 & 0x100000) != 0 && string.Equals(key, "host.OnAppDisposing", StringComparison.Ordinal))
			{
				_initFlag0 &= 4293918719u;
				_flag0 &= 4293918719u;
				_OnAppDisposing = default(CancellationToken);
				return true;
			}
			if ((_flag0 & 0x1000000) != 0 && string.Equals(key, "server.Capabilities", StringComparison.Ordinal))
			{
				_flag0 &= 4278190079u;
				_ServerCapabilities = null;
				return true;
			}
			break;
		case 14:
			if ((_flag0 & 0x400) != 0 && string.Equals(key, "owin.RequestId", StringComparison.Ordinal))
			{
				_initFlag0 &= 4294966271u;
				_flag0 &= 4294966271u;
				_RequestId = null;
				return true;
			}
			if ((_flag0 & 0x20000000) != 0 && string.Equals(key, "server.IsLocal", StringComparison.Ordinal))
			{
				_initFlag0 &= 3758096383u;
				_flag0 &= 3758096383u;
				_ServerIsLocal = false;
				return true;
			}
			break;
		case 30:
			if ((_flag0 & 0x800) != 0 && string.Equals(key, "server.DisableRequestBuffering", StringComparison.Ordinal))
			{
				_initFlag0 &= 4294965247u;
				_flag0 &= 4294965247u;
				_DisableRequestBuffering = null;
				return true;
			}
			break;
		case 25:
			if ((_flag0 & 0x2000) != 0 && string.Equals(key, "owin.ResponseReasonPhrase", StringComparison.Ordinal))
			{
				return true;
			}
			break;
		case 17:
			if ((_flag0 & 0x8000) != 0 && string.Equals(key, "owin.ResponseBody", StringComparison.Ordinal))
			{
				_initFlag0 &= 4294934527u;
				_flag0 &= 4294934527u;
				_ResponseBody = null;
				return true;
			}
			if ((_flag0 & 0x4000000) != 0 && string.Equals(key, "server.RemotePort", StringComparison.Ordinal))
			{
				_initFlag0 &= 4227858431u;
				_flag0 &= 4227858431u;
				_ServerRemotePort = null;
				return true;
			}
			break;
		case 31:
			if ((_flag0 & 0x10000) != 0 && string.Equals(key, "server.DisableResponseBuffering", StringComparison.Ordinal))
			{
				_initFlag0 &= 4294901759u;
				_flag0 &= 4294901759u;
				_DisableResponseBuffering = null;
				return true;
			}
			if ((_flag1 & 8) != 0 && string.Equals(key, "integratedpipeline.CurrentStage", StringComparison.Ordinal))
			{
				_flag1 &= 4294967287u;
				_IntegratedPipelineStage = null;
				return true;
			}
			break;
		case 36:
			if ((_flag0 & 0x200000) != 0 && string.Equals(key, "systemweb.DisableResponseCompression", StringComparison.Ordinal))
			{
				_flag0 &= 4292870143u;
				_DisableResponseCompression = null;
				return true;
			}
			break;
		case 11:
			if ((_flag0 & 0x400000) != 0 && string.Equals(key, "server.User", StringComparison.Ordinal))
			{
				return true;
			}
			break;
		case 22:
			if ((_flag0 & 0x2000000) != 0 && string.Equals(key, "server.RemoteIpAddress", StringComparison.Ordinal))
			{
				_initFlag0 &= 4261412863u;
				_flag0 &= 4261412863u;
				_ServerRemoteIpAddress = null;
				return true;
			}
			break;
		case 21:
			if ((_flag0 & 0x8000000) != 0 && string.Equals(key, "server.LocalIpAddress", StringComparison.Ordinal))
			{
				_initFlag0 &= 4160749567u;
				_flag0 &= 4160749567u;
				_ServerLocalIpAddress = null;
				return true;
			}
			if ((_flag0 & 0x40000000) != 0 && string.Equals(key, "ssl.ClientCertificate", StringComparison.Ordinal))
			{
				_initFlag0 &= 3221225471u;
				_flag0 &= 3221225471u;
				_ClientCert = null;
				return true;
			}
			break;
		case 26:
			if ((_flag1 & 4) != 0 && string.Equals(key, "integratedpipeline.Context", StringComparison.Ordinal))
			{
				_flag1 &= 4294967291u;
				_IntegratedPipelineContext = null;
				return true;
			}
			if ((_flag1 & 0x20) != 0 && string.Equals(key, "System.Web.HttpContextBase", StringComparison.Ordinal))
			{
				_flag1 &= 4294967263u;
				_HttpContextBase = null;
				return true;
			}
			break;
		case 33:
			if ((_flag1 & 0x10) != 0 && string.Equals(key, "System.Web.Routing.RequestContext", StringComparison.Ordinal))
			{
				_flag1 &= 4294967279u;
				_RequestContext = null;
				return true;
			}
			break;
		}
		return false;
	}

	private IEnumerable<string> PropertiesKeys()
	{
		if ((_flag0 & 1) != 0)
		{
			yield return "owin.Version";
		}
		if ((_flag0 & 2) != 0)
		{
			yield return "owin.CallCancelled";
		}
		if ((_flag0 & 4) != 0)
		{
			yield return "owin.RequestProtocol";
		}
		if ((_flag0 & 8) != 0)
		{
			yield return "owin.RequestMethod";
		}
		if ((_flag0 & 0x10) != 0)
		{
			yield return "owin.RequestScheme";
		}
		if ((_flag0 & 0x20) != 0)
		{
			yield return "owin.RequestPathBase";
		}
		if ((_flag0 & 0x40) != 0)
		{
			yield return "owin.RequestPath";
		}
		if ((_flag0 & 0x80) != 0)
		{
			yield return "owin.RequestQueryString";
		}
		if ((_flag0 & 0x100) != 0)
		{
			yield return "owin.RequestHeaders";
		}
		if ((_flag0 & 0x200) != 0)
		{
			yield return "owin.RequestBody";
		}
		if ((_flag0 & 0x400) != 0)
		{
			yield return "owin.RequestId";
		}
		if ((_flag0 & 0x800) != 0 && ((_initFlag0 & 0x800) == 0 || InitPropertyDisableRequestBuffering()))
		{
			yield return "server.DisableRequestBuffering";
		}
		if ((_flag0 & 0x1000) != 0)
		{
			yield return "owin.ResponseStatusCode";
		}
		if ((_flag0 & 0x2000) != 0)
		{
			yield return "owin.ResponseReasonPhrase";
		}
		if ((_flag0 & 0x4000) != 0)
		{
			yield return "owin.ResponseHeaders";
		}
		if ((_flag0 & 0x8000) != 0)
		{
			yield return "owin.ResponseBody";
		}
		if ((_flag0 & 0x10000) != 0)
		{
			yield return "server.DisableResponseBuffering";
		}
		if ((_flag0 & 0x20000) != 0)
		{
			yield return "host.TraceOutput";
		}
		if ((_flag0 & 0x40000) != 0)
		{
			yield return "host.AppName";
		}
		if ((_flag0 & 0x80000) != 0 && ((_initFlag0 & 0x80000) == 0 || InitPropertyHostAppMode()))
		{
			yield return "host.AppMode";
		}
		if ((_flag0 & 0x100000) != 0)
		{
			yield return "host.OnAppDisposing";
		}
		if ((_flag0 & 0x200000) != 0)
		{
			yield return "systemweb.DisableResponseCompression";
		}
		if ((_flag0 & 0x400000) != 0)
		{
			yield return "server.User";
		}
		if ((_flag0 & 0x800000) != 0)
		{
			yield return "server.OnSendingHeaders";
		}
		if ((_flag0 & 0x1000000) != 0)
		{
			yield return "server.Capabilities";
		}
		if ((_flag0 & 0x2000000) != 0)
		{
			yield return "server.RemoteIpAddress";
		}
		if ((_flag0 & 0x4000000) != 0)
		{
			yield return "server.RemotePort";
		}
		if ((_flag0 & 0x8000000) != 0)
		{
			yield return "server.LocalIpAddress";
		}
		if ((_flag0 & 0x10000000) != 0)
		{
			yield return "server.LocalPort";
		}
		if ((_flag0 & 0x20000000) != 0)
		{
			yield return "server.IsLocal";
		}
		if ((_flag0 & 0x40000000) != 0 && ((_initFlag0 & 0x40000000) == 0 || InitPropertyClientCert()))
		{
			yield return "ssl.ClientCertificate";
		}
		if ((_flag0 & 0x80000000u) != 0 && ((_initFlag0 & 0x80000000u) == 0 || InitPropertyLoadClientCert()))
		{
			yield return "ssl.LoadClientCertAsync";
		}
		if ((_flag1 & 1) != 0)
		{
			yield return "sendfile.SendAsync";
		}
		if ((_flag1 & 2) != 0 && ((_initFlag1 & 2) == 0 || InitPropertyWebSocketAccept()))
		{
			yield return "websocket.Accept";
		}
		if ((_flag1 & 4) != 0)
		{
			yield return "integratedpipeline.Context";
		}
		if ((_flag1 & 8) != 0)
		{
			yield return "integratedpipeline.CurrentStage";
		}
		if ((_flag1 & 0x10) != 0)
		{
			yield return "System.Web.Routing.RequestContext";
		}
		if ((_flag1 & 0x20) != 0)
		{
			yield return "System.Web.HttpContextBase";
		}
	}

	private IEnumerable<object> PropertiesValues()
	{
		if ((_flag0 & 1) != 0)
		{
			yield return OwinVersion;
		}
		if ((_flag0 & 2) != 0)
		{
			yield return CallCancelled;
		}
		if ((_flag0 & 4) != 0)
		{
			yield return RequestProtocol;
		}
		if ((_flag0 & 8) != 0)
		{
			yield return RequestMethod;
		}
		if ((_flag0 & 0x10) != 0)
		{
			yield return RequestScheme;
		}
		if ((_flag0 & 0x20) != 0)
		{
			yield return RequestPathBase;
		}
		if ((_flag0 & 0x40) != 0)
		{
			yield return RequestPath;
		}
		if ((_flag0 & 0x80) != 0)
		{
			yield return RequestQueryString;
		}
		if ((_flag0 & 0x100) != 0)
		{
			yield return RequestHeaders;
		}
		if ((_flag0 & 0x200) != 0)
		{
			yield return RequestBody;
		}
		if ((_flag0 & 0x400) != 0)
		{
			yield return RequestId;
		}
		if ((_flag0 & 0x800) != 0 && ((_initFlag0 & 0x800) == 0 || InitPropertyDisableRequestBuffering()))
		{
			yield return DisableRequestBuffering;
		}
		if ((_flag0 & 0x1000) != 0)
		{
			yield return ResponseStatusCode;
		}
		if ((_flag0 & 0x2000) != 0)
		{
			yield return ResponseReasonPhrase;
		}
		if ((_flag0 & 0x4000) != 0)
		{
			yield return ResponseHeaders;
		}
		if ((_flag0 & 0x8000) != 0)
		{
			yield return ResponseBody;
		}
		if ((_flag0 & 0x10000) != 0)
		{
			yield return DisableResponseBuffering;
		}
		if ((_flag0 & 0x20000) != 0)
		{
			yield return HostTraceOutput;
		}
		if ((_flag0 & 0x40000) != 0)
		{
			yield return HostAppName;
		}
		if ((_flag0 & 0x80000) != 0 && ((_initFlag0 & 0x80000) == 0 || InitPropertyHostAppMode()))
		{
			yield return HostAppMode;
		}
		if ((_flag0 & 0x100000) != 0)
		{
			yield return OnAppDisposing;
		}
		if ((_flag0 & 0x200000) != 0)
		{
			yield return DisableResponseCompression;
		}
		if ((_flag0 & 0x400000) != 0)
		{
			yield return ServerUser;
		}
		if ((_flag0 & 0x800000) != 0)
		{
			yield return OnSendingHeaders;
		}
		if ((_flag0 & 0x1000000) != 0)
		{
			yield return ServerCapabilities;
		}
		if ((_flag0 & 0x2000000) != 0)
		{
			yield return ServerRemoteIpAddress;
		}
		if ((_flag0 & 0x4000000) != 0)
		{
			yield return ServerRemotePort;
		}
		if ((_flag0 & 0x8000000) != 0)
		{
			yield return ServerLocalIpAddress;
		}
		if ((_flag0 & 0x10000000) != 0)
		{
			yield return ServerLocalPort;
		}
		if ((_flag0 & 0x20000000) != 0)
		{
			yield return ServerIsLocal;
		}
		if ((_flag0 & 0x40000000) != 0 && ((_initFlag0 & 0x40000000) == 0 || InitPropertyClientCert()))
		{
			yield return ClientCert;
		}
		if ((_flag0 & 0x80000000u) != 0 && ((_initFlag0 & 0x80000000u) == 0 || InitPropertyLoadClientCert()))
		{
			yield return LoadClientCert;
		}
		if ((_flag1 & 1) != 0)
		{
			yield return SendFileAsync;
		}
		if ((_flag1 & 2) != 0 && ((_initFlag1 & 2) == 0 || InitPropertyWebSocketAccept()))
		{
			yield return WebSocketAccept;
		}
		if ((_flag1 & 4) != 0)
		{
			yield return IntegratedPipelineContext;
		}
		if ((_flag1 & 8) != 0)
		{
			yield return IntegratedPipelineStage;
		}
		if ((_flag1 & 0x10) != 0)
		{
			yield return RequestContext;
		}
		if ((_flag1 & 0x20) != 0)
		{
			yield return HttpContextBase;
		}
	}

	private IEnumerable<KeyValuePair<string, object>> PropertiesEnumerable()
	{
		if ((_flag0 & 1) != 0)
		{
			yield return new KeyValuePair<string, object>("owin.Version", OwinVersion);
		}
		if ((_flag0 & 2) != 0)
		{
			yield return new KeyValuePair<string, object>("owin.CallCancelled", CallCancelled);
		}
		if ((_flag0 & 4) != 0)
		{
			yield return new KeyValuePair<string, object>("owin.RequestProtocol", RequestProtocol);
		}
		if ((_flag0 & 8) != 0)
		{
			yield return new KeyValuePair<string, object>("owin.RequestMethod", RequestMethod);
		}
		if ((_flag0 & 0x10) != 0)
		{
			yield return new KeyValuePair<string, object>("owin.RequestScheme", RequestScheme);
		}
		if ((_flag0 & 0x20) != 0)
		{
			yield return new KeyValuePair<string, object>("owin.RequestPathBase", RequestPathBase);
		}
		if ((_flag0 & 0x40) != 0)
		{
			yield return new KeyValuePair<string, object>("owin.RequestPath", RequestPath);
		}
		if ((_flag0 & 0x80) != 0)
		{
			yield return new KeyValuePair<string, object>("owin.RequestQueryString", RequestQueryString);
		}
		if ((_flag0 & 0x100) != 0)
		{
			yield return new KeyValuePair<string, object>("owin.RequestHeaders", RequestHeaders);
		}
		if ((_flag0 & 0x200) != 0)
		{
			yield return new KeyValuePair<string, object>("owin.RequestBody", RequestBody);
		}
		if ((_flag0 & 0x400) != 0)
		{
			yield return new KeyValuePair<string, object>("owin.RequestId", RequestId);
		}
		if ((_flag0 & 0x800) != 0 && ((_initFlag0 & 0x800) == 0 || InitPropertyDisableRequestBuffering()))
		{
			yield return new KeyValuePair<string, object>("server.DisableRequestBuffering", DisableRequestBuffering);
		}
		if ((_flag0 & 0x1000) != 0)
		{
			yield return new KeyValuePair<string, object>("owin.ResponseStatusCode", ResponseStatusCode);
		}
		if ((_flag0 & 0x2000) != 0)
		{
			yield return new KeyValuePair<string, object>("owin.ResponseReasonPhrase", ResponseReasonPhrase);
		}
		if ((_flag0 & 0x4000) != 0)
		{
			yield return new KeyValuePair<string, object>("owin.ResponseHeaders", ResponseHeaders);
		}
		if ((_flag0 & 0x8000) != 0)
		{
			yield return new KeyValuePair<string, object>("owin.ResponseBody", ResponseBody);
		}
		if ((_flag0 & 0x10000) != 0)
		{
			yield return new KeyValuePair<string, object>("server.DisableResponseBuffering", DisableResponseBuffering);
		}
		if ((_flag0 & 0x20000) != 0)
		{
			yield return new KeyValuePair<string, object>("host.TraceOutput", HostTraceOutput);
		}
		if ((_flag0 & 0x40000) != 0)
		{
			yield return new KeyValuePair<string, object>("host.AppName", HostAppName);
		}
		if ((_flag0 & 0x80000) != 0 && ((_initFlag0 & 0x80000) == 0 || InitPropertyHostAppMode()))
		{
			yield return new KeyValuePair<string, object>("host.AppMode", HostAppMode);
		}
		if ((_flag0 & 0x100000) != 0)
		{
			yield return new KeyValuePair<string, object>("host.OnAppDisposing", OnAppDisposing);
		}
		if ((_flag0 & 0x200000) != 0)
		{
			yield return new KeyValuePair<string, object>("systemweb.DisableResponseCompression", DisableResponseCompression);
		}
		if ((_flag0 & 0x400000) != 0)
		{
			yield return new KeyValuePair<string, object>("server.User", ServerUser);
		}
		if ((_flag0 & 0x800000) != 0)
		{
			yield return new KeyValuePair<string, object>("server.OnSendingHeaders", OnSendingHeaders);
		}
		if ((_flag0 & 0x1000000) != 0)
		{
			yield return new KeyValuePair<string, object>("server.Capabilities", ServerCapabilities);
		}
		if ((_flag0 & 0x2000000) != 0)
		{
			yield return new KeyValuePair<string, object>("server.RemoteIpAddress", ServerRemoteIpAddress);
		}
		if ((_flag0 & 0x4000000) != 0)
		{
			yield return new KeyValuePair<string, object>("server.RemotePort", ServerRemotePort);
		}
		if ((_flag0 & 0x8000000) != 0)
		{
			yield return new KeyValuePair<string, object>("server.LocalIpAddress", ServerLocalIpAddress);
		}
		if ((_flag0 & 0x10000000) != 0)
		{
			yield return new KeyValuePair<string, object>("server.LocalPort", ServerLocalPort);
		}
		if ((_flag0 & 0x20000000) != 0)
		{
			yield return new KeyValuePair<string, object>("server.IsLocal", ServerIsLocal);
		}
		if ((_flag0 & 0x40000000) != 0 && ((_initFlag0 & 0x40000000) == 0 || InitPropertyClientCert()))
		{
			yield return new KeyValuePair<string, object>("ssl.ClientCertificate", ClientCert);
		}
		if ((_flag0 & 0x80000000u) != 0 && ((_initFlag0 & 0x80000000u) == 0 || InitPropertyLoadClientCert()))
		{
			yield return new KeyValuePair<string, object>("ssl.LoadClientCertAsync", LoadClientCert);
		}
		if ((_flag1 & 1) != 0)
		{
			yield return new KeyValuePair<string, object>("sendfile.SendAsync", SendFileAsync);
		}
		if ((_flag1 & 2) != 0 && ((_initFlag1 & 2) == 0 || InitPropertyWebSocketAccept()))
		{
			yield return new KeyValuePair<string, object>("websocket.Accept", WebSocketAccept);
		}
		if ((_flag1 & 4) != 0)
		{
			yield return new KeyValuePair<string, object>("integratedpipeline.Context", IntegratedPipelineContext);
		}
		if ((_flag1 & 8) != 0)
		{
			yield return new KeyValuePair<string, object>("integratedpipeline.CurrentStage", IntegratedPipelineStage);
		}
		if ((_flag1 & 0x10) != 0)
		{
			yield return new KeyValuePair<string, object>("System.Web.Routing.RequestContext", RequestContext);
		}
		if ((_flag1 & 0x20) != 0)
		{
			yield return new KeyValuePair<string, object>("System.Web.HttpContextBase", HttpContextBase);
		}
	}
}
