using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Cryptography;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.AppManagement;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPAppIFrame : WebControl
{
	private class SenderInformation
	{
		internal string SenderId { get; set; }

		internal string IFrameId { get; set; }

		internal string MessageOrigin { get; set; }

		internal bool WidthSet { get; set; }

		internal bool HeightSet { get; set; }

		internal string WebPartInnermostDivId { get; set; }

		internal SenderInformation(string senderId, string iFrameId, string messageOrigin, string webPartInnermostDivId)
		{
			SenderId = senderId;
			IFrameId = iFrameId;
			MessageOrigin = messageOrigin;
			WebPartInnermostDivId = webPartInnermostDivId;
		}
	}

	private const string SilentSignInPage = "silentSignIn.aspx";

	private SPAppTokenContext m_appTokenContext;

	public string Name { get; set; }

	public string Src { get; set; }

	public new string Width { get; set; }

	public new string Height { get; set; }

	private bool WidthSet { get; set; }

	private bool HeightSet { get; set; }

	public new string Style { get; set; }

	public string DefaultWidth { get; set; }

	public string DefaultHeight { get; set; }

	private SenderInformation SenderInfo { get; set; }

	private string IFrameTag { get; set; }

	private string SenderId { get; set; }

	private Dictionary<string, bool> SenderIdDictionary { get; set; }

	private int SenderInfoIndex { get; set; }

	private string Origin
	{
		get
		{
			if (string.IsNullOrEmpty(Src))
			{
				return string.Empty;
			}
			Uri uri = null;
			try
			{
				bool flag = '/' == Src[0];
				if (!flag)
				{
					uri = new Uri(Src);
				}
				if (flag || !uri.IsAbsoluteUri)
				{
					SPWeb contextWeb = SPControl.GetContextWeb(Context);
					uri = contextWeb.GetFullUrlFromUrl(Src);
				}
			}
			catch
			{
				ULS.SendTraceTag(905314u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "Unable to convert '{0}' to a full url.", Src);
			}
			if (null == uri || !uri.IsAbsoluteUri)
			{
				return string.Empty;
			}
			return uri.GetLeftPart(UriPartial.Authority);
		}
	}

	public SPAppIFrame()
	{
	}

	internal SPAppIFrame(SPAppTokenContext appTokenContext)
	{
		if (appTokenContext == null)
		{
			throw new ArgumentNullException("appTokenContext");
		}
		m_appTokenContext = appTokenContext;
		ID = "g_" + Guid.NewGuid().ToString().Replace('-', '_');
	}

	internal static string ResolveUrl(string url, SPAppTokenContext appTokenContext, string senderId)
	{
		if (url == null || url.Length < 5 || appTokenContext == null)
		{
			return url;
		}
		Dictionary<string, SPTokenResolver.GetTokenValueCallback> dictionary = new Dictionary<string, SPTokenResolver.GetTokenValueCallback>(7, StringComparer.Ordinal);
		if ('~' == url[0])
		{
			bool flag = false;
			switch (url[1])
			{
			case 'r':
				dictionary.Add("~remoteAppUrl", appTokenContext.GetRemoteAppUrlTokenValue);
				break;
			case 'a':
				dictionary.Add("~appWebUrl", appTokenContext.GetAppWebUrlTokenValue);
				break;
			case 's':
				dictionary.Add("~site", appTokenContext.GetSiteTokenValue);
				dictionary.Add("~siteCollection", appTokenContext.GetSiteCollectionTokenValue);
				flag = true;
				break;
			case 'h':
				dictionary.Add("~hostUrl", appTokenContext.GetHostUrlTokenValue);
				break;
			}
			url = SPTokenResolver.ResolveTokens(url, dictionary, SPHttpUtility.HtmlUrlAttributeEncode, onlyResolveAtStart: true);
			if (string.IsNullOrEmpty(url))
			{
				if (!flag)
				{
					return string.Empty;
				}
				url = "/";
			}
			dictionary.Clear();
		}
		StringBuilder stringBuilder = new StringBuilder(url.Length + 200);
		StringBuilder stringBuilder2 = new StringBuilder(200);
		int num = url.IndexOf('?');
		string text = ((-1 == num) ? url : url.Substring(0, num));
		dictionary.Add("{Language}", appTokenContext.GetLanguageTokenValue);
		if (!string.IsNullOrEmpty(text))
		{
			text = SPTokenResolver.ResolveTokens(text, dictionary, SPHttpUtility.HtmlUrlAttributeEncode, onlyResolveAtStart: false);
		}
		stringBuilder.Append(text);
		if (senderId != null)
		{
			stringBuilder2.Append("SenderId=");
			stringBuilder2.Append(senderId);
		}
		if (-1 != num && num < url.Length - 1)
		{
			string text2 = url.Substring(num + 1);
			int num2 = text2.Length - 4;
			for (int i = 0; i < num2; i++)
			{
				if ('{' == text2[i])
				{
					text2 = text2.Replace("{StandardTokens}", appTokenContext.GetStandardTokensTokenValue());
					dictionary.Add("{Site}", appTokenContext.GetSiteTokenValue);
					dictionary.Add("{SiteCollection}", appTokenContext.GetSiteCollectionTokenValue);
					dictionary.Add("{AppWebUrl}", appTokenContext.GetAppWebUrlTokenValue);
					dictionary.Add("{RemoteAppUrl}", appTokenContext.GetRemoteAppUrlTokenValue);
					dictionary.Add("{HostUrl}", appTokenContext.GetHostUrlTokenValue);
					dictionary.Add("{HostTitle}", appTokenContext.GetHostTitleTokenValue);
					dictionary.Add("{HostLogoUrl}", appTokenContext.GetHostLogoUrlTokenValue);
					dictionary.Add("{ClientTag}", appTokenContext.GetClientTagTokenValue);
					dictionary.Add("{ProductNumber}", appTokenContext.GetProductNumberTokenValue);
					text2 = SPTokenResolver.ResolveTokens(text2, dictionary, SPHttpUtility.UrlKeyValueEncode, onlyResolveAtStart: false);
					break;
				}
			}
			stringBuilder.Append('?');
			stringBuilder.Append(text2);
			if (stringBuilder2.Length > 0)
			{
				stringBuilder.Append('&');
				stringBuilder.Append(stringBuilder2.ToString());
			}
		}
		else if (stringBuilder2.Length > 0)
		{
			stringBuilder.Append('?');
			stringBuilder.Append(stringBuilder2.ToString());
		}
		url = stringBuilder.ToString();
		return url;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		if (!string.IsNullOrEmpty(ID))
		{
			if (Page.Items["SPAppIFrame_InitCount"] == null)
			{
				SenderIdDictionary = new Dictionary<string, bool>();
				Page.Items.Add("SPAppIFrame_SenderIdDictionary", SenderIdDictionary);
				Page.Items.Add("SPAppIFrame_InitCount", 0);
			}
			else
			{
				SenderIdDictionary = (Dictionary<string, bool>)Page.Items["SPAppIFrame_SenderIdDictionary"];
			}
			SenderInfoIndex = (int)Page.Items["SPAppIFrame_InitCount"];
			SenderId = GetNextSenderId() + SenderInfoIndex.ToString(CultureInfo.InvariantCulture);
			while (SenderIdDictionary.ContainsKey(SenderId))
			{
				SenderId = GetNextSenderId() + SenderInfoIndex.ToString(CultureInfo.InvariantCulture);
			}
			SenderIdDictionary[SenderId] = true;
			Page.Items["SPAppIFrame_InitCount"] = SenderInfoIndex + 1;
		}
		if (m_appTokenContext == null)
		{
			SPWeb web = ((Context != null) ? SPControl.GetContextWeb(Context) : null);
			m_appTokenContext = new SPAppWebTokenContext(Context, web);
		}
		Src = ResolveUrl(Src, m_appTokenContext, SenderId);
		SenderInfo = new SenderInformation(SenderId, ID, Origin, (!(Parent is System.Web.UI.WebControls.WebParts.WebPart)) ? string.Empty : SPWebPartManager.GetQualifier(Parent as System.Web.UI.WebControls.WebParts.WebPart));
	}

	private string GetNextSenderId()
	{
		RNGCryptoServiceProvider rNGCryptoServiceProvider = new RNGCryptoServiceProvider();
		byte[] array = new byte[4];
		rNGCryptoServiceProvider.GetBytes(array);
		return string.Format(CultureInfo.InvariantCulture, "{0,8:X8}", new object[1] { BitConverter.ToInt32(array, 0) });
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		IFrameTag = BuildIFrameTag();
	}

	private string BuildDivTagForError(string errorMessage)
	{
		string value = Width;
		string value2 = Height;
		string text = "border:1px; border-style:solid; ";
		foreach (string key in base.Attributes.Keys)
		{
			string text3 = key.ToUpperInvariant();
			if (text3.Equals("WIDTH") && !string.IsNullOrEmpty(base.Attributes[key]) && string.IsNullOrEmpty(value))
			{
				value = base.Attributes[key];
			}
			else if (text3.Equals("HEIGHT") && !string.IsNullOrEmpty(base.Attributes[key]) && string.IsNullOrEmpty(value2))
			{
				value2 = base.Attributes[key];
			}
			else if (text3.Equals("FRAMEBORDER") && !string.IsNullOrEmpty(base.Attributes[key]) && "0" == base.Attributes[key])
			{
				text += "border-color:transparent; ";
			}
		}
		if (string.IsNullOrEmpty(value))
		{
			value = (string.IsNullOrEmpty(DefaultWidth) ? "300px" : DefaultWidth);
		}
		if (string.IsNullOrEmpty(value2))
		{
			value2 = (string.IsNullOrEmpty(DefaultHeight) ? "150px" : DefaultHeight);
		}
		StringBuilder stringBuilder = new StringBuilder(350);
		stringBuilder.Append("<div style='text-align:left; ");
		stringBuilder.Append(text);
		stringBuilder.Append("width:");
		stringBuilder.Append(value);
		stringBuilder.Append("; height:");
		stringBuilder.Append(value2);
		stringBuilder.Append("'>");
		stringBuilder.Append(errorMessage);
		stringBuilder.Append("</div>");
		return stringBuilder.ToString();
	}

	internal void PrepareForStandaloneRender()
	{
		Page = new Page();
		EventArgs e = new EventArgs();
		OnInit(e);
		OnPreRender(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		if (string.IsNullOrEmpty(IFrameTag) && base.DesignMode)
		{
			IFrameTag = BuildIFrameTag();
		}
		if (!string.IsNullOrEmpty(ID))
		{
			writer.Write("<script type='text/javascript'>");
			if (Page.Items["SPAppIFrame_FirstRender"] == null)
			{
				Page.Items.Add("SPAppIFrame_FirstRender", true);
				writer.Write(AddEventListener());
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "spAppIFrameSenderInfo[{0}] = new Array(\"{1}\",\"{2}\",\"{3}\",\"{4}\",\"{5}\",\"{6}\");\n", SenderInfoIndex, SenderInfo.SenderId, SPHttpUtility.EcmaScriptStringLiteralEncode(SenderInfo.IFrameId), SPHttpUtility.EcmaScriptStringLiteralEncode(SenderInfo.MessageOrigin), SenderInfo.WidthSet, SenderInfo.HeightSet, SenderInfo.WebPartInnermostDivId);
			writer.Write(stringBuilder.ToString());
			writer.Write("</script>");
		}
		writer.Write(IFrameTag);
		if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(2183818u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "SPAppIFrame rendered: {0}", IFrameTag);
		}
	}

	private string BuildIFrameTag()
	{
		string text = null;
		if (m_appTokenContext is SPHostWebTokenContext sPHostWebTokenContext)
		{
			if (!sPHostWebTokenContext.GetIsInstalled())
			{
				text = SPResource.GetString("AppLifecycleOM_AppInstalling");
			}
			else if (sPHostWebTokenContext.GetIsUpgrading())
			{
				text = SPResource.GetString("AppLifecycleOM_AppUpgrading");
			}
			else if (sPHostWebTokenContext.GetIsKilled())
			{
				text = SPResource.GetString("AppLifecycleOM_AppDisabled");
			}
		}
		if (text != null)
		{
			return BuildDivTagForError(text);
		}
		StringBuilder stringBuilder = new StringBuilder(350);
		stringBuilder.Append("<iframe");
		if (!string.IsNullOrEmpty(Name))
		{
			stringBuilder.AppendFormat(" name=\"{0}\"", Name);
			base.Attributes.Remove("name");
		}
		if (!string.IsNullOrEmpty(Src))
		{
			stringBuilder.Append(" src=\"");
			SPWeb contextWeb = SPControl.GetContextWeb(Context);
			if (m_appTokenContext == null)
			{
				m_appTokenContext = new SPAppWebTokenContext(Context, contextWeb);
			}
			StringBuilder stringBuilder2 = new StringBuilder();
			string appWebUrlTokenValue = m_appTokenContext.GetAppWebUrlTokenValue();
			bool flag = !string.IsNullOrEmpty(appWebUrlTokenValue) && Src.StartsWith(appWebUrlTokenValue, StringComparison.OrdinalIgnoreCase);
			string text2 = Src;
			if (!contextWeb.IsAppWeb && SPTenantAppUtils.ShouldUseAuthenticateAspx(contextWeb) && flag)
			{
				text2 = SPTenantAppUtils.CreateAuthenticateAppWebUrl(Src, appWebUrlTokenValue, contextWeb);
			}
			string redirectTokenValue = m_appTokenContext.GetRedirectTokenValue();
			if (!string.IsNullOrEmpty(redirectTokenValue) && !SPAppPrincipalInfo.IsInternalAppPrincipal(redirectTokenValue) && (Src.StartsWith("https:", StringComparison.OrdinalIgnoreCase) || (Src.StartsWith("http:", StringComparison.OrdinalIgnoreCase) && SPSecurityTokenServiceManager.Local.AllowOAuthOverHttp)) && (!contextWeb.IsAppWeb || !flag) && SPUtility.IsCompatibilityLevel15Up)
			{
				SPWeb web = (contextWeb.IsAppWeb ? contextWeb.ParentWeb : contextWeb);
				stringBuilder2.Append(SPUtility.GetNonAppDomainWebLayoutsFolder(web));
				stringBuilder2.Append("appredirect.aspx?");
				stringBuilder2.AppendFormat("{0}={1}", "redirect_uri", SPHttpUtility.UrlKeyValueEncode(text2));
				stringBuilder2.AppendFormat("&{0}={1}", "client_id", SPHttpUtility.UrlKeyValueEncode(redirectTokenValue));
				if (!SPUtilityInternal.IsUserAuthenticated)
				{
					stringBuilder2.Append("&anon=1");
				}
			}
			else
			{
				if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose))
				{
					ULS.SendTraceTag(2183819u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "SPAppIFrame is not using appredirect.aspx: redirectToken='{0}'; srcUrl='{1}'; compatMode15orGreater={2}", redirectTokenValue, Src, SPUtility.IsCompatibilityLevel15Up ? "true" : "false");
				}
				stringBuilder2.Append(text2);
			}
			string empty = string.Empty;
			empty = ((!SPSecurityTokenServiceManager.LocalOrThrow.BypassIdentityProviderForAppWebs) ? stringBuilder2.ToString() : WrapWithProofTokenAuthenticationUrl(contextWeb, stringBuilder2, appWebUrlTokenValue, flag));
			stringBuilder.Append(empty);
			stringBuilder.Append("\"");
			base.Attributes.Remove("src");
		}
		if (!string.IsNullOrEmpty(ID))
		{
			stringBuilder.AppendFormat(" id=\"{0}\"", ID);
			base.Attributes.Remove("id");
		}
		if (!string.IsNullOrEmpty(Width))
		{
			stringBuilder.Append(" width=\"" + Width + "\"");
			base.Attributes.Remove("width");
			if (SenderInfo != null)
			{
				SenderInfo.WidthSet = true;
			}
			WidthSet = true;
		}
		if (!string.IsNullOrEmpty(Height))
		{
			stringBuilder.Append(" height=\"" + Height + "\"");
			base.Attributes.Remove("height");
			if (SenderInfo != null)
			{
				SenderInfo.HeightSet = true;
			}
			HeightSet = true;
		}
		if (!string.IsNullOrEmpty(Style))
		{
			stringBuilder.Append(" style=\"" + Style + "\"");
			base.Attributes.Remove("style");
		}
		foreach (string key in base.Attributes.Keys)
		{
			string text4 = key.ToUpperInvariant();
			if (text4.Equals("WIDTH") && !string.IsNullOrEmpty(base.Attributes[key]))
			{
				WidthSet = true;
			}
			else if (text4.Equals("HEIGHT") && !string.IsNullOrEmpty(base.Attributes[key]))
			{
				HeightSet = true;
			}
			stringBuilder.AppendFormat(" {0}=\"{1}\"", key, base.Attributes[key]);
		}
		if (!WidthSet && !string.IsNullOrEmpty(DefaultWidth))
		{
			stringBuilder.Append(" width=\"" + DefaultWidth + "\"");
		}
		if (!HeightSet && !string.IsNullOrEmpty(DefaultHeight))
		{
			stringBuilder.Append(" height=\"" + DefaultHeight + "\"");
		}
		stringBuilder.Append("></iframe>");
		return stringBuilder.ToString();
	}

	private static string WrapWithProofTokenAuthenticationUrl(SPWeb contextWeb, StringBuilder finalUrl, string appWebUrl, bool isAppWebUrl)
	{
		if (contextWeb == null)
		{
			throw new ArgumentNullException("contextWeb");
		}
		if (finalUrl == null)
		{
			throw new ArgumentNullException("finalUrl");
		}
		string value = appWebUrl;
		if (appWebUrl == null)
		{
			value = string.Empty;
		}
		string empty = string.Empty;
		bool isAppWeb = contextWeb.IsAppWeb;
		bool flag = isAppWebUrl;
		if (!isAppWeb && flag)
		{
			ULS.SendTraceTag(3536902u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "SPAppIframe will build a silentSignIn.aspx wrap around the iframe url.");
			StringBuilder stringBuilder = new StringBuilder(contextWeb.Url);
			stringBuilder.Append("/");
			stringBuilder.Append(SPUtility.GetLayoutsFolder(contextWeb.Site.CompatibilityLevel));
			stringBuilder.Append("/");
			stringBuilder.Append("silentSignIn.aspx");
			stringBuilder.Append("?redirect_uri=");
			empty = stringBuilder.ToString();
			stringBuilder = new StringBuilder(value);
			stringBuilder.Append("/");
			stringBuilder.Append(SPUtility.GetLayoutsFolder(contextWeb.Site.CompatibilityLevel));
			stringBuilder.AppendFormat("/{0}?redirect_uri=", "silentSignIn.aspx");
			stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(finalUrl.ToString()));
			empty += SPHttpUtility.UrlKeyValueEncode(stringBuilder.ToString());
			ULS.SendTraceTag(3536903u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "SPAppIframe build iframe url: '{0}'.", empty);
		}
		else
		{
			empty = finalUrl.ToString();
		}
		return empty;
	}

	internal string AddEventListener()
	{
		int num = (int)Page.Items["SPAppIFrame_InitCount"];
		return "\r\n                var spAppIFrameSenderInfo = new Array(" + num + ");\r\n                var SPAppIFramePostMsgHandler = function(e)\r\n                {\r\n                    if (e.data.length > 100)\r\n                        return;\r\n\r\n                    var regex = RegExp(/(<\\s*[Mm]essage\\s+[Ss]ender[Ii]d\\s*=\\s*([\\dAaBbCcDdEdFf]{8})(\\d{1,3})\\s*>[Rr]esize\\s*\\(\\s*(\\s*(\\d*)\\s*([^,\\)\\s\\d]*)\\s*,\\s*(\\d*)\\s*([^,\\)\\s\\d]*))?\\s*\\)\\s*<\\/\\s*[Mm]essage\\s*>)/);\r\n                    var results = regex.exec(e.data);\r\n                    if (results == null)\r\n                        return;\r\n\r\n                    var senderIndex = results[3];\r\n                    if (senderIndex >= spAppIFrameSenderInfo.length)\r\n                        return;\r\n\r\n                    var senderId = results[2] + senderIndex;\r\n                    var iframeId = unescape(spAppIFrameSenderInfo[senderIndex][1]);\r\n                    var senderOrigin = unescape(spAppIFrameSenderInfo[senderIndex][2]);\r\n                    if (senderId != spAppIFrameSenderInfo[senderIndex][0] || senderOrigin != e.origin)\r\n                        return;\r\n\r\n                    var width = results[5];\r\n                    var height = results[7];\r\n                    if (width == \"\")\r\n                    {\r\n                        width = '300px';\r\n                    }\r\n                    else\r\n                    {\r\n                        var widthUnit = results[6];\r\n                        if (widthUnit == \"\")\r\n                            widthUnit = 'px';\r\n                    \r\n                        width = width + widthUnit;\r\n                    }\r\n\r\n                    if (height == \"\")\r\n                    {\r\n                        height = '150px';\r\n                    }\r\n                    else\r\n                    {\r\n                        var heightUnit = results[8];                        \r\n                        if (heightUnit == \"\")\r\n                            heightUnit = 'px';\r\n\r\n                        height = height + heightUnit;\r\n                    }\r\n                    \r\n                    var widthCssText = \"\";\r\n                    var resizeWidth = ('False' == spAppIFrameSenderInfo[senderIndex][3]);\r\n                    if (resizeWidth)\r\n                    {\r\n                        widthCssText = 'width:' + width + ' !important;';\r\n                    }\r\n                    \r\n                    var cssText = widthCssText;\r\n                    var resizeHeight = ('False' == spAppIFrameSenderInfo[senderIndex][4]);\r\n                    if (resizeHeight)\r\n                    {\r\n                        cssText += 'height:' + height + ' !important';\r\n                    }\r\n\r\n                    if (cssText != \"\")\r\n                    {\r\n                        var webPartInnermostDivId = spAppIFrameSenderInfo[senderIndex][5];\r\n                        if (webPartInnermostDivId != \"\")\r\n                        {\r\n                            var webPartDivId = 'WebPart' + webPartInnermostDivId;\r\n\r\n                            var webPartDiv = document.getElementById(webPartDivId);\r\n                            if (null != webPartDiv)\r\n                            {\r\n                                webPartDiv.style.cssText = cssText;\r\n                            }\r\n                            \r\n                            cssText = \"\";\r\n                            if (resizeWidth)\r\n                            {\r\n                                var webPartChromeTitle = document.getElementById(webPartDivId + '_ChromeTitle');\r\n                                if (null != webPartChromeTitle)\r\n                                {\r\n                                    webPartChromeTitle.style.cssText = widthCssText;\r\n                                }\r\n                                \r\n                                cssText = 'width:100% !important;'\r\n                            }\r\n\r\n                            if (resizeHeight)\r\n                            {\r\n                                cssText += 'height:100% !important';\r\n                            }\r\n                            \r\n                            var webPartInnermostDiv = document.getElementById(webPartInnermostDivId);\r\n                            if (null != webPartInnermostDiv)\r\n                            {\r\n                                webPartInnermostDiv.style.cssText = cssText;\r\n                            }\r\n                        }\r\n\r\n                        var iframe = document.getElementById(iframeId);\r\n                        if (null != iframe)\r\n                        {\r\n                            iframe.style.cssText = cssText;\r\n                        }\r\n                    }\r\n                }\r\n\r\n                if (typeof window.addEventListener != 'undefined')\r\n                {\r\n                    window.addEventListener('message', SPAppIFramePostMsgHandler, false);\r\n                }\r\n                else if (typeof window.attachEvent != 'undefined')\r\n                {\r\n                    window.attachEvent('onmessage', SPAppIFramePostMsgHandler);\r\n                }";
	}
}
