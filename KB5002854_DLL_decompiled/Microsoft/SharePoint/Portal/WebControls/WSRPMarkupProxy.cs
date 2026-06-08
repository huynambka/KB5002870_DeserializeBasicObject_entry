using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net;
using System.Security.Permissions;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Services.Protocols;
using System.Web.UI;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.SharePoint.Portal.WebControls.WSRPWebService;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class WSRPMarkupProxy : Page
{
	private delegate string MatchProcessor(string match);

	private WSRPProducer producer;

	private PortletContext portletContext;

	private RegistrationContext registrationContext;

	private SessionContext sessionContext;

	private ICredentials wsCredentials;

	private CookieContainer cookies;

	private WSRPProducer Producer
	{
		get
		{
			if (producer == null)
			{
				string value = SPRequestParameterUtility.GetValue<string>(base.Request, "WSRPProducer");
				if (value == null)
				{
					throw new ArgumentException("WSRPProducer must be specified");
				}
				Dictionary<string, WSRPProducer> producers = WSRPConfigurationToolPart.Producers;
				if (!string.IsNullOrEmpty(WSRPConfigurationToolPart.ConfigurationFileError))
				{
					throw new ArgumentException(WSRPConfigurationToolPart.ConfigurationFileError);
				}
				if (!producers.ContainsKey(value))
				{
					throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)6558), new object[1] { value }));
				}
				producer = producers[value];
			}
			return producer;
		}
	}

	private CookieContainer Cookies
	{
		get
		{
			if (cookies == null && base.Request.Cookies != null)
			{
				cookies = new CookieContainer();
				CollectCookies(cookies);
			}
			return cookies;
		}
		set
		{
			cookies = value;
		}
	}

	private bool AllowScripts => Producer.AllowScripts;

	private bool IsAnonymous => SPRequestParameterUtility.GetValue<bool?>(base.Request, "WSRPIsAnonymous").Value;

	private string UserContextKey
	{
		get
		{
			if (IsAnonymous)
			{
				return WSRPDisplayStrings.Anonymous;
			}
			return ((SPPrincipal)SPControl.GetContextWeb(Context).CurrentUser).Name;
		}
	}

	private string QualifiedName => SPRequestParameterUtility.GetValue<string>(base.Request, "WSRPQualifiedName");

	private ICredentials WSCredentials
	{
		get
		{
			if (wsCredentials == null)
			{
				if (!string.IsNullOrEmpty(SsoApplicationName))
				{
					wsCredentials = WSRPUtility.GetCredentials(SsoApplicationName);
				}
				else
				{
					wsCredentials = CredentialCache.DefaultNetworkCredentials;
				}
			}
			return wsCredentials;
		}
	}

	private string PortletHandle => SPRequestParameterUtility.GetValue<string>(base.Request, "WSRPPortletHandle");

	private string PortletState => SPRequestParameterUtility.GetValue<string>(base.Request, "WSRPPortletState");

	private string RegistrationHandle => SPRequestParameterUtility.GetValue<string>(base.Request, "WSRPRegistrationHandle");

	private string RegistrationState => SPRequestParameterUtility.GetValue<string>(base.Request, "WSRPRegistrationState");

	private string SessionID => SPRequestParameterUtility.GetValue<string>(base.Request, "WSRPSessionId");

	private string SessionExpiry => SPRequestParameterUtility.GetValue<string>(base.Request, "WSRPSessionExpiry");

	private PortletContext PortletContext
	{
		get
		{
			if (portletContext == null)
			{
				portletContext = new PortletContext();
				portletContext.portletHandle = PortletHandle;
				if (PortletState != null)
				{
					portletContext.portletState = WSRPUtility.GetBytes(PortletState);
				}
			}
			return portletContext;
		}
		set
		{
			portletContext = value;
		}
	}

	private RegistrationContext RegistrationContext
	{
		get
		{
			if (registrationContext == null)
			{
				registrationContext = new RegistrationContext();
				registrationContext.registrationHandle = RegistrationHandle;
				if (RegistrationState != null)
				{
					registrationContext.registrationState = WSRPUtility.GetBytes(RegistrationState);
				}
			}
			return registrationContext;
		}
	}

	private SessionContext SessionContext
	{
		get
		{
			if (sessionContext == null && SessionID != null)
			{
				sessionContext = new SessionContext();
				sessionContext.sessionID = SessionID;
				if (SessionExpiry != null)
				{
					sessionContext.expires = int.Parse(SessionExpiry, CultureInfo.CurrentCulture);
				}
			}
			return sessionContext;
		}
		set
		{
			sessionContext = value;
		}
	}

	private UserContext UserContext
	{
		get
		{
			UserContext userContext = new UserContext();
			userContext.userContextKey = UserContextKey;
			return userContext;
		}
	}

	private RuntimeContext RuntimeContext
	{
		get
		{
			RuntimeContext runtimeContext = new RuntimeContext();
			if (Page.Request.IsAuthenticated)
			{
				runtimeContext.userAuthentication = "wsrp:password";
			}
			else
			{
				runtimeContext.userAuthentication = "wsrp:none";
			}
			if (SessionContext != null)
			{
				runtimeContext.sessionID = SessionContext.sessionID;
			}
			runtimeContext.templates = CreateTemplates();
			return runtimeContext;
		}
	}

	private string SsoApplicationName => Producer.SsoApplicationName;

	private string MarkupUrl => Producer.MarkupUrl;

	private string WSRPFormAction
	{
		get
		{
			string text = SPRequestParameterUtility.GetValue<string>(base.Request, "WSRPAction");
			if (text != null)
			{
				text = SPEncode.UrlDecodeAsUrl(text);
				text = Uri.UnescapeDataString(text);
			}
			return text;
		}
	}

	private string Mode => SPRequestParameterUtility.GetValue<string>(base.Request, "WSRPMode");

	private string WindowState => SPRequestParameterUtility.GetValue<string>(base.Request, "WSRPWindowState");

	protected override void OnInit(EventArgs e)
	{
		((SPSecurableObject)SPContext.Current.Web).CheckPermissions((SPBasePermissions)4096);
		base.OnInit(e);
	}

	protected override void Render(HtmlTextWriter writer)
	{
		string empty = string.Empty;
		try
		{
			RenderPortlet(writer);
			SetCookies();
			return;
		}
		catch (ArgumentException ex)
		{
			WSRPUtility.LogException(ex, "WSRPMarkupProxy.Render");
			empty = ex.Message;
		}
		catch (SoapException ex2)
		{
			WSRPUtility.LogException(ex2, "WSRPMarkupProxy.Render");
			empty = ex2.Message;
		}
		catch (FormatException ex3)
		{
			WSRPUtility.LogException(ex3, "WSRPMarkupProxy.Render");
			empty = ex3.Message;
		}
		RenderPreHtml(writer);
		RenderError(empty, writer, encode: true);
		RenderPostHtml(writer);
	}

	private static void RenderPreHtml(HtmlTextWriter writer)
	{
		writer.Write("<html><head><link rel=\"stylesheet\" type=\"text/css\" href=\"/_layouts/" + CultureInfo.CurrentCulture.LCID + "/styles/core.css\"/></head>\n<body class=\"ms-WPBody\">");
	}

	private static void RenderPostHtml(HtmlTextWriter writer)
	{
		writer.Write("\n</body>\n</html>");
	}

	public void RenderPortlet(HtmlTextWriter writer)
	{
		//IL_00e7: Expected O, but got Unknown
		//IL_0192: Expected O, but got Unknown
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		try
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			if (WSRPFormAction != null)
			{
				dictionary = WSRPUtility.ParseWSRPParameters(WSRPFormAction);
				if (dictionary.ContainsKey("wsrp-urlType"))
				{
					string text = dictionary["wsrp-urlType"];
					if (text.Equals("blockingAction"))
					{
						RenderPreHtml(writer);
						writer.Write(DoBlockingInteraction(dictionary));
						RenderPostHtml(writer);
						return;
					}
					if (text.Equals("resource"))
					{
						RenderResource(dictionary["wsrp-url"]);
						return;
					}
				}
				else if (dictionary.ContainsKey("wsrp-url"))
				{
					RenderResource(dictionary["wsrp-url"]);
					return;
				}
			}
			RenderPreHtml(writer);
			writer.Write(DoGetMarkUp(dictionary));
			RenderPostHtml(writer);
		}
		catch (SecureStoreTargetApplicationNotFoundException)
		{
			RenderError(WSRPDisplayStrings.SsoApplicationNotFound, writer, encode: true);
		}
		catch (SecureStoreCredentialsNotFoundException ex2)
		{
			SecureStoreCredentialsNotFoundException ex3 = ex2;
			WSRPUtility.LogException((Exception)(object)ex3, "WSRPMarkupProxy.RenderPortlet");
			string text2 = ((ex3.CredentialManagementUrl != null) ? ex3.CredentialManagementUrl.ToString() : string.Empty);
			string setSsoCredentials = WSRPDisplayStrings.SetSsoCredentials;
			string text3 = WSRPUtility.Format("<{0} {1}=\"javascript:var ssoWindow=window.open('{2}')\">{3}{4}{5}</{0}>", HtmlConstants.A, HtmlConstants.HRef, WCUtil.EcmaText(text2), HtmlConstants.BTagStart, WSRPDisplayStrings.Link, HtmlConstants.BTagEnd);
			RenderError(string.Format(CultureInfo.CurrentCulture, setSsoCredentials, new object[1] { text3 }), writer, encode: false);
		}
		catch (SecureStoreException ex4)
		{
			SecureStoreException e = ex4;
			WSRPUtility.LogException((Exception)(object)e, "WSRPMarkupProxy.RenderPortlet");
			RenderError(WSRPDisplayStrings.SsoError, writer, encode: true);
		}
		catch (SoapException ex5)
		{
			WSRPUtility.LogException(ex5, "WSRPMarkupProxy.RenderPortlet");
			if (ex5.Code != null)
			{
				string name = ex5.Code.Name;
				string value = ex5.Code.Namespace;
				if ("urn:oasis:names:tc:wsrp:v1:types".Equals(value) && "UnsupportedMode".Equals(name))
				{
					RenderError(WSRPDisplayStrings.UnsupportedPortletMode, writer, encode: true);
					return;
				}
			}
			RenderError(WSRPDisplayStrings.SOAPError, writer, encode: true);
		}
		catch (WebException e2)
		{
			WSRPUtility.LogException(e2, "WSRPMarkupProxy.RenderPortlet");
			RenderError(WSRPDisplayStrings.WebExceptionMessage, writer, encode: true);
		}
	}

	private void RenderError(string errorMessage, HtmlTextWriter writer, bool encode)
	{
		if (!string.IsNullOrEmpty(errorMessage))
		{
			MessagePanel messagePanel = new MessagePanel();
			messagePanel.AddMessage(MessageKind.Error, encode, errorMessage);
			Controls.Add(messagePanel);
			messagePanel.RenderControl(writer);
			Controls.Remove(messagePanel);
		}
	}

	private string DoGetMarkUp(Dictionary<string, string> parameters)
	{
		WSRP_v1_Markup_Binding_SOAP wSRP_v1_Markup_Binding_SOAP = new WSRP_v1_Markup_Binding_SOAP();
		wSRP_v1_Markup_Binding_SOAP.Url = MarkupUrl;
		wSRP_v1_Markup_Binding_SOAP.CookieContainer = Cookies;
		wSRP_v1_Markup_Binding_SOAP.Credentials = WSCredentials;
		wSRP_v1_Markup_Binding_SOAP.Proxy = WSRPUtility.GetProxy(Producer.ProxyAddress);
		getMarkup getMarkup = new getMarkup();
		getMarkup.registrationContext = RegistrationContext;
		getMarkup.portletContext = PortletContext;
		getMarkup.runtimeContext = RuntimeContext;
		getMarkup.userContext = UserContext;
		getMarkup.markupParams = CreateMarkupParams(parameters);
		MarkupResponse markupResponse = null;
		try
		{
			markupResponse = wSRP_v1_Markup_Binding_SOAP.getMarkup(getMarkup);
		}
		catch (SoapException ex)
		{
			WSRPUtility.LogException(ex, "WSRPMarkupProxy.DoGetMarkup");
			if (ex.Code.IsEmpty || !ex.Code.Namespace.Equals("urn:oasis:names:tc:wsrp:v1:types"))
			{
				throw;
			}
			string name = ex.Code.Name;
			if (name.Equals("InvalidCookie"))
			{
				Cookies = new CookieContainer();
				wSRP_v1_Markup_Binding_SOAP.CookieContainer = Cookies;
				initCookie initCookie = new initCookie();
				initCookie.registrationContext = RegistrationContext;
				wSRP_v1_Markup_Binding_SOAP.initCookie(initCookie);
			}
			else
			{
				if (!name.Equals("InvalidSession"))
				{
					throw;
				}
				SessionContext = new SessionContext();
				getMarkup.runtimeContext = RuntimeContext;
			}
			markupResponse = wSRP_v1_Markup_Binding_SOAP.getMarkup(getMarkup);
		}
		if (markupResponse.sessionContext != null)
		{
			SessionContext = markupResponse.sessionContext;
		}
		return ProcessMarkup(markupResponse.markupContext.markupString);
	}

	private string DoBlockingInteraction(Dictionary<string, string> parameters)
	{
		WSRP_v1_Markup_Binding_SOAP wSRP_v1_Markup_Binding_SOAP = new WSRP_v1_Markup_Binding_SOAP();
		wSRP_v1_Markup_Binding_SOAP.Url = MarkupUrl;
		wSRP_v1_Markup_Binding_SOAP.CookieContainer = Cookies;
		wSRP_v1_Markup_Binding_SOAP.Credentials = WSCredentials;
		wSRP_v1_Markup_Binding_SOAP.Proxy = WSRPUtility.GetProxy(Producer.ProxyAddress);
		performBlockingInteraction performBlockingInteraction = new performBlockingInteraction();
		performBlockingInteraction.userContext = UserContext;
		performBlockingInteraction.portletContext = PortletContext;
		performBlockingInteraction.runtimeContext = RuntimeContext;
		performBlockingInteraction.registrationContext = RegistrationContext;
		performBlockingInteraction.markupParams = CreateMarkupParams(parameters);
		performBlockingInteraction.interactionParams = CreateInteractionParameters(parameters);
		BlockingInteractionResponse blockingInteractionResponse = null;
		try
		{
			blockingInteractionResponse = wSRP_v1_Markup_Binding_SOAP.performBlockingInteraction(performBlockingInteraction);
		}
		catch (SoapException ex)
		{
			WSRPUtility.LogException(ex, "WSRPMarkupProxy.DoBlockingInteraction");
			if (ex.Code.IsEmpty || !ex.Code.Namespace.Equals("urn:oasis:names:tc:wsrp:v1:types"))
			{
				throw;
			}
			string name = ex.Code.Name;
			if (name.Equals("InvalidCookie"))
			{
				Cookies = new CookieContainer();
				wSRP_v1_Markup_Binding_SOAP.CookieContainer = Cookies;
				initCookie initCookie = new initCookie();
				initCookie.registrationContext = RegistrationContext;
				wSRP_v1_Markup_Binding_SOAP.initCookie(initCookie);
			}
			else
			{
				if (!name.Equals("InvalidSession"))
				{
					throw;
				}
				SessionContext = new SessionContext();
				performBlockingInteraction.runtimeContext = RuntimeContext;
			}
			blockingInteractionResponse = wSRP_v1_Markup_Binding_SOAP.performBlockingInteraction(performBlockingInteraction);
		}
		if (blockingInteractionResponse.updateResponse.portletContext != null)
		{
			PortletContext = blockingInteractionResponse.updateResponse.portletContext;
		}
		if (blockingInteractionResponse.updateResponse.sessionContext != null)
		{
			SessionContext = blockingInteractionResponse.updateResponse.sessionContext;
		}
		if (blockingInteractionResponse.updateResponse.navigationalState != null)
		{
			parameters["wsrp-navigationalState"] = blockingInteractionResponse.updateResponse.navigationalState;
		}
		if (blockingInteractionResponse.updateResponse.newMode != null)
		{
			parameters["wsrp-mode"] = blockingInteractionResponse.updateResponse.newMode;
		}
		if (blockingInteractionResponse.updateResponse.newWindowState != null)
		{
			parameters["wsrp-windowState"] = blockingInteractionResponse.updateResponse.newWindowState;
		}
		if (blockingInteractionResponse.redirectURL != null)
		{
			string markupFromRedirectUrl = GetMarkupFromRedirectUrl(blockingInteractionResponse.redirectURL);
			return ProcessMarkup(markupFromRedirectUrl);
		}
		if (blockingInteractionResponse.updateResponse.markupContext != null)
		{
			return ProcessMarkup(blockingInteractionResponse.updateResponse.markupContext.markupString);
		}
		return DoGetMarkUp(parameters);
	}

	private Templates CreateTemplates()
	{
		Templates templates = new Templates();
		templates.blockingActionTemplate = "wsrp_rewrite?wsrp-urlType={wsrp-urlType}&wsrp-url={wsrp-url}&wsrp-requiresRewrite={wsrp-requiresRewrite}&wsrp-navigationalState={wsrp-navigationalState}&wsrp-interactionState={wsrp-interactionState}&wsrp-mode={wsrp-mode}&wsrp-windowState={wsrp-windowState}&wsrp-fragmentID={wsrp-fragmentID}&wsrp-secureURL={wsrp-secureURL}/wsrp_rewrite";
		templates.defaultTemplate = "wsrp_rewrite?wsrp-urlType={wsrp-urlType}&wsrp-url={wsrp-url}&wsrp-requiresRewrite={wsrp-requiresRewrite}&wsrp-navigationalState={wsrp-navigationalState}&wsrp-interactionState={wsrp-interactionState}&wsrp-mode={wsrp-mode}&wsrp-windowState={wsrp-windowState}&wsrp-fragmentID={wsrp-fragmentID}&wsrp-secureURL={wsrp-secureURL}/wsrp_rewrite";
		templates.renderTemplate = "wsrp_rewrite?wsrp-urlType={wsrp-urlType}&wsrp-url={wsrp-url}&wsrp-requiresRewrite={wsrp-requiresRewrite}&wsrp-navigationalState={wsrp-navigationalState}&wsrp-interactionState={wsrp-interactionState}&wsrp-mode={wsrp-mode}&wsrp-windowState={wsrp-windowState}&wsrp-fragmentID={wsrp-fragmentID}&wsrp-secureURL={wsrp-secureURL}/wsrp_rewrite";
		templates.resourceTemplate = "wsrp_rewrite?wsrp-urlType={wsrp-urlType}&wsrp-url={wsrp-url}&wsrp-requiresRewrite={wsrp-requiresRewrite}&wsrp-navigationalState={wsrp-navigationalState}&wsrp-interactionState={wsrp-interactionState}&wsrp-mode={wsrp-mode}&wsrp-windowState={wsrp-windowState}&wsrp-fragmentID={wsrp-fragmentID}&wsrp-secureURL={wsrp-secureURL}/wsrp_rewrite";
		templates.secureBlockingActionTemplate = "wsrp_rewrite?wsrp-urlType={wsrp-urlType}&wsrp-url={wsrp-url}&wsrp-requiresRewrite={wsrp-requiresRewrite}&wsrp-navigationalState={wsrp-navigationalState}&wsrp-interactionState={wsrp-interactionState}&wsrp-mode={wsrp-mode}&wsrp-windowState={wsrp-windowState}&wsrp-fragmentID={wsrp-fragmentID}&wsrp-secureURL={wsrp-secureURL}/wsrp_rewrite";
		templates.secureDefaultTemplate = "wsrp_rewrite?wsrp-urlType={wsrp-urlType}&wsrp-url={wsrp-url}&wsrp-requiresRewrite={wsrp-requiresRewrite}&wsrp-navigationalState={wsrp-navigationalState}&wsrp-interactionState={wsrp-interactionState}&wsrp-mode={wsrp-mode}&wsrp-windowState={wsrp-windowState}&wsrp-fragmentID={wsrp-fragmentID}&wsrp-secureURL={wsrp-secureURL}/wsrp_rewrite";
		templates.secureRenderTemplate = "wsrp_rewrite?wsrp-urlType={wsrp-urlType}&wsrp-url={wsrp-url}&wsrp-requiresRewrite={wsrp-requiresRewrite}&wsrp-navigationalState={wsrp-navigationalState}&wsrp-interactionState={wsrp-interactionState}&wsrp-mode={wsrp-mode}&wsrp-windowState={wsrp-windowState}&wsrp-fragmentID={wsrp-fragmentID}&wsrp-secureURL={wsrp-secureURL}/wsrp_rewrite";
		templates.secureResourceTemplate = "wsrp_rewrite?wsrp-urlType={wsrp-urlType}&wsrp-url={wsrp-url}&wsrp-requiresRewrite={wsrp-requiresRewrite}&wsrp-navigationalState={wsrp-navigationalState}&wsrp-interactionState={wsrp-interactionState}&wsrp-mode={wsrp-mode}&wsrp-windowState={wsrp-windowState}&wsrp-fragmentID={wsrp-fragmentID}&wsrp-secureURL={wsrp-secureURL}/wsrp_rewrite";
		return templates;
	}

	private string ComposeTargetUrl()
	{
		StringBuilder stringBuilder = new StringBuilder(100);
		stringBuilder.Append("?");
		stringBuilder.Append(WSRPUtility.Format("{0}={1}&", "WSRPProducer", SPHttpUtility.UrlKeyValueEncode(producer.Name)));
		if (SessionContext != null)
		{
			stringBuilder.Append(WSRPUtility.Format("{0}={1}&", "WSRPSessionId", SPHttpUtility.UrlKeyValueEncode(SessionContext.sessionID)));
			stringBuilder.Append(WSRPUtility.Format("{0}={1}&", "WSRPSessionExpiry", SPHttpUtility.UrlKeyValueEncode(SessionContext.expires)));
		}
		stringBuilder.Append(WSRPUtility.Format("{0}={1}&", "WSRPPortletHandle", SPHttpUtility.UrlKeyValueEncode(PortletContext.portletHandle)));
		stringBuilder.Append(WSRPUtility.Format("{0}={1}&", "WSRPPortletState", SPHttpUtility.UrlKeyValueEncode(WSRPUtility.ConvertToString(PortletContext.portletState))));
		stringBuilder.Append(WSRPUtility.Format("{0}={1}&", "WSRPRegistrationHandle", SPHttpUtility.UrlKeyValueEncode(RegistrationHandle)));
		stringBuilder.Append(WSRPUtility.Format("{0}={1}&", "WSRPRegistrationState", SPHttpUtility.UrlKeyValueEncode(RegistrationState)));
		stringBuilder.Append(WSRPUtility.Format("{0}={1}&", "WSRPMode", SPHttpUtility.UrlKeyValueEncode(Mode)));
		stringBuilder.Append(WSRPUtility.Format("{0}={1}&", "WSRPWindowState", SPHttpUtility.UrlKeyValueEncode(WindowState)));
		stringBuilder.Append(WSRPUtility.Format("{0}={1}&", "WSRPQualifiedName", SPHttpUtility.UrlKeyValueEncode(QualifiedName)));
		stringBuilder.Append(WSRPUtility.Format("{0}={1}", "WSRPIsAnonymous", IsAnonymous.ToString()));
		return stringBuilder.ToString();
	}

	private void CollectCookies(CookieContainer container)
	{
		string text = WSRPUtility.Format("{0}{1}{2}{1}", "WSRPCookie", "_", SPHttpUtility.UrlKeyValueEncode(QualifiedName), "_");
		Uri uri = new Uri(MarkupUrl);
		foreach (string cookie2 in base.Request.Cookies)
		{
			HttpCookie httpCookie = base.Request.Cookies[cookie2];
			if (httpCookie.Name.StartsWith(text))
			{
				Cookie cookie = new Cookie();
				cookie.Domain = uri.Host;
				cookie.Expires = httpCookie.Expires;
				cookie.HttpOnly = httpCookie.HttpOnly;
				cookie.Name = httpCookie.Name.Substring(text.Length);
				cookie.Value = httpCookie.Value;
				cookie.Path = uri.AbsolutePath;
				cookie.Secure = httpCookie.Secure;
				container.Add(cookie);
			}
		}
	}

	private void SetCookies()
	{
		string text = WSRPUtility.Format("{0}{1}{2}{1}", "WSRPCookie", "_", SPHttpUtility.UrlKeyValueEncode(QualifiedName), "_");
		CookieCollection cookieCollection = Cookies.GetCookies(new Uri(MarkupUrl));
		foreach (Cookie item in cookieCollection)
		{
			string name = WSRPUtility.Format("{0}{1}", text, item.Name);
			HttpCookie httpCookie = new HttpCookie(name, item.Value);
			httpCookie.Expires = item.Expires;
			httpCookie.HttpOnly = item.HttpOnly;
			httpCookie.Secure = item.Secure;
			base.Response.SetCookie(httpCookie);
		}
	}

	private HttpWebResponse GetHttpWebResponse(string url)
	{
		url = SPEncode.UrlDecodeAsUrl(url);
		url = Uri.UnescapeDataString(url);
		Uri uri = new Uri(url);
		if (!Producer.RedirectUrlAllowed(uri))
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)6558), new object[1] { uri }));
		}
		HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(uri);
		httpWebRequest.Proxy = WSRPUtility.GetProxy(Producer.ProxyAddress);
		httpWebRequest.Method = "GET";
		return (HttpWebResponse)httpWebRequest.GetResponse();
	}

	private string GetMarkupFromRedirectUrl(string url)
	{
		HttpWebResponse httpWebResponse = GetHttpWebResponse(url);
		Stream responseStream = httpWebResponse.GetResponseStream();
		StreamReader streamReader = new StreamReader(responseStream);
		string result = streamReader.ReadToEnd();
		streamReader.Close();
		responseStream.Close();
		httpWebResponse.Close();
		return result;
	}

	private void RenderResource(string url)
	{
		HttpWebResponse httpWebResponse = GetHttpWebResponse(url);
		Stream responseStream = httpWebResponse.GetResponseStream();
		byte[] array = new byte[1024];
		for (int num = responseStream.Read(array, 0, array.Length); num > 0; num = responseStream.Read(array, 0, array.Length))
		{
			Page.Response.OutputStream.Write(array, 0, num);
		}
		responseStream.Close();
		httpWebResponse.Close();
	}

	private InteractionParams CreateInteractionParameters(Dictionary<string, string> parameters)
	{
		List<NamedString> list = new List<NamedString>();
		foreach (string item in base.Request.Form)
		{
			NamedString namedString = new NamedString();
			namedString.name = item;
			namedString.value = SPRequestParameterUtility.GetValue<string>(base.Request, item, (SPRequestParameterSource)1);
			list.Add(namedString);
		}
		InteractionParams interactionParams = new InteractionParams();
		interactionParams.portletStateChange = StateChange.cloneBeforeWrite;
		interactionParams.interactionState = (parameters.ContainsKey("wsrp-interactionState") ? parameters["wsrp-interactionState"] : null);
		interactionParams.formParameters = list.ToArray();
		return interactionParams;
	}

	private MarkupParams CreateMarkupParams(Dictionary<string, string> parameters)
	{
		MarkupParams markupParams = new MarkupParams();
		string[] userLanguages = Page.Request.UserLanguages;
		markupParams.locales = ((userLanguages != null) ? userLanguages : new string[1] { "en-us" });
		markupParams.mimeTypes = new string[2] { "text/html", "text/xml" };
		markupParams.secureClientCommunication = Page.Request.IsSecureConnection;
		markupParams.navigationalState = (parameters.ContainsKey("wsrp-navigationalState") ? parameters["wsrp-navigationalState"] : null);
		markupParams.mode = (parameters.ContainsKey("wsrp-mode") ? parameters["wsrp-mode"] : Mode);
		markupParams.windowState = (parameters.ContainsKey("wsrp-windowState") ? parameters["wsrp-windowState"] : WindowState);
		return markupParams;
	}

	private string GetStateMarkup()
	{
		StringBuilder stringBuilder = new StringBuilder(200);
		string text;
		if (SessionContext != null)
		{
			text = WSRPUtility.Format("{0}_{1}", "WSRPSessionId", SPHttpUtility.HtmlEncode(QualifiedName));
			stringBuilder.Append(WSRPUtility.Format(HtmlConstants.HiddenInputTemplate, text, SessionContext.sessionID));
			text = WSRPUtility.Format("{0}_{1}", "WSRPSessionExpiry", SPHttpUtility.HtmlEncode(QualifiedName));
			stringBuilder.Append(WSRPUtility.Format(HtmlConstants.HiddenInputTemplate, text, SessionContext.expires));
		}
		text = WSRPUtility.Format("{0}_{1}", "WSRPPortletHandle", SPHttpUtility.HtmlEncode(QualifiedName));
		stringBuilder.Append(WSRPUtility.Format(HtmlConstants.HiddenInputTemplate, text, PortletContext.portletHandle));
		if (PortletContext.portletState != null)
		{
			text = WSRPUtility.Format("{0}_{1}", "WSRPPortletState", SPHttpUtility.HtmlEncode(QualifiedName));
			stringBuilder.Append(WSRPUtility.Format(HtmlConstants.HiddenInputTemplate, text, WSRPUtility.ConvertToString(PortletContext.portletState)));
		}
		return stringBuilder.ToString();
	}

	internal string ProcessMarkup(string markup)
	{
		if (string.IsNullOrEmpty(markup))
		{
			return markup;
		}
		string html = SPEncode.HtmlDecode(markup);
		html = ProcessRewrites(html);
		html = ProcessFormElements(html);
		if (!AllowScripts)
		{
			html = StripScripts(html);
		}
		return html + GetStateMarkup();
	}

	private string ProcessRewrites(string html)
	{
		Regex regex = new Regex("wsrp_rewrite?.*?/wsrp_rewrite", RegexOptions.IgnoreCase);
		return ProcessMatches(html, regex, ProcessRewrite);
	}

	private string ProcessRewrite(string rewrite)
	{
		return WSRPUtility.Format("{0}&{1}={2}", ComposeTargetUrl(), "WSRPAction", SPEncode.UrlEncode(rewrite));
	}

	private string StripScripts(string html)
	{
		string pattern = WSRPUtility.Format("<\\s*{0}(\\s.*?)*>.*?</\\s*{0}\\s*>", HtmlConstants.Script);
		Regex regex = new Regex(pattern, RegexOptions.IgnoreCase | RegexOptions.Singleline);
		return ProcessMatches(html, regex, RemoveMarkup);
	}

	private string RemoveMarkup(string markup)
	{
		return string.Empty;
	}

	private string ProcessFormElements(string html)
	{
		string pattern = WSRPUtility.Format("<{0}\\s[^/]*?>", HtmlConstants.Form);
		Regex regex = new Regex(pattern, RegexOptions.IgnoreCase);
		string html2 = ProcessMatches(html, regex, ProcessFormStartTag);
		string pattern2 = WSRPUtility.Format("</\\s*{0}\\s*>", HtmlConstants.Form);
		regex = new Regex(pattern2, RegexOptions.IgnoreCase);
		return ProcessMatches(html2, regex, ProcessFormEndTag);
	}

	private string ProcessFormEndTag(string tag)
	{
		return WSRPUtility.Format("</{0}>", HtmlConstants.Form);
	}

	private string ProcessFormStartTag(string tag)
	{
		Dictionary<string, string> dictionary = ParseAttributes(tag);
		StringBuilder stringBuilder = new StringBuilder(100);
		dictionary[HtmlConstants.Method] = WSRPUtility.Format("\"{0}\"", HtmlConstants.Post);
		dictionary[HtmlConstants.Target] = WSRPUtility.Format("\"{0}\"", HtmlConstants.Self);
		stringBuilder.Append("<");
		stringBuilder.Append(HtmlConstants.Form);
		stringBuilder.Append(" ");
		foreach (string key in dictionary.Keys)
		{
			stringBuilder.Append(key);
			stringBuilder.Append("=");
			stringBuilder.Append(dictionary[key]);
			stringBuilder.Append(" ");
		}
		stringBuilder.Append(">");
		return stringBuilder.ToString();
	}

	private string ProcessMatches(string html, Regex regex, MatchProcessor matchProcessor)
	{
		MatchCollection matchCollection = regex.Matches(html);
		int num = 0;
		checked
		{
			if (matchCollection != null)
			{
				StringBuilder stringBuilder = new StringBuilder(1000);
				foreach (Match item in matchCollection)
				{
					int index = item.Index;
					if (index > num)
					{
						stringBuilder.Append(html.Substring(num, index - num));
					}
					stringBuilder.Append(matchProcessor(item.Value));
					num = index + item.Value.Length;
				}
				if (num < html.Length - 1)
				{
					stringBuilder.Append(html.Substring(num));
				}
				return stringBuilder.ToString();
			}
			return html;
		}
	}

	private Dictionary<string, string> ParseAttributes(string tag)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		Regex regex = new Regex("\\s*[^\\s<]*?=\".*?\"");
		MatchCollection matchCollection = regex.Matches(tag);
		foreach (Match item in matchCollection)
		{
			AddAttribute(item.Value, dictionary);
		}
		regex = new Regex("\\s*[^\\s<]*?='.*?'");
		matchCollection = regex.Matches(tag);
		foreach (Match item2 in matchCollection)
		{
			AddAttribute(item2.Value, dictionary);
		}
		return dictionary;
	}

	private void AddAttribute(string nameValuePair, Dictionary<string, string> attributes)
	{
		nameValuePair = nameValuePair.Trim();
		int num = nameValuePair.IndexOf('=');
		string key = nameValuePair.Substring(0, num).ToLower(CultureInfo.CurrentCulture);
		string value = nameValuePair.Substring(checked(num + 1));
		attributes.Add(key, value);
	}
}
