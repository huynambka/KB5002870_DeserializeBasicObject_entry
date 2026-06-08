using System;
using System.ComponentModel;
using System.Globalization;
using System.Linq.Expressions;
using System.Net;
using System.Runtime.InteropServices;
using System.Web.Services.Protocols;
using System.Windows.Forms;
using Microsoft.SharePoint.Client;

namespace Microsoft.PerformancePoint.Scorecards;

[CLSCompliant(false)]
public class AuthenticationManager : IAuthenticationManager, IDisposable
{
	private const string HttpMethodGet = "GET";

	private const string HttpMethodHead = "HEAD";

	private const string HttpMethodOptions = "OPTIONS";

	private const string ClaimHeaderReturnUrl = "X-FORMS_BASED_AUTH_RETURN_URL";

	private const string ClaimHeaderAuthRequired = "X-FORMS_BASED_AUTH_REQUIRED";

	private const string ClaimHeaderDialogSize = "X-FORMS_BASED_AUTH_DIALOG_SIZE";

	private const string ClaimHeaderAuthAccepted = "X-FORMS_BASED_AUTH_ACCEPTED";

	private const string IdcrlHeaderAuthAccepted = "X-IDCRL_ACCEPTED";

	private const string IdcrlEndPoint = "EndPoint";

	private const string IdcrlPolicy = "Policy";

	private const string IdcrlRootDomain = "RootDomain";

	private const string IdcrlBposType = "BPOSIDCRL";

	private const string WssResources = "/_layouts/";

	private const string WssWebService = "/_vti_bin/";

	private const int ClaimsDialogDefaultWidth = 660;

	private const int ClaimsDialogDefaultHeight = 495;

	private static volatile IAuthenticationManager _instance;

	private static readonly object SyncRoot;

	private bool _isAuthenticated;

	private string _siteUrl;

	private Uri _siteUri;

	private NetworkCredential _credentials;

	private string _authCookies;

	private AuthenticationType _authenticationType;

	private bool _usingDefaultCredentials;

	private string _authScheme;

	public static IAuthenticationManager Instance
	{
		get
		{
			if (_instance == null)
			{
				lock (SyncRoot)
				{
					if (_instance == null)
					{
						_instance = new AuthenticationManager();
					}
				}
			}
			return _instance;
		}
	}

	public bool IsAuthenticated
	{
		get
		{
			return _isAuthenticated;
		}
		private set
		{
			_isAuthenticated = value;
			if (!_isAuthenticated)
			{
				ClearCookies();
				_authenticationType = AuthenticationType.Unknown;
				_credentials = null;
				_authCookies = null;
				_authScheme = null;
				if (_usingDefaultCredentials)
				{
					_usingDefaultCredentials = false;
				}
			}
		}
	}

	public string SiteUrl
	{
		get
		{
			return _siteUrl;
		}
		private set
		{
			_siteUrl = value;
			if (!string.IsNullOrEmpty(_siteUrl))
			{
				int num = value.IndexOf("/_layouts/", StringComparison.OrdinalIgnoreCase);
				if (num == -1)
				{
					num = value.IndexOf("/_vti_bin/", StringComparison.OrdinalIgnoreCase);
				}
				if (num != -1)
				{
					_siteUrl = value.Remove(num);
				}
				if (!_siteUrl.EndsWith("/", StringComparison.OrdinalIgnoreCase))
				{
					_siteUrl += "/";
				}
			}
			_siteUri = (string.IsNullOrEmpty(_siteUrl) ? null : new Uri(_siteUrl));
		}
	}

	public AuthenticationType AuthenticationType => _authenticationType;

	public bool UsingDefaultWinCredentials => _usingDefaultCredentials;

	public event EventHandler<EventArgs> AuthenticationInfoChanged;

	static AuthenticationManager()
	{
		SyncRoot = new object();
	}

	private static AuthenticationType GetAuthenticationType(Uri siteUri, out string scheme, out FbaInfo fbaInfo, out IdcrlInfo idcrlInfo)
	{
		WebRequest webRequest = WebRequest.Create(siteUri);
		webRequest.Method = "OPTIONS";
		webRequest.Headers.Add("X-FORMS_BASED_AUTH_ACCEPTED", "t");
		try
		{
			using HttpWebResponse response = (HttpWebResponse)webRequest.GetResponse();
			return ProcessResponseHeaders(response, out scheme, out fbaInfo, out idcrlInfo);
		}
		catch (WebException ex)
		{
			HttpWebResponse response2 = (HttpWebResponse)ex.Response;
			return ProcessResponseHeaders(response2, out scheme, out fbaInfo, out idcrlInfo);
		}
	}

	private static AuthenticationType ProcessResponseHeaders(HttpWebResponse response, out string scheme, out FbaInfo fbaInfo, out IdcrlInfo idcrlInfo)
	{
		AuthenticationType result = AuthenticationType.Unknown;
		scheme = null;
		fbaInfo = default(FbaInfo);
		idcrlInfo = default(IdcrlInfo);
		if (response != null)
		{
			switch (response.StatusCode)
			{
			case HttpStatusCode.OK:
				result = AuthenticationType.Anonymous;
				break;
			case HttpStatusCode.Unauthorized:
				scheme = response.Headers[HttpResponseHeader.WwwAuthenticate];
				if (string.IsNullOrEmpty(scheme))
				{
					result = AuthenticationType.Anonymous;
				}
				else if (scheme.StartsWith("BPOSIDCRL", StringComparison.OrdinalIgnoreCase))
				{
					result = AuthenticationType.Idcrl;
					string[] array = scheme.Split(',');
					for (int i = 0; i < array.Length; i++)
					{
						if (i == 0)
						{
							idcrlInfo.Type = array[i].Trim();
							continue;
						}
						string[] array2 = array[i].Split('=');
						if (array2.Length == 2)
						{
							string text = array2[0].Trim();
							string text2 = array2[1].Trim();
							if (text.Equals("EndPoint", StringComparison.OrdinalIgnoreCase))
							{
								idcrlInfo.EndPoint = text2;
							}
							else if (text.Equals("RootDomain", StringComparison.OrdinalIgnoreCase))
							{
								idcrlInfo.RootDomain = text2;
							}
							else if (text.Equals("Policy", StringComparison.OrdinalIgnoreCase))
							{
								idcrlInfo.Policy = text2;
							}
						}
					}
				}
				else
				{
					result = AuthenticationType.Windows;
				}
				break;
			case HttpStatusCode.Forbidden:
				fbaInfo.ReturnUrl = response.Headers["X-FORMS_BASED_AUTH_RETURN_URL"];
				fbaInfo.LoginUrl = response.Headers["X-FORMS_BASED_AUTH_REQUIRED"];
				fbaInfo.DialogSize = response.Headers["X-FORMS_BASED_AUTH_DIALOG_SIZE"];
				fbaInfo.DialogWidth = 660;
				fbaInfo.DialogHeight = 495;
				result = AuthenticationType.Forms;
				break;
			}
		}
		return result;
	}

	private bool ConnectUsingDefaultCredentials()
	{
		return ConnectUsingCredentials(null, useDefault: true);
	}

	private bool ConnectUsingCredentials(NetworkCredential credentials, bool useDefault)
	{
		WebRequest webRequest = WebRequest.Create(_siteUri);
		if (useDefault)
		{
			webRequest.Credentials = CredentialCache.DefaultCredentials;
		}
		else if (credentials != null)
		{
			webRequest.Credentials = new CredentialCache { { _siteUri, _authScheme, credentials } };
		}
		webRequest.Method = "HEAD";
		try
		{
			using HttpWebResponse httpWebResponse = webRequest.GetResponse() as HttpWebResponse;
			if (httpWebResponse != null && HttpStatusCode.OK == httpWebResponse.StatusCode)
			{
				return true;
			}
		}
		catch (WebException)
		{
			return false;
		}
		return false;
	}

	private void AuthenticateWebRequest(ref HttpWebRequest webRequest)
	{
		if (webRequest == null)
		{
			throw new ArgumentNullException("webRequest");
		}
		if (!IsAuthenticated)
		{
			return;
		}
		if (_authenticationType == AuthenticationType.Forms || _authenticationType == AuthenticationType.Idcrl)
		{
			webRequest.Headers.Add(HttpRequestHeader.Cookie, _authCookies);
		}
		else if (_authenticationType == AuthenticationType.Windows)
		{
			if (_usingDefaultCredentials)
			{
				webRequest.Credentials = CredentialCache.DefaultCredentials;
			}
			else if (_credentials != null)
			{
				webRequest.Credentials = new CredentialCache { { _siteUri, _authScheme, _credentials } };
			}
		}
	}

	private bool ShowWindowsCredentialDialog(ref NetworkCredential credentials)
	{
		bool result = false;
		WindowsCredentialsDialog windowsCredentialsDialog = new WindowsCredentialsDialog();
		windowsCredentialsDialog.MainInstruction = string.Format(CultureInfo.CurrentCulture, Helper.GetString("AuthMan_WinCredDlg_MainInstruction", Helper.GetCurrentUICulture()), new object[1] { SiteUrl });
		windowsCredentialsDialog.ShowSaveCheckBox = false;
		windowsCredentialsDialog.ShowUiForSavedCredentials = true;
		windowsCredentialsDialog.Target = SiteUrl;
		windowsCredentialsDialog.WindowTitle = SiteUrl;
		WindowsCredentialsDialog windowsCredentialsDialog2 = windowsCredentialsDialog;
		if (windowsCredentialsDialog2.ShowDialog() == DialogResult.OK && ConnectUsingCredentials(windowsCredentialsDialog2.Credentials, useDefault: false))
		{
			credentials = windowsCredentialsDialog2.Credentials;
			if (windowsCredentialsDialog2.IsSaveChecked)
			{
				windowsCredentialsDialog2.ConfirmCredentials(confirm: true);
			}
			result = true;
		}
		return result;
	}

	public void Disconnect()
	{
		ClearCookies();
		SiteUrl = string.Empty;
		IsAuthenticated = false;
	}

	public void SetCookies()
	{
		if (!IsAuthenticated || string.IsNullOrEmpty(_authCookies))
		{
			return;
		}
		CookieContainer cookieContainer = new CookieContainer();
		cookieContainer.SetCookies(_siteUri, _authCookies.Replace(';', ','));
		CookieCollection cookies = cookieContainer.GetCookies(_siteUri);
		foreach (Cookie item in cookies)
		{
			string lpszCookieData = string.Format(CultureInfo.InvariantCulture, "{0}={1};httponly;expires={2}{3}", item.Name, item.Value, DateTime.UtcNow.AddMinutes(60.0).ToString("dddd, dd-MM-yyyy hh:mm:ss GMT", CultureInfo.InvariantCulture), item.Secure ? ";Secure" : string.Empty);
			if (!NativeMethods.InternetSetCookieEx(_siteUri.ToString(), item.Name, lpszCookieData, 8192u, IntPtr.Zero))
			{
				throw new Win32Exception(Marshal.GetLastWin32Error());
			}
		}
	}

	public bool ClearCookies()
	{
		bool flag = true;
		if (_siteUri != null && !string.IsNullOrEmpty(_authCookies))
		{
			CookieContainer cookieContainer = new CookieContainer();
			cookieContainer.SetCookies(_siteUri, _authCookies.Replace(';', ','));
			CookieCollection cookies = cookieContainer.GetCookies(_siteUri);
			foreach (Cookie item in cookies)
			{
				string lpszCookieData = string.Format(CultureInfo.InvariantCulture, "{0}={1};httponly;expires={2}{3}", item.Name, string.Empty, DateTime.UtcNow.Subtract(new TimeSpan(365, 0, 0, 0)).ToString("dddd, dd-MM-yyyy hh:mm:ss GMT", CultureInfo.InvariantCulture), item.Secure ? ";secure" : string.Empty);
				flag = NativeMethods.InternetSetCookieEx(_siteUri.ToString(), item.Name, lpszCookieData, 8192u, IntPtr.Zero);
				if (!flag)
				{
					break;
				}
			}
		}
		return flag;
	}

	public bool Authenticate(string siteUrl)
	{
		if (string.IsNullOrEmpty(siteUrl))
		{
			throw new ArgumentNullException("siteUrl");
		}
		return Authenticate(new Uri(siteUrl));
	}

	public bool Authenticate(Uri siteUri)
	{
		if (siteUri == null)
		{
			throw new ArgumentNullException("siteUri");
		}
		if (_siteUri != null && _siteUri.Equals(siteUri) && IsAuthenticated)
		{
			return true;
		}
		Disconnect();
		SiteUrl = siteUri.OriginalString;
		if (_siteUri != null)
		{
			_authenticationType = GetAuthenticationType(_siteUri, out _authScheme, out var fbaInfo, out var idcrlInfo);
			if (_authenticationType == AuthenticationType.Forms)
			{
				try
				{
					using FormsLoginHost formsLoginHost = new FormsLoginHost(fbaInfo);
					formsLoginHost.Text = fbaInfo.LoginUrl;
					formsLoginHost.Width = fbaInfo.DialogWidth;
					formsLoginHost.Height = fbaInfo.DialogHeight;
					if (DialogResult.OK == formsLoginHost.ShowDialog())
					{
						_authCookies = formsLoginHost.AuthCookies;
						IsAuthenticated = true;
					}
				}
				catch (Exception)
				{
					IsAuthenticated = false;
				}
			}
			else if (_authenticationType == AuthenticationType.Idcrl)
			{
				string empty = string.Empty;
				WebRequest webRequest = WebRequest.Create(idcrlInfo.EndPoint);
				webRequest.Method = "GET";
				webRequest.Headers.Add(HttpRequestHeader.Authorization, string.Format(CultureInfo.InvariantCulture, "{0} {1}", new object[2] { idcrlInfo.Type, empty }));
				try
				{
					using HttpWebResponse httpWebResponse = webRequest.GetResponse() as HttpWebResponse;
					if (httpWebResponse != null && HttpStatusCode.OK == httpWebResponse.StatusCode)
					{
						_authCookies = CredentialUtils.GetHttpOnlyCookiesForUrl(siteUri.ToString());
					}
				}
				catch (WebException)
				{
					_authCookies = string.Empty;
				}
			}
			else if (_authenticationType == AuthenticationType.Windows)
			{
				if (ConnectUsingDefaultCredentials())
				{
					IsAuthenticated = true;
					_usingDefaultCredentials = true;
				}
				else
				{
					try
					{
						IsAuthenticated = ShowWindowsCredentialDialog(ref _credentials);
					}
					catch (CredentialException)
					{
						IsAuthenticated = false;
					}
				}
			}
			else if (_authenticationType == AuthenticationType.Anonymous)
			{
				IsAuthenticated = false;
			}
			else if (_authenticationType == AuthenticationType.Unknown)
			{
				IsAuthenticated = false;
			}
		}
		if (this.AuthenticationInfoChanged != null)
		{
			this.AuthenticationInfoChanged(null, EventArgs.Empty);
		}
		return IsAuthenticated;
	}

	public ClientContext GetAuthenticatedClientContext(string siteUrl)
	{
		if (string.IsNullOrEmpty(siteUrl))
		{
			throw new ArgumentNullException("siteUrl");
		}
		return GetAuthenticatedClientContext(new Uri(siteUrl));
	}

	public ClientContext GetAuthenticatedClientContext(Uri siteUri)
	{
		return GetAuthenticatedClientContext(siteUri, overrideUrl: false);
	}

	public ClientContext GetAuthenticatedClientContext(Uri siteUri, bool overrideUrl)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected O, but got Unknown
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		ClientContext val = null;
		if (siteUri == null)
		{
			throw new ArgumentNullException("siteUri");
		}
		if (!IsAuthenticated)
		{
			if (overrideUrl)
			{
				return new ClientContext(siteUri);
			}
			Authenticate(siteUri);
		}
		if (IsAuthenticated)
		{
			try
			{
				val = new ClientContext(siteUri);
				((ClientRuntimeContext)val).ExecutingWebRequest += delegate(object sender, WebRequestEventArgs e)
				{
					if (!string.IsNullOrEmpty(_authCookies))
					{
						e.WebRequestExecutor.RequestHeaders.Add(HttpRequestHeader.Cookie, _authCookies);
					}
					e.WebRequestExecutor.RequestHeaders.Add(HttpRequestHeader.AcceptLanguage, Helper.GetCurrentUICulture().Name);
				};
				if (_authenticationType == AuthenticationType.Windows && !_usingDefaultCredentials && _credentials != null)
				{
					((ClientRuntimeContext)val).Credentials = _credentials;
				}
			}
			catch
			{
				if (val != null)
				{
					((ClientRuntimeContext)val).Dispose();
				}
				throw;
			}
		}
		return val;
	}

	public HttpWebRequest GetAuthenticatedWebRequest(string siteUrl)
	{
		if (string.IsNullOrEmpty(siteUrl))
		{
			throw new ArgumentNullException("siteUrl");
		}
		return GetAuthenticatedWebRequest(new Uri(siteUrl));
	}

	public HttpWebRequest GetAuthenticatedWebRequest(Uri siteUri)
	{
		if (siteUri == null)
		{
			throw new ArgumentNullException("siteUri");
		}
		if (!IsAuthenticated)
		{
			Authenticate(siteUri);
		}
		if (IsAuthenticated)
		{
			HttpWebRequest webRequest = WebRequest.Create(siteUri) as HttpWebRequest;
			AuthenticateWebRequest(ref webRequest);
			return webRequest;
		}
		return null;
	}

	public void AuthenticateWebService(SoapHttpClientProtocol webService)
	{
		AuthenticateWebService(webService, _siteUri);
	}

	public void AuthenticateWebService(SoapHttpClientProtocol webService, string siteUrl)
	{
		if (string.IsNullOrEmpty(siteUrl))
		{
			throw new ArgumentNullException("siteUrl");
		}
		AuthenticateWebService(webService, new Uri(siteUrl));
	}

	public void AuthenticateWebService(SoapHttpClientProtocol webService, Uri siteUri)
	{
		if (webService == null)
		{
			throw new ArgumentNullException("webService");
		}
		if (!IsAuthenticated && !string.IsNullOrEmpty(webService.Url))
		{
			Instance.Authenticate(webService.Url);
		}
		if (!IsAuthenticated)
		{
			return;
		}
		if (_authenticationType == AuthenticationType.Forms || _authenticationType == AuthenticationType.Idcrl)
		{
			webService.CookieContainer = new CookieContainer();
			webService.CookieContainer.SetCookies(_siteUri, _authCookies.Replace(';', ','));
		}
		else if (_authenticationType == AuthenticationType.Windows)
		{
			if (_usingDefaultCredentials)
			{
				webService.Credentials = CredentialCache.DefaultCredentials;
			}
			else if (_credentials != null)
			{
				webService.Credentials = new CredentialCache { { siteUri, _authScheme, _credentials } };
			}
		}
	}

	public string GetWebBrowserAdditionalHeaders()
	{
		if (!IsAuthenticated)
		{
			return string.Empty;
		}
		if (_authCookies != null)
		{
			return string.Format(CultureInfo.InvariantCulture, "{0}: {1}{2}", new object[3]
			{
				HttpRequestHeader.Cookie,
				_authCookies,
				Environment.NewLine
			});
		}
		return string.Empty;
	}

	public string GetAuthenticatedUserName()
	{
		if (!IsAuthenticated)
		{
			return string.Empty;
		}
		ClientContext authenticatedClientContext = GetAuthenticatedClientContext(SiteUrl);
		try
		{
			Web web = authenticatedClientContext.Web;
			User currentUser = authenticatedClientContext.Web.CurrentUser;
			((ClientRuntimeContext)authenticatedClientContext).Load<Web>(web, new Expression<Func<Web, object>>[0]);
			((ClientRuntimeContext)authenticatedClientContext).Load<User>(currentUser, new Expression<Func<User, object>>[0]);
			((ClientRuntimeContext)authenticatedClientContext).ExecuteQuery();
			return ((Principal)web.CurrentUser).Title;
		}
		finally
		{
			((IDisposable)authenticatedClientContext)?.Dispose();
		}
	}

	protected virtual void Dispose(bool disposing)
	{
		if (disposing)
		{
			Disconnect();
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}
}
