using System;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002390 RID: 9104
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public abstract class ContextSelector<T> : WebControl, IPostBackEventHandler, INamingContainer
	{
		// Token: 0x17006A86 RID: 27270
		// (get) Token: 0x060164D7 RID: 91351 RVA: 0x00889B84 File Offset: 0x00887D84
		// (set) Token: 0x060164D8 RID: 91352 RVA: 0x00889BAD File Offset: 0x00887DAD
		public bool AllowPopup
		{
			get
			{
				object obj = this.ViewState["AllowPopup"];
				return obj == null || (bool)obj;
			}
			set
			{
				this.ViewState["AllowPopup"] = value;
			}
		}

		// Token: 0x17006A87 RID: 27271
		// (get) Token: 0x060164D9 RID: 91353 RVA: 0x00889BC8 File Offset: 0x00887DC8
		// (set) Token: 0x060164DA RID: 91354 RVA: 0x00889C00 File Offset: 0x00887E00
		public string NoSelectionText
		{
			get
			{
				string text = this.ViewState["NoSelectionText"] as string;
				if (text != null)
				{
					return text;
				}
				return SPResource.GetString("ContextSelectorNoSelection", new object[0]);
			}
			set
			{
				this.ViewState["NoSelectionText"] = value;
			}
		}

		// Token: 0x17006A88 RID: 27272
		// (get) Token: 0x060164DB RID: 91355 RVA: 0x00889C13 File Offset: 0x00887E13
		// (set) Token: 0x060164DC RID: 91356 RVA: 0x00889C40 File Offset: 0x00887E40
		public string CurrentId
		{
			get
			{
				if (this.m_currentId == null)
				{
					this.m_currentId = (string)this.ViewState["CurrentId"];
				}
				return this.m_currentId;
			}
			set
			{
				if (!SPUtility.StsCompareStrings(this.CurrentId, value))
				{
					T currentItem = this.m_currentItem;
					this.m_currentId = value;
					this.m_currentItem = this.GetItem();
					ContextSelector<T>.CookieCurrentId = this.m_currentId;
					this.ViewState["CurrentId"] = this.m_currentId;
					if (this.m_currentItem == null && currentItem == null)
					{
						return;
					}
					this.OnContextChange(new EventArgs());
				}
			}
		}

		// Token: 0x17006A89 RID: 27273
		// (get) Token: 0x060164DD RID: 91357 RVA: 0x00889CB8 File Offset: 0x00887EB8
		// (set) Token: 0x060164DE RID: 91358 RVA: 0x00889D08 File Offset: 0x00887F08
		internal static string CookieCurrentId
		{
			get
			{
				HttpContext httpContext = HttpContext.Current;
				if (httpContext == null)
				{
					return null;
				}
				string text = typeof(T).ToString();
				HttpCookie httpCookie = httpContext.Request.Cookies[text];
				if (httpCookie != null)
				{
					return httpCookie.Values["CurrentId"];
				}
				return null;
			}
			set
			{
				HttpContext httpContext = HttpContext.Current;
				if (httpContext == null)
				{
					return;
				}
				string text = typeof(T).ToString();
				HttpCookie httpCookie = httpContext.Response.Cookies[text];
				if (httpCookie == null)
				{
					httpCookie = new HttpCookie(text);
					if (httpContext.Request.IsSecureConnection)
					{
						httpCookie.Secure = true;
					}
					httpCookie.Expires = DateTime.Now.AddYears(1);
					SPUtility.MarkCookieAsShareable(httpCookie, true);
					httpContext.Response.Cookies.Add(httpCookie);
				}
				httpCookie.Values["CurrentId"] = value;
			}
		}

		// Token: 0x17006A8A RID: 27274
		// (get) Token: 0x060164DF RID: 91359 RVA: 0x00889D9C File Offset: 0x00887F9C
		// (set) Token: 0x060164E0 RID: 91360 RVA: 0x00889DC5 File Offset: 0x00887FC5
		public bool AllowChange
		{
			get
			{
				object obj = this.ViewState["AllowChange"];
				return obj == null || (bool)obj;
			}
			set
			{
				this.ViewState["AllowChange"] = value;
			}
		}

		// Token: 0x17006A8B RID: 27275
		// (get) Token: 0x060164E1 RID: 91361 RVA: 0x00889DDD File Offset: 0x00887FDD
		// (set) Token: 0x060164E2 RID: 91362 RVA: 0x00889DE5 File Offset: 0x00887FE5
		public string ClearSelectionText
		{
			get
			{
				return this.clearSelectionText;
			}
			set
			{
				this.clearSelectionText = value;
			}
		}

		// Token: 0x17006A8C RID: 27276
		// (get) Token: 0x060164E3 RID: 91363 RVA: 0x00889DEE File Offset: 0x00887FEE
		// (set) Token: 0x060164E4 RID: 91364 RVA: 0x00889DF6 File Offset: 0x00887FF6
		[DefaultValue("")]
		[Category("Appearance")]
		public string TypeLabelCssClass
		{
			get
			{
				return this.typeLabelCssClass;
			}
			set
			{
				this.typeLabelCssClass = value;
			}
		}

		// Token: 0x17006A8D RID: 27277
		// (get) Token: 0x060164E5 RID: 91365 RVA: 0x00889DFF File Offset: 0x00887FFF
		// (set) Token: 0x060164E6 RID: 91366 RVA: 0x00889E07 File Offset: 0x00888007
		[Category("Appearance")]
		[DefaultValue("")]
		public string TypeOuterCssClass
		{
			get
			{
				return this.typeOuterCssClass;
			}
			set
			{
				this.typeOuterCssClass = value;
			}
		}

		// Token: 0x17006A8E RID: 27278
		// (get) Token: 0x060164E7 RID: 91367 RVA: 0x00889E10 File Offset: 0x00888010
		// (set) Token: 0x060164E8 RID: 91368 RVA: 0x00889E18 File Offset: 0x00888018
		[Category("Appearance")]
		[DefaultValue("")]
		public string HoverCellActiveCssClass
		{
			get
			{
				return this.hoverCellActiveCssClass;
			}
			set
			{
				this.hoverCellActiveCssClass = value;
			}
		}

		// Token: 0x17006A8F RID: 27279
		// (get) Token: 0x060164E9 RID: 91369 RVA: 0x00889E21 File Offset: 0x00888021
		// (set) Token: 0x060164EA RID: 91370 RVA: 0x00889E29 File Offset: 0x00888029
		[Category("Appearance")]
		[DefaultValue("")]
		public string HoverCellInActiveCssClass
		{
			get
			{
				return this.hoverCellInActiveCssClass;
			}
			set
			{
				this.hoverCellInActiveCssClass = value;
			}
		}

		// Token: 0x17006A90 RID: 27280
		// (get) Token: 0x060164EB RID: 91371 RVA: 0x00889E32 File Offset: 0x00888032
		// (set) Token: 0x060164EC RID: 91372 RVA: 0x00889E3A File Offset: 0x0088803A
		public uint DialogWidth
		{
			get
			{
				return this.m_dialogWidth;
			}
			set
			{
				this.m_dialogWidth = value;
			}
		}

		// Token: 0x17006A91 RID: 27281
		// (get) Token: 0x060164ED RID: 91373 RVA: 0x00889E43 File Offset: 0x00888043
		// (set) Token: 0x060164EE RID: 91374 RVA: 0x00889E4B File Offset: 0x0088804B
		public uint DialogHeight
		{
			get
			{
				return this.m_dialogHeight;
			}
			set
			{
				this.m_dialogHeight = value;
			}
		}

		// Token: 0x17006A92 RID: 27282
		// (get) Token: 0x060164EF RID: 91375 RVA: 0x00889E54 File Offset: 0x00888054
		protected virtual string NavigateUrl
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x17006A93 RID: 27283
		// (get) Token: 0x060164F0 RID: 91376 RVA: 0x00889E5B File Offset: 0x0088805B
		protected virtual string TypeName
		{
			get
			{
				return typeof(T).ToString();
			}
		}

		// Token: 0x17006A94 RID: 27284
		// (get) Token: 0x060164F1 RID: 91377
		public abstract string CurrentName { get; }

		// Token: 0x17006A95 RID: 27285
		// (get) Token: 0x060164F2 RID: 91378 RVA: 0x00889E6C File Offset: 0x0088806C
		// (set) Token: 0x060164F3 RID: 91379 RVA: 0x00889E74 File Offset: 0x00888074
		[Category("Appearance")]
		[DefaultValue(ContentDirection.NotSet)]
		internal ContentDirection NameDirection
		{
			get
			{
				return this.m_nameDirection;
			}
			set
			{
				this.m_nameDirection = value;
			}
		}

		// Token: 0x17006A96 RID: 27286
		// (get) Token: 0x060164F4 RID: 91380 RVA: 0x00889E80 File Offset: 0x00888080
		public T CurrentItem
		{
			get
			{
				if (this.m_currentItem == null || (this.m_currentItem.Equals(default(T)) && !string.IsNullOrEmpty(this.CurrentId)))
				{
					this.m_currentItem = this.GetItem();
				}
				return this.m_currentItem;
			}
		}

		// Token: 0x17006A97 RID: 27287
		// (get) Token: 0x060164F5 RID: 91381 RVA: 0x00889EDA File Offset: 0x008880DA
		protected virtual string Key
		{
			get
			{
				return "ItemId";
			}
		}

		// Token: 0x17006A98 RID: 27288
		// (get) Token: 0x060164F6 RID: 91382 RVA: 0x00889EE1 File Offset: 0x008880E1
		// (set) Token: 0x060164F7 RID: 91383 RVA: 0x00889EE9 File Offset: 0x008880E9
		public string[] RemoveQueryStringParameters
		{
			get
			{
				return this.m_removeQueryStringParameters;
			}
			set
			{
				this.m_removeQueryStringParameters = value;
			}
		}

		// Token: 0x17006A99 RID: 27289
		// (get) Token: 0x060164F8 RID: 91384 RVA: 0x00889EF4 File Offset: 0x008880F4
		// (set) Token: 0x060164F9 RID: 91385 RVA: 0x00889F27 File Offset: 0x00888127
		public bool UseDefaultSelection
		{
			get
			{
				object obj = this.ViewState["UseDefaultSelection"];
				if (obj == null)
				{
					return string.IsNullOrEmpty(this.ClearSelectionText);
				}
				return (bool)obj;
			}
			set
			{
				this.ViewState["UseDefaultSelection"] = value;
			}
		}

		// Token: 0x060164FA RID: 91386
		protected abstract T GetItem();

		// Token: 0x060164FB RID: 91387 RVA: 0x00889F40 File Offset: 0x00888140
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			if (!this.Page.IsPostBack)
			{
				if (this.CurrentItem != null)
				{
					T currentItem = this.CurrentItem;
					if (!currentItem.Equals(default(T)))
					{
						return;
					}
				}
				string idFromQueryString = this.IdFromQueryString;
				if (idFromQueryString != null)
				{
					this.CurrentId = idFromQueryString;
					return;
				}
				this.CurrentId = ContextSelector<T>.CookieCurrentId;
				if (this.CurrentItem != null)
				{
					T currentItem2 = this.CurrentItem;
					if (!currentItem2.Equals(default(T)))
					{
						return;
					}
				}
				if (this.UseDefaultSelection)
				{
					this.CurrentId = this.DefaultSelectionId();
				}
			}
		}

		// Token: 0x060164FC RID: 91388 RVA: 0x00889FF8 File Offset: 0x008881F8
		protected virtual string DefaultSelectionId()
		{
			return null;
		}

		// Token: 0x060164FD RID: 91389 RVA: 0x00889FFC File Offset: 0x008881FC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public void RaisePostBackEvent(string eventArgument)
		{
			if (SPUtility.StsCompareStrings(eventArgument, "_REDIRECT_ACTION"))
			{
				string text = SPAlternateUrl.ContextUri.AbsolutePath;
				string[] allKeys = this.Page.Request.QueryString.AllKeys;
				for (int i = 0; i < allKeys.Length; i++)
				{
					if (string.Compare(allKeys[i], this.Key, true, CultureInfo.InvariantCulture) != 0)
					{
						text = SPUtilityInternal.AppendQueryStringParameterToUrl(text, allKeys[i], this.Page.Request.QueryString[i]);
					}
				}
				string text2;
				if (this.CurrentItem != null)
				{
					text2 = SPUtilityInternal.AppendQueryStringParameterToUrl(this.NavigateUrl, this.Key, this.CurrentId);
				}
				else
				{
					text2 = this.NavigateUrl;
				}
				SPUtility.Redirect(SPUtilityInternal.AppendQueryStringParameterToUrl(text2, "ReturnSelectionPage", text), SPRedirectFlags.Default, this.Context);
			}
		}

		// Token: 0x060164FE RID: 91390 RVA: 0x0088A0C5 File Offset: 0x008882C5
		public void RefreshCurrentItem()
		{
			this.m_currentItem = this.GetItem();
		}

		// Token: 0x1400005B RID: 91
		// (add) Token: 0x060164FF RID: 91391 RVA: 0x0088A0D4 File Offset: 0x008882D4
		// (remove) Token: 0x06016500 RID: 91392 RVA: 0x0088A10C File Offset: 0x0088830C
		public event EventHandler ContextChange;

		// Token: 0x06016501 RID: 91393 RVA: 0x0088A141 File Offset: 0x00888341
		protected virtual void OnContextChange(EventArgs e)
		{
			if (this.ContextChange != null)
			{
				this.ContextChange(this, e);
			}
		}

		// Token: 0x17006A9A RID: 27290
		// (get) Token: 0x06016502 RID: 91394 RVA: 0x0088A158 File Offset: 0x00888358
		protected virtual string IdFromQueryString
		{
			get
			{
				return SPRequestParameterUtility.GetValue<string>(this.Page.Request, this.Key);
			}
		}

		// Token: 0x06016503 RID: 91395 RVA: 0x0088A170 File Offset: 0x00888370
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			this.DropDownMenu = new MenuTemplate();
			this.DropDownMenu.ID = "MenuTemplate";
			this.Controls.Add(this.DropDownMenu);
			this.MenuControl = new Menu();
			this.MenuControl.ClientIdOverride = SPUtility.GetNewIdPrefix(this.Context) + "_" + this.ID;
			this.MenuControl.TemplateId = "MenuTemplate";
			this.MenuControl.MenuFormat = MenuFormat.ArrowAlwaysVisible;
			this.MenuControl.AccessKey = SPResource.GetString("ContextSelectorAccessKey", new object[0]);
			this.Controls.Add(this.MenuControl);
			base.CreateChildControls();
		}

		// Token: 0x06016504 RID: 91396 RVA: 0x0088A228 File Offset: 0x00888428
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			if (this.AllowChange)
			{
				string text = "SelectContext_" + this.ID;
				string text2;
				if (this.CurrentItem != null)
				{
					text2 = SPUtilityInternal.AppendQueryStringParameterToUrl(this.NavigateUrl, this.Key, this.CurrentId);
				}
				else
				{
					text2 = this.NavigateUrl;
				}
				string @string = SPResource.GetString("ContextSelectorChange", new object[] { (this.TypeName != null) ? this.TypeName : string.Empty });
				this.ChangeItem = new MenuItemTemplate();
				this.ChangeItem.ID = "ContextSelectorChangeLink";
				this.ChangeItem.Text = @string;
				this.ChangeItem.MenuGroupId = 100;
				this.ChangeItem.Sequence = 100;
				this.DropDownMenu.Controls.Add(this.ChangeItem);
				if (this.CurrentItem != null && !string.IsNullOrEmpty(this.ClearSelectionText))
				{
					MenuItemTemplate menuItemTemplate = new MenuItemTemplate();
					menuItemTemplate.ID = "ContextSelectorClearLink";
					menuItemTemplate.Text = this.ClearSelectionText;
					menuItemTemplate.MenuGroupId = 100;
					menuItemTemplate.Sequence = 200;
					menuItemTemplate.ClientOnClickScript = string.Format(CultureInfo.InvariantCulture, "STSNavigate(StURLSetVar2(window.location.href, '{0}', ''));", new object[] { SPHttpUtility.EcmaScriptStringLiteralEncode(this.Key) });
					this.DropDownMenu.Controls.Add(menuItemTemplate);
				}
				if (this.AllowPopup)
				{
					if (!SPPageContentManager.IsClientScriptBlockRegistered(this.Page, typeof(ContextSelector<T>), text))
					{
						string text3 = string.Empty;
						if (this.RemoveQueryStringParameters != null)
						{
							foreach (string text4 in this.RemoveQueryStringParameters)
							{
								text3 += string.Format(CultureInfo.InvariantCulture, "strUrl = RemoveQueryParameterFromUrl(strUrl,'{0}');", new object[] { text4 });
							}
						}
						string text5 = string.Concat(new string[]
						{
							"\r\n                        function ",
							text,
							"(returnValue)\r\n                        {\r\n                            if (typeof(returnValue)!= 'undefined' && returnValue != '",
							SPHttpUtility.EcmaScriptStringLiteralEncode(this.CurrentId),
							"' ) \r\n                            {\r\n                                var strUrl = window.location.href;\r\n                                ",
							text3,
							"\r\n                                STSNavigate(StURLSetVar2(strUrl, '",
							SPHttpUtility.EcmaScriptStringLiteralEncode(this.Key),
							"' , returnValue));\r\n                            }\r\n                        }\r\n"
						});
						SPPageContentManager.RegisterClientScriptBlock(this.Page, typeof(ContextSelector<T>), text, text5);
					}
					string text6 = string.Format(CultureInfo.InvariantCulture, "commonShowModalDialog('{0}','resizable: yes; status: no; scroll: no; help: no; center: yes; dialogWidth : {1}pt; dialogHeight : {2}pt;',{3});", new object[]
					{
						SPHttpUtility.EcmaScriptStringLiteralEncode(text2),
						this.DialogWidth,
						this.DialogHeight,
						SPHttpUtility.EcmaScriptStringLiteralEncode(text)
					});
					this.ChangeItem.ClientOnClickScript = SPHttpUtility.NoEncode(text6);
					PickerDialog.RegisterPickerReturnValueHiddenFields(this.Page);
					return;
				}
				this.ChangeItem.ClientOnClickScript = this.Page.ClientScript.GetPostBackEventReference(this, "_REDIRECT_ACTION");
			}
		}

		// Token: 0x06016505 RID: 91397 RVA: 0x0088A520 File Offset: 0x00888720
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void RenderContents(HtmlTextWriter output)
		{
			output.Write(string.Concat(new string[]
			{
				"<table border=\"0\" cellpadding=\"0\" cellspacing=\"0\" style='margin-right: 4px'>\r\n                <tr>\r\n                  <td>&#160;</td>\r\n                  <td nowrap=\"nowrap\" class='",
				SPHttpUtility.HtmlEncode(this.TypeLabelCssClass),
				"'>",
				SPHttpUtility.HtmlEncode(this.TypeName),
				":</td>\r\n                  <td>&#160;</td>"
			}));
			string text = ((this.CurrentItem == null) ? this.NoSelectionText : this.CurrentName);
			if (this.AllowChange)
			{
				output.Write("<td nowrap=\"nowrap\"");
				if (!string.IsNullOrEmpty(this.TypeOuterCssClass))
				{
					output.Write(" class='" + SPHttpUtility.HtmlEncode(this.TypeOuterCssClass) + "' ");
				}
				output.Write(">");
				this.MenuControl.HoverCellActiveCssClass = this.HoverCellActiveCssClass;
				this.MenuControl.HoverCellInActiveCssClass = this.HoverCellInActiveCssClass;
				this.MenuControl.Text = text;
				this.MenuControl.TextDirection = this.NameDirection;
				this.MenuControl.RenderControl(output);
				this.DropDownMenu.RenderControl(output);
			}
			else
			{
				output.Write("<td class='{0}' nowrap=\"nowrap\" style='cursor:text'><nobr>", SPHttpUtility.HtmlEncode(this.HoverCellInActiveCssClass));
				if (this.NameDirection != ContentDirection.NotSet)
				{
					output.Write("<span dir=\"{0}\">", (this.NameDirection == ContentDirection.LeftToRight) ? "ltr" : "rtl");
				}
				output.Write(SPHttpUtility.HtmlEncode(text));
				if (this.NameDirection != ContentDirection.NotSet)
				{
					output.Write("</span>");
				}
				output.Write("</nobr>");
			}
			output.Write("</td></tr></table>");
		}

		// Token: 0x06016506 RID: 91398 RVA: 0x0088A6AA File Offset: 0x008888AA
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void Dispose()
		{
			this.ReleaseCurrentItem();
			GC.SuppressFinalize(this);
			base.Dispose();
		}

		// Token: 0x06016507 RID: 91399 RVA: 0x0088A6C0 File Offset: 0x008888C0
		private void ReleaseCurrentItem()
		{
			if (this.m_currentItem != null && !this.m_currentItem.Equals(default(T)))
			{
				IDisposable disposable = this.m_currentItem as IDisposable;
				if (disposable != null)
				{
					disposable.Dispose();
				}
				this.m_currentItem = default(T);
			}
		}

		// Token: 0x06016508 RID: 91400 RVA: 0x0088A721 File Offset: 0x00888921
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnUnload(EventArgs e)
		{
			this.ReleaseCurrentItem();
			base.OnUnload(e);
		}

		// Token: 0x0400E3F5 RID: 58357
		private const string CURRENT_ID = "CurrentId";

		// Token: 0x0400E3F6 RID: 58358
		private const string CHANGE_LINK_ID = "ContextSelectorChangeLink";

		// Token: 0x0400E3F7 RID: 58359
		private const string CLEAR_LINK_ID = "ContextSelectorClearLink";

		// Token: 0x0400E3F8 RID: 58360
		private const string MENU_TEMPLATE_ID = "MenuTemplate";

		// Token: 0x0400E3F9 RID: 58361
		private const string REDIRECT_ACTION = "_REDIRECT_ACTION";

		// Token: 0x0400E3FA RID: 58362
		protected Menu MenuControl;

		// Token: 0x0400E3FB RID: 58363
		protected MenuTemplate DropDownMenu;

		// Token: 0x0400E3FC RID: 58364
		protected MenuItemTemplate ChangeItem;

		// Token: 0x0400E3FD RID: 58365
		private string m_currentId;

		// Token: 0x0400E3FE RID: 58366
		private string clearSelectionText;

		// Token: 0x0400E3FF RID: 58367
		private string typeLabelCssClass = "ms-authoringcontrols";

		// Token: 0x0400E400 RID: 58368
		private string typeOuterCssClass = "ms-viewselector";

		// Token: 0x0400E401 RID: 58369
		private string hoverCellActiveCssClass = "ms-viewselectorhover";

		// Token: 0x0400E402 RID: 58370
		private string hoverCellInActiveCssClass = "ms-viewselector";

		// Token: 0x0400E403 RID: 58371
		private uint m_dialogWidth = 550U;

		// Token: 0x0400E404 RID: 58372
		private uint m_dialogHeight = 400U;

		// Token: 0x0400E405 RID: 58373
		private ContentDirection m_nameDirection;

		// Token: 0x0400E406 RID: 58374
		private T m_currentItem = default(T);

		// Token: 0x0400E407 RID: 58375
		private string[] m_removeQueryStringParameters;
	}
}
