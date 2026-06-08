using System;
using System.Collections.Specialized;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Mobile.WebControls;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class FCCheckControl
{
	private const string c_fccParameterName = "wdFCCState";

	private const string c_fccCookieName = "Contemp";

	private const string c_fccNormalPagePathParameterName = "normPath";

	private const string c_fccAdvancedPagePathParameterName = "advPath";

	private const string c_fccIsSecureMobileRenderingEnabledParameterName = "isSecureMobileRenderingEnabled";

	private const string c_fccAuthKeyParameterName = "authKey";

	private const string c_fccAccessTokenParameterName = "accessToken";

	private const string c_fccAccessTokenTtlParameterName = "accessTokenTtl";

	private const string WopiOmAccessTokenParamName = "access_token";

	private const string WopiOmAccessTokenTtlParamName = "access_token_ttl";

	private const string WshiOmAuthKeyParamName = "ak";

	private string m_fccJsPath;

	private FCCResultValue m_fccResult;

	public FCCResultValue Result => m_fccResult;

	public FCCheckControl(string fccJsPath, string cookieName = "")
	{
		m_fccJsPath = fccJsPath;
		m_fccResult = new FCCResultValue(Utility.TriState.NotSet, FCCAction.NotRunYet, string.Empty);
	}

	public void DoFCCheck(HttpRequest request, HttpResponse response, PageTypes pageType, string normalPagePath, string advancedPagePath, bool isSecureMobileRenderingEnabled = false)
	{
		normalPagePath = SetFCCQueryString(normalPagePath, Utility.TriState.False);
		advancedPagePath = SetFCCQueryString(advancedPagePath, Utility.TriState.True);
		MobileScriptManager mobileScriptManager = new MobileScriptManager();
		Utility.TriState triState = CheckQueryString(request);
		HttpCookie httpCookie = request.Cookies["Contemp"];
		if (httpCookie != null && !string.IsNullOrEmpty(httpCookie.Value))
		{
			HttpCookie httpCookie2 = new HttpCookie("Contemp", "");
			httpCookie2.Expires = DateTime.Now.AddDays(-1.0);
			response.SetCookie(httpCookie2);
		}
		switch (triState)
		{
		case Utility.TriState.NotSet:
		{
			string codeBlock = "<meta http-equiv=\"refresh\" content=\"0;url=" + normalPagePath + "\" />";
			mobileScriptManager.RegisterNoScriptBlock(codeBlock);
			Utility.Javascript.FunctionBuilder functionBuilder = new Utility.Javascript.FunctionBuilder("fccParams");
			functionBuilder.AppendVariable("normPath", normalPagePath);
			functionBuilder.AppendVariable("advPath", advancedPagePath);
			string value = string.Empty;
			string value2 = string.Empty;
			string value3 = string.Empty;
			string value4 = (isSecureMobileRenderingEnabled ? "1" : "0");
			if (request.Form.Count > 0)
			{
				value = request.Form["access_token"] ?? string.Empty;
				value2 = request.Form["access_token_ttl"] ?? string.Empty;
				value3 = request.Form["ak"] ?? string.Empty;
			}
			functionBuilder.AppendVariable("accessToken", value);
			functionBuilder.AppendVariable("accessTokenTtl", value2);
			functionBuilder.AppendVariable("authKey", value3);
			functionBuilder.AppendVariable("isSecureMobileRenderingEnabled", value4);
			mobileScriptManager.RegisterJavaScriptBlock(functionBuilder.ToString());
			mobileScriptManager.RegisterJavaScriptExternalLink(m_fccJsPath);
			m_fccResult = new FCCResultValue(Utility.TriState.NotSet, FCCAction.PushFCCJavaScript, mobileScriptManager.GetScriptString());
			return;
		}
		case Utility.TriState.True:
			if ((pageType & PageTypes.AdvancedViewPage) == 0)
			{
				m_fccResult = new FCCResultValue(Utility.TriState.True, FCCAction.RedirectDirectly, advancedPagePath);
				return;
			}
			break;
		case Utility.TriState.False:
			if ((pageType & PageTypes.NormalViewPage) == 0)
			{
				m_fccResult = new FCCResultValue(Utility.TriState.False, FCCAction.RedirectDirectly, normalPagePath);
				return;
			}
			break;
		}
		m_fccResult = new FCCResultValue(triState, FCCAction.ByPass, string.Empty);
	}

	public void ProcessPushFCCJavaScript(HttpContext context, Page page, bool fSetDefaultCookie = true)
	{
		if (m_fccResult.Action != FCCAction.PushFCCJavaScript)
		{
			throw new InvalidOperationException();
		}
		page.Controls.Clear();
		page.Controls.Add(new LiteralControl("<!DOCTYPE html PUBLIC \"-//W3C//DTD XHTML 1.0 Strict//EN\" \"http://www.w3.org/TR/xhtml1/DTD/xhtml1-strict.dtd\"><html><head><meta http-equiv=\"X-UA-Compatible\" content=\"IE=10\" />" + m_fccResult.HeadHtml + "</head></html>"));
		context.ApplicationInstance.CompleteRequest();
	}

	private static Utility.TriState CheckQueryString(HttpRequest request)
	{
		string text = request.QueryString["wdFCCState"];
		if (text == null)
		{
			return Utility.TriState.NotSet;
		}
		try
		{
			return Utility.ParseTriState(text);
		}
		catch (ArgumentException)
		{
			return Utility.TriState.NotSet;
		}
	}

	private static string ConvertTriStateToString(Utility.TriState state)
	{
		switch (state)
		{
		case Utility.TriState.False:
		case Utility.TriState.True:
			return state.ToString("d");
		default:
			throw new InvalidOperationException("Invalid FCC state");
		}
	}

	private static string SetFCCQueryString(string rawUrl, Utility.TriState state)
	{
		string text = "wdFCCState=" + ConvertTriStateToString(state);
		int num = rawUrl.IndexOf('?');
		if (num < 0)
		{
			return rawUrl + "?" + text;
		}
		string text2 = rawUrl.Substring(0, num + 1);
		NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(rawUrl.Substring(num + 1));
		nameValueCollection["wdFCCState"] = ConvertTriStateToString(state);
		return text2 + nameValueCollection.ToString();
	}
}
