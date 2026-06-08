using System;
using System.Web.UI.WebControls.WebParts;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002EE8 RID: 12008
	public sealed class SPChromeSettings
	{
		// Token: 0x0601D097 RID: 118935 RVA: 0x009F2E25 File Offset: 0x009F1025
		public SPChromeSettings(WebPart part, SPChrome spChrome)
		{
			this._part = part;
			this._spChrome = spChrome;
		}

		// Token: 0x17009605 RID: 38405
		// (get) Token: 0x0601D098 RID: 118936 RVA: 0x009F2E3B File Offset: 0x009F103B
		public Menu Menu
		{
			get
			{
				this._menuAccessed = true;
				if (this._menu == null)
				{
					this._menu = this._spChrome._spChromeHelper.GetMenuToRender(this._part, true);
				}
				return this._menu;
			}
		}

		// Token: 0x17009606 RID: 38406
		// (get) Token: 0x0601D099 RID: 118937 RVA: 0x009F2E6F File Offset: 0x009F106F
		// (set) Token: 0x0601D09A RID: 118938 RVA: 0x009F2E77 File Offset: 0x009F1077
		public bool UseDefaultStyles
		{
			get
			{
				return this._useDefaultStyles;
			}
			set
			{
				this._useDefaultStyles = value;
				this._useDefaultStylesSet = true;
			}
		}

		// Token: 0x17009607 RID: 38407
		// (get) Token: 0x0601D09B RID: 118939 RVA: 0x009F2E87 File Offset: 0x009F1087
		// (set) Token: 0x0601D09C RID: 118940 RVA: 0x009F2E8F File Offset: 0x009F108F
		public bool OverflowAuto
		{
			get
			{
				return this._overflowAuto;
			}
			set
			{
				this._overflowAuto = value;
				this._overflowAutoSet = true;
			}
		}

		// Token: 0x0401870F RID: 100111
		private WebPart _part;

		// Token: 0x04018710 RID: 100112
		private SPChrome _spChrome;

		// Token: 0x04018711 RID: 100113
		private Menu _menu;

		// Token: 0x04018712 RID: 100114
		internal bool _menuAccessed;

		// Token: 0x04018713 RID: 100115
		private bool _useDefaultStyles;

		// Token: 0x04018714 RID: 100116
		internal bool _useDefaultStylesSet;

		// Token: 0x04018715 RID: 100117
		private bool _overflowAuto;

		// Token: 0x04018716 RID: 100118
		internal bool _overflowAutoSet;
	}
}
