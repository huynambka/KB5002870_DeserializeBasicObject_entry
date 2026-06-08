using System;
using System.Collections.Specialized;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x0200018D RID: 397
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class FCCheckControl
	{
		// Token: 0x1700060C RID: 1548
		// (get) Token: 0x06001780 RID: 6016 RVA: 0x0019908A File Offset: 0x0019728A
		public FCCResultValue Result
		{
			get
			{
				return this.m_fccResult;
			}
		}

		// Token: 0x06001781 RID: 6017 RVA: 0x00199092 File Offset: 0x00197292
		public FCCheckControl(string fccJsPath, string cookieName = "")
		{
			this.m_fccJsPath = fccJsPath;
			this.m_fccResult = new FCCResultValue(Utility.TriState.NotSet, FCCAction.NotRunYet, string.Empty);
		}

		// Token: 0x06001782 RID: 6018 RVA: 0x001990B4 File Offset: 0x001972B4
		public void DoFCCheck(HttpRequest request, HttpResponse response, PageTypes pageType, string normalPagePath, string advancedPagePath, bool isSecureMobileRenderingEnabled = false)
		{
			normalPagePath = FCCheckControl.SetFCCQueryString(normalPagePath, Utility.TriState.False);
			advancedPagePath = FCCheckControl.SetFCCQueryString(advancedPagePath, Utility.TriState.True);
			MobileScriptManager mobileScriptManager = new MobileScriptManager();
			Utility.TriState triState = FCCheckControl.CheckQueryString(request);
			HttpCookie httpCookie = request.Cookies["Contemp"];
			if (httpCookie != null && !string.IsNullOrEmpty(httpCookie.Value))
			{
				response.SetCookie(new HttpCookie("Contemp", "")
				{
					Expires = DateTime.Now.AddDays(-1.0)
				});
			}
			switch (triState)
			{
			case Utility.TriState.NotSet:
			{
				string text = "<meta http-equiv=\"refresh\" content=\"0;url=" + normalPagePath + "\" />";
				mobileScriptManager.RegisterNoScriptBlock(text);
				Utility.Javascript.FunctionBuilder functionBuilder = new Utility.Javascript.FunctionBuilder("fccParams");
				functionBuilder.AppendVariable("normPath", normalPagePath);
				functionBuilder.AppendVariable("advPath", advancedPagePath);
				string text2 = string.Empty;
				string text3 = string.Empty;
				string text4 = string.Empty;
				string text5 = (isSecureMobileRenderingEnabled ? "1" : "0");
				if (request.Form.Count > 0)
				{
					text2 = request.Form["access_token"] ?? string.Empty;
					text3 = request.Form["access_token_ttl"] ?? string.Empty;
					text4 = request.Form["ak"] ?? string.Empty;
				}
				functionBuilder.AppendVariable("accessToken", text2);
				functionBuilder.AppendVariable("accessTokenTtl", text3);
				functionBuilder.AppendVariable("authKey", text4);
				functionBuilder.AppendVariable("isSecureMobileRenderingEnabled", text5);
				mobileScriptManager.RegisterJavaScriptBlock(functionBuilder.ToString());
				mobileScriptManager.RegisterJavaScriptExternalLink(this.m_fccJsPath);
				this.m_fccResult = new FCCResultValue(Utility.TriState.NotSet, FCCAction.PushFCCJavaScript, mobileScriptManager.GetScriptString());
				return;
			}
			case Utility.TriState.False:
				if ((pageType & PageTypes.NormalViewPage) == (PageTypes)0)
				{
					this.m_fccResult = new FCCResultValue(Utility.TriState.False, FCCAction.RedirectDirectly, normalPagePath);
					return;
				}
				break;
			case Utility.TriState.True:
				if ((pageType & PageTypes.AdvancedViewPage) == (PageTypes)0)
				{
					this.m_fccResult = new FCCResultValue(Utility.TriState.True, FCCAction.RedirectDirectly, advancedPagePath);
					return;
				}
				break;
			}
			this.m_fccResult = new FCCResultValue(triState, FCCAction.ByPass, string.Empty);
		}

		// Token: 0x06001783 RID: 6019 RVA: 0x001992C0 File Offset: 0x001974C0
		public void ProcessPushFCCJavaScript(HttpContext context, Page page, bool fSetDefaultCookie = true)
		{
			if (this.m_fccResult.Action != FCCAction.PushFCCJavaScript)
			{
				throw new InvalidOperationException();
			}
			page.Controls.Clear();
			page.Controls.Add(new LiteralControl("<!DOCTYPE html PUBLIC \"-//W3C//DTD XHTML 1.0 Strict//EN\" \"http://www.w3.org/TR/xhtml1/DTD/xhtml1-strict.dtd\"><html><head><meta http-equiv=\"X-UA-Compatible\" content=\"IE=10\" />" + this.m_fccResult.HeadHtml + "</head></html>"));
			context.ApplicationInstance.CompleteRequest();
		}

		// Token: 0x06001784 RID: 6020 RVA: 0x00199324 File Offset: 0x00197524
		private static Utility.TriState CheckQueryString(HttpRequest request)
		{
			string text = request.QueryString["wdFCCState"];
			if (text == null)
			{
				return Utility.TriState.NotSet;
			}
			Utility.TriState triState;
			try
			{
				triState = Utility.ParseTriState(text);
			}
			catch (ArgumentException)
			{
				triState = Utility.TriState.NotSet;
			}
			return triState;
		}

		// Token: 0x06001785 RID: 6021 RVA: 0x00199368 File Offset: 0x00197568
		private static string ConvertTriStateToString(Utility.TriState state)
		{
			switch (state)
			{
			case Utility.TriState.False:
			case Utility.TriState.True:
				return state.ToString("d");
			}
			throw new InvalidOperationException("Invalid FCC state");
		}

		// Token: 0x06001786 RID: 6022 RVA: 0x001993A8 File Offset: 0x001975A8
		private static string SetFCCQueryString(string rawUrl, Utility.TriState state)
		{
			string text = "wdFCCState=" + FCCheckControl.ConvertTriStateToString(state);
			int num = rawUrl.IndexOf('?');
			if (num < 0)
			{
				return rawUrl + "?" + text;
			}
			string text2 = rawUrl.Substring(0, num + 1);
			NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(rawUrl.Substring(num + 1));
			nameValueCollection["wdFCCState"] = FCCheckControl.ConvertTriStateToString(state);
			return text2 + nameValueCollection.ToString();
		}

		// Token: 0x04000AE3 RID: 2787
		private const string c_fccParameterName = "wdFCCState";

		// Token: 0x04000AE4 RID: 2788
		private const string c_fccCookieName = "Contemp";

		// Token: 0x04000AE5 RID: 2789
		private const string c_fccNormalPagePathParameterName = "normPath";

		// Token: 0x04000AE6 RID: 2790
		private const string c_fccAdvancedPagePathParameterName = "advPath";

		// Token: 0x04000AE7 RID: 2791
		private const string c_fccIsSecureMobileRenderingEnabledParameterName = "isSecureMobileRenderingEnabled";

		// Token: 0x04000AE8 RID: 2792
		private const string c_fccAuthKeyParameterName = "authKey";

		// Token: 0x04000AE9 RID: 2793
		private const string c_fccAccessTokenParameterName = "accessToken";

		// Token: 0x04000AEA RID: 2794
		private const string c_fccAccessTokenTtlParameterName = "accessTokenTtl";

		// Token: 0x04000AEB RID: 2795
		private const string WopiOmAccessTokenParamName = "access_token";

		// Token: 0x04000AEC RID: 2796
		private const string WopiOmAccessTokenTtlParamName = "access_token_ttl";

		// Token: 0x04000AED RID: 2797
		private const string WshiOmAuthKeyParamName = "ak";

		// Token: 0x04000AEE RID: 2798
		private string m_fccJsPath;

		// Token: 0x04000AEF RID: 2799
		private FCCResultValue m_fccResult;
	}
}
