using System;
using System.Globalization;
using System.IO;
using System.Net;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Internal.UI;
using Microsoft.Office.Server.Search.WebControls;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using mshtml;

namespace Microsoft.Office.Server.Search.Internal;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class FormsAuthenticationProxyPage : SearchAdminPageBase, IPostBackEventHandler
{
	internal static class FormParameters
	{
		internal const string AuthLocationInputName = "__AUTHFORMINPUTLOCATION";

		internal const string AuthFormMethodInputName = "__AUTHFORMMETHOD";

		internal const string AuthFormActionInputName = "__AUTHFORMACTION";

		internal const string DialogWindowName = "__DIALOGWINDOW";

		internal const string FormsAuthenticationProxyPageName = "FormsAuthenticationProxyPage.aspx";
	}

	internal enum PageMode
	{
		Get,
		Post
	}

	private string authenticationLocation;

	private PageMode mode;

	private string AuthenticationLocation
	{
		get
		{
			if (authenticationLocation == null)
			{
				authenticationLocation = ((Page)(object)this).Request.Form["__AUTHFORMINPUTLOCATION"];
				if (authenticationLocation == null)
				{
					authenticationLocation = string.Empty;
				}
			}
			return authenticationLocation;
		}
		set
		{
			authenticationLocation = value;
		}
	}

	protected override void Render(HtmlTextWriter writer)
	{
		((Page)(object)this).Response.Cache.SetMaxAge(new TimeSpan(0, 5, 0));
		if (SearchAdminUtils.IsSpo())
		{
			RenderError(string.Format(CultureInfo.CurrentUICulture, StringResourceManager.GetString(LocStringId.FormsAuthProxyPage_HttpStatusMessage), new object[1] { HttpStatusCode.BadRequest }), writer);
			return;
		}
		RegisterInitialFocusScript();
		RegisterDialogStartUpScripts();
		RegisterHiddenFields();
		RegisterScripts();
		if (((Page)(object)this).IsPostBack)
		{
			try
			{
				if (!string.IsNullOrEmpty(AuthenticationLocation))
				{
					if (mode == PageMode.Post)
					{
						DoPost(writer);
					}
					else
					{
						DoGet(writer);
					}
				}
				else
				{
					((UnsecuredLayoutsPageBase)this).Render(writer);
				}
				return;
			}
			catch (Exception ex)
			{
				RenderException(writer, ex, AuthenticationLocation);
				return;
			}
		}
		RenderPostBackScript(writer);
	}

	private void RegisterScripts()
	{
		string script = "\r\n        var authData ;\r\n\t\tvar nukeMarkUp = false;\r\n        \r\n\t\tfunction IFrameOnLoad()\r\n\t\t{\r\n\t\t\t  if(nukeMarkUp)\r\n\t\t\t  {\r\n\t\t\t\tdocument.getElementById('proxyContent').innerHTML = '';\r\n                if (confirm('" + SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString(LocStringId.FormsAuthProxyPage_LoginSuccessfulConfirmationMessage)) + "'))\r\n                {\r\n                    " + ((Page)(object)this).ClientScript.GetPostBackEventReference((Control)(object)this, PageMode.Post.ToString()) + ";\r\n                }\r\n                else\r\n                {\r\n                    " + ((Page)(object)this).ClientScript.GetPostBackEventReference((Control)(object)this, PageMode.Get.ToString()) + ";\r\n                }\r\n\t\t\t  }\r\n\t\t}\r\n";
		((Page)(object)this).ClientScript.RegisterClientScriptBlock(((object)this).GetType(), "IFRAMESCRIPTS", script, addScriptTags: true);
	}

	private void RegisterDialogStartUpScripts()
	{
		string script = "window.name='__DIALOGWINDOW';";
		((Page)(object)this).ClientScript.RegisterStartupScript(((object)this).GetType(), "__DIALOGSTARTUPSCRIPTS", script, addScriptTags: true);
	}

	private void RegisterHiddenFields()
	{
		((Page)(object)this).ClientScript.RegisterHiddenField("__spPickerHasReturnValue", string.Empty);
		((Page)(object)this).ClientScript.RegisterHiddenField("__spPickerReturnValueHolder", string.Empty);
		((Page)(object)this).ClientScript.RegisterHiddenField("__AUTHFORMINPUTLOCATION", AuthenticationLocation);
	}

	private void RegisterInitialFocusScript()
	{
		string script = "\r\n\r\nif (_spBodyOnLoadFunctionNames == null)\r\n{ \r\n    _spBodyOnLoadFunctionNames = new Array();\r\n}\r\n_spBodyOnLoadFunctionNames.push('OnInitialFocus');\r\n\r\nfunction OnInitialFocus()\r\n{\r\n    for (var f = 0; f < document.forms.length; f++)\r\n    {\r\n        var inputEls = document.forms[f];\r\n        if (inputEls != null)\r\n        {\r\n            for (var i=0;i<inputEls.length;i++)\r\n            {\r\n                if (inputEls[i].tagName.toLowerCase() == 'input')\r\n                {\r\n                    var attr = inputEls[i].attributes;\r\n                    var attrtype = (attr.getNamedItem('type'))?attr.getNamedItem('type').value : '';\r\n\r\n                    if (attrtype != 'hidden')\r\n                    {\r\n                        var attrid = (attr.getNamedItem('id'))?attr.getNamedItem('id').value : '';\r\n                        if (attrid != '')\r\n                        {\r\n                            var edit = document.getElementById(attrid);\r\n                            edit.focus();\r\n\r\n                            return;\r\n                        }\r\n                    }\r\n                }\r\n            }\r\n        }\r\n    }\r\n}\r\n";
		((Page)(object)this).ClientScript.RegisterClientScriptBlock(((object)this).GetType(), "__InitialFocus", script, addScriptTags: true);
	}

	private void RenderPostBackScript(HtmlTextWriter writer)
	{
		string text = SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString(LocStringId.S2AdminWebPart_Loading));
		string script = "\r\nfunction postBackAuthLocation() {\r\n    document.getElementById('proxyForm').__REQUESTDIGEST.value = window.frameElement.dialogArgs[0]; \r\n    document.getElementById('proxyForm').__AUTHFORMINPUTLOCATION.value = window.frameElement.dialogArgs[1];\r\n    document.title = '" + text + "';\r\n    " + ((Page)(object)this).ClientScript.GetPostBackEventReference((Control)(object)this, PageMode.Get.ToString()) + ";\r\n}\r\n_spBodyOnLoadFunctionNames.push('postBackAuthLocation');\r\n";
		((Page)(object)this).ClientScript.RegisterClientScriptBlock(((object)this).GetType(), "PostBackScript", script, addScriptTags: true);
		((UnsecuredLayoutsPageBase)this).Render(writer);
	}

	private void DoGet(HtmlTextWriter writer)
	{
		((Page)(object)this).ClientScript.RegisterHiddenField("__AUTHFORMMETHOD", "");
		((Page)(object)this).ClientScript.RegisterHiddenField("__AUTHFORMACTION", "");
		string script = "\r\nfunction ErrorIgnorer()\r\n{\r\n    return true;\r\n}\r\n\r\n";
		((Page)(object)this).ClientScript.RegisterClientScriptBlock(((object)this).GetType(), "ProxyErrorHandler", script, addScriptTags: true);
		((Page)(object)this).ClientScript.RegisterStartupScript(((object)this).GetType(), "ErrorHandlerRegister", "window.onerror=ErrorIgnorer", addScriptTags: true);
		string text = AuthenticationLocation;
		HttpWebRequest httpWebRequest = (HttpWebRequest)SPWebRequest.SafeCreate(new Uri(text), SPContext.Current);
		httpWebRequest.Proxy = WebProxy.GetDefaultProxy();
		httpWebRequest.Method = "GET";
		httpWebRequest.CookieContainer = new CookieContainer();
		HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
		if (httpWebResponse.StatusCode == HttpStatusCode.OK)
		{
			AuthenticationLocation = ((httpWebResponse.ResponseUri != null) ? httpWebResponse.ResponseUri.ToString() : text);
			((Page)(object)this).ClientScript.RegisterHiddenField("__AUTHFORMINPUTLOCATION", AuthenticationLocation);
			string responseAsString = GetResponseAsString(httpWebResponse);
			string value = ProcessMarkup(responseAsString, stripScripts: true);
			((UnsecuredLayoutsPageBase)this).Render(writer);
			RenderBanner(writer);
			writer.Write("<div id=\"proxyContent\" style=\"padding: 8px\">");
			writer.Write(value);
			writer.Write("</div>");
			writer.Write("<iframe name=\"__LOGINWINDOW\" onload=\"IFrameOnLoad()\" width=\"100%\" height=\"100%\" frameborder=0>\r\n                            </iframe>");
		}
		else
		{
			((UnsecuredLayoutsPageBase)this).Render(writer);
			RenderBanner(writer);
			RenderError(string.Format(CultureInfo.CurrentUICulture, StringResourceManager.GetString(LocStringId.FormsAuthProxyPage_HttpStatusMessage), new object[1] { httpWebResponse.StatusCode }), writer);
		}
	}

	private void DoPost(HtmlTextWriter writer)
	{
		string a = ((Page)(object)this).Request.Form["__AUTHFORMMETHOD"];
		string uriString = ((Page)(object)this).Request.Form["__AUTHFORMACTION"];
		StringBuilder stringBuilder = new StringBuilder(1000);
		HttpWebRequest httpWebRequest = null;
		if (((Page)(object)this).Request.Form.Count > 2)
		{
			for (int i = 0; i < ((Page)(object)this).Request.Form.Count; i++)
			{
				string inputName = ((Page)(object)this).Request.Form.AllKeys[i];
				bool isPrivate;
				string formInputName = FormsAuthenticationControl.GetFormInputName(inputName, out isPrivate);
				if (!string.IsNullOrEmpty(formInputName))
				{
					stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(formInputName));
					stringBuilder.Append("=");
					stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(((Page)(object)this).Request.Form[i]));
					if (i < ((Page)(object)this).Request.Form.Count - 1)
					{
						stringBuilder.Append("&");
					}
				}
			}
		}
		if (string.Equals(a, "POST", StringComparison.OrdinalIgnoreCase))
		{
			httpWebRequest = (HttpWebRequest)SPWebRequest.SafeCreate(new Uri(uriString), SPContext.Current);
			httpWebRequest.Proxy = WebProxy.GetDefaultProxy();
			httpWebRequest.Method = "POST";
			httpWebRequest.CookieContainer = new CookieContainer();
			string s = stringBuilder.ToString();
			ASCIIEncoding aSCIIEncoding = new ASCIIEncoding();
			byte[] bytes = aSCIIEncoding.GetBytes(s);
			httpWebRequest.ContentType = "application/x-www-form-urlencoded";
			httpWebRequest.ContentLength = bytes.Length;
			Stream requestStream = httpWebRequest.GetRequestStream();
			requestStream.Write(bytes, 0, bytes.Length);
			requestStream.Close();
		}
		else
		{
			Uri uri = new Uri(uriString);
			string text = uri.ToString();
			string text2 = stringBuilder.ToString();
			if (!string.IsNullOrEmpty(text2))
			{
				text = ((!string.IsNullOrEmpty(uri.Query)) ? (text + "&" + text2) : (text + "?" + text2));
			}
			httpWebRequest = (HttpWebRequest)SPWebRequest.SafeCreate(new Uri(text), SPContext.Current);
			httpWebRequest.Proxy = WebProxy.GetDefaultProxy();
			httpWebRequest.CookieContainer = new CookieContainer();
			httpWebRequest.Method = "GET";
		}
		HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
		if (httpWebResponse.StatusCode == HttpStatusCode.OK)
		{
			string script = "\r\n                    var returnValue = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(SerializeLoginForm(httpWebRequest, httpWebResponse)) + "';\r\n                    if(null!=window.frameElement) \r\n                        window.frameElement.commonModalDialogClose(1, returnValue);\r\n";
			((Page)(object)this).ClientScript.RegisterStartupScript(((object)this).GetType(), "ProxyStartUpScript", script, addScriptTags: true);
			((UnsecuredLayoutsPageBase)this).Render(writer);
		}
		else
		{
			RenderError(string.Format(CultureInfo.CurrentUICulture, StringResourceManager.GetString(LocStringId.FormsAuthProxyPage_HttpStatusMessage), new object[1] { httpWebResponse.StatusCode }), writer);
		}
	}

	private string SerializeLoginForm(HttpWebRequest httpRequest, HttpWebResponse httpResponse)
	{
		CookieCollection cookies = httpResponse.Cookies;
		if (cookies.Count == 0)
		{
			cookies = httpRequest.CookieContainer.GetCookies(httpRequest.RequestUri);
		}
		string text = ((Page)(object)this).Request.QueryString["appid"];
		if (!string.IsNullOrEmpty(text))
		{
			Guid guid;
			try
			{
				guid = new Guid(text);
			}
			catch (FormatException)
			{
				guid = Guid.Empty;
			}
			SearchServiceApplication value = ((SPPersistedObjectCollection<SPServiceApplication>)(object)SearchService.Service.SearchApplications).GetValue<SearchServiceApplication>(guid);
			return FormsAuthenticationControl.SerializeAuthenticationInfo(value, ((Page)(object)this).Request.Form["__AUTHFORMACTION"], ((Page)(object)this).Request.Form["__AUTHFORMMETHOD"], ((Page)(object)this).Request.Form, cookies, ((Page)(object)this).Request.Form["__AUTHFORMINPUTLOCATION"]);
		}
		SearchServiceApplicationProxy ssaProxy = (SearchServiceApplicationProxy)SearchServiceApplicationProxy.GetProxy(SPServiceContext.Current);
		return FormsAuthenticationControl.SerializeAuthenticationInfo(ssaProxy, ((Page)(object)this).Request.Form["__AUTHFORMACTION"], ((Page)(object)this).Request.Form["__AUTHFORMMETHOD"], ((Page)(object)this).Request.Form, cookies, ((Page)(object)this).Request.Form["__AUTHFORMINPUTLOCATION"]);
	}

	private static void RenderBanner(HtmlTextWriter writer)
	{
		writer.Write("\r\n<table border=0 width='100%' class='ms-descriptiontext' style='padding-bottom: 10px'>\r\n<tr style='vertical-align:bottom;'>  \r\n        <td>\r\n            <table border=0>\r\n                <tr>\r\n                    <td nowrap style='border-right:hidden'>\r\n                        <img ID=onetidHeadbnnr0 alt=\"Logo\" src=\"/_layouts/images/logo.gif\"/>\r\n                    </td>       \r\n                    <td >        \r\n                        " + SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.FormsAuthProxyPage_BannerText)) + "\r\n                    </td>\r\n                </tr>\r\n            </table>\r\n        </td>      \r\n</tr>\r\n</table>\r\n");
	}

	private void RenderException(HtmlTextWriter writer, Exception ex, string resourceLocation)
	{
		string error = ((!(ex is WebException ex2)) ? string.Format(CultureInfo.CurrentUICulture, StringResourceManager.GetString(LocStringId.FormsAuthProxyPage_GenericErrorMessage)) : string.Format(CultureInfo.CurrentUICulture, StringResourceManager.GetString(LocStringId.FormsAuthProxyPage_ExceptionErrorMessage), new object[2]
		{
			SPHttpUtility.HtmlEncode(resourceLocation),
			ex2.Message
		}));
		RenderError(error, writer);
	}

	private void RenderError(string error, HtmlTextWriter writer)
	{
		((UnsecuredLayoutsPageBase)this).Render(writer);
		writer.Write("<table width='100%' height='100%' border=1><tr><td align='center' style='font-family:tahoma;font-size:12pt;font-weight:bold'>");
		writer.Write(SPHttpUtility.HtmlEncode(error));
		writer.Write("</td></tr></table>");
	}

	private static string GetLayoutsUrlRelativeToWeb(string resourceName)
	{
		return SPContext.Current.Web.Url + "/_layouts/" + resourceName;
	}

	private static string GetResponseAsString(HttpWebResponse httpResponse)
	{
		Stream responseStream = httpResponse.GetResponseStream();
		Encoding encoding = Encoding.GetEncoding("utf-8");
		if (!string.IsNullOrEmpty(httpResponse.ContentEncoding))
		{
			encoding = Encoding.GetEncoding(httpResponse.ContentEncoding);
		}
		StreamReader streamReader = new StreamReader(responseStream, encoding);
		StringBuilder stringBuilder = new StringBuilder(10000);
		char[] array = new char[256];
		for (int num = streamReader.Read(array, 0, 256); num > 0; num = streamReader.Read(array, 0, 256))
		{
			string value = new string(array, 0, num);
			stringBuilder.Append(value);
		}
		httpResponse.Close();
		streamReader.Close();
		return stringBuilder.ToString();
	}

	private string ProcessMarkup(string markup, bool stripScripts)
	{
		if (string.IsNullOrEmpty(markup))
		{
			return markup;
		}
		IHTMLDocument2 iHTMLDocument = new HTMLDocumentClass();
		iHTMLDocument.write(markup);
		ProcessFormElements(iHTMLDocument);
		ProcessImageElements(iHTMLDocument);
		ProcessScriptElements(iHTMLDocument, stripScripts);
		ProcessLinkElements(iHTMLDocument);
		ProcessAnchorElements(iHTMLDocument);
		string result = ScrapeMarkUp(iHTMLDocument);
		iHTMLDocument.close();
		return result;
	}

	private static string ScrapeMarkUp(IHTMLDocument2 doc2)
	{
		IHTMLDocument3 iHTMLDocument = (IHTMLDocument3)doc2;
		StringBuilder stringBuilder = new StringBuilder();
		IHTMLElementCollection elementsByTagName = iHTMLDocument.getElementsByTagName("html");
		if (elementsByTagName != null)
		{
			foreach (IHTMLElement item in elementsByTagName)
			{
				stringBuilder.Append(item.outerHTML);
			}
		}
		return stringBuilder.ToString();
	}

	private void ProcessImageElements(IHTMLDocument2 doc)
	{
		IHTMLDocument3 iHTMLDocument = (IHTMLDocument3)doc;
		foreach (IHTMLImgElement image in doc.images)
		{
			string text = ((IHTMLElement)image).getAttribute("src", 2) as string;
			if (!string.IsNullOrEmpty(text))
			{
				SetAttribute(image, "src", ConstructResourceLocation(text));
			}
		}
		IHTMLElementCollection elementsByTagName = iHTMLDocument.getElementsByTagName("input");
		foreach (IHTMLElement item in elementsByTagName)
		{
			string text2 = item.getAttribute("src", 2) as string;
			if (!string.IsNullOrEmpty(text2))
			{
				SetAttribute(item, "src", ConstructResourceLocation(text2));
			}
		}
		elementsByTagName = iHTMLDocument.getElementsByTagName("INPUT");
		foreach (IHTMLElement item2 in elementsByTagName)
		{
			string text3 = item2.getAttribute("src", 2) as string;
			if (!string.IsNullOrEmpty(text3))
			{
				SetAttribute(item2, "src", ConstructResourceLocation(text3));
			}
		}
	}

	private void ProcessScriptElements(IHTMLDocument2 doc, bool stripScripts)
	{
		foreach (IHTMLScriptElement script in doc.scripts)
		{
			if (stripScripts)
			{
				IHTMLDOMNode iHTMLDOMNode = (IHTMLDOMNode)script;
				IHTMLDOMNode parentNode = iHTMLDOMNode.parentNode;
				parentNode.removeChild(iHTMLDOMNode);
				continue;
			}
			string text = ((IHTMLElement)script).getAttribute("src", 2) as string;
			if (!string.IsNullOrEmpty(text))
			{
				SetAttribute(script, "src", ConstructResourceLocation(text));
			}
		}
	}

	private void ProcessLinkElements(IHTMLDocument2 doc)
	{
		foreach (IHTMLStyleSheet styleSheet in doc.styleSheets)
		{
			string href = styleSheet.href;
			if (!string.IsNullOrEmpty(href))
			{
				styleSheet.href = ConstructResourceLocation(href);
			}
		}
	}

	private static void ProcessAnchorElements(IHTMLDocument2 doc)
	{
		foreach (IHTMLElement link in doc.links)
		{
			string value = link.getAttribute("href", 2) as string;
			if (!string.IsNullOrEmpty(value))
			{
				SetAttribute(link, "href", "");
			}
		}
	}

	private void ProcessFormElements(IHTMLDocument2 doc)
	{
		int num = 0;
		StringBuilder stringBuilder = new StringBuilder();
		foreach (IHTMLFormElement form in doc.forms)
		{
			string text = "FORM" + num++;
			if (string.IsNullOrEmpty(form.name))
			{
				form.name = text;
				SetAttribute(form, "name", text);
			}
			string text2 = form.name + "_Submit";
			stringBuilder.Append("function " + text2 + "()\n");
			stringBuilder.Append("{\n");
			stringBuilder.Append("nukeMarkUp=true;\n");
			stringBuilder.Append("document.getElementById('proxyForm').__AUTHFORMMETHOD.value = '" + form.method + "';\n");
			form.action = (string.IsNullOrEmpty(form.action) ? HttpUtility.HtmlEncode(AuthenticationLocation) : ConstructResourceLocation(form.action));
			stringBuilder.Append("document.getElementById('proxyForm').__AUTHFORMACTION.value = '" + form.action + "';\n");
			form.target = "__LOGINWINDOW";
			stringBuilder.Append("\r\n    var targetForm = null;\r\n\r\n    if (document.getElementById('" + form.name + "'))\r\n    {\r\n\t    targetForm = document.getElementById('" + form.name + "');\r\n    }\r\n    else\r\n    {\r\n\t    targetForm = event.srcElement;\r\n    }\r\n    var inputEls = targetForm.elements;\r\n    if (inputEls != null)\r\n    {\r\n\t    for (var i=0;i<inputEls.length;i++)\r\n\t    {\r\n\t\t    if (inputEls[i].tagName.toLowerCase() == 'input')\r\n\t\t    {\r\n\t\t\t    var attr = inputEls[i].attributes;\r\n\t\t\t    var attrtype = (attr.getNamedItem('type'))?attr.getNamedItem('type').value : '';\r\n\t\t\t    var inputName = 'SCRAPPED_';\r\n\r\n\t\t\t    if (attrtype == 'hidden')\r\n\t\t\t    {\r\n\t\t\t\t    inputName = inputName+'PUBLIC_';\r\n\t\t\t    }\r\n\t\t\t    else\r\n\t\t\t    {\r\n\t\t\t\t    inputName = inputName+'PRIVATE_';\r\n\t\t\t    }\r\n\r\n\t\t\t    var useName = -1;\r\n\t\t\t    if (attr.getNamedItem('name'))\r\n\t\t\t    {\r\n\t\t\t\t    useName = 0;\r\n\t\t\t\t    inputName = inputName + attr.getNamedItem('name').value;\r\n\t\t\t    }\r\n\t\t\t    else if (attr.getNamedItem('id'))\r\n\t\t\t    {\r\n\t\t\t\t    useName = 1;\r\n\t\t\t\t    inputName = inputName + attr.getNamedItem('id').value;\r\n\t\t\t    }\r\n\r\n\t\t\t    var formEl = document.getElementById('proxyForm');\r\n\t\t\t    var elms = formEl.elements;\r\n\t\t\t    var foundId=-1;\r\n\r\n\t\t\t    for (var ii=0;ii<formEl.length;ii++)\r\n\t\t\t    {\r\n\t\t\t\t    if (useName == 0)\r\n\t\t\t\t    {\r\n\t\t\t\t\t    if (inputName == elms[ii].attributes.getNamedItem('name').value)\r\n\t\t\t\t\t    {\r\n\t\t\t\t\t\t    foundId = ii;\r\n\t\t\t\t\t\t    break;\r\n\t\t\t\t\t    }\r\n\t\t\t\t    }\r\n\t\t\t\t    else if (useName == 1)\r\n\t\t\t\t    {\r\n\t\t\t\t\t    if (inputName == elms[ii].attributes.getNamedItem('id').value)\r\n\t\t\t\t\t    {\r\n\t\t\t\t\t\t    foundId = ii;\r\n\t\t\t\t\t\t    break;\r\n\t\t\t\t\t    }\r\n\t\t\t\t    }\r\n\t\t\t    }\r\n\t\t\t    if (foundId > -1)\r\n\t\t\t    {\r\n\t\t\t\t    var inputEl = elms[foundId];\r\n\t\t\t\t    inputEl.setAttribute('value',attr.getNamedItem('value').value);\r\n\t\t\t    }\r\n\t\t\t    else\r\n\t\t\t    {\r\n\t\t\t\t    var e = document.createElement('input');\r\n\t\t\t\t    e.setAttribute('name',inputName);\r\n\t\t\t\t    if ((attrtype == 'checkbox')||(attrtype == 'radio'))\r\n\t\t\t\t    {\r\n\t\t\t\t\t    if (inputEls[i].checked)\r\n\t\t\t\t\t    {\r\n\t\t\t\t\t\t    e.setAttribute('value','on');\r\n\t\t\t\t\t    }\r\n\t\t\t\t    }\r\n\t\t\t\t    else if (inputEls[i].value)\r\n\t\t\t\t    {\r\n\t\t\t\t\t    e.setAttribute('value',inputEls[i].value);\r\n\t\t\t\t    }\r\n\t\t\t\t    var newEl = null;\r\n\t\t\t\t    if (formEl.firstChild)\r\n\t\t\t\t    {\r\n\t\t\t\t\t    newEl = formEl.insertBefore(e,formEl.firstChild); \r\n\t\t\t\t    }\r\n\t\t\t\t    else\r\n\t\t\t\t    {\r\n\t\t\t\t\t    newEl = formEl.appendChild(e); \r\n\t\t\t\t    }\r\n\t\t\t\t    newEl.style.display='none';\r\n    \t\t\t\t\r\n\t\t\t    }\r\n\t\t    }\r\n\t    }\r\n    }\r\n");
			SetAttribute(form, "onsubmit", text2 + "();");
			stringBuilder.Append("}\n");
			((Page)(object)this).ClientScript.RegisterClientScriptBlock(((object)this).GetType(), "SUBMITHIJACKSCRIPTS+" + form.name, stringBuilder.ToString(), addScriptTags: true);
		}
	}

	private static void SetAttribute(object htmlElement, string attrName, string value)
	{
		((IHTMLElement)htmlElement).setAttribute(attrName, value, 0);
	}

	private string ConstructResourceLocation(string resourceLocation)
	{
		try
		{
			new Uri(resourceLocation);
			return resourceLocation;
		}
		catch (UriFormatException)
		{
			Uri baseUri = new Uri(AuthenticationLocation);
			Uri uri = new Uri(baseUri, resourceLocation);
			return uri.ToString();
		}
	}

	public void RaisePostBackEvent(string eventArgument)
	{
		mode = (PageMode)Enum.Parse(typeof(PageMode), eventArgument, ignoreCase: true);
	}
}
