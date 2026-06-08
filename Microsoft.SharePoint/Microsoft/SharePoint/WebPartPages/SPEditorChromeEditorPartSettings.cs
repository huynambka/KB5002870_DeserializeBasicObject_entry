using System;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002EF5 RID: 12021
	[Serializable]
	internal class SPEditorChromeEditorPartSettings
	{
		// Token: 0x0601D176 RID: 119158 RVA: 0x009F6E88 File Offset: 0x009F5088
		internal SPEditorChromeEditorPartSettings()
		{
			this.m_useDefaultStyles = true;
			this.m_allowMinimize = true;
		}

		// Token: 0x0601D177 RID: 119159 RVA: 0x009F6EA0 File Offset: 0x009F50A0
		internal SPEditorChromeEditorPartSettings(EditorPart editorPart)
			: this()
		{
			this.m_editorPart = editorPart;
			this.m_title = editorPart.Title;
			this.m_clientID = editorPart.ClientID;
			this.m_chromeType = editorPart.ChromeType;
			this.m_chromeState = editorPart.ChromeState;
			ToolPart toolPart = editorPart as ToolPart;
			if (toolPart != null)
			{
				this.m_useDefaultStyles = toolPart.UseDefaultStyles;
				this.m_allowMinimize = toolPart.AllowMinimize;
			}
		}

		// Token: 0x0601D178 RID: 119160 RVA: 0x009F6F0C File Offset: 0x009F510C
		internal void SetRenderHtml(string renderHtml)
		{
			this.m_renderHtml = renderHtml;
		}

		// Token: 0x1700964F RID: 38479
		// (get) Token: 0x0601D179 RID: 119161 RVA: 0x009F6F15 File Offset: 0x009F5115
		internal string Title
		{
			get
			{
				return this.m_title;
			}
		}

		// Token: 0x17009650 RID: 38480
		// (get) Token: 0x0601D17A RID: 119162 RVA: 0x009F6F1D File Offset: 0x009F511D
		internal string ClientID
		{
			get
			{
				return this.m_clientID;
			}
		}

		// Token: 0x17009651 RID: 38481
		// (get) Token: 0x0601D17B RID: 119163 RVA: 0x009F6F25 File Offset: 0x009F5125
		internal PartChromeType ChromeType
		{
			get
			{
				return this.m_chromeType;
			}
		}

		// Token: 0x17009652 RID: 38482
		// (get) Token: 0x0601D17C RID: 119164 RVA: 0x009F6F2D File Offset: 0x009F512D
		internal PartChromeState ChromeState
		{
			get
			{
				return this.m_chromeState;
			}
		}

		// Token: 0x17009653 RID: 38483
		// (get) Token: 0x0601D17D RID: 119165 RVA: 0x009F6F35 File Offset: 0x009F5135
		internal bool UseDefaultStyles
		{
			get
			{
				return this.m_useDefaultStyles;
			}
		}

		// Token: 0x17009654 RID: 38484
		// (get) Token: 0x0601D17E RID: 119166 RVA: 0x009F6F3D File Offset: 0x009F513D
		internal bool AllowMinimize
		{
			get
			{
				return this.m_allowMinimize;
			}
		}

		// Token: 0x0601D17F RID: 119167 RVA: 0x009F6F45 File Offset: 0x009F5145
		internal void RenderControl(HtmlTextWriter writer)
		{
			if (this.m_renderHtml != null)
			{
				writer.Write(this.m_renderHtml);
				return;
			}
			if (this.m_editorPart != null)
			{
				this.m_editorPart.RenderControl(writer);
			}
		}

		// Token: 0x04018760 RID: 100192
		[NonSerialized]
		private EditorPart m_editorPart;

		// Token: 0x04018761 RID: 100193
		private string m_title;

		// Token: 0x04018762 RID: 100194
		private string m_clientID;

		// Token: 0x04018763 RID: 100195
		private PartChromeType m_chromeType;

		// Token: 0x04018764 RID: 100196
		private bool m_useDefaultStyles;

		// Token: 0x04018765 RID: 100197
		private bool m_allowMinimize;

		// Token: 0x04018766 RID: 100198
		private PartChromeState m_chromeState;

		// Token: 0x04018767 RID: 100199
		private string m_renderHtml;
	}
}
