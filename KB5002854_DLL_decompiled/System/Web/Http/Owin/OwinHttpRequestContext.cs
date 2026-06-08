using System.Net.Http;
using System.Security.Cryptography.X509Certificates;
using System.Security.Principal;
using System.Threading;
using System.Web.Http.Controllers;
using System.Web.Http.Routing;
using Microsoft.Owin;

namespace System.Web.Http.Owin;

internal class OwinHttpRequestContext : HttpRequestContext
{
	private readonly IOwinContext _context;

	private readonly HttpRequestMessage _request;

	private X509Certificate2 _clientCertificate;

	private bool _clientCertificateSet;

	private bool _includeErrorDetail;

	private bool _includeErrorDetailSet;

	private bool _isLocal;

	private bool _isLocalSet;

	private UrlHelper _url;

	private bool _urlSet;

	private string _virtualPathRoot;

	private bool _virtualPathRootSet;

	public IOwinContext Context => _context;

	public HttpRequestMessage Request => _request;

	public override X509Certificate2 ClientCertificate
	{
		get
		{
			if (!_clientCertificateSet)
			{
				_clientCertificate = _context.Get<X509Certificate2>("ssl.ClientCertificate");
				_clientCertificateSet = true;
			}
			return _clientCertificate;
		}
		set
		{
			_clientCertificate = value;
			_clientCertificateSet = true;
		}
	}

	public override bool IncludeErrorDetail
	{
		get
		{
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected I4, but got Unknown
			if (!_includeErrorDetailSet)
			{
				HttpConfiguration configuration = ((HttpRequestContext)this).Configuration;
				IncludeErrorDetailPolicy val = ((configuration == null) ? ((IncludeErrorDetailPolicy)0) : configuration.IncludeErrorDetailPolicy);
				IncludeErrorDetailPolicy val2 = val;
				bool includeErrorDetail;
				switch ((int)val2)
				{
				case 0:
				case 1:
					includeErrorDetail = ((HttpRequestContext)this).IsLocal;
					break;
				case 2:
					includeErrorDetail = true;
					break;
				default:
					includeErrorDetail = false;
					break;
				}
				_includeErrorDetail = includeErrorDetail;
				_includeErrorDetailSet = true;
			}
			return _includeErrorDetail;
		}
		set
		{
			_includeErrorDetail = value;
			_includeErrorDetailSet = true;
		}
	}

	public override bool IsLocal
	{
		get
		{
			if (!_isLocalSet)
			{
				_isLocal = _context.Get<bool>("server.IsLocal");
				_isLocalSet = true;
			}
			return _isLocal;
		}
		set
		{
			_isLocal = value;
			_isLocalSet = true;
		}
	}

	public override IPrincipal Principal
	{
		get
		{
			return _context.Request.User;
		}
		set
		{
			_context.Request.User = value;
			Thread.CurrentPrincipal = value;
		}
	}

	public override UrlHelper Url
	{
		get
		{
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Expected O, but got Unknown
			if (!_urlSet)
			{
				_url = new UrlHelper(_request);
				_urlSet = true;
			}
			return _url;
		}
		set
		{
			_url = value;
			_urlSet = true;
		}
	}

	public override string VirtualPathRoot
	{
		get
		{
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			if (!_virtualPathRootSet)
			{
				string text = ((object)_context.Request.PathBase/*cast due to .constrained prefix*/).ToString();
				_virtualPathRoot = (string.IsNullOrEmpty(text) ? "/" : text);
				_virtualPathRootSet = true;
			}
			return _virtualPathRoot;
		}
		set
		{
			_virtualPathRoot = value;
			_virtualPathRootSet = true;
		}
	}

	public OwinHttpRequestContext(IOwinContext context, HttpRequestMessage request)
	{
		_context = context;
		_request = request;
	}
}
