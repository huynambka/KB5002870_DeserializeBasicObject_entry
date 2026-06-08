using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002C9D RID: 11421
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class HtcMenu : Control
	{
		// Token: 0x170090BB RID: 37051
		// (get) Token: 0x0601BB9F RID: 113567 RVA: 0x0096E21F File Offset: 0x0096C41F
		public HtcMenuItemCollection MenuChildren
		{
			get
			{
				return this._menuChildren;
			}
		}

		// Token: 0x170090BC RID: 37052
		// (get) Token: 0x0601BBA0 RID: 113568 RVA: 0x0096E227 File Offset: 0x0096C427
		// (set) Token: 0x0601BBA1 RID: 113569 RVA: 0x0096E22F File Offset: 0x0096C42F
		public string MenuID
		{
			get
			{
				return this._menuID;
			}
			set
			{
				this._menuID = value;
			}
		}

		// Token: 0x170090BD RID: 37053
		// (get) Token: 0x0601BBA2 RID: 113570 RVA: 0x0096E238 File Offset: 0x0096C438
		// (set) Token: 0x0601BBA3 RID: 113571 RVA: 0x0096E240 File Offset: 0x0096C440
		public string Title
		{
			get
			{
				return this._title;
			}
			set
			{
				this._title = value;
			}
		}

		// Token: 0x170090BE RID: 37054
		// (get) Token: 0x0601BBA4 RID: 113572 RVA: 0x0096E249 File Offset: 0x0096C449
		// (set) Token: 0x0601BBA5 RID: 113573 RVA: 0x0096E251 File Offset: 0x0096C451
		public string Caption
		{
			get
			{
				return this._caption;
			}
			set
			{
				this._caption = value;
			}
		}

		// Token: 0x170090BF RID: 37055
		// (get) Token: 0x0601BBA6 RID: 113574 RVA: 0x0096E25A File Offset: 0x0096C45A
		// (set) Token: 0x0601BBA7 RID: 113575 RVA: 0x0096E262 File Offset: 0x0096C462
		public bool LargeIconMode
		{
			get
			{
				return this._largeIconMode;
			}
			set
			{
				this._largeIconMode = value;
			}
		}

		// Token: 0x170090C0 RID: 37056
		// (get) Token: 0x0601BBA8 RID: 113576 RVA: 0x0096E26B File Offset: 0x0096C46B
		// (set) Token: 0x0601BBA9 RID: 113577 RVA: 0x0096E273 File Offset: 0x0096C473
		public string Type
		{
			get
			{
				return this._type;
			}
			set
			{
				this._type = value;
			}
		}

		// Token: 0x0601BBAA RID: 113578 RVA: 0x0096E27C File Offset: 0x0096C47C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void AddParsedSubObject(object obj)
		{
			HtcMenuItem htcMenuItem = obj as HtcMenuItem;
			if (htcMenuItem != null)
			{
				this.AddChild(htcMenuItem);
			}
		}

		// Token: 0x0601BBAB RID: 113579 RVA: 0x0096E29A File Offset: 0x0096C49A
		public void AddChild(HtcMenuItem NewMenuItem)
		{
			this._menuChildren.Add(NewMenuItem);
		}

		// Token: 0x0601BBAC RID: 113580 RVA: 0x0096E2A8 File Offset: 0x0096C4A8
		public void ResetMenuList()
		{
			this._menuChildren.Clear();
		}

		// Token: 0x0601BBAD RID: 113581 RVA: 0x0096E2B5 File Offset: 0x0096C4B5
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
			if (HtcMenu.FMenuSupportedOnBrowser(this.Context))
			{
				this.RenderAsPopup(output, false);
			}
		}

		// Token: 0x0601BBAE RID: 113582 RVA: 0x0096E2CC File Offset: 0x0096C4CC
		public void RenderAsPopup(HtmlTextWriter output, bool isSubMenu)
		{
			string text = ((this._menuID != null && this._menuID.Length > 0) ? this._menuID : this.ClientID);
			HtcMenu.RenderPopupBeginTag(output, isSubMenu, text, this._type, this._largeIconMode);
			int i = 0;
			int count = this._menuChildren.Count;
			while (i < count)
			{
				this._menuChildren.Item(i).RenderAsPopup(output);
				i++;
			}
			HtcMenu.RenderPopupEndTag(output, isSubMenu);
		}

		// Token: 0x0601BBAF RID: 113583 RVA: 0x0096E344 File Offset: 0x0096C544
		public static void RenderPopupBeginTag(HtmlTextWriter output, bool isSubMenu, string menuID, string type, bool largeIconMode)
		{
			if (!isSubMenu)
			{
				if (menuID != null && menuID.Length > 0)
				{
					output.AddAttribute(HtmlTextWriterAttribute.Id, menuID);
				}
				if (type != null && type.Length > 0)
				{
					output.AddAttribute("type", type);
				}
				if (largeIconMode)
				{
					output.AddAttribute("largeiconmode", "true");
				}
				output.AddAttribute(HtmlTextWriterAttribute.Class, "ms-hide");
				output.RenderBeginTag("menu");
			}
		}

		// Token: 0x0601BBB0 RID: 113584 RVA: 0x0096E3AD File Offset: 0x0096C5AD
		public static void RenderPopupBeginTag(HtmlTextWriter output, bool isSubMenu, string menuID)
		{
			HtcMenu.RenderPopupBeginTag(output, isSubMenu, menuID, null, false);
		}

		// Token: 0x0601BBB1 RID: 113585 RVA: 0x0096E3B9 File Offset: 0x0096C5B9
		public static void RenderPopupEndTag(HtmlTextWriter output, bool isSubMenu)
		{
			if (!isSubMenu)
			{
				output.RenderEndTag();
			}
		}

		// Token: 0x0601BBB2 RID: 113586 RVA: 0x0096E3C4 File Offset: 0x0096C5C4
		public static bool FMenuSupportedOnBrowser(HttpContext context)
		{
			if (context == null)
			{
				context = HttpContext.Current;
			}
			bool flag = false;
			if (context != null)
			{
				HttpRequest request = context.Request;
				if (request != null)
				{
					HttpBrowserCapabilities browser = request.Browser;
					if (browser != null)
					{
						string browser2 = browser.Browser;
						double num = 0.0;
						try
						{
							num = (double)browser.MajorVersion;
						}
						catch (ArgumentException)
						{
						}
						if (string.Compare(browser2, "IE", true, CultureInfo.InvariantCulture) == 0)
						{
							flag = num >= 5.5;
						}
						else if (string.Compare(browser2, "Opera", true, CultureInfo.InvariantCulture) == 0)
						{
							flag = false;
						}
						else
						{
							BrowserType browserType = Utility.GetBrowserType(context);
							flag = browserType == BrowserType.Type1 || browserType == BrowserType.Type2;
						}
					}
				}
			}
			return flag;
		}

		// Token: 0x04015239 RID: 86585
		protected HtcMenuItemCollection _menuChildren = new HtcMenuItemCollection();

		// Token: 0x0401523A RID: 86586
		protected string _menuID;

		// Token: 0x0401523B RID: 86587
		protected string _title;

		// Token: 0x0401523C RID: 86588
		protected string _caption;

		// Token: 0x0401523D RID: 86589
		protected string _type;

		// Token: 0x0401523E RID: 86590
		protected bool _largeIconMode;
	}
}
