using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200242A RID: 9258
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SearchArea : SPControl
	{
		// Token: 0x06016C12 RID: 93202 RVA: 0x008B03F6 File Offset: 0x008AE5F6
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			this.EnsureChildControls();
		}

		// Token: 0x17006D35 RID: 27957
		// (get) Token: 0x06016C13 RID: 93203 RVA: 0x008B0408 File Offset: 0x008AE608
		// (set) Token: 0x06016C14 RID: 93204 RVA: 0x008B0445 File Offset: 0x008AE645
		public string SearchTextToolTip
		{
			get
			{
				string text = this.ViewState["SearchTextToolTip"] as string;
				if (string.IsNullOrEmpty(text))
				{
					text = SPResource.GetString("SearchAreaSearchThisSite", new object[0]);
				}
				return text;
			}
			set
			{
				this.ViewState["SearchTextToolTip"] = value;
			}
		}

		// Token: 0x17006D36 RID: 27958
		// (get) Token: 0x06016C15 RID: 93205 RVA: 0x008B0458 File Offset: 0x008AE658
		// (set) Token: 0x06016C16 RID: 93206 RVA: 0x008B0495 File Offset: 0x008AE695
		public string SearchImageToolTip
		{
			get
			{
				string text = this.ViewState["SearchImageToolTip"] as string;
				if (string.IsNullOrEmpty(text))
				{
					text = SPResource.GetString("SearchAreaGo", new object[0]);
				}
				return text;
			}
			set
			{
				this.ViewState["SearchImageToolTip"] = value;
			}
		}

		// Token: 0x17006D37 RID: 27959
		// (get) Token: 0x06016C17 RID: 93207 RVA: 0x008B04A8 File Offset: 0x008AE6A8
		// (set) Token: 0x06016C18 RID: 93208 RVA: 0x008B04E5 File Offset: 0x008AE6E5
		public string SearchScopeToolTip
		{
			get
			{
				string text = this.ViewState["SearchScopeToolTip"] as string;
				if (string.IsNullOrEmpty(text))
				{
					text = SPResource.GetString("SearchScopeToolTip", new object[0]);
				}
				return text;
			}
			set
			{
				this.ViewState["SearchScopeToolTip"] = value;
			}
		}

		// Token: 0x17006D38 RID: 27960
		// (get) Token: 0x06016C19 RID: 93209 RVA: 0x008B04F8 File Offset: 0x008AE6F8
		// (set) Token: 0x06016C1A RID: 93210 RVA: 0x008B0535 File Offset: 0x008AE735
		public string SearchTextValue
		{
			get
			{
				string text = this.ViewState["SearchTextValue"] as string;
				if (string.IsNullOrEmpty(text))
				{
					text = SPResource.GetString("SearchTextValue", new object[0]);
				}
				return text;
			}
			set
			{
				this.ViewState["SearchTextValue"] = value;
			}
		}

		// Token: 0x17006D39 RID: 27961
		// (get) Token: 0x06016C1B RID: 93211 RVA: 0x008B0548 File Offset: 0x008AE748
		private string EncodedUrl
		{
			get
			{
				SPWeb contextWeb = SPControl.GetContextWeb(this.Context);
				return SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.UrlPathEncode(contextWeb.Url + this.resultsPage, false, false));
			}
		}

		// Token: 0x06016C1C RID: 93212 RVA: 0x008B0580 File Offset: 0x008AE780
		private bool IsInResultsPage()
		{
			return SPAlternateUrl.ContextUri.ToString().IndexOf(this.resultsPage, StringComparison.OrdinalIgnoreCase) >= 0;
		}

		// Token: 0x06016C1D RID: 93213 RVA: 0x008B05A0 File Offset: 0x008AE7A0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			SearchAreaHyperlink searchAreaHyperlink = new SearchAreaHyperlink();
			if (SPUtility.ContextCompatibilityLevel >= 15)
			{
				searchAreaHyperlink.ImageUrl = "/_layouts/15/images/fgimg.png?rev=43";
				searchAreaHyperlink.Width = 13;
				searchAreaHyperlink.Height = 13;
				searchAreaHyperlink.OffsetX = 0;
				searchAreaHyperlink.OffsetY = 232;
			}
			else
			{
				searchAreaHyperlink.ImageUrl = "/_layouts/images/fgimg.png";
				searchAreaHyperlink.Width = 13;
				searchAreaHyperlink.Height = 13;
				searchAreaHyperlink.OffsetX = 0;
				searchAreaHyperlink.OffsetY = 296;
			}
			searchAreaHyperlink.Text = SPHttpUtility.HtmlEncode(this.SearchImageToolTip);
			searchAreaHyperlink.NavigateUrl = "javascript:";
			searchAreaHyperlink.Attributes["onclick"] = this.GetHyperlinkOnClickAttribute();
			this.Controls.Add(searchAreaHyperlink);
		}

		// Token: 0x06016C1E RID: 93214 RVA: 0x008B066C File Offset: 0x008AE86C
		protected override void OnPreRender(EventArgs e)
		{
			SPPageContentManager.RegisterStartupScript(this, typeof(SearchArea), "searchAreaUrl", "var searchAreaUrl = '" + this.EncodedUrl + "';");
			string text = "SearchAreaPageUpdate(ctrl,data);";
			string text2;
			bool flag = SearchArea.IsListScope(SPContext.Current.List, out text2);
			string text3 = string.Concat(new string[]
			{
				"{\r\n\"Site\" : {\"text\" : \"",
				SPHttpUtility.EcmaScriptStringLiteralEncode((string)HttpContext.GetGlobalResourceObject("wss", "search_Scope_Site", CultureInfo.CurrentUICulture)),
				"\",\r\n            \"value\" : \"",
				SPHttpUtility.EcmaScriptStringLiteralEncode(SPContext.Current.Web.Url),
				"\"},\r\n\"List\" : {\"text\" : \"",
				SPHttpUtility.EcmaScriptStringLiteralEncode((string)HttpContext.GetGlobalResourceObject("wss", "search_Scope_List", CultureInfo.CurrentUICulture)),
				"\",\r\n            \"value\" : \"",
				SPHttpUtility.EcmaScriptStringLiteralEncode(text2),
				"\",\r\n            \"isValid\" : ",
				flag.ToString().ToLowerInvariant(),
				"},\r\n\"SearchAreaUrl\" : \"",
				this.EncodedUrl,
				"\"\r\n};\r\n"
			});
			MdsChromeControl.RegisterPageUpdateFunction(text, this);
			MdsChromeControl.RegisterPageUpdateJson(text3, this);
			base.OnPreRender(e);
		}

		// Token: 0x06016C1F RID: 93215 RVA: 0x008B07A4 File Offset: 0x008AE9A4
		private static bool IsListScope(SPList list, out string strScopeList)
		{
			strScopeList = string.Empty;
			if (list != null && !list.NoCrawl && ((list.BaseTemplate != SPListTemplateType.DocumentLibrary && list.BaseTemplate != SPListTemplateType.WebPageLibrary) || SPContext.Current.ItemId <= 0))
			{
				strScopeList = list.ID.ToString();
			}
			return !string.IsNullOrEmpty(strScopeList);
		}

		// Token: 0x06016C20 RID: 93216 RVA: 0x008B0804 File Offset: 0x008AEA04
		private string GetOnKeyDownAttribute()
		{
			return "return SearchKeyDown(event, searchAreaUrl);";
		}

		// Token: 0x06016C21 RID: 93217 RVA: 0x008B080B File Offset: 0x008AEA0B
		private string GetHyperlinkOnClickAttribute()
		{
			return "javascript:return SubmitSearchRedirect(searchAreaUrl)";
		}

		// Token: 0x06016C22 RID: 93218 RVA: 0x008B0814 File Offset: 0x008AEA14
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
			output.WriteLine("<span id=\"" + this.ClientID + "\">");
			SPWeb contextWeb = SPControl.GetContextWeb(this.Context);
			SPList list = SPContext.Current.List;
			string text = "'" + SPHttpUtility.HtmlEncode(contextWeb.Url) + "'";
			string text2 = null;
			string text3 = null;
			if (!SearchArea.IsListScope(list, out text2))
			{
				text3 = "selected=\"selected\"";
			}
			bool flag = !this.IsInResultsPage();
			output.WriteLine(string.Concat(new string[]
			{
				"<select id='idSearchScope' name='SearchScope' class='ms-searchbox' ",
				flag ? "style='display:none' " : "",
				"title=\"",
				SPHttpUtility.HtmlEncode(this.SearchScopeToolTip),
				"\">"
			}));
			output.WriteLine(string.Concat(new string[]
			{
				"<option value=",
				text,
				" ",
				text3,
				"> ",
				SPHttpUtility.HtmlEncode((string)HttpContext.GetGlobalResourceObject("wss", "search_Scope_Site", CultureInfo.CurrentUICulture)),
				" </option>"
			}));
			if (!string.IsNullOrEmpty(text2))
			{
				output.WriteLine(string.Concat(new string[]
				{
					"<option value='",
					text2,
					"' selected=\"selected\"> ",
					SPHttpUtility.HtmlEncode((string)HttpContext.GetGlobalResourceObject("wss", "search_Scope_List", CultureInfo.CurrentUICulture)),
					" </option>"
				}));
			}
			output.WriteLine("</select>");
			output.WriteLine(string.Concat(new string[]
			{
				"<input type=\"text\" id='idSearchInput' size=\"25\" name='SearchString' maxlength=\"255\" accesskey=\"S\" value=\"",
				this.SearchTextValue,
				"\" class='ms-searchbox' onkeydown=\"",
				this.GetOnKeyDownAttribute(),
				"\" onblur=\"CoreInvoke('SearchOnBlur');\" onfocus=\"CoreInvoke('SearchOnFocus');\" title=\"",
				SPHttpUtility.HtmlEncode(this.SearchTextToolTip),
				"\" />"
			}));
			if (!SPUtility.IsCompatibilityLevel15Up)
			{
				output.WriteLine("<div class=\"ms-searchimage\">");
			}
			else
			{
				output.WriteLine("<div class=\"ms-search-image\">");
			}
			this.RenderChildren(output);
			output.WriteLine("</div>");
			output.WriteLine("</span>");
		}

		// Token: 0x0400E895 RID: 59541
		internal const string SearchInputID = "idSearchInput";

		// Token: 0x0400E896 RID: 59542
		private string resultsPage = "/" + SPUtility.ContextLayoutsFolder + "/searchresults.aspx";
	}
}
