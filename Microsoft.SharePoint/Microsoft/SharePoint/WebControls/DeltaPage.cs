using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Permissions;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web;
using System.Web.Hosting;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Applications.GroupBoard.Utilities;
using Microsoft.SharePoint.ClientSideComponent;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.JsonUtilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02000D84 RID: 3460
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class DeltaPage : Page
	{
		// Token: 0x06009514 RID: 38164 RVA: 0x003FE48E File Offset: 0x003FC68E
		public DeltaPage()
		{
			this._specialControls = new Collection<Control>();
			this._ajaxDeltaControls = new Collection<AjaxDelta>();
		}

		// Token: 0x06009515 RID: 38165 RVA: 0x003FE4B7 File Offset: 0x003FC6B7
		internal void AddScriptSubstitutionControl(Control control)
		{
			this._specialControls.Add(control);
		}

		// Token: 0x06009516 RID: 38166 RVA: 0x003FE4C5 File Offset: 0x003FC6C5
		internal void RegisterAjaxDelta(AjaxDelta control)
		{
			this._ajaxDeltaControls.Add(control);
		}

		// Token: 0x17002CCC RID: 11468
		// (get) Token: 0x06009517 RID: 38167 RVA: 0x003FE4D3 File Offset: 0x003FC6D3
		// (set) Token: 0x06009518 RID: 38168 RVA: 0x003FE4DB File Offset: 0x003FC6DB
		internal bool PostChildrenRender
		{
			get
			{
				return this._postChildrenRender;
			}
			set
			{
				this._postChildrenRender = value;
			}
		}

		// Token: 0x17002CCD RID: 11469
		// (get) Token: 0x06009519 RID: 38169 RVA: 0x003FE4E4 File Offset: 0x003FC6E4
		// (set) Token: 0x0600951A RID: 38170 RVA: 0x003FE4EC File Offset: 0x003FC6EC
		public string MainContentID
		{
			get
			{
				return this._mainContentID;
			}
			set
			{
				this._mainContentID = value;
			}
		}

		// Token: 0x0600951B RID: 38171 RVA: 0x003FE4F8 File Offset: 0x003FC6F8
		public static Control FilterControl(Control control)
		{
			Page page = control.Page;
			DeltaPage deltaPage = page as DeltaPage;
			if (deltaPage != null && deltaPage.RenderDelta)
			{
				return page;
			}
			return control;
		}

		// Token: 0x17002CCE RID: 11470
		// (get) Token: 0x0600951C RID: 38172 RVA: 0x003FE521 File Offset: 0x003FC721
		public static bool IsStartPage
		{
			get
			{
				return DeltaPage.IsMDSStartPageUrl(SPAlternateUrl.ContextUri.AbsolutePath);
			}
		}

		// Token: 0x0600951D RID: 38173 RVA: 0x003FE534 File Offset: 0x003FC734
		internal static bool IsMDSUrl(string path)
		{
			int indexOfQueryOrHashDelimiter = DeltaPage.GetIndexOfQueryOrHashDelimiter(path);
			path = path.Substring(0, indexOfQueryOrHashDelimiter);
			return DeltaPage.IsMDSStartPageUrl(path);
		}

		// Token: 0x0600951E RID: 38174 RVA: 0x003FE558 File Offset: 0x003FC758
		private static bool IsMDSStartPageUrl(string path)
		{
			string text = ("/" + SPUtility.GetLayoutsFolder(14) + "/start.aspx").ToUpperInvariant();
			string text2 = ("/" + SPUtility.GetLayoutsFolder(15) + "/start.aspx").ToUpperInvariant();
			return path.ToUpperInvariant().EndsWith(text2, StringComparison.OrdinalIgnoreCase) || path.ToUpperInvariant().EndsWith(text, StringComparison.OrdinalIgnoreCase);
		}

		// Token: 0x0600951F RID: 38175 RVA: 0x003FE5BC File Offset: 0x003FC7BC
		internal static bool IsCurrentRequestInitialMDSStartPage()
		{
			bool flag = false;
			Uri contextUri = SPAlternateUrl.ContextUri;
			if (contextUri == null)
			{
				ULS.SendTraceTag(2427095U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "DeltaPage.IsCurrentRequestInitialMDSStartPage: SPAlternateUrl.ContextUri is null, returning false.");
			}
			else
			{
				bool flag2 = DeltaPage.IsMDSStartPageUrl(contextUri.AbsolutePath);
				bool flag3 = contextUri.Query.Contains("MDSLoginAllowed=");
				flag = flag2 && !flag3;
				ULS.SendTraceTag(2427096U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "DeltaPage.IsCurrentRequestInitialMDSStartPage: returned {0} for url {1}", new object[] { flag, contextUri.AbsoluteUri });
			}
			return flag;
		}

		// Token: 0x06009520 RID: 38176 RVA: 0x003FE654 File Offset: 0x003FC854
		internal static void ModifyCurrentResponseForUnauthorizedMDSRequest(HttpContext context, string currentLocation)
		{
			context.Response.Clear();
			string text = DateTime.Now.Ticks.ToString(CultureInfo.InvariantCulture);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<html><head><script type='text/javascript'>");
			stringBuilder.Append("var hashSaverUrl = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(currentLocation) + "' + window.location.hash;");
			stringBuilder.Append(string.Concat(new string[]
			{
				"window.location.href = '",
				SPHttpUtility.EcmaScriptStringLiteralEncode(currentLocation),
				"?MDSLoginAllowed=",
				text,
				"&MDSLoginAllowedUrl=' + encodeURIComponent(hashSaverUrl);"
			}));
			stringBuilder.Append("</script></head><body></body></html>");
			context.Response.Write(stringBuilder);
			context.Response.StatusCode = 200;
			context.Response.RedirectLocation = null;
			context.Response.ContentType = "text/html; charset=utf-8";
			context.Response.Cache.SetExpires(context.Timestamp.AddDays(-15.0));
			context.Response.Cache.SetMaxAge(TimeSpan.Zero);
			context.Response.Flush();
			try
			{
				context.Response.End();
			}
			catch (ThreadAbortException)
			{
			}
			ULS.SendTraceTag(2427097U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "DeltaPage.ModifyCurrentResponseForUnauthorizedMDSRequest: special response returned for url {0}", new object[] { currentLocation });
		}

		// Token: 0x06009521 RID: 38177 RVA: 0x003FE7CC File Offset: 0x003FC9CC
		public static bool IsRenderingDelta(Page page)
		{
			if (DeltaPage.IsStartPage)
			{
				return true;
			}
			DeltaPage deltaPage = page as DeltaPage;
			return deltaPage != null && deltaPage.RenderDelta;
		}

		// Token: 0x06009522 RID: 38178 RVA: 0x003FE7F4 File Offset: 0x003FC9F4
		public static bool IsRenderingDelta(HttpContext context)
		{
			if (context != null)
			{
				DeltaPage deltaPage = context.Handler as DeltaPage;
				return deltaPage != null && deltaPage.RenderDelta;
			}
			return false;
		}

		// Token: 0x17002CCF RID: 11471
		// (get) Token: 0x06009523 RID: 38179 RVA: 0x003FE81D File Offset: 0x003FCA1D
		public bool RenderDelta
		{
			get
			{
				return this.Page.MasterPageFile != null && SPUtility.RenderDelta(HttpContext.Current);
			}
		}

		// Token: 0x06009524 RID: 38180 RVA: 0x003FE838 File Offset: 0x003FCA38
		public static string ConvertRegularURLtoMDSURL(SPWeb web, string fullPath)
		{
			return DeltaPage.ConvertRegularURLtoMDSURL((web != null) ? web.Url : null, fullPath);
		}

		// Token: 0x06009525 RID: 38181 RVA: 0x003FE84C File Offset: 0x003FCA4C
		public static string ConvertRegularURLtoMDSURL(string webUrl, string fullPath)
		{
			if (DeltaPage.IsMDSUrl(fullPath))
			{
				return fullPath;
			}
			string text = null;
			if (!string.IsNullOrEmpty(webUrl))
			{
				char[] array = new char[] { '/' };
				webUrl = webUrl.TrimEnd(array);
			}
			if (webUrl != null && fullPath.StartsWith(webUrl + "/", StringComparison.CurrentCultureIgnoreCase))
			{
				string text2 = fullPath.Substring(webUrl.Length + 1);
				if (string.IsNullOrEmpty(text2))
				{
					text2 = "/";
				}
				else if ('/' != text2[0])
				{
					text2 = "/" + text2;
				}
				text = SPUrlUtility.CombineUrl(webUrl, SPUtility.ContextLayoutsFolder + "/start.aspx#" + text2);
			}
			else
			{
				int num = fullPath.IndexOf("://", StringComparison.OrdinalIgnoreCase);
				if (num != -1)
				{
					int num2 = fullPath.IndexOf("/", num + 3, StringComparison.OrdinalIgnoreCase);
					if (num2 != -1)
					{
						string text3 = fullPath.Substring(0, num2);
						string text4 = fullPath.Substring(num2);
						if (string.IsNullOrEmpty(text4))
						{
							text4 = "/";
						}
						else if ('/' != text4[0])
						{
							text4 = "/" + text4;
						}
						text = SPUrlUtility.CombineUrl(text3, SPUtility.ContextLayoutsFolder + "/start.aspx#/" + text4);
					}
				}
			}
			return text;
		}

		// Token: 0x06009526 RID: 38182 RVA: 0x003FE974 File Offset: 0x003FCB74
		public static string ConvertMDSURLtoRegularURL(string mdsPath)
		{
			string text = mdsPath;
			if (!string.IsNullOrEmpty(mdsPath))
			{
				string text2 = SPUtility.ContextLayoutsFolder + "/start.aspx";
				int num = mdsPath.IndexOf(text2, StringComparison.OrdinalIgnoreCase);
				if (num != -1)
				{
					string text3 = mdsPath.Substring(0, num);
					num += text2.Length;
					if (mdsPath.Length == num)
					{
						text = text3;
					}
					else if (mdsPath[num] == '#')
					{
						num++;
						if (mdsPath.Length == num)
						{
							text = text3;
						}
						else if (mdsPath.Length >= num + 2 && mdsPath[num] == '/' && mdsPath[num + 1] == '/')
						{
							int num2 = mdsPath.IndexOf("://", StringComparison.OrdinalIgnoreCase);
							if (num2 != -1)
							{
								int num3 = mdsPath.IndexOf("/", num2 + 3, StringComparison.OrdinalIgnoreCase);
								if (num3 != -1)
								{
									string text4 = mdsPath.Substring(0, num3);
									string text5 = mdsPath.Substring(num + 1);
									text = SPUrlUtility.CombineUrl(text4, text5);
								}
							}
						}
						else if (mdsPath.Length >= num + 1 && mdsPath[num] == '/')
						{
							string text6 = mdsPath.Substring(num);
							text = SPUrlUtility.CombineUrl(text3, text6);
						}
					}
				}
			}
			return text;
		}

		// Token: 0x17002CD0 RID: 11472
		// (get) Token: 0x06009527 RID: 38183 RVA: 0x003FEA8A File Offset: 0x003FCC8A
		internal static bool IsErrorPage
		{
			get
			{
				return !string.IsNullOrEmpty(SPUtility.GetStringFromContextOrQueryString("ErrorCorrelationId"));
			}
		}

		// Token: 0x17002CD1 RID: 11473
		// (get) Token: 0x06009528 RID: 38184 RVA: 0x003FEA9E File Offset: 0x003FCC9E
		// (set) Token: 0x06009529 RID: 38185 RVA: 0x003FEAA6 File Offset: 0x003FCCA6
		internal bool SuppressDelta
		{
			get
			{
				return this.suppressDelta;
			}
			set
			{
				this.suppressDelta = value;
			}
		}

		// Token: 0x17002CD2 RID: 11474
		// (get) Token: 0x0600952A RID: 38186 RVA: 0x003FEAAF File Offset: 0x003FCCAF
		// (set) Token: 0x0600952B RID: 38187 RVA: 0x003FEAB7 File Offset: 0x003FCCB7
		private string RedirectLocation
		{
			get
			{
				return this._redirectLocation;
			}
			set
			{
				this._redirectLocation = value;
			}
		}

		// Token: 0x17002CD3 RID: 11475
		// (get) Token: 0x0600952C RID: 38188 RVA: 0x003FEAC0 File Offset: 0x003FCCC0
		// (set) Token: 0x0600952D RID: 38189 RVA: 0x003FEAC8 File Offset: 0x003FCCC8
		public TextWriter Output
		{
			get
			{
				return this._output;
			}
			set
			{
				this._output = value;
			}
		}

		// Token: 0x17002CD4 RID: 11476
		// (get) Token: 0x0600952E RID: 38190 RVA: 0x003FEAD1 File Offset: 0x003FCCD1
		internal HtmlTextWriter DirectOutput
		{
			get
			{
				return this._directOutput;
			}
		}

		// Token: 0x17002CD5 RID: 11477
		// (get) Token: 0x0600952F RID: 38191 RVA: 0x003FEADC File Offset: 0x003FCCDC
		internal int CurrentID
		{
			get
			{
				return this._currentId++;
			}
		}

		// Token: 0x17002CD6 RID: 11478
		// (get) Token: 0x06009530 RID: 38192 RVA: 0x003FEAFA File Offset: 0x003FCCFA
		internal HtmlTextWriter DeltaOutput
		{
			get
			{
				return this._deltaOutput;
			}
		}

		// Token: 0x17002CD7 RID: 11479
		// (get) Token: 0x06009531 RID: 38193 RVA: 0x003FEB02 File Offset: 0x003FCD02
		// (set) Token: 0x06009532 RID: 38194 RVA: 0x003FEB0A File Offset: 0x003FCD0A
		internal CssLink CssLink
		{
			get
			{
				return this._cssLink;
			}
			set
			{
				if (this._cssLink != null)
				{
					throw new InvalidOperationException();
				}
				this._cssLink = value;
			}
		}

		// Token: 0x17002CD8 RID: 11480
		// (get) Token: 0x06009533 RID: 38195 RVA: 0x003FEB21 File Offset: 0x003FCD21
		// (set) Token: 0x06009534 RID: 38196 RVA: 0x003FEB29 File Offset: 0x003FCD29
		internal string ContentTitle
		{
			get
			{
				return this._contentTitle;
			}
			set
			{
				this._contentTitle = value;
			}
		}

		// Token: 0x17002CD9 RID: 11481
		// (get) Token: 0x06009535 RID: 38197 RVA: 0x003FEB34 File Offset: 0x003FCD34
		internal static string OriginalMPToken
		{
			get
			{
				string text = HttpContext.Current.Request.Headers["Pragma"];
				string text2 = DeltaPage.FindSharePointMPToken(text);
				if (string.IsNullOrEmpty(text2))
				{
					text = HttpContext.Current.Request.Headers["X-SharePoint"];
					text2 = DeltaPage.FindSharePointMPToken(text);
				}
				if (!string.IsNullOrEmpty(text2))
				{
					return text2;
				}
				if ("POST" == HttpContext.Current.Request.HttpMethod)
				{
					return SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "OrigMaster", SPRequestParameterSource.Form);
				}
				return SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "OrigMaster");
			}
		}

		// Token: 0x06009536 RID: 38198 RVA: 0x003FEBDC File Offset: 0x003FCDDC
		private static string FindSharePointMPToken(string headerToken)
		{
			if (headerToken != null)
			{
				string[] array = headerToken.Split(new char[] { ',' });
				foreach (string text in array)
				{
					if (text.StartsWith("SharePointAjaxDelta=", StringComparison.OrdinalIgnoreCase))
					{
						return text.Substring("SharePointAjaxDelta=".Length);
					}
				}
			}
			return null;
		}

		// Token: 0x17002CDA RID: 11482
		// (get) Token: 0x06009537 RID: 38199 RVA: 0x003FEC40 File Offset: 0x003FCE40
		internal bool IsMdsCompliant
		{
			get
			{
				if (this.isMdsCompliant == null)
				{
					this.isMdsCompliant = new bool?(DeltaPage.IsControlMdsCompliant(this, false));
				}
				return this.isMdsCompliant.Value;
			}
		}

		// Token: 0x17002CDB RID: 11483
		// (get) Token: 0x06009538 RID: 38200 RVA: 0x003FEC6C File Offset: 0x003FCE6C
		protected internal virtual bool DisableDeltaRedirect
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06009539 RID: 38201 RVA: 0x003FEC70 File Offset: 0x003FCE70
		internal static bool IsDeltaRedirectDisabled(HttpContext context)
		{
			if (context != null)
			{
				DeltaPage deltaPage = context.Handler as DeltaPage;
				return deltaPage != null && deltaPage.DisableDeltaRedirect;
			}
			return false;
		}

		// Token: 0x17002CDC RID: 11484
		// (get) Token: 0x0600953A RID: 38202 RVA: 0x003FEC99 File Offset: 0x003FCE99
		internal static bool ClassicToModernOnePageNavigationEnabled
		{
			get
			{
				return !SPKillSwitch.IsActivated(DeltaPage.s_ClassicToModernOnePageNavigation, "02/18/2017", "classic UX to modern UX one page navigation") && SPContext.IsCurrentContextInitialized && SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ClassicToModernOnePageNavigation);
			}
		}

		// Token: 0x17002CDD RID: 11485
		// (get) Token: 0x0600953B RID: 38203 RVA: 0x003FECCC File Offset: 0x003FCECC
		internal string CurrentMasterPage
		{
			get
			{
				string text = SPHttpUtility.UrlPathDecode(DeltaPage.GetPathOnly(HttpContext.Current.Request.Url.PathAndQuery), true);
				SPDatabaseFile spdatabaseFile = SPVirtualFile.GetFile(text, false) as SPDatabaseFile;
				return DeltaPage.GetRealMasterPageUrl(spdatabaseFile, this.Page);
			}
		}

		// Token: 0x17002CDE RID: 11486
		// (get) Token: 0x0600953C RID: 38204 RVA: 0x003FED14 File Offset: 0x003FCF14
		internal string CurrentMPToken
		{
			get
			{
				if (this.currentMPToken == null)
				{
					string text = SPHttpUtility.UrlPathDecode(DeltaPage.GetPathOnly(HttpContext.Current.Request.Url.PathAndQuery), true);
					SPDatabaseFile spdatabaseFile = SPVirtualFile.GetFile(text, false) as SPDatabaseFile;
					string text2 = DeltaPage.GetRealMasterPageUrl(spdatabaseFile, this.Page);
					if (!string.IsNullOrEmpty(text2))
					{
						VirtualPathProvider virtualPathProvider = HostingEnvironment.VirtualPathProvider;
						text2 = virtualPathProvider.CombineVirtualPaths(text, text2);
						this.currentMPToken = this.GeneratePageModeToken(text2, text);
					}
					else
					{
						text2 = string.Empty;
					}
				}
				return this.currentMPToken.Replace('/', '|');
			}
		}

		// Token: 0x17002CDF RID: 11487
		// (get) Token: 0x0600953D RID: 38205 RVA: 0x003FEDA0 File Offset: 0x003FCFA0
		internal string WebDefaultMPToken
		{
			get
			{
				string masterUrl = SPContext.Current.Web.MasterUrl;
				string text = SPHttpUtility.UrlPathDecode(DeltaPage.GetPathOnly(HttpContext.Current.Request.Url.PathAndQuery), true);
				this.currentMPToken = this.GeneratePageModeToken(masterUrl, text).Replace('/', '|');
				return this.currentMPToken;
			}
		}

		// Token: 0x17002CE0 RID: 11488
		// (get) Token: 0x0600953E RID: 38206 RVA: 0x003FEDFA File Offset: 0x003FCFFA
		// (set) Token: 0x0600953F RID: 38207 RVA: 0x003FEE02 File Offset: 0x003FD002
		internal Guid[] PageCustomActionClientSideComponentIds { get; set; }

		// Token: 0x06009540 RID: 38208 RVA: 0x003FEE0C File Offset: 0x003FD00C
		private string GeneratePageModeToken(string mpUrl, string reqUrl)
		{
			string text = this.GenerateMPTokenFromMasterPageUrl(mpUrl, reqUrl);
			text += this.GenerateLangToken();
			return text + this.GenerateAccessModeToken();
		}

		// Token: 0x06009541 RID: 38209 RVA: 0x003FEE40 File Offset: 0x003FD040
		private string GenerateLangToken()
		{
			string text = ':' + Thread.CurrentThread.CurrentUICulture.Name;
			return text + ':' + Thread.CurrentThread.CurrentCulture.Name;
		}

		// Token: 0x06009542 RID: 38210 RVA: 0x003FEE88 File Offset: 0x003FD088
		private string GenerateAccessModeToken()
		{
			SPWeb web = SPContext.Current.Web;
			return ':' + (web.Site.ReadOnly ? "RO" : "RW");
		}

		// Token: 0x06009543 RID: 38211 RVA: 0x003FEEC8 File Offset: 0x003FD0C8
		private string GenerateMPTokenFromMasterPageUrl(string mpUrl, string reqUrl)
		{
			string text = string.Empty;
			if (!string.IsNullOrEmpty(mpUrl))
			{
				SPRequestModuleData requestData = SPRequestModuleData.GetRequestData(HttpContext.Current, true);
				SPVirtualFile webPartPageData = requestData.GetWebPartPageData(HttpContext.Current, mpUrl, false);
				Assembly executingAssembly = Assembly.GetExecutingAssembly();
				string text2 = executingAssembly.GetName().Version.ToString();
				string text3 = this.GetSideBySideToken();
				if (string.IsNullOrEmpty(text3))
				{
					text3 = FileVersionInfo.GetVersionInfo(executingAssembly.Location).FileVersion;
				}
				SPWeb web = SPContext.Current.Web;
				string serverRelativeUrlFromUrl = web.GetServerRelativeUrlFromUrl(web.Url);
				string text4 = web.ClientTag.ToString(CultureInfo.CurrentCulture);
				text = DeltaPage.CreateMasterPageToken(serverRelativeUrlFromUrl, mpUrl, DeltaPage.GetVersionFromVirtualFile(webPartPageData), text2, text3, text4);
			}
			return text;
		}

		// Token: 0x06009544 RID: 38212 RVA: 0x003FEF84 File Offset: 0x003FD184
		public static string GetQuery(Uri uri)
		{
			if (!(null != uri))
			{
				return string.Empty;
			}
			string text = uri.Query;
			if (!string.IsNullOrEmpty(text))
			{
				text = DeltaPage.RemoveDeltaParametersFromQueryString(text.Substring(1));
				if (!string.IsNullOrEmpty(text))
				{
					text = "?" + text;
				}
				return text;
			}
			return string.Empty;
		}

		// Token: 0x06009545 RID: 38213 RVA: 0x003FEFD8 File Offset: 0x003FD1D8
		public static string RemoveDeltaQueryParameters(string strAddress)
		{
			if (!string.IsNullOrEmpty(strAddress))
			{
				int num = strAddress.IndexOf("?", StringComparison.OrdinalIgnoreCase);
				if (num != -1)
				{
					string text = strAddress.Substring(num + 1);
					strAddress = strAddress.Substring(0, num);
					if (!string.IsNullOrEmpty(text))
					{
						text = DeltaPage.RemoveDeltaParametersFromQueryString(text);
						if (!string.IsNullOrEmpty(text))
						{
							strAddress = strAddress + "?" + text;
						}
					}
				}
				return strAddress;
			}
			return string.Empty;
		}

		// Token: 0x06009546 RID: 38214 RVA: 0x003FF03E File Offset: 0x003FD23E
		private static string RemoveDeltaParametersFromQueryString(string query)
		{
			if (!string.IsNullOrEmpty(query))
			{
				query = GroupBoardUtility.RemoveQueryString(GroupBoardUtility.RemoveQueryString(query, "AjaxDelta"), "isStartPlt1");
				return query;
			}
			return string.Empty;
		}

		// Token: 0x06009547 RID: 38215 RVA: 0x003FF068 File Offset: 0x003FD268
		private static string GetRealMasterPageUrl(SPDatabaseFile spvf, Page page)
		{
			SPVirtualPathProvider spvirtualPathProvider = new SPVirtualPathProvider();
			string text;
			string masterPageFile;
			if (!spvirtualPathProvider.GetRealMasterPageUrl(page.MasterPageFile, spvf, out text, out masterPageFile))
			{
				masterPageFile = page.MasterPageFile;
			}
			return masterPageFile;
		}

		// Token: 0x06009548 RID: 38216 RVA: 0x003FF098 File Offset: 0x003FD298
		private static string GetVersionFromVirtualFile(SPVirtualFile vf)
		{
			SPDatabaseFile spdatabaseFile = vf as SPDatabaseFile;
			return ((spdatabaseFile != null) ? spdatabaseFile.Version : 0U).ToString(CultureInfo.InvariantCulture);
		}

		// Token: 0x06009549 RID: 38217 RVA: 0x003FF0C8 File Offset: 0x003FD2C8
		private static string GetPathOnly(string pathAndQuery)
		{
			int num = pathAndQuery.IndexOf('?');
			if (num <= 0)
			{
				return pathAndQuery;
			}
			return pathAndQuery.Substring(0, num);
		}

		// Token: 0x0600954A RID: 38218 RVA: 0x003FF0F0 File Offset: 0x003FD2F0
		private static string CreateMasterPageToken(string webUrl, string masterPageUrl, string mpversion, string assemblyVersion, string assemblyFileVersion, string webCTag)
		{
			bool flag = false;
			bool flag2 = false;
			VariantConfigurationSnapshot globalSnapshot = VariantConfiguration.GetGlobalSnapshot();
			if (globalSnapshot != null)
			{
				IExpFeatureToggle expFeature = globalSnapshot.GetExpFeature<IExpFeatureToggle>(ExpFeatureId.IEEdgeMode, new KeyValuePair<string, string>[0]);
				if (expFeature != null && expFeature.Enabled)
				{
					flag = true;
				}
				IExpFeatureToggle expFeature2 = globalSnapshot.GetExpFeature<IExpFeatureToggle>(ExpFeatureId.IEBrowserDetection, new KeyValuePair<string, string>[0]);
				if (expFeature2 != null && expFeature2.Enabled)
				{
					flag2 = true;
				}
			}
			string text = string.Concat(new object[]
			{
				SPEncode.UrlEncodeAsUrl(webUrl, true).Replace(",", "---"),
				':',
				SPEncode.UrlEncodeAsUrl(masterPageUrl, true).Replace(",", "---"),
				':',
				mpversion,
				".",
				assemblyVersion,
				".",
				assemblyFileVersion,
				".",
				webCTag,
				".",
				SPUtility.EnableCdn.ToString(),
				".",
				SPUtility.CdnPrefix,
				".",
				SPUtility.SideBySideToken,
				".Bundle=",
				SPUtility.EnableAjaxBundling.ToString(),
				".Flags=",
				flag ? "1" : "0",
				flag2 ? "1" : "0",
				".TAG=",
				SPUtility.ResourceTag.ToString("D", CultureInfo.InvariantCulture)
			});
			return text.ToUpperInvariant();
		}

		// Token: 0x0600954B RID: 38219 RVA: 0x003FF29C File Offset: 0x003FD49C
		private static DeltaPage.MasterPageMatchType GetMatchType(string currentMPToken, string originalMPToken)
		{
			DeltaPage.MasterPageMatchType masterPageMatchType = DeltaPage.MasterPageMatchType.Invalid;
			if (!string.IsNullOrEmpty(currentMPToken) && !string.IsNullOrEmpty(originalMPToken))
			{
				if (string.Equals(currentMPToken, originalMPToken))
				{
					masterPageMatchType = DeltaPage.MasterPageMatchType.FullMatch;
					ULS.SendTraceTag(307846U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "MDSLog: Successful master page match in MDS: Context Page MP (currentMPToken) = ['{0}'], MP supplied by page in URL (originalMPToken) = ['{1}'], Current Request URL = ['{2}']", new object[]
					{
						(!string.IsNullOrEmpty(currentMPToken)) ? currentMPToken : string.Empty,
						(!string.IsNullOrEmpty(originalMPToken)) ? originalMPToken : string.Empty,
						SPAlternateUrl.ContextUri.ToString()
					});
				}
				else if (DeltaPage.IsErrorPage)
				{
					masterPageMatchType = DeltaPage.MasterPageMatchType.ErrorPage;
					ULS.SendTraceTag(307847U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "MDSLog: An error page was detected by MDS: Context Page MP (currentMPToken) = ['{0}'], MP supplied by page in URL (originalMPToken) = ['{1}'], Current Request URL = ['{2}']", new object[]
					{
						(!string.IsNullOrEmpty(currentMPToken)) ? currentMPToken : string.Empty,
						(!string.IsNullOrEmpty(originalMPToken)) ? originalMPToken : string.Empty,
						SPAlternateUrl.ContextUri.ToString()
					});
				}
				else
				{
					string[] array = currentMPToken.Split(new char[] { ':' });
					string[] array2 = originalMPToken.Split(new char[] { ':' });
					if (!string.Equals(array[0], array2[0]))
					{
						masterPageMatchType = DeltaPage.MasterPageMatchType.WebMismatch;
						ULS.SendTraceTag(307848U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "MDSLog: MDSFailover: Web page mismatch occurred in MDS: Context Page token (currentMPToken) = ['{0}'], token supplied by page in URL (originalMPToken) = ['{1}'], Current Request URL = ['{2}']", new object[]
						{
							(!string.IsNullOrEmpty(currentMPToken)) ? currentMPToken : string.Empty,
							(!string.IsNullOrEmpty(originalMPToken)) ? originalMPToken : string.Empty,
							SPAlternateUrl.ContextUri.ToString()
						});
					}
					else if (!string.Equals(array[1], array2[1]))
					{
						masterPageMatchType = DeltaPage.MasterPageMatchType.FileMismatch;
						ULS.SendTraceTag(2110146U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "MDSLog: MDSFailover: Master page mismatch occurred in MDS: Context Page MP (currentMPToken) = ['{0}'], MP supplied by page in URL (originalMPToken) = ['{1}'], Current Request URL = ['{2}']", new object[]
						{
							(!string.IsNullOrEmpty(currentMPToken)) ? currentMPToken : string.Empty,
							(!string.IsNullOrEmpty(originalMPToken)) ? originalMPToken : string.Empty,
							SPAlternateUrl.ContextUri.ToString()
						});
					}
					else if (!string.Equals(array[2], array2[2]) || !string.Equals(array[3], array2[3]) || !string.Equals(array[4], array2[4]))
					{
						masterPageMatchType = DeltaPage.MasterPageMatchType.VersionMismatch;
						ULS.SendTraceTag(307849U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "MDSLog: Master page version mismatch occurred in MDS: Context Page MP (currentMPToken) = ['{0}'], MP supplied by page in URL (originalMPToken) = ['{1}'], Current Request URL = ['{2}']", new object[]
						{
							(!string.IsNullOrEmpty(currentMPToken)) ? currentMPToken : string.Empty,
							(!string.IsNullOrEmpty(originalMPToken)) ? originalMPToken : string.Empty,
							SPAlternateUrl.ContextUri.ToString()
						});
					}
				}
			}
			if (masterPageMatchType == DeltaPage.MasterPageMatchType.Invalid)
			{
				ULS.SendTraceTag(139358U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "MDSLog: MDSFailover: Master page or master page token mismatch occurred in MDS: Context Page MP (currentMPToken) = ['{0}'], MP supplied by page in URL (originalMPToken) = ['{1}'], Current Request URL = ['{2}']", new object[]
				{
					(!string.IsNullOrEmpty(currentMPToken)) ? currentMPToken : string.Empty,
					(!string.IsNullOrEmpty(originalMPToken)) ? originalMPToken : string.Empty,
					SPAlternateUrl.ContextUri.ToString()
				});
			}
			return masterPageMatchType;
		}

		// Token: 0x0600954C RID: 38220 RVA: 0x003FF564 File Offset: 0x003FD764
		internal static string DetermineRedirectUrl(HttpContext context, string redirect)
		{
			if (context != null && redirect != null)
			{
				DeltaPage deltaPage = context.Handler as DeltaPage;
				if (deltaPage != null && "POST" == context.Request.HttpMethod && !SPRequestParameterUtility.HasParameter(context.Request, "AjaxDelta", SPRequestParameterSource.Form) && "1" == SPRequestParameterUtility.GetValue<string>(context.Request, "__MINIMALDOWNLOAD", SPRequestParameterSource.Form) && SPContext.Current != null)
				{
					redirect = DeltaPage.ConvertToMDSUrl(redirect);
				}
			}
			return redirect;
		}

		// Token: 0x0600954D RID: 38221 RVA: 0x003FF5E0 File Offset: 0x003FD7E0
		private static string ConvertToMDSUrl(string redirect)
		{
			SPWeb web = SPContext.Current.Web;
			if (web != null && !DeltaPage.IsMDSUrl(redirect))
			{
				string text3;
				try
				{
					string text = string.Empty;
					string text2 = redirect;
					int indexOfQueryOrHashDelimiter = DeltaPage.GetIndexOfQueryOrHashDelimiter(redirect);
					if (indexOfQueryOrHashDelimiter > 0)
					{
						text = redirect.Substring(indexOfQueryOrHashDelimiter);
						text2 = redirect.Substring(0, indexOfQueryOrHashDelimiter);
					}
					text3 = web.GetWebRelativeUrlFromUrl(text2);
					if (!string.IsNullOrEmpty(text))
					{
						text3 += text;
					}
				}
				catch (Exception)
				{
					return null;
				}
				if (string.IsNullOrEmpty(text3))
				{
					text3 = "/";
				}
				else if ('/' != text3[0])
				{
					text3 = "/" + text3;
				}
				redirect = SPUrlUtility.CombineUrl(web.ServerRelativeUrl, SPUtility.ContextLayoutsFolder + "/start.aspx#" + text3);
				Uri uri = new Uri(SPAlternateUrl.ContextUri.OriginalString);
				return SPUrlUtility.CombineUrl(new UriBuilder(uri.Scheme, uri.Host, uri.Port).ToString(), redirect);
			}
			return redirect;
		}

		// Token: 0x0600954E RID: 38222 RVA: 0x003FF6E4 File Offset: 0x003FD8E4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void VerifyRenderingInServerForm(Control control)
		{
			if (this.RenderDelta)
			{
				return;
			}
			base.VerifyRenderingInServerForm(control);
		}

		// Token: 0x0600954F RID: 38223 RVA: 0x003FF6F8 File Offset: 0x003FD8F8
		internal void EncodeDynamicToken(string type, string id, string content)
		{
			this.DirectOutput.Write(content);
			this.DirectOutput.Write(this.DeltaBoundary);
			DeltaPage.EncodeString(this.DeltaOutput, type, id, this.CurrentID.ToString("D", CultureInfo.InvariantCulture));
		}

		// Token: 0x06009550 RID: 38224 RVA: 0x003FF748 File Offset: 0x003FD948
		internal static void EncodeString(TextWriter writer, string type, string id, string content)
		{
			if (id == null)
			{
				id = string.Empty;
			}
			if (content == null)
			{
				content = string.Empty;
			}
			writer.Write(content.Length.ToString(CultureInfo.InvariantCulture));
			writer.Write('|');
			writer.Write(type);
			writer.Write('|');
			writer.Write(id);
			writer.Write('|');
			writer.Write(content);
			writer.Write('|');
		}

		// Token: 0x06009551 RID: 38225 RVA: 0x003FF7B8 File Offset: 0x003FD9B8
		private static void CheckScriptTagTweenSpace(string text, int start, int length)
		{
			string text2 = text.Substring(start, length);
			if (text2.Trim().Length != 0)
			{
				throw new InvalidOperationException();
			}
		}

		// Token: 0x06009552 RID: 38226 RVA: 0x003FF7E4 File Offset: 0x003FD9E4
		private void WriteScriptWithTags(string token, string scriptContent)
		{
			int num = 0;
			Match match = DeltaPage.ScriptTagRegex.Match(scriptContent, num);
			while (match.Success)
			{
				DeltaPage.CheckScriptTagTweenSpace(scriptContent, num, match.Index - num);
				OrderedDictionary orderedDictionary = new OrderedDictionary();
				if (match.Groups["empty"].Captures.Count > 0)
				{
					num = match.Index + match.Length;
				}
				else
				{
					int num2 = match.Index + match.Length;
					int num3 = scriptContent.IndexOf("</script>", num2, StringComparison.OrdinalIgnoreCase);
					if (num3 == -1)
					{
						throw new InvalidOperationException();
					}
					string text = scriptContent.Substring(num2, num3 - num2);
					orderedDictionary.Add("text", text);
					num = num3 + 9;
				}
				CaptureCollection captures = match.Groups["attrname"].Captures;
				CaptureCollection captures2 = match.Groups["attrval"].Captures;
				for (int i = 0; i < captures.Count; i++)
				{
					string text2 = captures[i].ToString();
					string text3 = captures2[i].ToString();
					text3 = HttpUtility.HtmlDecode(text3);
					orderedDictionary.Add(text2, text3);
				}
				JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
				string text4 = javaScriptSerializer.Serialize(orderedDictionary);
				this.EncodeDynamicToken(token, "ScriptContentWithTags", text4);
				match = DeltaPage.ScriptTagRegex.Match(scriptContent, num);
			}
			DeltaPage.CheckScriptTagTweenSpace(scriptContent, num, scriptContent.Length - num);
			if (num == 0)
			{
				throw new InvalidOperationException();
			}
		}

		// Token: 0x06009553 RID: 38227 RVA: 0x003FF958 File Offset: 0x003FDB58
		private void RenderActiveScriptBlocks<T>(HtmlTextWriter writer, string token, ReadOnlyCollection<T> scriptRegistrations)
		{
			StringBuilder stringBuilder = new StringBuilder();
			List<T> list = new List<T>();
			ListDictionary listDictionary = new ListDictionary();
			foreach (T t in scriptRegistrations)
			{
				Control control;
				Type type;
				string text;
				if (t is RegisteredScript)
				{
					RegisteredScript registeredScript = t as RegisteredScript;
					control = registeredScript.Control;
					type = registeredScript.Type;
					text = registeredScript.Key;
				}
				else
				{
					RegisteredHeadScript registeredHeadScript = t as RegisteredHeadScript;
					control = registeredHeadScript.Control;
					type = registeredHeadScript.Type;
					text = registeredHeadScript.Key;
				}
				if (this.IsControlRegistrationActive(control, true) || control == ScriptManager.GetCurrent(this.Page))
				{
					ScriptKey scriptKey = new ScriptKey(type, text);
					if (!listDictionary.Contains(scriptKey))
					{
						list.Add(t);
						listDictionary.Add(scriptKey, t);
					}
				}
			}
			foreach (T t2 in list)
			{
				bool flag;
				string text2;
				string text3;
				if (t2 is RegisteredScript)
				{
					RegisteredScript registeredScript2 = t2 as RegisteredScript;
					flag = registeredScript2.AddScriptTags;
					text2 = registeredScript2.Url;
					text3 = registeredScript2.Script;
					Control control2 = registeredScript2.Control;
					string key = registeredScript2.Key;
				}
				else
				{
					RegisteredHeadScript registeredHeadScript2 = t2 as RegisteredHeadScript;
					flag = registeredHeadScript2.AddScriptTags;
					text2 = registeredHeadScript2.Url;
					text3 = registeredHeadScript2.Script;
					Control control3 = registeredHeadScript2.Control;
					string key2 = registeredHeadScript2.Key;
				}
				if (string.IsNullOrEmpty(text2))
				{
					if (flag)
					{
						stringBuilder.AppendLine(text3);
					}
					else
					{
						if (stringBuilder.Length > 0)
						{
							this.EncodeDynamicToken(token, "ScriptContentNoTags", stringBuilder.ToString());
							stringBuilder.Clear();
						}
						this.WriteScriptWithTags(token, text3);
					}
				}
				else
				{
					if (stringBuilder.Length > 0)
					{
						this.EncodeDynamicToken(token, "ScriptContentNoTags", stringBuilder.ToString());
						stringBuilder.Clear();
					}
					DeltaPage.EncodeString(writer, token, "ScriptPath", text2);
				}
			}
			if (stringBuilder.Length > 0)
			{
				this.EncodeDynamicToken(token, "ScriptContentNoTags", stringBuilder.ToString());
				stringBuilder.Clear();
			}
		}

		// Token: 0x06009554 RID: 38228 RVA: 0x003FFBC8 File Offset: 0x003FDDC8
		private bool IsControlRegistrationActive(Control child, bool pageAlwaysActive)
		{
			if (child == null)
			{
				return true;
			}
			if (pageAlwaysActive)
			{
				Page page = child as Page;
				if (page == this.Page)
				{
					return true;
				}
			}
			return DeltaPage.IsControlInsideAjaxDelta(child, true);
		}

		// Token: 0x06009555 RID: 38229 RVA: 0x003FFBF6 File Offset: 0x003FDDF6
		private static bool IsControlInsideAjaxDelta(Control child, bool allowKnownControls)
		{
			while (child != null)
			{
				if (child is AjaxDelta || (allowKnownControls && child is SPWebPartManager))
				{
					return true;
				}
				child = child.Parent;
			}
			return false;
		}

		// Token: 0x17002CE1 RID: 11489
		// (get) Token: 0x06009556 RID: 38230 RVA: 0x003FFC1B File Offset: 0x003FDE1B
		private static bool CanUseLayoutsBundle
		{
			get
			{
				if (DeltaPage.canUseLayoutsBundle == null)
				{
					DeltaPage.canUseLayoutsBundle = new bool?(DeltaPage.VersionsAllowBundle());
				}
				return DeltaPage.canUseLayoutsBundle.Value;
			}
		}

		// Token: 0x06009557 RID: 38231 RVA: 0x003FFC44 File Offset: 0x003FDE44
		private static bool VersionsAllowBundle()
		{
			Assembly assembly = new ScriptResourceDefinition().GetType().Assembly;
			FileVersionInfo versionInfo = FileVersionInfo.GetVersionInfo(assembly.Location);
			string text = versionInfo.FileVersion.ToString();
			int num = text.IndexOf(" ");
			if (-1 == num)
			{
				num = text.Length;
			}
			string text2 = text.Substring(0, num);
			Version version;
			if (!Version.TryParse(text2, out version) || version > new Version(4, 0, 30319, 36249))
			{
				return false;
			}
			Assembly assembly2 = new HtmlString(string.Empty).GetType().Assembly;
			FileVersionInfo versionInfo2 = FileVersionInfo.GetVersionInfo(assembly2.Location);
			string text3 = versionInfo2.FileVersion.ToString();
			num = text3.IndexOf(" ");
			if (-1 == num)
			{
				num = text3.Length;
			}
			text2 = text3.Substring(0, num);
			return Version.TryParse(text2, out version) && !(version > new Version(4, 0, 30319, 36249));
		}

		// Token: 0x06009558 RID: 38232 RVA: 0x003FFD48 File Offset: 0x003FDF48
		private void AddScriptManagerProxy(ScriptManager scriptManager, string[] pathList, Assembly assembly, string pathBundle)
		{
			ScriptManagerProxy scriptManagerProxy = new ScriptManagerProxy();
			foreach (string text in pathList)
			{
				scriptManagerProxy.CompositeScript.Scripts.Add(new ScriptReference(text, assembly.ToString()));
			}
			scriptManagerProxy.CompositeScript.Path = pathBundle;
			Control parent = scriptManager.Parent;
			if (parent != null)
			{
				int num = parent.Controls.IndexOf(scriptManager);
				parent.Controls.AddAt(num, scriptManagerProxy);
			}
		}

		// Token: 0x06009559 RID: 38233 RVA: 0x003FFDC4 File Offset: 0x003FDFC4
		protected virtual void RegisterDeferredControl()
		{
		}

		// Token: 0x17002CE2 RID: 11490
		// (get) Token: 0x0600955A RID: 38234 RVA: 0x003FFDC6 File Offset: 0x003FDFC6
		// (set) Token: 0x0600955B RID: 38235 RVA: 0x003FFDCE File Offset: 0x003FDFCE
		protected bool ShouldDeferRenderListData { get; set; }

		// Token: 0x17002CE3 RID: 11491
		// (get) Token: 0x0600955C RID: 38236 RVA: 0x003FFDD7 File Offset: 0x003FDFD7
		// (set) Token: 0x0600955D RID: 38237 RVA: 0x003FFDDF File Offset: 0x003FDFDF
		protected virtual bool ShouldDeferRenderModuleLink { get; set; }

		// Token: 0x17002CE4 RID: 11492
		// (get) Token: 0x0600955E RID: 38238 RVA: 0x003FFDE8 File Offset: 0x003FDFE8
		protected virtual bool ClientAllowsFraming
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600955F RID: 38239 RVA: 0x003FFDEC File Offset: 0x003FDFEC
		protected static bool IsModernScenarioAndSupportsFraming()
		{
			string value = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "p");
			return (value == "2" && !SPKillSwitch.IsActivated(DeltaPage.PickerFramingKillswitch, "6/22/2017", "Allow framing of Picker scenario.")) || (value == "12" && !SPKillSwitch.IsActivated(DeltaPage.ShareFramingKillswitch, "6/22/2017", "Allow framing of Share scenario.")) || (value == "16" && !SPKillSwitch.IsActivated(DeltaPage.EmbedFramingKillswitch, "6/22/2017", "Allow framing of Embed scenario."));
		}

		// Token: 0x06009560 RID: 38240 RVA: 0x003FFE80 File Offset: 0x003FE080
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			if (!SPKillSwitch.IsActivated(DeltaPage.AllowFramingKillswitch, "6/22/2017", "Allow pages to override framing behavior.") && this.ClientAllowsFraming)
			{
				this.Context.Items[SPRequestModule.AllowFramingFlag] = true;
			}
			if (this.IsClientRender && !string.IsNullOrEmpty(this.m_manifestName) && !string.IsNullOrEmpty(this.m_scenarioName))
			{
				ScriptLink.GetScriptLinks().Clear();
				SPHtmlTag sphtmlTag = SPUtility.GetSPHtmlTag(this.Page);
				if (sphtmlTag != null)
				{
					sphtmlTag.Controls.Clear();
					IEVersionMetaTag ieversionMetaTag = new IEVersionMetaTag();
					ieversionMetaTag.VersionName = "IE=edge";
					sphtmlTag.Controls.Add(ieversionMetaTag);
					sphtmlTag.Controls.Add(new ViewPortMetaTag());
					SPShortcutIcon spshortcutIcon = new SPShortcutIcon();
					if (SPKillSwitch.IsActivated(DeltaPage.addSlashToShortcutIconKillSwitch, "5/11/2017", "Add leading slash to shortcut icon path"))
					{
						spshortcutIcon.IconUrl = new Uri(SPUtility.ContextLayoutsFolder + "/images/favicon.ico?rev=43", UriKind.Relative);
					}
					else
					{
						spshortcutIcon.IconUrl = new Uri("/" + SPUtility.ContextLayoutsFolder + "/images/favicon.ico?rev=43", UriKind.Relative);
					}
					sphtmlTag.Controls.Add(spshortcutIcon);
					if (this.RenderScriptLink)
					{
						ScriptLink scriptLink = new ScriptLink();
						scriptLink.NoRenderAxdScripts = true;
						scriptLink.RenderJSLinkScript = this.HasJSLink;
						sphtmlTag.Controls.Add(scriptLink);
					}
					if (!SPKillSwitch.IsActivated(DeltaPage.changePageContextScriptOrder, "06/17/2016", "inject page context info json before module link scripts to minimize race condition"))
					{
						this.PageContextInfo.EmitNavigationInfo = true;
						sphtmlTag.Controls.Add(this.PageContextInfo);
					}
					if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.LiteModuleLink) && !SPKillSwitch.IsActivated(DeltaPage.s_LiteModuleLinkKillSwitch, "1/12/2018", "lite module link control") && this.m_manifestName == "SPList")
					{
						LiteModuleLink liteModuleLink = new LiteModuleLink();
						liteModuleLink.ManifestName = this.m_manifestName;
						liteModuleLink.ScenarioName = this.m_scenarioName;
						liteModuleLink.Page = this.Page;
						sphtmlTag.Controls.Add(liteModuleLink);
						this.PageCustomActionClientSideComponentIds = this.GetPageCustomActions();
					}
					else
					{
						ModuleLink moduleLink = new ModuleLink();
						moduleLink.ManifestName = this.m_manifestName;
						moduleLink.ScenarioName = this.m_scenarioName;
						moduleLink.Page = this.Page;
						sphtmlTag.Controls.Add(moduleLink);
						this.PageCustomActionClientSideComponentIds = this.GetPageCustomActions();
					}
					if (string.CompareOrdinal(this.m_manifestName.ToUpperInvariant(), "SPLIST") == 0 && string.CompareOrdinal(this.m_scenarioName.ToUpperInvariant(), "SPLIST") == 0)
					{
						this.ShouldDeferRenderListData = true;
					}
					this.IsClientRender = true;
					if (string.CompareOrdinal(this.m_manifestName, "SPList") == 0)
					{
						SPReliabilityMonitorBase.WriteUsageTag(19784918U, "SPList Rendered", null, default(Guid), null, null);
					}
					if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ListShowSharePointAppBanner) && this.IsCurrentListTemplateSharePointAppBannerEnabled)
					{
						HtmlControl htmlControl = null;
						if (MobileAppBanner.TryGenerateAppleAppBannerControl(HttpContext.Current.Request.Url, out htmlControl))
						{
							sphtmlTag.Controls.Add(htmlControl);
						}
						HtmlControl htmlControl2 = null;
						if (MobileAppBanner.TryGenerateAndroidAppBannerControl(HttpContext.Current.Request.Url, out htmlControl2))
						{
							sphtmlTag.Controls.Add(htmlControl2);
						}
					}
					base.OnInit(e);
					return;
				}
			}
			else if (HttpContext.Current.Items["NU_CheckMobileRedir"] != null && (SPMobileUtility.IsMobilePageRequest(HttpContext.Current, HttpContext.Current.Request.Browser) || (SPTouchAppHelper.IsClientSupportedByTouchApp(HttpContext.Current, SPContext.Current.Web) && !string.IsNullOrEmpty(SPTouchAppHelper.GetTouchAppUrl(SPContext.Current.Web, HttpContext.Current.Request)))))
			{
				ULS.SendTraceTag(18384027U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "DeltaPage.OnPreRender: Client rendering is not supported. Redirecting back to mobile.");
				HttpContext.Current.Items["NU_CheckMobileRedir"] = "0";
				SPRequestModule.HandleMobilePageRequest(HttpContext.Current);
			}
			if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ListShowSharePointAppBanner) && this.IsCurrentListTemplateSharePointAppBannerEnabled)
			{
				MobileAppBanner.InjectMobileAppBanner(this.Page);
			}
			if (SPUtility.IsCompatibilityLevel15Up && SPUtility.EnableAjaxBundling && DeltaPage.CanUseLayoutsBundle)
			{
				ScriptManager current = ScriptManager.GetCurrent(this.Page);
				if (current != null)
				{
					if (!current.Parent.Controls.IsReadOnly)
					{
						Assembly assembly = new ScriptResourceDefinition().GetType().Assembly;
						Assembly assembly2 = new HtmlString(string.Empty).GetType().Assembly;
						string[] array = new string[] { "MicrosoftAjax.js", "MicrosoftAjaxApplicationServices.js", "MicrosoftAjaxTimer.js", "MicrosoftAjaxWebForms.js" };
						string text = SPHttpUtility.UrlPathEncode(SPUtility.MakeBrowserCacheSafeLayoutsUrl("msajaxbundle.js", this.GetSideBySideToken(), false), true);
						text = SPUtility.TransformLayoutsUrlToCdnUrlIfAppropriate(text);
						this.AddScriptManagerProxy(current, array, assembly, text);
						string[] array2 = new string[] { "WebForms.js", "WebUIValidation.js", "MenuStandards.js", "Focus.js", "GridView.js", "DetailsView.js", "TreeView.js", "WebParts.js", "Menu.js" };
						string text2 = SPHttpUtility.UrlPathEncode(SPUtility.MakeBrowserCacheSafeLayoutsUrl("msformbundle.js", this.GetSideBySideToken(), false), true);
						text2 = SPUtility.TransformLayoutsUrlToCdnUrlIfAppropriate(text2);
						this.AddScriptManagerProxy(current, array2, assembly2, text2);
					}
					else
					{
						ULS.SendTraceTag(6115798U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "AjaxBundle: Page is read only.");
					}
				}
			}
			this.InjectIdleSessionActivityMonitorIfNeeded();
			base.OnInit(e);
		}

		// Token: 0x17002CE5 RID: 11493
		// (get) Token: 0x06009561 RID: 38241 RVA: 0x00400405 File Offset: 0x003FE605
		protected virtual bool ShouldLoadSPFramework
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17002CE6 RID: 11494
		// (get) Token: 0x06009562 RID: 38242 RVA: 0x00400408 File Offset: 0x003FE608
		internal virtual bool IsCurrentListTemplateSharePointAppBannerEnabled
		{
			get
			{
				bool flag = false;
				if (SPContext.Current != null)
				{
					SPList list = SPContext.Current.List;
					if (list != null && (list.BaseTemplate == SPListTemplateType.GenericList || list.BaseTemplate == SPListTemplateType.Contacts || list.BaseTemplate == SPListTemplateType.Events || list.BaseTemplate == SPListTemplateType.Tasks || list.BaseTemplate == SPListTemplateType.Announcements || list.BaseTemplate == SPListTemplateType.Links))
					{
						flag = true;
					}
				}
				return flag;
			}
		}

		// Token: 0x17002CE7 RID: 11495
		// (get) Token: 0x06009563 RID: 38243 RVA: 0x0040046C File Offset: 0x003FE66C
		private static string FixedDomainUrl
		{
			get
			{
				if (string.IsNullOrEmpty(DeltaPage.s_domainUrl))
				{
					string[] array = new string[] { "https://contentstorage.osi.office.net", "https://swx.cdn.skype.com", "https://res.delve.office.com", "https://static.sharepointonline.com", "https://widget.uservoice.com", "https://by2.uservoice.com" };
					if (!SPKillSwitch.IsActivated(SPList.IncludeSPFPageContextAndAssemblyUrl, "11/16/2017", "Include client-side pageContenxt and assembly url for inpace navigation to work for a page that has client-side extensions"))
					{
						List<string> list = new List<string>(array);
						if (DeltaPage.IsProd)
						{
							list.Add("https://spoprod-a.akamaihd.net");
							array = list.ToArray();
						}
						else
						{
							list.Add("https://spoprod-a.akamaihd.net");
							list.Add("https://spoppe-a.akamaihd.net");
							list.Add("https://webshell.suite.officeppe.com");
							list.Add("https://az742526.vo.msecnd.net");
							array = list.ToArray();
						}
					}
					DeltaPage.s_domainUrl = string.Join(" ", array);
				}
				return DeltaPage.s_domainUrl;
			}
		}

		// Token: 0x06009564 RID: 38244 RVA: 0x00400544 File Offset: 0x003FE744
		private static void EnsureEnvironmentInitialized()
		{
			if (!DeltaPage.s_environmentInitilized)
			{
				string text;
				string text2;
				int num;
				int num2;
				bool flag;
				if (SPUtility.TryGetGridInformation(SPFarm.Local, out text, out text2, out num, out num2, out flag))
				{
					DeltaPage.s_isProd = string.Equals(text, "DataCenter", StringComparison.OrdinalIgnoreCase) && string.Equals(text2, "Prod", StringComparison.OrdinalIgnoreCase);
				}
				DeltaPage.s_environmentInitilized = true;
			}
		}

		// Token: 0x17002CE8 RID: 11496
		// (get) Token: 0x06009565 RID: 38245 RVA: 0x00400596 File Offset: 0x003FE796
		private static bool IsProd
		{
			get
			{
				DeltaPage.EnsureEnvironmentInitialized();
				return DeltaPage.s_isProd;
			}
		}

		// Token: 0x06009566 RID: 38246 RVA: 0x004005A2 File Offset: 0x003FE7A2
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreInit(EventArgs e)
		{
			base.OnPreInit(e);
			base.EnableViewStateMac = true;
		}

		// Token: 0x06009567 RID: 38247 RVA: 0x004005B2 File Offset: 0x003FE7B2
		protected virtual bool ShouldClientRender(out string manifestName, out string scenarioName)
		{
			manifestName = null;
			scenarioName = null;
			return false;
		}

		// Token: 0x06009568 RID: 38248 RVA: 0x004005C4 File Offset: 0x003FE7C4
		protected virtual void RenderDeferredContent(HtmlTextWriter writer)
		{
			if (this._deferredRenderControls != null && this._deferredRenderControls.Count > 0)
			{
				try
				{
					using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("WebPartPageFlush", TaggingUtilities.ReserveTag(21878612U), TaggingUtilities.ReserveTag(21878613U), TaggingUtilities.ReserveTag(21878614U), SPLogType.Engagement, null))
					{
						using (new SPMonitoredScope("DeferredControlRenderMonitoredScope", TraceSeverity.High, new ISPScopedPerformanceMonitor[0]))
						{
							try
							{
								this.Page.Response.Flush();
								spreliabilityMonitor.Success(null);
							}
							catch (Exception ex)
							{
								ULS.SendTraceTag(21878615U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "Web part page flush encountered exception: {0}.", new object[] { ex.ToString() });
								spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(21878616U), ex, null);
							}
						}
					}
					foreach (IDeferredRender deferredRender in this._deferredRenderControls.OrderBy<IDeferredRender, DeferredRenderPriority>((IDeferredRender c) => c.Priority))
					{
						deferredRender.PostRender(writer);
						this.Page.Response.Flush();
					}
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(21878617U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "RenderDeferredContent encountered exception: {0}.", new object[] { ex2.ToString() });
				}
			}
		}

		// Token: 0x06009569 RID: 38249 RVA: 0x004007B0 File Offset: 0x003FE9B0
		public virtual void RegisterDeferredRenderControl(IDeferredRender control)
		{
			this._deferredRenderControls = this._deferredRenderControls ?? new List<IDeferredRender>();
			this._deferredRenderControls.Add(control);
		}

		// Token: 0x17002CE9 RID: 11497
		// (get) Token: 0x0600956A RID: 38250 RVA: 0x004007D4 File Offset: 0x003FE9D4
		// (set) Token: 0x0600956B RID: 38251 RVA: 0x00400821 File Offset: 0x003FEA21
		internal bool IsClientRender
		{
			get
			{
				if (this.m_isClientRender == null)
				{
					this.m_isClientRender = new bool?(this.CanClientRender && this.ShouldClientRender(out this.m_manifestName, out this.m_scenarioName));
				}
				return this.m_isClientRender.Value;
			}
			set
			{
				this.m_isClientRender = new bool?(value);
			}
		}

		// Token: 0x17002CEA RID: 11498
		// (get) Token: 0x0600956C RID: 38252 RVA: 0x0040082F File Offset: 0x003FEA2F
		protected virtual bool HasJSLink
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17002CEB RID: 11499
		// (get) Token: 0x0600956D RID: 38253 RVA: 0x00400832 File Offset: 0x003FEA32
		protected virtual bool RenderScriptLink
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17002CEC RID: 11500
		// (get) Token: 0x0600956E RID: 38254 RVA: 0x00400835 File Offset: 0x003FEA35
		private bool CanClientRender
		{
			get
			{
				if (this.m_canClientRender == null)
				{
					this.m_canClientRender = new bool?(this._CanClientRender);
				}
				return this.m_canClientRender.Value;
			}
		}

		// Token: 0x17002CED RID: 11501
		// (get) Token: 0x0600956F RID: 38255 RVA: 0x00400860 File Offset: 0x003FEA60
		private bool _CanClientRender
		{
			get
			{
				if (SPContext.Current == null || SPContext.Current.IsDesignTime || SPContext.Current.Web == null)
				{
					return false;
				}
				HttpContext httpContext = HttpContext.Current;
				return httpContext != null && httpContext.Request != null && !base.IsPostBack && this.Page != null && (string.IsNullOrEmpty(httpContext.Request.UserAgent) || !httpContext.Request.UserAgent.StartsWith("ACTIVEMONITORING", StringComparison.OrdinalIgnoreCase)) && SPUtility.IsCompatibilityLevel15Up;
			}
		}

		// Token: 0x17002CEE RID: 11502
		// (get) Token: 0x06009570 RID: 38256 RVA: 0x004008E9 File Offset: 0x003FEAE9
		protected virtual bool IsClientRenderBasedContent
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17002CEF RID: 11503
		// (get) Token: 0x06009571 RID: 38257 RVA: 0x004008EC File Offset: 0x003FEAEC
		internal SPPageContextInfo PageContextInfo
		{
			get
			{
				if (this._pageContextInfo == null)
				{
					this._pageContextInfo = new SPPageContextInfo();
				}
				return this._pageContextInfo;
			}
		}

		// Token: 0x06009572 RID: 38258 RVA: 0x00400908 File Offset: 0x003FEB08
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			if (!SPKillSwitch.IsActivated(DeltaPage.logLocaleSettingKillswitch, "07/20/2017", "logging MUI") && SPContext.Current != null && SPContext.Current.Web != null)
			{
				SPUserEngagement.WriteLog("MUISetting", new Dictionary<string, object>
				{
					{
						"uiCultureLCID",
						Thread.CurrentThread.CurrentUICulture.LCID
					},
					{
						"webCultureLCID",
						SPContext.Current.Web.Language
					}
				});
			}
			if (this.IsClientRender || this.IsClientRenderBasedContent)
			{
				base.OnPreRender(e);
				return;
			}
			if (DeltaPage.IsStartPage)
			{
				ScriptManager.RegisterStartupScript(this.Page, typeof(DeltaPage), "mpid", "var origMP = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(this.CurrentMPToken) + "';", true);
				string sideBySideToken = this.GetSideBySideToken();
				if (!string.IsNullOrEmpty(sideBySideToken))
				{
					ScriptManager.RegisterStartupScript(this.Page, typeof(DeltaPage), "SideBySideToken", "var sxsResourcesVersion = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(sideBySideToken) + "';", true);
				}
			}
			if (this.RenderDelta)
			{
				HttpContext.Current.Response.ContentType = "text/plain; charset=UTF-8";
				HttpContext.Current.Response.AddHeader("deltaBoundary", this.DeltaBoundary);
			}
			base.OnPreRender(e);
			bool flag = SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DisablePrefetch);
			if (this.RenderDelta)
			{
				Button button = new Button();
				button.ID = "CtlPostFullPageLoad";
				button.Width = default(Unit);
				button.Visible = false;
				this.Controls.Add(button);
				ScriptManager.RegisterStartupScript(this.Page, typeof(DeltaPage), "PostFullPageLoad", "function PostFullPageLoad(){" + this.Page.ClientScript.GetPostBackEventReference(button, "") + ";}", true);
				if (!flag)
				{
					ScriptManager.RegisterStartupScript(this.Page, typeof(DeltaPage), "prefetch", "_spPreFetch();", true);
				}
			}
			if (flag)
			{
				ScriptManager.RegisterStartupScript(this.Page, typeof(DeltaPage), "prefetch", "SP.SOD.set_prefetch(0);", true);
			}
		}

		// Token: 0x06009573 RID: 38259 RVA: 0x00400B3C File Offset: 0x003FED3C
		private static bool IsControlMdsCompliant(Control control, bool insideAjaxDelta)
		{
			if (!insideAjaxDelta || DeltaPage.IsControlOnWhitelist(control) || DeltaPage.IsControlTaggedMdsCompliant(control))
			{
				bool flag = control is AjaxDelta || control is SPWebPartManager;
				using (IEnumerator enumerator = control.Controls.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Current;
						Control control2 = (Control)obj;
						if (!DeltaPage.IsControlMdsCompliant(control2, flag || insideAjaxDelta))
						{
							return false;
						}
						PageRenderMode pageRenderMode = control2 as PageRenderMode;
						if (pageRenderMode != null && pageRenderMode.RenderModeType == PageRenderModeType.Standard)
						{
							ULS.SendTraceTag(1361027U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "MDSLog: MDSFailover: A PageRenderMode control is on the page which specifies RenderModeType='Standard', Current Request URL = ['{0}']", new object[] { SPAlternateUrl.ContextUri.ToString() });
							return false;
						}
					}
					return true;
				}
			}
			ULS.SendTraceTag(307850U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "MDSLog: MDSFailover: A control was discovered which does not comply with MDS: Control ID = ['{0}'], Control Type = ['{1}'], Current Request URL = ['{2}']", new object[]
			{
				(control != null) ? control.ID : "<empty>",
				(control != null) ? control.GetType().ToString() : "<null>",
				SPAlternateUrl.ContextUri.ToString()
			});
			return false;
		}

		// Token: 0x06009574 RID: 38260 RVA: 0x00400C7C File Offset: 0x003FEE7C
		private static bool IsControlOnWhitelist(Control control)
		{
			Type type = control.GetType();
			if (control is UserControl)
			{
				type = type.BaseType;
			}
			if (type.Assembly.Equals(Assembly.GetExecutingAssembly()))
			{
				return true;
			}
			foreach (string text in DeltaPage.MdsAssemblyWhitelist)
			{
				if (string.Equals(text, type.Assembly.FullName))
				{
					return true;
				}
			}
			return control is Page || control is MasterPage;
		}

		// Token: 0x06009575 RID: 38261 RVA: 0x00400CFC File Offset: 0x003FEEFC
		private static bool IsControlTaggedMdsCompliant(Control control)
		{
			bool flag = false;
			Type type = ((control is UserControl) ? control.GetType().BaseType : control.GetType());
			Assembly assembly = Assembly.GetAssembly(type);
			AssemblyName name = assembly.GetName();
			bool flag2 = DeltaPage.AllowInheritanceForComplianceAttribute(control);
			bool flag3 = false;
			if (DeltaPage._assemblies.TryGetValue(name.FullName, out flag3))
			{
				if (flag3)
				{
					flag = true;
				}
				else
				{
					object[] customAttributes = control.GetType().GetCustomAttributes(typeof(MdsCompliantAttribute), flag2);
					if (customAttributes.Length > 0)
					{
						MdsCompliantAttribute mdsCompliantAttribute = customAttributes[0] as MdsCompliantAttribute;
						flag = mdsCompliantAttribute != null && mdsCompliantAttribute.IsCompliant;
					}
				}
			}
			else
			{
				object[] array = assembly.GetCustomAttributes(typeof(MdsCompliantAttribute), false);
				if (array.Length > 0)
				{
					MdsCompliantAttribute mdsCompliantAttribute2 = array[0] as MdsCompliantAttribute;
					flag = mdsCompliantAttribute2 != null && mdsCompliantAttribute2.IsCompliant;
				}
				DeltaPage._assemblies.TryAdd(name.FullName, flag);
				if (!flag)
				{
					array = control.GetType().GetCustomAttributes(typeof(MdsCompliantAttribute), flag2);
					if (array.Length > 0)
					{
						MdsCompliantAttribute mdsCompliantAttribute3 = array[0] as MdsCompliantAttribute;
						flag = mdsCompliantAttribute3 != null && mdsCompliantAttribute3.IsCompliant;
					}
				}
			}
			return flag;
		}

		// Token: 0x06009576 RID: 38262 RVA: 0x00400E25 File Offset: 0x003FF025
		private static bool AllowInheritanceForComplianceAttribute(Control control)
		{
			return control is UserControl;
		}

		// Token: 0x17002CF0 RID: 11504
		// (get) Token: 0x06009577 RID: 38263 RVA: 0x00400E30 File Offset: 0x003FF030
		internal string DeltaBoundary
		{
			get
			{
				if (this._deltaBoundary == null)
				{
					this._deltaBoundary = "-deltaboundary-" + SPMonitoredScope.Current.Id.ToString() + "-";
				}
				return this._deltaBoundary;
			}
		}

		// Token: 0x06009578 RID: 38264 RVA: 0x00400E78 File Offset: 0x003FF078
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		internal void RenderForRenderDelta(HtmlTextWriter writer)
		{
			this._directOutput = writer;
			ParserStringWriter parserStringWriter = new ParserStringWriter();
			parserStringWriter.ParseWrites = true;
			HtmlTextWriter htmlTextWriter = new HtmlTextWriter(parserStringWriter);
			ParserHtmlTextWriter parserHtmlTextWriter = new ParserHtmlTextWriter(htmlTextWriter);
			this.Output = htmlTextWriter.InnerWriter;
			if (null == HttpContext.Current.Request.UrlReferrer)
			{
				DeltaPage.EncodeString(writer, "fullPageLoadRequired", this.Page.ClientID, string.Empty);
			}
			else
			{
				string text = HttpContext.Current.Request.UrlReferrer.ToString();
				int num = text.IndexOf('#');
				if (-1 != num)
				{
					text = text.Substring(0, num);
				}
				string text2 = SPUrlUtility.CombineUrl(SPControl.GetContextWeb(this.Context).Url, SPUtility.ContextLayoutsFolder + "/start.aspx");
				DeltaPage.MasterPageMatchType matchType = DeltaPage.GetMatchType(this.CurrentMPToken, DeltaPage.OriginalMPToken);
				if (matchType == DeltaPage.MasterPageMatchType.WebMismatch)
				{
					SPWeb web = SPContext.Current.Web;
					bool flag = null != web;
					if (flag && SPUtility.IsCompatibilityLevel15Up)
					{
						DeltaPage.EncodeString(writer, "pageStartRedirect", string.Empty, SPHttpUtility.UrlPathEncode(text2, true, true, true));
					}
					else
					{
						DeltaPage.EncodeString(writer, "fullPageLoadRequired", this.Page.ClientID, string.Empty);
					}
				}
				else if (matchType == DeltaPage.MasterPageMatchType.FileMismatch)
				{
					DeltaPage.EncodeString(writer, "fileMismatch", this.Page.ClientID, this.CurrentMasterPage);
				}
				else if (matchType == DeltaPage.MasterPageMatchType.VersionMismatch)
				{
					DeltaPage.EncodeString(writer, "versionMismatch", this.Page.ClientID, this.CurrentMPToken);
				}
				else if (matchType == DeltaPage.MasterPageMatchType.Invalid)
				{
					DeltaPage.EncodeString(writer, "invalidMaster", this.Page.ClientID, this.CurrentMPToken);
				}
				else if (!this.IsMdsCompliant)
				{
					DeltaPage.EncodeString(writer, "fullPageLoadRequired", this.Page.ClientID, string.Empty);
				}
				else if (SPControl.IsAccessibilityMode(HttpContext.Current))
				{
					DeltaPage.EncodeString(writer, "fullPageLoadRequired", this.Page.ClientID, string.Empty);
					ULS.SendTraceTag(2111449U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "MDSLog: MDSFailover: Page is in accessibility mode.");
				}
				else if (matchType == DeltaPage.MasterPageMatchType.FullMatch || matchType == DeltaPage.MasterPageMatchType.ErrorPage)
				{
					if (!string.IsNullOrEmpty(this.RedirectLocation))
					{
						DeltaPage.EncodeString(writer, "pageRedirect", string.Empty, this.RedirectLocation);
					}
					else
					{
						StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
						this._deltaOutput = new HtmlTextWriter(stringWriter);
						this.RenderChildren(parserHtmlTextWriter);
						this.PostChildrenRender = true;
						foreach (Control control in this._specialControls)
						{
							control.RenderControl(this.DirectOutput);
							this.DirectOutput.Write(this.DeltaBoundary);
							DeltaPage.EncodeString(this.DeltaOutput, "dynamicScriptBlock", control.ID, this.CurrentID.ToString("D", CultureInfo.InvariantCulture));
						}
						this.RenderASPPrivateScripts(parserStringWriter.ToString());
						this.RenderDeltaPageOutput(this.DeltaOutput, parserStringWriter, parserHtmlTextWriter);
						writer.Write(stringWriter.ToString());
					}
				}
			}
			htmlTextWriter.Close();
			parserStringWriter.Close();
			if (!DeltaPage.IsStartPage && SPUtility.IsInitialContentForStartPage(HttpContext.Current, false))
			{
				base.Response.Cache.SetCacheability(HttpCacheability.Private);
				return;
			}
			base.Response.Cache.SetCacheability(HttpCacheability.NoCache);
		}

		// Token: 0x06009579 RID: 38265 RVA: 0x004011E4 File Offset: 0x003FF3E4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		internal void RenderToBase(HtmlTextWriter writer)
		{
			if (!this.SuppressDelta && SPContext.Current != null)
			{
				using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
				{
					try
					{
						SPWeb web = SPContext.Current.Web;
						bool flag = null != web;
						if ("POST" == HttpContext.Current.Request.HttpMethod && "1" == SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "__MINIMALDOWNLOAD", SPRequestParameterSource.Form))
						{
							SPPageContentManager.RegisterHiddenField(this.Page, "__MINIMALDOWNLOAD", "1");
						}
						if (flag && web.EnableMinimalDownload && SPUtility.IsCompatibilityLevel15Up)
						{
							SPPageContentManager.RegisterStartupScript(this.Page, typeof(DeltaPage), "MinimalDownload", "var g_MinimalDownload = true;");
							SPPageContentManager.RegisterStartupScript(this.Page, typeof(DeltaPage), "WebServerRelativeUrl", "var g_WebServerRelativeUrl = \"" + web.ServerRelativeUrl + "\";");
							ULS.SendTraceTag(307851U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "MDSLog: MDS is currently enabled.");
							DeltaPage.RenderExceptionList(this.Page);
						}
						else
						{
							ULS.SendTraceTag(307852U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "MDSLog: MDS is currently disabled.  web = [{0}], web.EnableMinimalDownload = [{1}], SPUtility.IsCompatibilityLevel15Up = [{2}]", new object[]
							{
								flag ? web.ServerRelativeUrl : "<null>",
								flag ? web.EnableMinimalDownload.ToString() : "<web null>",
								flag ? SPUtility.IsCompatibilityLevel15Up.ToString() : "<web null>"
							});
						}
					}
					catch (UnauthorizedAccessException)
					{
					}
				}
			}
			if (DeltaPage.IsStartPage)
			{
				this.RenderAjaxDeltaList();
			}
			base.Render(writer);
		}

		// Token: 0x0600957A RID: 38266 RVA: 0x004013C0 File Offset: 0x003FF5C0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter writer)
		{
			if (this.IsClientRender)
			{
				base.Render(writer);
				if (!SPKillSwitch.IsActivated(DeltaPage.writeHTMLBody, "06/19/2016", "write empty body element to modern page") && SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DeferredListData))
				{
					writer.RenderBeginTag(HtmlTextWriterTag.Body);
					writer.RenderEndTag();
				}
				this.EmitServerRequestDuration(writer);
				return;
			}
			if (!string.IsNullOrEmpty(this.GetSideBySideToken()))
			{
				SPPageContentManager.RegisterHiddenField(this.Page, "SideBySideToken", this.GetSideBySideToken());
			}
			if (this.RenderDelta)
			{
				this.RenderForRenderDelta(writer);
			}
			else
			{
				this.RenderToBase(writer);
			}
			this.EmitServerRequestDuration(writer);
		}

		// Token: 0x0600957B RID: 38267 RVA: 0x00401464 File Offset: 0x003FF664
		internal static void RenderExceptionList(Page page)
		{
			string text = "var _spFullDownloadList = ['closeconnection', 'download', 'signout', 'xlviewer', 'wordviewer', 'wordeditor', 'powerpoint', 'powerpointframe', 'onenote', 'visiowebaccess', 'storefront', 'wopiembedframe', 'wopihiddenframe', 'doc', 'wopiframe', 'appredirect', 'wfstart', 'developertools'];\n";
			SPPageContentManager.RegisterStartupScript(page, typeof(DeltaPage), "ExceptionList", text);
		}

		// Token: 0x0600957C RID: 38268 RVA: 0x00401490 File Offset: 0x003FF690
		internal void RenderAjaxDeltaList()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("var g_AjaxDeltaList = [");
			bool flag = true;
			foreach (AjaxDelta ajaxDelta in this._ajaxDeltaControls)
			{
				if (flag)
				{
					flag = false;
				}
				else
				{
					stringBuilder.Append(",");
				}
				stringBuilder.Append("{id:'");
				stringBuilder.Append(ajaxDelta.ClientID);
				stringBuilder.Append("', container:");
				stringBuilder.Append(ajaxDelta.Container.ToString().ToLower());
				stringBuilder.Append("}");
			}
			stringBuilder.Append("];\n");
			SPPageContentManager.RegisterStartupScript(this.Page, typeof(DeltaPage), "AjaxDeltaList", stringBuilder.ToString());
		}

		// Token: 0x0600957D RID: 38269 RVA: 0x00401578 File Offset: 0x003FF778
		private void EmitServerRequestDuration(HtmlTextWriter writer)
		{
			if (!this.RenderDelta && !base.IsPostBack && this.Context.Response != null && this.Context.Response.ContentType.StartsWith("text/html") && (string.IsNullOrEmpty(this.Context.Response.Headers["Content-Disposition"]) || !this.Context.Response.Headers["Content-Disposition"].StartsWith("attachment;")) && SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.RUMOneServerLatency))
			{
				long num;
				long num2;
				SPUtility.GetRequestLatency(out num, out num2);
				this.WriteTelemetryScriptMarkup(writer, new KeyValuePair<string, long>[]
				{
					new KeyValuePair<string, long>("duration", num),
					new KeyValuePair<string, long>("iisLatency", num2)
				});
			}
		}

		// Token: 0x0600957E RID: 38270 RVA: 0x00401670 File Offset: 0x003FF870
		private void WriteTelemetryScriptMarkup(HtmlTextWriter writer, params KeyValuePair<string, long>[] telemetries)
		{
			if (writer != null && telemetries.Length > 0)
			{
				writer.AddAttribute("type", "text/javascript");
				if (!SPKillSwitch.IsActivated(CSPHelpers.SPFXCSPKillSwitch, "2018/04/02", "SPFX CSP"))
				{
					CSPHelpers.AddCSPNonceAttribute(writer);
				}
				else
				{
					string text = SPThreadContext.Items[DeltaPage.s_CSPKey] as string;
					if (!string.IsNullOrEmpty(text))
					{
						writer.AddAttribute("nonce", text);
					}
				}
				writer.RenderBeginTag(HtmlTextWriterTag.Script);
				foreach (KeyValuePair<string, long> keyValuePair in telemetries)
				{
					writer.Write(string.Format(CultureInfo.InvariantCulture, "var g_{0} = {1};\n", new object[]
					{
						keyValuePair.Key,
						keyValuePair.Value.ToString(CultureInfo.InvariantCulture)
					}));
				}
				writer.Write("var g_requireJSDone = new Date().getTime();");
				writer.RenderEndTag();
			}
		}

		// Token: 0x0600957F RID: 38271 RVA: 0x0040175C File Offset: 0x003FF95C
		private static string GetRedirectLocation(string redirectUrl)
		{
			string text = string.Empty;
			int indexOfQueryOrHashDelimiter = DeltaPage.GetIndexOfQueryOrHashDelimiter(redirectUrl);
			string text2 = redirectUrl.Substring(0, indexOfQueryOrHashDelimiter);
			if (Uri.IsWellFormedUriString(text2, UriKind.Absolute))
			{
				text = redirectUrl;
			}
			else if (redirectUrl.StartsWith("http:", StringComparison.OrdinalIgnoreCase) || redirectUrl.StartsWith("https:", StringComparison.OrdinalIgnoreCase))
			{
				text = redirectUrl;
			}
			else if (redirectUrl.Length > 0 && redirectUrl[0] == '/')
			{
				text = redirectUrl;
			}
			else
			{
				text = SPUrlUtility.CombineUrl(SPUtility.GetUrlDirectory(SPUtility.GetPageUrlPath(HttpContext.Current)), redirectUrl);
			}
			return text;
		}

		// Token: 0x06009580 RID: 38272 RVA: 0x004017DC File Offset: 0x003FF9DC
		private static int GetIndexOfQueryOrHashDelimiter(string url)
		{
			int num = url.IndexOf("?", StringComparison.Ordinal);
			if (-1 == num)
			{
				num = url.Length;
			}
			int num2 = url.IndexOf("#", StringComparison.Ordinal);
			if (-1 == num2)
			{
				num2 = url.Length;
			}
			return Math.Min(num, num2);
		}

		// Token: 0x06009581 RID: 38273 RVA: 0x00401820 File Offset: 0x003FFA20
		internal void Redirect(HttpContext context, string redirectUrl, bool fEndResponse)
		{
			context.Response.Clear();
			context.Response.AddHeader("deltaBoundary", this.DeltaBoundary);
			string redirectLocation = DeltaPage.GetRedirectLocation(redirectUrl);
			StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
			DeltaPage.EncodeString(stringWriter, "pageRedirect", string.Empty, redirectLocation);
			context.Response.Write(stringWriter.ToString());
			stringWriter.Close();
			if (fEndResponse)
			{
				context.Response.Flush();
				try
				{
					context.Response.End();
				}
				catch (ThreadAbortException)
				{
				}
			}
		}

		// Token: 0x06009582 RID: 38274 RVA: 0x004018B8 File Offset: 0x003FFAB8
		internal static bool AttemptMDSRedirect(HttpContext context, string redirectUrl, bool fEndResponse)
		{
			string text = DeltaPage.ConvertToMDSUrl(redirectUrl);
			if (!string.IsNullOrEmpty(text))
			{
				context.Response.Clear();
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("<script type='text/javascript'>");
				stringBuilder.Append("window.location.href = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(text) + "';");
				stringBuilder.Append("</script>");
				context.Response.Write(stringBuilder);
				if (fEndResponse)
				{
					context.Response.Flush();
					try
					{
						context.Response.End();
					}
					catch (ThreadAbortException)
					{
					}
				}
				return true;
			}
			return false;
		}

		// Token: 0x06009583 RID: 38275 RVA: 0x00401958 File Offset: 0x003FFB58
		internal void RenderASPPrivateScripts(string pageText)
		{
			int num = -1;
			int num2 = 0;
			int num3;
			do
			{
				num3 = pageText.IndexOf("<script type=\"text/javascript\">", num2, StringComparison.OrdinalIgnoreCase);
				if (-1 != num3)
				{
					num = pageText.IndexOf("</script>", num3, StringComparison.OrdinalIgnoreCase);
					if (-1 != num)
					{
						StringBuilder stringBuilder = new StringBuilder(pageText, num3 + "<script type=\"text/javascript\">".Length, num - (num3 + "<script type=\"text/javascript\">".Length), 0);
						string text = stringBuilder.ToString();
						if (text.Contains("Sys.WebForms.PageRequestManager._initialize"))
						{
							this.EncodeDynamicToken("scriptBlock", "ScriptContentNoTags", stringBuilder.Replace("//<![CDATA[", "           ").Replace("//]]>", "     ").ToString());
						}
						else if (text.Contains("Sys.Application.setServerId"))
						{
							this.EncodeDynamicToken("scriptBlock", "ScriptContentNoTags", stringBuilder.Replace("//<![CDATA[", "           ").Replace("//]]>", "     ").ToString());
						}
						num2 = num + "</script>".Length;
					}
				}
			}
			while (-1 != num3 && -1 != num);
			Type type = this.Page.ClientScript.GetType();
			ArrayList arrayList = (ArrayList)type.InvokeMember("_clientStartupScripts", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.GetField, null, this.Page.ClientScript, null);
			if (arrayList != null)
			{
				foreach (object obj in arrayList)
				{
					Type type2 = obj.GetType();
					PropertyInfo property = type2.GetProperty("Item2");
					string text2 = (string)property.GetValue(obj, null);
					PropertyInfo property2 = type2.GetProperty("Item3");
					bool flag = (bool)property2.GetValue(obj, null);
					if (text2.Contains("WebForm_InitCallback(") || text2.Contains("WebForm_AutoFocus("))
					{
						if (flag)
						{
							this.EncodeDynamicToken("scriptStartupBlock", "ScriptContentNoTags", text2);
						}
						else
						{
							this.WriteScriptWithTags("scriptStartupBlock", text2);
						}
					}
				}
			}
			arrayList = (ArrayList)type.InvokeMember("_clientScriptBlocks", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.GetField, null, this.Page.ClientScript, null);
			if (arrayList != null)
			{
				foreach (object obj2 in arrayList)
				{
					Type type3 = obj2.GetType();
					PropertyInfo property3 = type3.GetProperty("Item2");
					string text3 = (string)property3.GetValue(obj2, null);
					PropertyInfo property4 = type3.GetProperty("Item3");
					if (!(bool)property4.GetValue(obj2, null))
					{
						num3 = text3.IndexOf("<script src=\"", StringComparison.OrdinalIgnoreCase);
						if (-1 != num3)
						{
							num = text3.IndexOf("\"", num3 + "<script src=\"".Length, StringComparison.OrdinalIgnoreCase);
							if (-1 != num)
							{
								DeltaPage.EncodeString(this.DeltaOutput, "scriptBlock", "ScriptPath", text3.Substring(num3 + "<script src=\"".Length, num - (num3 + "<script src=\"".Length)));
							}
						}
					}
				}
			}
		}

		// Token: 0x06009584 RID: 38276 RVA: 0x00401C90 File Offset: 0x003FFE90
		internal void RenderPageTitle(HtmlTextWriter writer)
		{
			if (!string.IsNullOrEmpty(this._contentTitle))
			{
				DeltaPage.EncodeString(writer, "pageTitle", string.Empty, this._contentTitle.Replace("\r", "").Replace("\n", ""));
				return;
			}
			if (this.Page.Header != null)
			{
				string title = this.Page.Title;
				if (!string.IsNullOrEmpty(title))
				{
					DeltaPage.EncodeString(writer, "pageTitle", string.Empty, title.Replace("\r", "").Replace("\n", ""));
				}
			}
		}

		// Token: 0x06009585 RID: 38277 RVA: 0x00401D30 File Offset: 0x003FFF30
		internal void RenderDeltaPageOutput(HtmlTextWriter writer, ParserStringWriter stringWriter, ParserHtmlTextWriter parserHtmlTextWriter)
		{
			ScriptManager current = ScriptManager.GetCurrent(this.Page);
			if (parserHtmlTextWriter.FormAction != null)
			{
				string text = SPHttpUtility.UrlPathEncode(parserHtmlTextWriter.FormAction, true, true);
				DeltaPage.EncodeString(writer, "formAction", base.Form.ClientID, text);
			}
			if (parserHtmlTextWriter.FormEnctype != null)
			{
				DeltaPage.EncodeString(writer, "formEnctype", base.Form.ClientID, parserHtmlTextWriter.FormEnctype);
			}
			string styleSheet = parserHtmlTextWriter.StyleSheet;
			if (!string.IsNullOrEmpty(styleSheet))
			{
				this.RegisterStyleBlock(styleSheet, this.ClientID);
			}
			this.RenderRegisteredStyleBlocks();
			this.RenderPageTitle(writer);
			string pageUrlPath = SPUtility.GetPageUrlPath(HttpContext.Current);
			DeltaPage.EncodeString(writer, "basePath", this.Page.ClientID, pageUrlPath);
			foreach (KeyValuePair<string, string> keyValuePair in stringWriter.HiddenFields)
			{
				DeltaPage.EncodeString(writer, "hiddenField", keyValuePair.Key, keyValuePair.Value);
			}
			ScriptLink.RenderScriptBlockDeltaPage(this, writer, false);
			if (current != null)
			{
				this.RenderScriptRegistrations(writer, current);
			}
			if (this._cssLink != null)
			{
				IEnumerator<CssRegistrationRecord> cssRefEnumerator = this._cssLink.GetCssRefEnumerator();
				bool flag;
				do
				{
					flag = cssRefEnumerator.MoveNext();
					CssRegistrationRecord cssRegistrationRecord = cssRefEnumerator.Current;
					if (cssRegistrationRecord != null && this.IsControlRegistrationActive(cssRegistrationRecord.Control, true) && !string.IsNullOrEmpty(cssRegistrationRecord.ThemedCssReference) && !cssRegistrationRecord.bDelayLoad)
					{
						Dictionary<string, string> dictionary = new Dictionary<string, string>();
						string themedCssReference = cssRegistrationRecord.ThemedCssReference;
						dictionary["href"] = themedCssReference;
						if (themedCssReference != cssRegistrationRecord.ThemedCssReference)
						{
							dictionary["data-original-href"] = themedCssReference;
						}
						string text2 = Serializer.Shared.SerializeToJson(dictionary);
						DeltaPage.EncodeString(writer, "cssLink", cssRegistrationRecord.Id, text2);
					}
				}
				while (flag);
			}
		}

		// Token: 0x06009586 RID: 38278 RVA: 0x00401F10 File Offset: 0x00400110
		private void InjectIdleSessionActivityMonitorIfNeeded()
		{
		}

		// Token: 0x06009587 RID: 38279 RVA: 0x00401F14 File Offset: 0x00400114
		internal void RegisterStyleBlock(string styleBlock, string id)
		{
			if (this._deltaPageStyleBlockCollection == null)
			{
				this._deltaPageStyleBlockCollection = new List<DeltaPage.RegisteredStyleBlock>();
			}
			DeltaPage.RegisteredStyleBlock registeredStyleBlock = new DeltaPage.RegisteredStyleBlock(id, styleBlock);
			this._deltaPageStyleBlockCollection.Add(registeredStyleBlock);
		}

		// Token: 0x06009588 RID: 38280 RVA: 0x00401F48 File Offset: 0x00400148
		internal void RenderRegisteredStyleBlocks()
		{
			if (this._deltaPageStyleBlockCollection != null && this._deltaPageStyleBlockCollection.Count > 0)
			{
				foreach (DeltaPage.RegisteredStyleBlock registeredStyleBlock in this._deltaPageStyleBlockCollection)
				{
					this.EncodeDynamicToken("styleBlock", registeredStyleBlock.id, registeredStyleBlock.content);
				}
			}
		}

		// Token: 0x06009589 RID: 38281 RVA: 0x00401FC4 File Offset: 0x004001C4
		internal void RegisterHeadScriptBlock(Control control, Type type, string key, string script)
		{
			if (this._deltaPageHeadScriptCollection == null)
			{
				this._deltaPageHeadScriptCollection = new List<RegisteredHeadScript>();
			}
			RegisteredHeadScript registeredHeadScript = new RegisteredHeadScript(control, type, key, script);
			this._deltaPageHeadScriptCollection.Add(registeredHeadScript);
		}

		// Token: 0x0600958A RID: 38282 RVA: 0x00401FFC File Offset: 0x004001FC
		private void RenderScriptRegistrations(HtmlTextWriter writer, ScriptManager scriptManager)
		{
			if (this._deltaPageHeadScriptCollection != null && this._deltaPageHeadScriptCollection.Count > 0)
			{
				this.RenderActiveScriptBlocks<RegisteredHeadScript>(writer, "scriptBlock", this._deltaPageHeadScriptCollection.AsReadOnly());
			}
			this.RenderActiveScriptBlocks<RegisteredScript>(writer, "scriptBlock", scriptManager.GetRegisteredClientScriptBlocks());
			this.RenderActiveScriptBlocks<RegisteredScript>(writer, "scriptStartupBlock", scriptManager.GetRegisteredStartupScripts());
			foreach (RegisteredScript registeredScript in scriptManager.GetRegisteredOnSubmitStatements())
			{
				if (this.IsControlRegistrationActive(registeredScript.Control, true))
				{
					this.EncodeDynamicToken("onSubmit", null, registeredScript.Script);
				}
			}
			foreach (RegisteredExpandoAttribute registeredExpandoAttribute in scriptManager.GetRegisteredExpandoAttributes())
			{
				if (this.IsControlRegistrationActive(registeredExpandoAttribute.Control, true))
				{
					string text;
					if (registeredExpandoAttribute.Encode)
					{
						text = "\"" + HttpUtility.JavaScriptStringEncode(registeredExpandoAttribute.Value) + "\"";
					}
					else if (registeredExpandoAttribute.Value != null)
					{
						text = "\"" + registeredExpandoAttribute.Value + "\"";
					}
					else
					{
						text = "null";
					}
					string text2 = string.Concat(new string[] { "document.getElementById('", registeredExpandoAttribute.ControlId, "')['", registeredExpandoAttribute.Name, "']" });
					this.EncodeDynamicToken("expando", text2, text);
				}
			}
			foreach (RegisteredArrayDeclaration registeredArrayDeclaration in scriptManager.GetRegisteredArrayDeclarations())
			{
				if (this.IsControlRegistrationActive(registeredArrayDeclaration.Control, true))
				{
					this.EncodeDynamicToken("arrayDeclaration", registeredArrayDeclaration.Name, registeredArrayDeclaration.Value);
				}
			}
		}

		// Token: 0x0600958B RID: 38283 RVA: 0x00402208 File Offset: 0x00400408
		protected virtual string GetSideBySideToken()
		{
			return SPUtility.SideBySideToken;
		}

		// Token: 0x0600958C RID: 38284 RVA: 0x0040221C File Offset: 0x0040041C
		private Guid[] GetPageCustomActions()
		{
			SPWeb spweb = ((SPContext.Current == null) ? null : SPContext.Current.Web);
			if (spweb == null)
			{
				ULS.SendTraceTag(24262363U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "GetPageCustomActions(): contextWeb is null");
				return null;
			}
			SPList list = SPContext.Current.List;
			return DeltaPage.GetPageCustomActions(spweb, list);
		}

		// Token: 0x0600958D RID: 38285 RVA: 0x0040226C File Offset: 0x0040046C
		internal static Guid[] GetPageCustomActions(SPWeb web, SPList list)
		{
			if (SPKillSwitch.IsActivated(SPClientSideFrameworkFlights.ClientSideExtensionTenantCheckKillSwitch, "05/17/2017", "Enable client side extensions via dev tenant") || ((SPContext.Current == null || !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.CustomActionsInModernPage)) && !SPClientSideFrameworkFlights.IsTenantDevSite()))
			{
				return null;
			}
			Guid[] array;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("GetPageCustomActions", TaggingUtilities.ReserveTag(22616074U), TaggingUtilities.ReserveTag(22616075U), TaggingUtilities.ReserveTag(22616076U), SPLogType.Engagement, null))
			{
				using (new SPMonitoredScope("DeltaPage.GetPageCustomActions", TraceSeverity.High, new ISPScopedPerformanceMonitor[]
				{
					new SPExecutionTimeCounter(),
					new SPSqlQueryCounter()
				}))
				{
					try
					{
						SPElementProvider availableProvider = SPElementProvider.GetAvailableProvider();
						if (availableProvider != null)
						{
							List<SPCustomActionElement> list2 = availableProvider.QueryForCustomActions(web, list, null, "ClientSideExtension.ApplicationCustomizer", null);
							if (list2 != null && list2.Count > 0)
							{
								HashSet<Guid> hashSet = new HashSet<Guid>();
								foreach (SPCustomActionElement spcustomActionElement in list2)
								{
									Guid clientSideComponentId = spcustomActionElement.ClientSideComponentId;
									if (clientSideComponentId != Guid.Empty)
									{
										hashSet.Add(clientSideComponentId);
									}
								}
								spreliabilityMonitor.Success(null);
								return hashSet.ToArray<Guid>();
							}
						}
						spreliabilityMonitor.Success(null);
						array = null;
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(22616078U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "GetPageCustomActions encountered exception: {0}.", new object[] { ex });
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22616079U), ex, null);
						array = null;
					}
				}
			}
			return array;
		}

		// Token: 0x040052EA RID: 21226
		internal const string LinkClickHandler = "return STSNavigate(this.href);";

		// Token: 0x040052EB RID: 21227
		internal const string MinimalDownloadField = "__MINIMALDOWNLOAD";

		// Token: 0x040052EC RID: 21228
		internal const string AjaxLoadMaster = "OrigMaster";

		// Token: 0x040052ED RID: 21229
		internal const string IsDlg = "IsDlg";

		// Token: 0x040052EE RID: 21230
		private const char LengthEncodeDelimiter = '|';

		// Token: 0x040052EF RID: 21231
		private const char PageModePropertiesDelimiter = ':';

		// Token: 0x040052F0 RID: 21232
		private const char MasterPageUrlDelimiter = '|';

		// Token: 0x040052F1 RID: 21233
		private const string BasePathToken = "basePath";

		// Token: 0x040052F2 RID: 21234
		private const string StyleBlockToken = "styleBlock";

		// Token: 0x040052F3 RID: 21235
		internal const string ScriptBlockToken = "scriptBlock";

		// Token: 0x040052F4 RID: 21236
		internal const string ScriptPathToken = "ScriptPath";

		// Token: 0x040052F5 RID: 21237
		internal const string ScriptContentNoTagsToken = "ScriptContentNoTags";

		// Token: 0x040052F6 RID: 21238
		internal const string DynamicScriptContent = "dynamicScriptBlock";

		// Token: 0x040052F7 RID: 21239
		internal const string ScriptStartupBlockToken = "scriptStartupBlock";

		// Token: 0x040052F8 RID: 21240
		private const string OnSubmitToken = "onSubmit";

		// Token: 0x040052F9 RID: 21241
		private const string HiddenFieldToken = "hiddenField";

		// Token: 0x040052FA RID: 21242
		private const string CssLinkToken = "cssLink";

		// Token: 0x040052FB RID: 21243
		internal const string ControlDeltaToken = "controlDelta";

		// Token: 0x040052FC RID: 21244
		private const string PageTitleToken = "pageTitle";

		// Token: 0x040052FD RID: 21245
		private const string ArrayDeclarationToken = "arrayDeclaration";

		// Token: 0x040052FE RID: 21246
		private const string PageRedirectToken = "pageRedirect";

		// Token: 0x040052FF RID: 21247
		private const string PageStartRedirectToken = "pageStartRedirect";

		// Token: 0x04005300 RID: 21248
		private const string FullPageLoadRequired = "fullPageLoadRequired";

		// Token: 0x04005301 RID: 21249
		private const string FileMismatch = "fileMismatch";

		// Token: 0x04005302 RID: 21250
		private const string VersionMismatch = "versionMismatch";

		// Token: 0x04005303 RID: 21251
		private const string InvalidMaster = "invalidMaster";

		// Token: 0x04005304 RID: 21252
		internal const string ExpandoToken = "expando";

		// Token: 0x04005305 RID: 21253
		internal const string c_loadSPFrameworkQueryParameter = "loadSpfx";

		// Token: 0x04005306 RID: 21254
		private const string startPath = "start.aspx";

		// Token: 0x04005307 RID: 21255
		private const string MDSLoginAllowedQuery = "MDSLoginAllowed";

		// Token: 0x04005308 RID: 21256
		internal const string MDSHashSaverQuery = "MDSLoginAllowedUrl";

		// Token: 0x04005309 RID: 21257
		private static ConcurrentDictionary<string, bool> _assemblies = new ConcurrentDictionary<string, bool>();

		// Token: 0x0400530A RID: 21258
		private TextWriter _output;

		// Token: 0x0400530B RID: 21259
		private HtmlTextWriter _deltaOutput;

		// Token: 0x0400530C RID: 21260
		private HtmlTextWriter _directOutput;

		// Token: 0x0400530D RID: 21261
		private string _contentTitle;

		// Token: 0x0400530E RID: 21262
		private SPPageContextInfo _pageContextInfo;

		// Token: 0x0400530F RID: 21263
		private IList<IDeferredRender> _deferredRenderControls;

		// Token: 0x04005310 RID: 21264
		private static Regex ScriptTagRegex = new Regex("<script(\\s+(?<attrname>\\w[-\\w:]*)(\\s*=\\s*\"(?<attrval>[^\"]*)\"|\\s*=\\s*'(?<attrval>[^']*)'))*\\s*(?<empty>/)?>", RegexOptions.IgnoreCase | RegexOptions.Multiline | RegexOptions.Compiled | RegexOptions.Singleline);

		// Token: 0x04005311 RID: 21265
		private Collection<Control> _specialControls;

		// Token: 0x04005312 RID: 21266
		private Collection<AjaxDelta> _ajaxDeltaControls;

		// Token: 0x04005313 RID: 21267
		private bool _postChildrenRender;

		// Token: 0x04005314 RID: 21268
		private string _mainContentID = "PlaceHolderMain";

		// Token: 0x04005315 RID: 21269
		private bool suppressDelta;

		// Token: 0x04005316 RID: 21270
		private string _redirectLocation;

		// Token: 0x04005317 RID: 21271
		private int _currentId;

		// Token: 0x04005318 RID: 21272
		private CssLink _cssLink;

		// Token: 0x04005319 RID: 21273
		private bool? isMdsCompliant;

		// Token: 0x0400531A RID: 21274
		private static readonly Guid s_ClassicToModernOnePageNavigation = new Guid("79D8320F-D4AA-45D1-A83F-9B7AF522EE5C");

		// Token: 0x0400531B RID: 21275
		private string currentMPToken;

		// Token: 0x0400531C RID: 21276
		private static bool? canUseLayoutsBundle;

		// Token: 0x0400531D RID: 21277
		private static readonly Guid AllowFramingKillswitch = new Guid("1B838A3C-3992-4358-943C-D94DAAFA8174");

		// Token: 0x0400531E RID: 21278
		private static readonly Guid PickerFramingKillswitch = new Guid("8EE4766B-2B15-4719-853A-B9F61FFFDDBE");

		// Token: 0x0400531F RID: 21279
		private static readonly Guid ShareFramingKillswitch = new Guid("FFEDB455-1278-4FB7-A124-01F6F13E618A");

		// Token: 0x04005320 RID: 21280
		private static readonly Guid EmbedFramingKillswitch = new Guid("17B160EB-BDC2-4AA5-B738-7F22AE7FD4F5");

		// Token: 0x04005321 RID: 21281
		private static readonly Guid logLocaleSettingKillswitch = new Guid("1F56EBE3-415E-4050-8CB3-B5974FDC090D");

		// Token: 0x04005322 RID: 21282
		private static readonly Guid changePageContextScriptOrder = new Guid("BC6CCB26-9C4B-4C14-8BBC-BCB2F2BBE22F");

		// Token: 0x04005323 RID: 21283
		private static readonly Guid SupportCSPKillSwitch = new Guid("6AF3ACEF-C53A-4493-ADE6-71EF5947BC8B");

		// Token: 0x04005324 RID: 21284
		private static readonly Guid externalServiceCSPKillSwitch = new Guid("55995199-B38C-42DD-B0C0-8FAEC920397C");

		// Token: 0x04005325 RID: 21285
		private static readonly Guid SupportXSSHeaderKillSwitch = new Guid("CE35B9A0-6493-4673-A050-175E13C0FA45");

		// Token: 0x04005326 RID: 21286
		private static readonly Guid addSlashToShortcutIconKillSwitch = new Guid("8358ED38-3464-4A46-857F-C3B558E0EEF8");

		// Token: 0x04005327 RID: 21287
		private static readonly Guid activityMonitorMinifiedScriptKillSwitch = new Guid("a038b8ae-7408-4caf-9fb2-1c32df1ee4a1");

		// Token: 0x04005328 RID: 21288
		private static readonly Guid s_LiteModuleLinkKillSwitch = new Guid("B152B199-1DD5-486B-BCCD-A2935A5DE41D");

		// Token: 0x04005329 RID: 21289
		private static string s_domainUrl;

		// Token: 0x0400532A RID: 21290
		internal static string s_CSPKey = "CSPKey";

		// Token: 0x0400532B RID: 21291
		private static bool s_environmentInitilized;

		// Token: 0x0400532C RID: 21292
		private static bool s_isProd;

		// Token: 0x0400532D RID: 21293
		private bool? m_isClientRender;

		// Token: 0x0400532E RID: 21294
		private string m_manifestName;

		// Token: 0x0400532F RID: 21295
		private string m_scenarioName;

		// Token: 0x04005330 RID: 21296
		private bool? m_canClientRender;

		// Token: 0x04005331 RID: 21297
		private static string[] MdsAssemblyWhitelist = new string[] { "System.Web, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35" };

		// Token: 0x04005332 RID: 21298
		private string _deltaBoundary;

		// Token: 0x04005333 RID: 21299
		private static readonly Guid writeHTMLBody = new Guid("FF0EC9C9-7C28-45E4-B01A-8225728EF32C");

		// Token: 0x04005334 RID: 21300
		private List<DeltaPage.RegisteredStyleBlock> _deltaPageStyleBlockCollection;

		// Token: 0x04005335 RID: 21301
		private List<RegisteredHeadScript> _deltaPageHeadScriptCollection;

		// Token: 0x02000D85 RID: 3461
		private class RegisteredStyleBlock
		{
			// Token: 0x06009590 RID: 38288 RVA: 0x00402579 File Offset: 0x00400779
			internal RegisteredStyleBlock(string styleBlockId, string styleBlockContent)
			{
				this.id = styleBlockId;
				this.content = styleBlockContent;
			}

			// Token: 0x0400533A RID: 21306
			internal string id;

			// Token: 0x0400533B RID: 21307
			internal string content;
		}

		// Token: 0x02000D86 RID: 3462
		internal enum MasterPageMatchType
		{
			// Token: 0x0400533D RID: 21309
			FullMatch,
			// Token: 0x0400533E RID: 21310
			ErrorPage,
			// Token: 0x0400533F RID: 21311
			VersionMismatch,
			// Token: 0x04005340 RID: 21312
			FileMismatch,
			// Token: 0x04005341 RID: 21313
			WebMismatch,
			// Token: 0x04005342 RID: 21314
			Invalid
		}
	}
}
