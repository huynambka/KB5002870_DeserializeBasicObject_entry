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

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200237E RID: 9086
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class SPAppIFrame : WebControl
	{
		// Token: 0x0601634E RID: 90958 RVA: 0x00882A54 File Offset: 0x00880C54
		public SPAppIFrame()
		{
		}

		// Token: 0x0601634F RID: 90959 RVA: 0x00882A5C File Offset: 0x00880C5C
		internal SPAppIFrame(SPAppTokenContext appTokenContext)
		{
			if (appTokenContext == null)
			{
				throw new ArgumentNullException("appTokenContext");
			}
			this.m_appTokenContext = appTokenContext;
			this.ID = "g_" + Guid.NewGuid().ToString().Replace('-', '_');
		}

		// Token: 0x170069FB RID: 27131
		// (get) Token: 0x06016350 RID: 90960 RVA: 0x00882AB0 File Offset: 0x00880CB0
		// (set) Token: 0x06016351 RID: 90961 RVA: 0x00882AB8 File Offset: 0x00880CB8
		public string Name { get; set; }

		// Token: 0x170069FC RID: 27132
		// (get) Token: 0x06016352 RID: 90962 RVA: 0x00882AC1 File Offset: 0x00880CC1
		// (set) Token: 0x06016353 RID: 90963 RVA: 0x00882AC9 File Offset: 0x00880CC9
		public string Src { get; set; }

		// Token: 0x170069FD RID: 27133
		// (get) Token: 0x06016354 RID: 90964 RVA: 0x00882AD2 File Offset: 0x00880CD2
		// (set) Token: 0x06016355 RID: 90965 RVA: 0x00882ADA File Offset: 0x00880CDA
		public new string Width { get; set; }

		// Token: 0x170069FE RID: 27134
		// (get) Token: 0x06016356 RID: 90966 RVA: 0x00882AE3 File Offset: 0x00880CE3
		// (set) Token: 0x06016357 RID: 90967 RVA: 0x00882AEB File Offset: 0x00880CEB
		public new string Height { get; set; }

		// Token: 0x170069FF RID: 27135
		// (get) Token: 0x06016358 RID: 90968 RVA: 0x00882AF4 File Offset: 0x00880CF4
		// (set) Token: 0x06016359 RID: 90969 RVA: 0x00882AFC File Offset: 0x00880CFC
		private bool WidthSet { get; set; }

		// Token: 0x17006A00 RID: 27136
		// (get) Token: 0x0601635A RID: 90970 RVA: 0x00882B05 File Offset: 0x00880D05
		// (set) Token: 0x0601635B RID: 90971 RVA: 0x00882B0D File Offset: 0x00880D0D
		private bool HeightSet { get; set; }

		// Token: 0x17006A01 RID: 27137
		// (get) Token: 0x0601635C RID: 90972 RVA: 0x00882B16 File Offset: 0x00880D16
		// (set) Token: 0x0601635D RID: 90973 RVA: 0x00882B1E File Offset: 0x00880D1E
		public new string Style { get; set; }

		// Token: 0x17006A02 RID: 27138
		// (get) Token: 0x0601635E RID: 90974 RVA: 0x00882B27 File Offset: 0x00880D27
		// (set) Token: 0x0601635F RID: 90975 RVA: 0x00882B2F File Offset: 0x00880D2F
		public string DefaultWidth { get; set; }

		// Token: 0x17006A03 RID: 27139
		// (get) Token: 0x06016360 RID: 90976 RVA: 0x00882B38 File Offset: 0x00880D38
		// (set) Token: 0x06016361 RID: 90977 RVA: 0x00882B40 File Offset: 0x00880D40
		public string DefaultHeight { get; set; }

		// Token: 0x17006A04 RID: 27140
		// (get) Token: 0x06016362 RID: 90978 RVA: 0x00882B49 File Offset: 0x00880D49
		// (set) Token: 0x06016363 RID: 90979 RVA: 0x00882B51 File Offset: 0x00880D51
		private SPAppIFrame.SenderInformation SenderInfo { get; set; }

		// Token: 0x17006A05 RID: 27141
		// (get) Token: 0x06016364 RID: 90980 RVA: 0x00882B5A File Offset: 0x00880D5A
		// (set) Token: 0x06016365 RID: 90981 RVA: 0x00882B62 File Offset: 0x00880D62
		private string IFrameTag { get; set; }

		// Token: 0x17006A06 RID: 27142
		// (get) Token: 0x06016366 RID: 90982 RVA: 0x00882B6B File Offset: 0x00880D6B
		// (set) Token: 0x06016367 RID: 90983 RVA: 0x00882B73 File Offset: 0x00880D73
		private string SenderId { get; set; }

		// Token: 0x17006A07 RID: 27143
		// (get) Token: 0x06016368 RID: 90984 RVA: 0x00882B7C File Offset: 0x00880D7C
		// (set) Token: 0x06016369 RID: 90985 RVA: 0x00882B84 File Offset: 0x00880D84
		private Dictionary<string, bool> SenderIdDictionary { get; set; }

		// Token: 0x17006A08 RID: 27144
		// (get) Token: 0x0601636A RID: 90986 RVA: 0x00882B8D File Offset: 0x00880D8D
		// (set) Token: 0x0601636B RID: 90987 RVA: 0x00882B95 File Offset: 0x00880D95
		private int SenderInfoIndex { get; set; }

		// Token: 0x17006A09 RID: 27145
		// (get) Token: 0x0601636C RID: 90988 RVA: 0x00882BA0 File Offset: 0x00880DA0
		private string Origin
		{
			get
			{
				if (string.IsNullOrEmpty(this.Src))
				{
					return string.Empty;
				}
				Uri uri = null;
				try
				{
					bool flag = '/' == this.Src[0];
					if (!flag)
					{
						uri = new Uri(this.Src);
					}
					if (flag || !uri.IsAbsoluteUri)
					{
						SPWeb contextWeb = SPControl.GetContextWeb(this.Context);
						uri = contextWeb.GetFullUrlFromUrl(this.Src);
					}
				}
				catch
				{
					ULS.SendTraceTag(905314U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "Unable to convert '{0}' to a full url.", new object[] { this.Src });
				}
				if (null == uri || !uri.IsAbsoluteUri)
				{
					return string.Empty;
				}
				return uri.GetLeftPart(UriPartial.Authority);
			}
		}

		// Token: 0x0601636D RID: 90989 RVA: 0x00882C60 File Offset: 0x00880E60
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
				char c = url[1];
				if (c != 'a')
				{
					if (c != 'h')
					{
						switch (c)
						{
						case 'r':
							dictionary.Add("~remoteAppUrl", new SPTokenResolver.GetTokenValueCallback(appTokenContext.GetRemoteAppUrlTokenValue));
							break;
						case 's':
							dictionary.Add("~site", new SPTokenResolver.GetTokenValueCallback(appTokenContext.GetSiteTokenValue));
							dictionary.Add("~siteCollection", new SPTokenResolver.GetTokenValueCallback(appTokenContext.GetSiteCollectionTokenValue));
							flag = true;
							break;
						}
					}
					else
					{
						dictionary.Add("~hostUrl", new SPTokenResolver.GetTokenValueCallback(appTokenContext.GetHostUrlTokenValue));
					}
				}
				else
				{
					dictionary.Add("~appWebUrl", new SPTokenResolver.GetTokenValueCallback(appTokenContext.GetAppWebUrlTokenValue));
				}
				url = SPTokenResolver.ResolveTokens(url, dictionary, new SPTokenResolver.EncodingCallback(SPHttpUtility.HtmlUrlAttributeEncode), true);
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
			dictionary.Add("{Language}", new SPTokenResolver.GetTokenValueCallback(appTokenContext.GetLanguageTokenValue));
			if (!string.IsNullOrEmpty(text))
			{
				text = SPTokenResolver.ResolveTokens(text, dictionary, new SPTokenResolver.EncodingCallback(SPHttpUtility.HtmlUrlAttributeEncode), false);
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
						dictionary.Add("{Site}", new SPTokenResolver.GetTokenValueCallback(appTokenContext.GetSiteTokenValue));
						dictionary.Add("{SiteCollection}", new SPTokenResolver.GetTokenValueCallback(appTokenContext.GetSiteCollectionTokenValue));
						dictionary.Add("{AppWebUrl}", new SPTokenResolver.GetTokenValueCallback(appTokenContext.GetAppWebUrlTokenValue));
						dictionary.Add("{RemoteAppUrl}", new SPTokenResolver.GetTokenValueCallback(appTokenContext.GetRemoteAppUrlTokenValue));
						dictionary.Add("{HostUrl}", new SPTokenResolver.GetTokenValueCallback(appTokenContext.GetHostUrlTokenValue));
						dictionary.Add("{HostTitle}", new SPTokenResolver.GetTokenValueCallback(appTokenContext.GetHostTitleTokenValue));
						dictionary.Add("{HostLogoUrl}", new SPTokenResolver.GetTokenValueCallback(appTokenContext.GetHostLogoUrlTokenValue));
						dictionary.Add("{ClientTag}", new SPTokenResolver.GetTokenValueCallback(appTokenContext.GetClientTagTokenValue));
						dictionary.Add("{ProductNumber}", new SPTokenResolver.GetTokenValueCallback(appTokenContext.GetProductNumberTokenValue));
						text2 = SPTokenResolver.ResolveTokens(text2, dictionary, new SPTokenResolver.EncodingCallback(SPHttpUtility.UrlKeyValueEncode), false);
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

		// Token: 0x0601636E RID: 90990 RVA: 0x00882FBC File Offset: 0x008811BC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			if (!string.IsNullOrEmpty(this.ID))
			{
				if (this.Page.Items["SPAppIFrame_InitCount"] == null)
				{
					this.SenderIdDictionary = new Dictionary<string, bool>();
					this.Page.Items.Add("SPAppIFrame_SenderIdDictionary", this.SenderIdDictionary);
					this.Page.Items.Add("SPAppIFrame_InitCount", 0);
				}
				else
				{
					this.SenderIdDictionary = (Dictionary<string, bool>)this.Page.Items["SPAppIFrame_SenderIdDictionary"];
				}
				this.SenderInfoIndex = (int)this.Page.Items["SPAppIFrame_InitCount"];
				this.SenderId = this.GetNextSenderId() + this.SenderInfoIndex.ToString(CultureInfo.InvariantCulture);
				while (this.SenderIdDictionary.ContainsKey(this.SenderId))
				{
					this.SenderId = this.GetNextSenderId() + this.SenderInfoIndex.ToString(CultureInfo.InvariantCulture);
				}
				this.SenderIdDictionary[this.SenderId] = true;
				this.Page.Items["SPAppIFrame_InitCount"] = this.SenderInfoIndex + 1;
			}
			if (this.m_appTokenContext == null)
			{
				SPWeb spweb = ((this.Context != null) ? SPControl.GetContextWeb(this.Context) : null);
				this.m_appTokenContext = new SPAppWebTokenContext(this.Context, spweb);
			}
			this.Src = SPAppIFrame.ResolveUrl(this.Src, this.m_appTokenContext, this.SenderId);
			this.SenderInfo = new SPAppIFrame.SenderInformation(this.SenderId, this.ID, this.Origin, (!(this.Parent is global::System.Web.UI.WebControls.WebParts.WebPart)) ? string.Empty : SPWebPartManager.GetQualifier(this.Parent as global::System.Web.UI.WebControls.WebParts.WebPart));
		}

		// Token: 0x0601636F RID: 90991 RVA: 0x0088319C File Offset: 0x0088139C
		private string GetNextSenderId()
		{
			RNGCryptoServiceProvider rngcryptoServiceProvider = new RNGCryptoServiceProvider();
			byte[] array = new byte[4];
			rngcryptoServiceProvider.GetBytes(array);
			return string.Format(CultureInfo.InvariantCulture, "{0,8:X8}", new object[] { BitConverter.ToInt32(array, 0) });
		}

		// Token: 0x06016370 RID: 90992 RVA: 0x008831E3 File Offset: 0x008813E3
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			this.IFrameTag = this.BuildIFrameTag();
		}

		// Token: 0x06016371 RID: 90993 RVA: 0x008831F8 File Offset: 0x008813F8
		private string BuildDivTagForError(string errorMessage)
		{
			string text = this.Width;
			string text2 = this.Height;
			string text3 = "border:1px; border-style:solid; ";
			foreach (object obj in base.Attributes.Keys)
			{
				string text4 = (string)obj;
				string text5 = text4.ToUpperInvariant();
				if (text5.Equals("WIDTH") && !string.IsNullOrEmpty(base.Attributes[text4]) && string.IsNullOrEmpty(text))
				{
					text = base.Attributes[text4];
				}
				else if (text5.Equals("HEIGHT") && !string.IsNullOrEmpty(base.Attributes[text4]) && string.IsNullOrEmpty(text2))
				{
					text2 = base.Attributes[text4];
				}
				else if (text5.Equals("FRAMEBORDER") && !string.IsNullOrEmpty(base.Attributes[text4]) && "0" == base.Attributes[text4])
				{
					text3 += "border-color:transparent; ";
				}
			}
			if (string.IsNullOrEmpty(text))
			{
				text = (string.IsNullOrEmpty(this.DefaultWidth) ? "300px" : this.DefaultWidth);
			}
			if (string.IsNullOrEmpty(text2))
			{
				text2 = (string.IsNullOrEmpty(this.DefaultHeight) ? "150px" : this.DefaultHeight);
			}
			StringBuilder stringBuilder = new StringBuilder(350);
			stringBuilder.Append("<div style='text-align:left; ");
			stringBuilder.Append(text3);
			stringBuilder.Append("width:");
			stringBuilder.Append(text);
			stringBuilder.Append("; height:");
			stringBuilder.Append(text2);
			stringBuilder.Append("'>");
			stringBuilder.Append(errorMessage);
			stringBuilder.Append("</div>");
			return stringBuilder.ToString();
		}

		// Token: 0x06016372 RID: 90994 RVA: 0x008833EC File Offset: 0x008815EC
		internal void PrepareForStandaloneRender()
		{
			this.Page = new Page();
			EventArgs e = new EventArgs();
			this.OnInit(e);
			this.OnPreRender(e);
		}

		// Token: 0x06016373 RID: 90995 RVA: 0x00883418 File Offset: 0x00881618
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter writer)
		{
			if (string.IsNullOrEmpty(this.IFrameTag) && base.DesignMode)
			{
				this.IFrameTag = this.BuildIFrameTag();
			}
			if (!string.IsNullOrEmpty(this.ID))
			{
				writer.Write("<script type='text/javascript'>");
				if (this.Page.Items["SPAppIFrame_FirstRender"] == null)
				{
					this.Page.Items.Add("SPAppIFrame_FirstRender", true);
					writer.Write(this.AddEventListener());
				}
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "spAppIFrameSenderInfo[{0}] = new Array(\"{1}\",\"{2}\",\"{3}\",\"{4}\",\"{5}\",\"{6}\");\n", new object[]
				{
					this.SenderInfoIndex,
					this.SenderInfo.SenderId,
					SPHttpUtility.EcmaScriptStringLiteralEncode(this.SenderInfo.IFrameId),
					SPHttpUtility.EcmaScriptStringLiteralEncode(this.SenderInfo.MessageOrigin),
					this.SenderInfo.WidthSet,
					this.SenderInfo.HeightSet,
					this.SenderInfo.WebPartInnermostDivId
				});
				writer.Write(stringBuilder.ToString());
				writer.Write("</script>");
			}
			writer.Write(this.IFrameTag);
			if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(2183818U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "SPAppIFrame rendered: {0}", new object[] { this.IFrameTag });
			}
		}

		// Token: 0x06016374 RID: 90996 RVA: 0x0088358C File Offset: 0x0088178C
		private string BuildIFrameTag()
		{
			string text = null;
			SPHostWebTokenContext sphostWebTokenContext = this.m_appTokenContext as SPHostWebTokenContext;
			if (sphostWebTokenContext != null)
			{
				if (!sphostWebTokenContext.GetIsInstalled())
				{
					text = SPResource.GetString("AppLifecycleOM_AppInstalling", new object[0]);
				}
				else if (sphostWebTokenContext.GetIsUpgrading())
				{
					text = SPResource.GetString("AppLifecycleOM_AppUpgrading", new object[0]);
				}
				else if (sphostWebTokenContext.GetIsKilled())
				{
					text = SPResource.GetString("AppLifecycleOM_AppDisabled", new object[0]);
				}
			}
			if (text != null)
			{
				return this.BuildDivTagForError(text);
			}
			StringBuilder stringBuilder = new StringBuilder(350);
			stringBuilder.Append("<iframe");
			if (!string.IsNullOrEmpty(this.Name))
			{
				stringBuilder.AppendFormat(" name=\"{0}\"", this.Name);
				base.Attributes.Remove("name");
			}
			if (!string.IsNullOrEmpty(this.Src))
			{
				stringBuilder.Append(" src=\"");
				SPWeb contextWeb = SPControl.GetContextWeb(this.Context);
				if (this.m_appTokenContext == null)
				{
					this.m_appTokenContext = new SPAppWebTokenContext(this.Context, contextWeb);
				}
				StringBuilder stringBuilder2 = new StringBuilder();
				string appWebUrlTokenValue = this.m_appTokenContext.GetAppWebUrlTokenValue();
				bool flag = !string.IsNullOrEmpty(appWebUrlTokenValue) && this.Src.StartsWith(appWebUrlTokenValue, StringComparison.OrdinalIgnoreCase);
				string text2 = this.Src;
				if (!contextWeb.IsAppWeb && SPTenantAppUtils.ShouldUseAuthenticateAspx(contextWeb) && flag)
				{
					text2 = SPTenantAppUtils.CreateAuthenticateAppWebUrl(this.Src, appWebUrlTokenValue, contextWeb);
				}
				string redirectTokenValue = this.m_appTokenContext.GetRedirectTokenValue();
				if (!string.IsNullOrEmpty(redirectTokenValue) && !SPAppPrincipalInfo.IsInternalAppPrincipal(redirectTokenValue) && (this.Src.StartsWith("https:", StringComparison.OrdinalIgnoreCase) || (this.Src.StartsWith("http:", StringComparison.OrdinalIgnoreCase) && SPSecurityTokenServiceManager.Local.AllowOAuthOverHttp)) && (!contextWeb.IsAppWeb || !flag) && SPUtility.IsCompatibilityLevel15Up)
				{
					SPWeb spweb = (contextWeb.IsAppWeb ? contextWeb.ParentWeb : contextWeb);
					stringBuilder2.Append(SPUtility.GetNonAppDomainWebLayoutsFolder(spweb));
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
						ULS.SendTraceTag(2183819U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "SPAppIFrame is not using appredirect.aspx: redirectToken='{0}'; srcUrl='{1}'; compatMode15orGreater={2}", new object[]
						{
							redirectTokenValue,
							this.Src,
							SPUtility.IsCompatibilityLevel15Up ? "true" : "false"
						});
					}
					stringBuilder2.Append(text2);
				}
				string text3 = string.Empty;
				bool bypassIdentityProviderForAppWebs = SPSecurityTokenServiceManager.LocalOrThrow.BypassIdentityProviderForAppWebs;
				if (bypassIdentityProviderForAppWebs)
				{
					text3 = SPAppIFrame.WrapWithProofTokenAuthenticationUrl(contextWeb, stringBuilder2, appWebUrlTokenValue, flag);
				}
				else
				{
					text3 = stringBuilder2.ToString();
				}
				stringBuilder.Append(text3);
				stringBuilder.Append("\"");
				base.Attributes.Remove("src");
			}
			if (!string.IsNullOrEmpty(this.ID))
			{
				stringBuilder.AppendFormat(" id=\"{0}\"", this.ID);
				base.Attributes.Remove("id");
			}
			if (!string.IsNullOrEmpty(this.Width))
			{
				stringBuilder.Append(" width=\"" + this.Width + "\"");
				base.Attributes.Remove("width");
				if (this.SenderInfo != null)
				{
					this.SenderInfo.WidthSet = true;
				}
				this.WidthSet = true;
			}
			if (!string.IsNullOrEmpty(this.Height))
			{
				stringBuilder.Append(" height=\"" + this.Height + "\"");
				base.Attributes.Remove("height");
				if (this.SenderInfo != null)
				{
					this.SenderInfo.HeightSet = true;
				}
				this.HeightSet = true;
			}
			if (!string.IsNullOrEmpty(this.Style))
			{
				stringBuilder.Append(" style=\"" + this.Style + "\"");
				base.Attributes.Remove("style");
			}
			foreach (object obj in base.Attributes.Keys)
			{
				string text4 = (string)obj;
				string text5 = text4.ToUpperInvariant();
				if (text5.Equals("WIDTH") && !string.IsNullOrEmpty(base.Attributes[text4]))
				{
					this.WidthSet = true;
				}
				else if (text5.Equals("HEIGHT") && !string.IsNullOrEmpty(base.Attributes[text4]))
				{
					this.HeightSet = true;
				}
				stringBuilder.AppendFormat(" {0}=\"{1}\"", text4, base.Attributes[text4]);
			}
			if (!this.WidthSet && !string.IsNullOrEmpty(this.DefaultWidth))
			{
				stringBuilder.Append(" width=\"" + this.DefaultWidth + "\"");
			}
			if (!this.HeightSet && !string.IsNullOrEmpty(this.DefaultHeight))
			{
				stringBuilder.Append(" height=\"" + this.DefaultHeight + "\"");
			}
			stringBuilder.Append("></iframe>");
			return stringBuilder.ToString();
		}

		// Token: 0x06016375 RID: 90997 RVA: 0x00883AD8 File Offset: 0x00881CD8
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
			string text = appWebUrl ?? string.Empty;
			string text2 = string.Empty;
			if (!contextWeb.IsAppWeb && isAppWebUrl)
			{
				ULS.SendTraceTag(3536902U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "SPAppIframe will build a silentSignIn.aspx wrap around the iframe url.");
				StringBuilder stringBuilder = new StringBuilder(contextWeb.Url);
				stringBuilder.Append("/");
				stringBuilder.Append(SPUtility.GetLayoutsFolder(contextWeb.Site.CompatibilityLevel));
				stringBuilder.Append("/");
				stringBuilder.Append("silentSignIn.aspx");
				stringBuilder.Append("?redirect_uri=");
				text2 = stringBuilder.ToString();
				stringBuilder = new StringBuilder(text);
				stringBuilder.Append("/");
				stringBuilder.Append(SPUtility.GetLayoutsFolder(contextWeb.Site.CompatibilityLevel));
				stringBuilder.AppendFormat("/{0}?redirect_uri=", "silentSignIn.aspx");
				stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(finalUrl.ToString()));
				text2 += SPHttpUtility.UrlKeyValueEncode(stringBuilder.ToString());
				ULS.SendTraceTag(3536903U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "SPAppIframe build iframe url: '{0}'.", new object[] { text2 });
			}
			else
			{
				text2 = finalUrl.ToString();
			}
			return text2;
		}

		// Token: 0x06016376 RID: 90998 RVA: 0x00883C34 File Offset: 0x00881E34
		internal string AddEventListener()
		{
			int num = (int)this.Page.Items["SPAppIFrame_InitCount"];
			return "\r\n                var spAppIFrameSenderInfo = new Array(" + num + ");\r\n                var SPAppIFramePostMsgHandler = function(e)\r\n                {\r\n                    if (e.data.length > 100)\r\n                        return;\r\n\r\n                    var regex = RegExp(/(<\\s*[Mm]essage\\s+[Ss]ender[Ii]d\\s*=\\s*([\\dAaBbCcDdEdFf]{8})(\\d{1,3})\\s*>[Rr]esize\\s*\\(\\s*(\\s*(\\d*)\\s*([^,\\)\\s\\d]*)\\s*,\\s*(\\d*)\\s*([^,\\)\\s\\d]*))?\\s*\\)\\s*<\\/\\s*[Mm]essage\\s*>)/);\r\n                    var results = regex.exec(e.data);\r\n                    if (results == null)\r\n                        return;\r\n\r\n                    var senderIndex = results[3];\r\n                    if (senderIndex >= spAppIFrameSenderInfo.length)\r\n                        return;\r\n\r\n                    var senderId = results[2] + senderIndex;\r\n                    var iframeId = unescape(spAppIFrameSenderInfo[senderIndex][1]);\r\n                    var senderOrigin = unescape(spAppIFrameSenderInfo[senderIndex][2]);\r\n                    if (senderId != spAppIFrameSenderInfo[senderIndex][0] || senderOrigin != e.origin)\r\n                        return;\r\n\r\n                    var width = results[5];\r\n                    var height = results[7];\r\n                    if (width == \"\")\r\n                    {\r\n                        width = '300px';\r\n                    }\r\n                    else\r\n                    {\r\n                        var widthUnit = results[6];\r\n                        if (widthUnit == \"\")\r\n                            widthUnit = 'px';\r\n                    \r\n                        width = width + widthUnit;\r\n                    }\r\n\r\n                    if (height == \"\")\r\n                    {\r\n                        height = '150px';\r\n                    }\r\n                    else\r\n                    {\r\n                        var heightUnit = results[8];                        \r\n                        if (heightUnit == \"\")\r\n                            heightUnit = 'px';\r\n\r\n                        height = height + heightUnit;\r\n                    }\r\n                    \r\n                    var widthCssText = \"\";\r\n                    var resizeWidth = ('False' == spAppIFrameSenderInfo[senderIndex][3]);\r\n                    if (resizeWidth)\r\n                    {\r\n                        widthCssText = 'width:' + width + ' !important;';\r\n                    }\r\n                    \r\n                    var cssText = widthCssText;\r\n                    var resizeHeight = ('False' == spAppIFrameSenderInfo[senderIndex][4]);\r\n                    if (resizeHeight)\r\n                    {\r\n                        cssText += 'height:' + height + ' !important';\r\n                    }\r\n\r\n                    if (cssText != \"\")\r\n                    {\r\n                        var webPartInnermostDivId = spAppIFrameSenderInfo[senderIndex][5];\r\n                        if (webPartInnermostDivId != \"\")\r\n                        {\r\n                            var webPartDivId = 'WebPart' + webPartInnermostDivId;\r\n\r\n                            var webPartDiv = document.getElementById(webPartDivId);\r\n                            if (null != webPartDiv)\r\n                            {\r\n                                webPartDiv.style.cssText = cssText;\r\n                            }\r\n                            \r\n                            cssText = \"\";\r\n                            if (resizeWidth)\r\n                            {\r\n                                var webPartChromeTitle = document.getElementById(webPartDivId + '_ChromeTitle');\r\n                                if (null != webPartChromeTitle)\r\n                                {\r\n                                    webPartChromeTitle.style.cssText = widthCssText;\r\n                                }\r\n                                \r\n                                cssText = 'width:100% !important;'\r\n                            }\r\n\r\n                            if (resizeHeight)\r\n                            {\r\n                                cssText += 'height:100% !important';\r\n                            }\r\n                            \r\n                            var webPartInnermostDiv = document.getElementById(webPartInnermostDivId);\r\n                            if (null != webPartInnermostDiv)\r\n                            {\r\n                                webPartInnermostDiv.style.cssText = cssText;\r\n                            }\r\n                        }\r\n\r\n                        var iframe = document.getElementById(iframeId);\r\n                        if (null != iframe)\r\n                        {\r\n                            iframe.style.cssText = cssText;\r\n                        }\r\n                    }\r\n                }\r\n\r\n                if (typeof window.addEventListener != 'undefined')\r\n                {\r\n                    window.addEventListener('message', SPAppIFramePostMsgHandler, false);\r\n                }\r\n                else if (typeof window.attachEvent != 'undefined')\r\n                {\r\n                    window.attachEvent('onmessage', SPAppIFramePostMsgHandler);\r\n                }";
		}

		// Token: 0x0400E386 RID: 58246
		private const string SilentSignInPage = "silentSignIn.aspx";

		// Token: 0x0400E387 RID: 58247
		private SPAppTokenContext m_appTokenContext;

		// Token: 0x0200237F RID: 9087
		private class SenderInformation
		{
			// Token: 0x06016377 RID: 90999 RVA: 0x00883C71 File Offset: 0x00881E71
			internal SenderInformation(string senderId, string iFrameId, string messageOrigin, string webPartInnermostDivId)
			{
				this.SenderId = senderId;
				this.IFrameId = iFrameId;
				this.MessageOrigin = messageOrigin;
				this.WebPartInnermostDivId = webPartInnermostDivId;
			}

			// Token: 0x17006A0A RID: 27146
			// (get) Token: 0x06016378 RID: 91000 RVA: 0x00883C96 File Offset: 0x00881E96
			// (set) Token: 0x06016379 RID: 91001 RVA: 0x00883C9E File Offset: 0x00881E9E
			internal string SenderId { get; set; }

			// Token: 0x17006A0B RID: 27147
			// (get) Token: 0x0601637A RID: 91002 RVA: 0x00883CA7 File Offset: 0x00881EA7
			// (set) Token: 0x0601637B RID: 91003 RVA: 0x00883CAF File Offset: 0x00881EAF
			internal string IFrameId { get; set; }

			// Token: 0x17006A0C RID: 27148
			// (get) Token: 0x0601637C RID: 91004 RVA: 0x00883CB8 File Offset: 0x00881EB8
			// (set) Token: 0x0601637D RID: 91005 RVA: 0x00883CC0 File Offset: 0x00881EC0
			internal string MessageOrigin { get; set; }

			// Token: 0x17006A0D RID: 27149
			// (get) Token: 0x0601637E RID: 91006 RVA: 0x00883CC9 File Offset: 0x00881EC9
			// (set) Token: 0x0601637F RID: 91007 RVA: 0x00883CD1 File Offset: 0x00881ED1
			internal bool WidthSet { get; set; }

			// Token: 0x17006A0E RID: 27150
			// (get) Token: 0x06016380 RID: 91008 RVA: 0x00883CDA File Offset: 0x00881EDA
			// (set) Token: 0x06016381 RID: 91009 RVA: 0x00883CE2 File Offset: 0x00881EE2
			internal bool HeightSet { get; set; }

			// Token: 0x17006A0F RID: 27151
			// (get) Token: 0x06016382 RID: 91010 RVA: 0x00883CEB File Offset: 0x00881EEB
			// (set) Token: 0x06016383 RID: 91011 RVA: 0x00883CF3 File Offset: 0x00881EF3
			internal string WebPartInnermostDivId { get; set; }
		}
	}
}
