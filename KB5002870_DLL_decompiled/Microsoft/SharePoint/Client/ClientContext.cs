using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;

namespace Microsoft.SharePoint.Client;

public class ClientContext : ClientRuntimeContext
{
	private class AsyncRequestState
	{
		private ClientRequestSucceededEventHandler m_succeededCallback;

		private ClientRequestFailedEventHandler m_failedCallback;

		private HttpWebRequest m_webRequest;

		private ClientRequest m_clientRequest;

		public ClientRequestSucceededEventHandler SucceededCallback => m_succeededCallback;

		public ClientRequestFailedEventHandler FailedCallback => m_failedCallback;

		public HttpWebRequest WebRequest => m_webRequest;

		public ClientRequest ClientRequest => m_clientRequest;

		public AsyncRequestState(ClientRequestSucceededEventHandler succeededCallback, ClientRequestFailedEventHandler failedCallback, HttpWebRequest webRequest, ClientRequest clientRequest)
		{
			m_succeededCallback = succeededCallback;
			m_failedCallback = failedCallback;
			m_webRequest = webRequest;
			m_clientRequest = clientRequest;
		}
	}

	private class CallbackAuthenticator
	{
		private AuthenticatorBase m_authenticator;

		private ClientContext m_clientContext;

		private ClientRequestSucceededEventHandler m_succeededCallback;

		private ClientRequestFailedEventHandler m_failedCallback;

		private ClientRequest m_request;

		public CallbackAuthenticator(AuthenticatorBase atr, ClientContext clientContext, ClientRequest request, ClientRequestSucceededEventHandler succeededCallback, ClientRequestFailedEventHandler failedCallback)
		{
			m_authenticator = atr;
			m_authenticator.AuthenticationCompleted += OnAuthenticationCompleted;
			m_succeededCallback = succeededCallback;
			m_failedCallback = failedCallback;
			m_request = request;
			m_clientContext = clientContext;
		}

		public void Authenticate()
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Invalid comparison between Unknown and I4
			if ((int)m_authenticator.Status != 1)
			{
				m_authenticator.Authenticate(new Uri(((ClientRuntimeContext)m_clientContext).Url));
			}
		}

		private void OnAuthenticationCompleted(object sender, AuthenticationCompletedEventArgs e)
		{
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Expected O, but got Unknown
			m_authenticator.AuthenticationCompleted -= OnAuthenticationCompleted;
			if (((AsyncCompletedEventArgs)(object)e).Error != null)
			{
				if (m_failedCallback != null)
				{
					m_failedCallback.Invoke((object)m_clientContext, new ClientRequestFailedEventArgs(m_request, ((AsyncCompletedEventArgs)(object)e).Error));
				}
			}
			else
			{
				((ClientRuntimeContext)m_clientContext).Url = ((AuthenticatorBase)((sender is AuthenticatorBase) ? sender : null)).Url.AbsoluteUri;
				m_clientContext.ExecuteQueryAsyncInternal(m_request, m_succeededCallback, m_failedCallback);
			}
		}
	}

	private const string GetUpdatedFormDigestInfoRequestBody = "<?xml version=\"1.0\" encoding=\"utf-8\"?>\r\n<soap:Envelope xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns:soap=\"http://schemas.xmlsoap.org/soap/envelope/\">\r\n  <soap:Body>\r\n    <GetUpdatedFormDigestInformation xmlns=\"http://schemas.microsoft.com/sharepoint/soap/\" />\r\n  </soap:Body>\r\n</soap:Envelope>";

	private Web m_web;

	private Site m_site;

	private RequestResources m_requestResources;

	private bool m_formDigestHandlingEnabled = true;

	private FormDigestInfo m_formDigestInfo;

	private static bool s_addedScriptTypeAssembly;

	public Web Web
	{
		get
		{
			if (m_web == null)
			{
				RequestContext current = RequestContext.GetCurrent((ClientRuntimeContext)(object)this);
				m_web = current.Web;
			}
			return m_web;
		}
	}

	public Site Site
	{
		get
		{
			if (m_site == null)
			{
				RequestContext current = RequestContext.GetCurrent((ClientRuntimeContext)(object)this);
				m_site = current.Site;
			}
			return m_site;
		}
	}

	public RequestResources RequestResources
	{
		get
		{
			if (m_requestResources == null)
			{
				m_requestResources = new RequestResources();
			}
			return m_requestResources;
		}
	}

	private string RequestResourceHeaderValue
	{
		get
		{
			if (m_requestResources == null)
			{
				return null;
			}
			return m_requestResources.ToHttpHeaderValue();
		}
	}

	public bool FormDigestHandlingEnabled
	{
		get
		{
			return m_formDigestHandlingEnabled;
		}
		set
		{
			m_formDigestHandlingEnabled = value;
		}
	}

	public Version ServerVersion => ((ClientRuntimeContext)this).ServerLibraryVersion;

	public ClientContext(string webFullUrl)
		: base(webFullUrl)
	{
	}

	public ClientContext(Uri webFullUrl)
		: base((webFullUrl == null) ? null : webFullUrl.ToString())
	{
	}

	private string GetValueFromResponse(string response, string beginTag, string endTag)
	{
		int num = response.IndexOf(beginTag);
		if (num < 0)
		{
			return null;
		}
		num += beginTag.Length;
		int num2 = response.IndexOf(endTag);
		if (num2 < 0)
		{
			return null;
		}
		if (num > num2)
		{
			return null;
		}
		return response.Substring(num, num2 - num);
	}

	private string GetSitesAsmxUrl()
	{
		string text = ((ClientRuntimeContext)this).Url;
		if (!text.EndsWith("/"))
		{
			text += "/";
		}
		text += "_vti_bin/sites.asmx";
		if (ApplicationContext.Current != null && string.Compare(ApplicationContext.Current.Url, ((ClientRuntimeContext)this).Url, StringComparison.OrdinalIgnoreCase) == 0)
		{
			text = ApplicationContext.Current.GetRequestUrl(text);
		}
		return text;
	}

	private void BuildGetUpdatedFormDigestInfoRequestBody(Stream requestStream)
	{
		TextWriter textWriter = new StreamWriter(requestStream, Encoding.UTF8);
		textWriter.Write("<?xml version=\"1.0\" encoding=\"utf-8\"?>\r\n<soap:Envelope xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns:soap=\"http://schemas.xmlsoap.org/soap/envelope/\">\r\n  <soap:Body>\r\n    <GetUpdatedFormDigestInformation xmlns=\"http://schemas.microsoft.com/sharepoint/soap/\" />\r\n  </soap:Body>\r\n</soap:Envelope>");
		textWriter.Flush();
	}

	private FormDigestInfo ParseFormDigest(Stream responseStream)
	{
		TextReader textReader = new StreamReader(responseStream);
		string response = textReader.ReadToEnd();
		string valueFromResponse = GetValueFromResponse(response, "<DigestValue>", "</DigestValue>");
		string valueFromResponse2 = GetValueFromResponse(response, "<TimeoutSeconds>", "</TimeoutSeconds>");
		string valueFromResponse3 = GetValueFromResponse(response, "<SupportedSchemaVersions>", "</SupportedSchemaVersions>");
		if (valueFromResponse == null || valueFromResponse2 == null)
		{
			return null;
		}
		int num = int.Parse(valueFromResponse2, CultureInfo.InvariantCulture);
		Version version = null;
		if (valueFromResponse3 != null)
		{
			IEnumerable<Version> source = from str in valueFromResponse3.Split(',')
				select new Version(str);
			foreach (Version item in source.OrderBy((Version v) => v))
			{
				if (!(item > ClientSchemaVersions.CurrentVersion))
				{
					version = item;
					continue;
				}
				break;
			}
		}
		if (version == null)
		{
			version = ClientSchemaVersions.CurrentVersion;
		}
		FormDigestInfo formDigestInfo = new FormDigestInfo();
		formDigestInfo.DigestValue = valueFromResponse;
		formDigestInfo.Expiration = DateTime.UtcNow.AddSeconds((double)num * 0.75);
		formDigestInfo.RequestSchemaVersion = version;
		return formDigestInfo;
	}

	internal void FireExecutingWebRequestEventInternal(WebRequestEventArgs args)
	{
		((ClientRuntimeContext)this).OnExecutingWebRequest(args);
	}

	public override void ExecuteQueryAsync(ClientRequestSucceededEventHandler succeededCallback, ClientRequestFailedEventHandler failedCallback)
	{
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Invalid comparison between Unknown and I4
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Expected O, but got Unknown
		string requestResourceHeaderValue = RequestResourceHeaderValue;
		if (!string.IsNullOrEmpty(requestResourceHeaderValue))
		{
			((ClientRuntimeContext)this).PendingRequest.WebRequest.Headers["X-SP-REQUESTRESOURCES"] = requestResourceHeaderValue;
		}
		if (((ClientRuntimeContext)this).Credentials != null)
		{
			ICredentials credentials = ((ClientRuntimeContext)this).Credentials;
			AuthenticatorBase val = (AuthenticatorBase)((credentials is AuthenticatorBase) ? credentials : null);
			if (val != null)
			{
				if (val.Url != null && Uri.Compare(new Uri(((ClientRuntimeContext)this).Url), val.Url, UriComponents.HttpRequestUrl, UriFormat.Unescaped, StringComparison.OrdinalIgnoreCase) != 0)
				{
					if (failedCallback != null)
					{
						failedCallback.Invoke((object)this, new ClientRequestFailedEventArgs(((ClientRuntimeContext)this).PendingRequest, (Exception)new InvalidOperationException(Resources.GetString("InvalidAuthenticatorObj"))));
					}
					return;
				}
				if ((int)val.Status != 2)
				{
					ClientRequest request = ((ClientRuntimeContext)this).SetPendingRequestToBeExecuted();
					m_formDigestInfo = null;
					CallbackAuthenticator callbackAuthenticator = new CallbackAuthenticator(val, this, request, succeededCallback, failedCallback);
					callbackAuthenticator.Authenticate();
					return;
				}
			}
		}
		ExecuteQueryAsyncInternal(null, succeededCallback, failedCallback);
	}

	private void ExecuteQueryAsyncInternal(ClientRequest clientRequest, ClientRequestSucceededEventHandler succeededCallback, ClientRequestFailedEventHandler failedCallback)
	{
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Expected O, but got Unknown
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Expected O, but got Unknown
		if (!s_addedScriptTypeAssembly)
		{
			s_addedScriptTypeAssembly = true;
			ClientRuntimeContext.AddClientTypeAssembly(typeof(ClientContext).Assembly);
		}
		if (!FormDigestHandlingEnabled)
		{
			((ClientRuntimeContext)this).ExecuteQueryAsync(succeededCallback, failedCallback);
			return;
		}
		try
		{
			if (m_formDigestInfo == null && ApplicationContext.Current != null && string.Compare(ApplicationContext.Current.Url, ((ClientRuntimeContext)this).Url, StringComparison.OrdinalIgnoreCase) == 0 && !string.IsNullOrEmpty(ApplicationContext.Current.FormDigest))
			{
				m_formDigestInfo = new FormDigestInfo();
				m_formDigestInfo.DigestValue = ApplicationContext.Current.FormDigest;
				m_formDigestInfo.Expiration = ApplicationContext.Current.FormDigestExpiration;
			}
			if (m_formDigestInfo != null && m_formDigestInfo.Expiration > DateTime.UtcNow)
			{
				((ClientRuntimeContext)this).PendingRequest.WebRequest.Headers["X-RequestDigest"] = m_formDigestInfo.DigestValue;
				if (m_formDigestInfo.RequestSchemaVersion != null)
				{
					((ClientRuntimeContext)this).RequestSchemaVersion = m_formDigestInfo.RequestSchemaVersion;
				}
				((ClientRuntimeContext)this).ExecuteQueryAsync(succeededCallback, failedCallback);
				return;
			}
			string sitesAsmxUrl = GetSitesAsmxUrl();
			HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(sitesAsmxUrl));
			FireExecutingWebRequestEventInternal(new WebRequestEventArgs(httpWebRequest));
			httpWebRequest.ContentType = "text/xml";
			httpWebRequest.Method = "POST";
			httpWebRequest.Headers["SOAPAction"] = "http://schemas.microsoft.com/sharepoint/soap/GetUpdatedFormDigestInformation";
			if (ApplicationContext.Current != null && !string.IsNullOrEmpty(ApplicationContext.Current.RequestToken))
			{
				httpWebRequest.Headers["X-RequestToken"] = ApplicationContext.Current.RequestToken;
			}
			ClientRuntimeContext.SetupRequestCredentialForPhone((ClientRuntimeContext)(object)this, httpWebRequest);
			if (clientRequest == null)
			{
				clientRequest = ((ClientRuntimeContext)this).SetPendingRequestToBeExecuted();
			}
			httpWebRequest.BeginGetRequestStream(OnGetRequestStream, new AsyncRequestState(succeededCallback, failedCallback, httpWebRequest, clientRequest));
		}
		catch (Exception ex)
		{
			if (failedCallback != null)
			{
				failedCallback.Invoke((object)this, new ClientRequestFailedEventArgs(((ClientRuntimeContext)this).PendingRequest, ex));
			}
		}
	}

	private void OnGetRequestStream(IAsyncResult asyncResult)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected O, but got Unknown
		AsyncRequestState asyncRequestState = (AsyncRequestState)asyncResult.AsyncState;
		try
		{
			using (Stream requestStream = asyncRequestState.WebRequest.EndGetRequestStream(asyncResult))
			{
				BuildGetUpdatedFormDigestInfoRequestBody(requestStream);
			}
			asyncRequestState.WebRequest.BeginGetResponse(OnGetResponse, asyncRequestState);
		}
		catch (Exception ex)
		{
			ClientRuntimeContext.ClearCookieIfExpired((ClientRuntimeContext)(object)this, ex);
			if (asyncRequestState.FailedCallback != null)
			{
				asyncRequestState.FailedCallback.Invoke((object)this, new ClientRequestFailedEventArgs(((ClientRuntimeContext)this).PendingRequest, ex));
			}
		}
	}

	private void OnGetResponse(IAsyncResult asyncResult)
	{
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Expected O, but got Unknown
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		AsyncRequestState asyncRequestState = (AsyncRequestState)asyncResult.AsyncState;
		try
		{
			HttpWebResponse httpWebResponse = (HttpWebResponse)asyncRequestState.WebRequest.EndGetResponse(asyncResult);
			if (httpWebResponse.StatusCode != HttpStatusCode.OK || httpWebResponse.ContentType.ToLower(CultureInfo.InvariantCulture).IndexOf("text/xml") < 0)
			{
				throw new ClientRequestException(Resources.GetString("CannotContactSite", new object[1] { ((ClientRuntimeContext)this).Url }));
			}
			FormDigestInfo formDigestInfo = ParseFormDigest(httpWebResponse.GetResponseStream());
			if (formDigestInfo == null)
			{
				throw new ClientRequestException(Resources.GetString("CannotContactSite", new object[1] { ((ClientRuntimeContext)this).Url }));
			}
			m_formDigestInfo = formDigestInfo;
			asyncRequestState.ClientRequest.WebRequest.Headers["X-RequestDigest"] = m_formDigestInfo.DigestValue;
			if (m_formDigestInfo.RequestSchemaVersion != null)
			{
				((ClientRuntimeContext)this).RequestSchemaVersion = m_formDigestInfo.RequestSchemaVersion;
			}
			((ClientRuntimeContext)this).ExecuteQueryAsync(asyncRequestState.ClientRequest, asyncRequestState.SucceededCallback, asyncRequestState.FailedCallback);
		}
		catch (Exception ex)
		{
			ClientRuntimeContext.ClearCookieIfExpired((ClientRuntimeContext)(object)this, ex);
			if (asyncRequestState.FailedCallback != null)
			{
				asyncRequestState.FailedCallback.Invoke((object)this, new ClientRequestFailedEventArgs(((ClientRuntimeContext)this).PendingRequest, ex));
			}
		}
	}
}
