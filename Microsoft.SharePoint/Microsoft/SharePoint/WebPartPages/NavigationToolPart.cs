using System;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002E9B RID: 11931
	internal sealed class NavigationToolPart : ToolPart
	{
		// Token: 0x0601CDC2 RID: 118210 RVA: 0x009DB987 File Offset: 0x009D9B87
		public NavigationToolPart(SPMenuCollection.MenuName ParentMenuName)
		{
			this._parentMenuName = ParentMenuName;
			this.Title = SPMenuCollection.GetTitle(ParentMenuName);
			this.ChromeType = PartChromeType.None;
		}

		// Token: 0x0601CDC3 RID: 118211 RVA: 0x009DB9A9 File Offset: 0x009D9BA9
		internal NavigationToolPart(SPMenuCollection.MenuName ParentMenuName, bool AddSeparator)
			: this(ParentMenuName)
		{
			this._addSeparator = AddSeparator;
		}

		// Token: 0x0601CDC4 RID: 118212 RVA: 0x009DB9B9 File Offset: 0x009D9BB9
		internal NavigationToolPart(SPMenuCollection.MenuName ParentMenuName, WebPart ParentWebPart)
			: this(ParentMenuName)
		{
			this._parentWebPart = ParentWebPart;
		}

		// Token: 0x0601CDC5 RID: 118213 RVA: 0x009DB9CC File Offset: 0x009D9BCC
		protected override void RenderToolPart(HtmlTextWriter output)
		{
			if (this._addSeparator)
			{
				output.Write("<div style='width:100%' class='UserDottedLine' ></div>");
			}
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionHead", false);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			output.AddAttribute(HtmlTextWriterAttribute.Class, "ms-bold", false);
			output.RenderBeginTag(HtmlTextWriterTag.Span);
			output.Write(SPHttpUtility.HtmlEncode(this.Title));
			output.RenderEndTag();
			output.RenderEndTag();
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionBody", false);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			if (this._parentMenuName == SPMenuCollection.MenuName.WebPart && this._parentWebPart != null)
			{
				SPWebPartManager spwebPartManager = WebPartManager.GetCurrentWebPartManager(this.Page) as SPWebPartManager;
				Menu menu;
				if (this._parentWebPart.Zone != null)
				{
					SPAttachedProperty spattachedProperty = ((spwebPartManager == null) ? null : spwebPartManager.AttachedProperties.Get(this._parentWebPart, SPChrome.ChromeSettingsLabel));
					SPChromeSettings spchromeSettings = ((spattachedProperty == null) ? null : ((SPChromeSettings)spattachedProperty.Value));
					SPChrome spchrome = ((WebPartZone)this._parentWebPart.Zone).WebPartChrome as SPChrome;
					menu = spchrome.GetMenu(this._parentWebPart, spchromeSettings, true);
				}
				else
				{
					SPChrome.SPChromeHelper spchromeHelper = new SPChrome.SPChromeHelper(null, spwebPartManager, base.Web, false);
					menu = spchromeHelper.GetMenu(this._parentWebPart, null, true);
				}
				menu.RenderAsNavigation(output, this._parentWebPart);
			}
			else
			{
				SPMenuCollection.Render(this._parentMenuName, output, false, base.WebPartManager as SPWebPartManager, null);
			}
			output.RenderEndTag();
			this.RenderChildren(output);
		}

		// Token: 0x0601CDC6 RID: 118214 RVA: 0x009DBB34 File Offset: 0x009D9D34
		public override void ApplyChanges()
		{
		}

		// Token: 0x04018079 RID: 98425
		private SPMenuCollection.MenuName _parentMenuName;

		// Token: 0x0401807A RID: 98426
		private WebPart _parentWebPart;

		// Token: 0x0401807B RID: 98427
		private bool _addSeparator;
	}
}
