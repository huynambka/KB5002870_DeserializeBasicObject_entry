using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002EF6 RID: 12022
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class SPEditorPartChrome : EditorPartChrome
	{
		// Token: 0x0601D180 RID: 119168 RVA: 0x009F6F70 File Offset: 0x009F5170
		public SPEditorPartChrome(ToolPane toolPane, WebPartManager webPartManager, SPWeb web)
			: base(toolPane)
		{
			this._toolPane = toolPane;
			this._spWebPartManager = webPartManager as SPWebPartManager;
		}

		// Token: 0x17009655 RID: 38485
		// (get) Token: 0x0601D181 RID: 119169 RVA: 0x009F6F8C File Offset: 0x009F518C
		internal BrowserType BrowserType
		{
			get
			{
				return SmartControl.GetBrowserType(this._spWebPartManager);
			}
		}

		// Token: 0x17009656 RID: 38486
		// (get) Token: 0x0601D182 RID: 119170 RVA: 0x009F6F99 File Offset: 0x009F5199
		private string ChromeStateFieldName
		{
			get
			{
				return this.DomObjectID + "ChromeState";
			}
		}

		// Token: 0x17009657 RID: 38487
		// (get) Token: 0x0601D183 RID: 119171 RVA: 0x009F6FAB File Offset: 0x009F51AB
		private string FrameAttributeName
		{
			get
			{
				return this.DomObjectID + "Chrome";
			}
		}

		// Token: 0x17009658 RID: 38488
		// (get) Token: 0x0601D184 RID: 119172 RVA: 0x009F6FBD File Offset: 0x009F51BD
		private string ExpandCollapseAnchorName
		{
			get
			{
				return this.DomObjectID + "_ANCHOR";
			}
		}

		// Token: 0x17009659 RID: 38489
		// (get) Token: 0x0601D185 RID: 119173 RVA: 0x009F6FCF File Offset: 0x009F51CF
		private string ExpandCollapseImgName
		{
			get
			{
				return this.DomObjectID + "_IMAGE";
			}
		}

		// Token: 0x1700965A RID: 38490
		// (get) Token: 0x0601D186 RID: 119174 RVA: 0x009F6FE1 File Offset: 0x009F51E1
		private string ExpandCollapseImgAnchorName
		{
			get
			{
				return this.DomObjectID + "_IMAGEANCHOR";
			}
		}

		// Token: 0x1700965B RID: 38491
		// (get) Token: 0x0601D187 RID: 119175 RVA: 0x009F6FF3 File Offset: 0x009F51F3
		internal string DomObjectID
		{
			get
			{
				return "ToolPart" + this.m_editorChromeSettings.ClientID;
			}
		}

		// Token: 0x0601D188 RID: 119176 RVA: 0x009F700A File Offset: 0x009F520A
		public override void PerformPreRender()
		{
		}

		// Token: 0x0601D189 RID: 119177 RVA: 0x009F700C File Offset: 0x009F520C
		private bool GetEffectiveIsMinimized()
		{
			return this._effectiveChromeState == PartChromeState.Minimized;
		}

		// Token: 0x0601D18A RID: 119178 RVA: 0x009F7018 File Offset: 0x009F5218
		private void SetupForRender()
		{
			if (this.BrowserType == BrowserType.Type1)
			{
				string value = SPRequestParameterUtility.GetValue<string>(this._spWebPartManager.Page.Request, this.ChromeStateFieldName, SPRequestParameterSource.Form);
				bool flag = false;
				PartChromeState partChromeState = PartChromeState.Normal;
				if (value != null)
				{
					try
					{
						partChromeState = (PartChromeState)Enum.Parse(typeof(PartChromeState), value, true);
						flag = true;
					}
					catch (ArgumentException)
					{
					}
				}
				this._effectiveChromeState = (flag ? partChromeState : this.m_editorChromeSettings.ChromeState);
				SPPageContentManager.RegisterHiddenField(this._spWebPartManager.Page, this.ChromeStateFieldName, SPHttpUtility.NoEncode(this._effectiveChromeState.ToString()));
			}
		}

		// Token: 0x0601D18B RID: 119179 RVA: 0x009F70C4 File Offset: 0x009F52C4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void RenderPartContents(HtmlTextWriter output, EditorPart editorPart)
		{
			this.RenderPartContents(output, new SPEditorChromeEditorPartSettings(editorPart));
		}

		// Token: 0x0601D18C RID: 119180 RVA: 0x009F70D3 File Offset: 0x009F52D3
		public override void RenderEditorPart(HtmlTextWriter output, EditorPart editorPart)
		{
			if (editorPart == null)
			{
				throw new ArgumentNullException("editorPart");
			}
			this.RenderPartContents(output, editorPart);
		}

		// Token: 0x0601D18D RID: 119181 RVA: 0x009F70EB File Offset: 0x009F52EB
		internal void RenderPartContents(HtmlTextWriter output, SPEditorChromeEditorPartSettings editorChromSettings)
		{
			this.m_editorChromeSettings = editorChromSettings;
			this.SetupForRender();
			this.RenderInternal(output);
		}

		// Token: 0x0601D18E RID: 119182 RVA: 0x009F7104 File Offset: 0x009F5304
		private void RenderFrameTypeStandard(HtmlTextWriter writer)
		{
			SmartControl.RenderBeginTable(writer, "ms-TPBorder", "0");
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-TPHeader", false);
			writer.RenderBeginTag(HtmlTextWriterTag.Tr);
			this.RenderTitleTd(writer);
			this.RenderMinMaxTd(writer, "images/TPMin1.gif", "images/TPMax1.gif", this.m_editorChromeSettings.Title);
			writer.RenderEndTag();
			this.RenderFrameStateAttributes(writer);
			writer.AddAttribute(HtmlTextWriterAttribute.Id, this.FrameAttributeName);
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-WPBorder", false);
			writer.RenderBeginTag(HtmlTextWriterTag.Tr);
			this.RenderToolPartInTd(writer);
			writer.RenderEndTag();
			writer.RenderEndTag();
		}

		// Token: 0x0601D18F RID: 119183 RVA: 0x009F719E File Offset: 0x009F539E
		private void RenderToolPartInTd(HtmlTextWriter writer)
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Colspan, "2");
			writer.AddAttribute("class", "ms-TPSectionTD");
			writer.RenderBeginTag(HtmlTextWriterTag.Td);
			this.RenderToolPartInDiv(writer);
			writer.RenderEndTag();
		}

		// Token: 0x0601D190 RID: 119184 RVA: 0x009F71D4 File Offset: 0x009F53D4
		private void RenderToolPartInDiv(HtmlTextWriter writer)
		{
			writer.Write("<div id=\"" + this.DomObjectID + "\"");
			if (this.m_editorChromeSettings.UseDefaultStyles)
			{
				writer.Write(" class=\"ms-TPBody\"");
			}
			writer.Write(">");
			this.m_editorChromeSettings.RenderControl(writer);
			writer.Write("</div>");
		}

		// Token: 0x0601D191 RID: 119185 RVA: 0x009F7238 File Offset: 0x009F5438
		private void RenderOnCollapseExpand(HtmlTextWriter writer, string title)
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Onclick, string.Concat(new string[]
			{
				"javascript:MSOLayout_MinimizeRestoreToolPart('",
				this.DomObjectID,
				"', '",
				SPHttpUtility.EcmaScriptStringLiteralEncode(title),
				"', '",
				this.ExpandCollapseImgName,
				"', '",
				this.ExpandCollapseAnchorName,
				"', '",
				this.ExpandCollapseImgAnchorName,
				"');return false;"
			}), false);
			writer.AddAttribute("onkeydown", "WebPartMenuKeyboardClick(this, 13, 32, event);", false);
			writer.AddStyleAttribute("cursor", "hand");
		}

		// Token: 0x0601D192 RID: 119186 RVA: 0x009F72DC File Offset: 0x009F54DC
		private void RenderTitleTd(HtmlTextWriter writer)
		{
			writer.AddStyleAttribute("width", "100%");
			writer.AddAttribute("class", "ms-TPSubHeader");
			writer.AddAttribute(HtmlTextWriterAttribute.Title, SPHttpUtility.HtmlEncode(this.m_editorChromeSettings.Title), false);
			if (this.m_editorChromeSettings.AllowMinimize && this.BrowserType == BrowserType.Type1)
			{
				this.RenderOnCollapseExpand(writer, this.m_editorChromeSettings.Title);
			}
			writer.AddAttribute(HtmlTextWriterAttribute.Id, this.ExpandCollapseAnchorName);
			writer.RenderBeginTag(HtmlTextWriterTag.Td);
			int num = (this._toolPane.InCustomToolPane ? 160 : 200);
			if (this._toolPane.ToolPaneMaximized)
			{
				num += Utility.ChangeInToolPaneWidthWhenMaximized;
			}
			writer.AddStyleAttribute("width", num + "px");
			writer.AddStyleAttribute("text-overflow", "ellipsis");
			writer.AddStyleAttribute("overflow", "hidden");
			writer.AddAttribute("class", "ms-TPTitle");
			writer.AddAttribute(Utility.ToolpaneWidenAttribute, "true", false);
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
			SmartControl.RenderTitle(this._spWebPartManager, writer, SPHttpUtility.HtmlEncode(this.m_editorChromeSettings.Title), string.Empty, string.Empty);
			writer.RenderEndTag();
			writer.RenderEndTag();
		}

		// Token: 0x0601D193 RID: 119187 RVA: 0x009F7424 File Offset: 0x009F5624
		private void RenderMinMaxTd(HtmlTextWriter writer, string imageMin, string imageMax, string partTitle)
		{
			if (this.m_editorChromeSettings.AllowMinimize && this.BrowserType == BrowserType.Type1)
			{
				string text = imageMin;
				string text2 = WebPartPageResource.GetString("CollapseToolPart", new object[] { partTitle });
				if (this.GetEffectiveIsMinimized())
				{
					text2 = WebPartPageResource.GetString("ExpandToolPart", new object[] { partTitle });
					text = imageMax;
				}
				string text3 = SPHttpUtility.HtmlEncode(text2);
				writer.AddAttribute("class", "ms-TPMinMaxTD");
				writer.RenderBeginTag(HtmlTextWriterTag.Td);
				writer.AddAttribute(HtmlTextWriterAttribute.Href, "#", false);
				this.RenderOnCollapseExpand(writer, partTitle);
				writer.AddAttribute(HtmlTextWriterAttribute.Title, text3, false);
				writer.AddAttribute(HtmlTextWriterAttribute.Align, "right");
				writer.AddAttribute(HtmlTextWriterAttribute.Id, this.ExpandCollapseImgAnchorName);
				writer.AddStyleAttribute("padding", "2px");
				writer.AddStyleAttribute("padding-right", "10px");
				writer.RenderBeginTag(HtmlTextWriterTag.A);
				writer.AddAttribute(HtmlTextWriterAttribute.Src, SPHttpUtility.NoEncode(Utility.MakeLayoutsRootServerRelative(text)), false);
				writer.AddAttribute(HtmlTextWriterAttribute.Alt, text3, false);
				writer.AddAttribute(HtmlTextWriterAttribute.Name, this.ExpandCollapseImgName);
				writer.AddStyleAttribute("border", "0px");
				writer.RenderBeginTag(HtmlTextWriterTag.Img);
				writer.RenderEndTag();
				writer.RenderEndTag();
				writer.RenderEndTag();
			}
		}

		// Token: 0x0601D194 RID: 119188 RVA: 0x009F7561 File Offset: 0x009F5761
		private void RenderFrameStateAttributes(HtmlTextWriter writer)
		{
			if (this.BrowserType == BrowserType.Type1)
			{
				SmartControl.RenderDisplayNone(writer, this.GetEffectiveIsMinimized());
			}
		}

		// Token: 0x0601D195 RID: 119189 RVA: 0x009F7578 File Offset: 0x009F5778
		internal void RenderInternal(HtmlTextWriter writer)
		{
			switch (this.m_editorChromeSettings.ChromeType)
			{
			case PartChromeType.Default:
			case PartChromeType.TitleAndBorder:
			case PartChromeType.TitleOnly:
			case PartChromeType.BorderOnly:
				this.RenderFrameTypeStandard(writer);
				return;
			case PartChromeType.None:
				this.RenderToolPartInDiv(writer);
				return;
			default:
				return;
			}
		}

		// Token: 0x04018768 RID: 100200
		private ToolPane _toolPane;

		// Token: 0x04018769 RID: 100201
		private SPWebPartManager _spWebPartManager;

		// Token: 0x0401876A RID: 100202
		private SPEditorChromeEditorPartSettings m_editorChromeSettings;

		// Token: 0x0401876B RID: 100203
		private PartChromeState _effectiveChromeState;
	}
}
