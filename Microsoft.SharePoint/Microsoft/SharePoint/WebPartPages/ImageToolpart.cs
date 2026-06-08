using System;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002E31 RID: 11825
	internal sealed class ImageToolpart : FrameworkClassesToolPart
	{
		// Token: 0x0601C976 RID: 117110 RVA: 0x009C1DD1 File Offset: 0x009BFFD1
		public ImageToolpart()
		{
			this.Title = WebPartPageResource.GetString("ImageToolPartCaption");
		}

		// Token: 0x1700947F RID: 38015
		// (get) Token: 0x0601C977 RID: 117111 RVA: 0x009C1DE9 File Offset: 0x009BFFE9
		private string BuilderFunctionCall
		{
			get
			{
				if (Utility.CheckForCustomToolpane(this.Page))
				{
					return "javascript:MsoImageToolpartBackgroundColorBuilder(null);event.returnValue=false; event.cancelBubble=true;";
				}
				return "javascript:MsoImageToolpartBackgroundColorBuilder('" + SPHttpUtility.EcmaScriptStringLiteralEncode(Utility.MakeLayoutsLangRootServerRelative("selcolor.htm")) + "');event.returnValue=false; event.cancelBubble=true;";
			}
		}

		// Token: 0x17009480 RID: 38016
		// (get) Token: 0x0601C978 RID: 117112 RVA: 0x009C1E1C File Offset: 0x009C001C
		private string BackgroundColorBuilderButtons
		{
			get
			{
				return string.Format("<table cellspacing=\"0\" cellpadding=\"0\"><tr onselectstart=\"javascript:event.returnValue=false; event.cancelBubble=true;\"><td title=\"{7}\" onclick=\"{2}\" onkeydown=\"{5}\" style=\"border-style:solid;border-width:1px;border-color:inactivecaption;background-color:window;cursor:hand\"><a id=\"{1}\" href=\"#\" title=\"{7}\" onclick=\"{2}\" onkeydown=\"{5}\" style=\"display:inline-block;background-color:{0};height:16px;width:150px;text-align:center;border-style:solid;border-width:2px;border-color:window\">{6}</a></td><td>&#160;</td><td><img alt=\"{8}\" title=\"{8}\" id=\"{3}\" src=\"{4}\" onkeydown=\"{5}\" onclick=\"{2}\"style=\"position:relative;top:0;border-style:solid;border-width:1;border-color:inactivecaption;background-color:buttonface;width:20;height:20;\" /></td></tr></table>", new object[]
				{
					SPHttpUtility.HtmlEncode(this.m_backgroundColorValue),
					SPHttpUtility.HtmlEncode("MsoImageToolpartbackgroundColorDisplay"),
					SPHttpUtility.NoEncode(this.BuilderFunctionCall),
					SPHttpUtility.HtmlEncode("MsoImageToolpartbackgroundColorBuilderButton"),
					SPHttpUtility.NoEncode(Utility.MakeLayoutsRootServerRelative("images/bgcolor.gif")),
					SPHttpUtility.NoEncode("javascript:if(event.keyCode==32 || event.keyCode==13) {this.click(); event.returnValue=false; event.cancelBubble=true;}"),
					(string.Compare(this.m_backgroundColorValue, "transparent", true, CultureInfo.CurrentUICulture) == 0) ? SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("TransparentLiteral")) : string.Empty,
					SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("BackgroundColorToolTip")),
					SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("BuilderToolTip"))
				});
			}
		}

		// Token: 0x0601C979 RID: 117113 RVA: 0x009C1EE8 File Offset: 0x009C00E8
		protected override void CreateChildControls()
		{
			ScriptLink.Register(this, this.Page, "itp.js", SPUtility.ContextCompatibilityLevel < 15);
			SPPageContentManager.RegisterStartupScript(this.Page, typeof(ImageToolpart), "MsoImageToolpartOnLoadPageScript", " if(typeof(MsoImageToolpartSetColorNameText) != 'undefined')   { MsoImageToolpartSetColorNameText(); }");
			this.m_imagePart = (ImageWebPart)base.ParentToolPane.SelectedAspWebPart;
			this.m_imageLink = new TextBox();
			this.m_imageLink.Text = this.m_imagePart.ImageLink;
			this.m_imageLink.CssClass = "UserInput";
			int num = (Utility.IsToolPaneMaximized(this.Page) ? (175 + Utility.ChangeInToolPaneWidthWhenMaximized) : 175);
			this.m_imageLink.Style["width"] = num + "px";
			this.m_imageLink.Style["direction"] = "ltr";
			this.m_imageLink.ID = "MsoImageToolpartimagelink";
			this.m_imageLink.ToolTip = WebPartPageResource.GetString("ImageLinkLiteral");
			this.m_imageLink.Attributes.Add(Utility.ToolpaneWidenAttribute, "true");
			this.Controls.Add(this.m_imageLink);
			if (!Utility.CheckForCustomToolpane(this.Page))
			{
				this.m_previewButton = base.CreatePreviewButton(WebPartPageResource.GetString("TestLink"), this.m_imageLink.ClientID, WebPartPageResource.GetString("GenericPathError", new object[] { WebPartPageResource.GetString("ImageLinkLiteral") }), "15", "MsoImageToolpartTestLink");
			}
			this.m_alternativeText = new TextBox();
			this.m_alternativeText.Text = this.m_imagePart.AlternativeText;
			this.m_alternativeText.CssClass = "UserInput";
			int num2 = (Utility.IsToolPaneMaximized(this.Page) ? (175 + Utility.ChangeInToolPaneWidthWhenMaximized) : 175);
			this.m_alternativeText.Style["width"] = num2 + "px";
			this.m_alternativeText.ID = "MsoImageToolpartalternativeText";
			this.m_alternativeText.ToolTip = WebPartPageResource.GetString("AlternativeTextLiteral");
			this.m_alternativeText.Attributes.Add(Utility.ToolpaneWidenAttribute, "true");
			this.Controls.Add(this.m_alternativeText);
			this.m_verticalAlignment = new DropDownList();
			this.m_verticalAlignment.Items.Add(new ListItem(WebPartPageResource.GetString("TopLiteral"), "0"));
			this.m_verticalAlignment.Items.Add(new ListItem(WebPartPageResource.GetString("MiddleLiteral"), "1"));
			this.m_verticalAlignment.Items.Add(new ListItem(WebPartPageResource.GetString("BottomLiteral"), "2"));
			this.m_verticalAlignment.Style["width"] = "180px";
			this.m_verticalAlignment.ID = "MsoImageToolpartverticalAlignment";
			this.m_verticalAlignment.Attributes["title"] = WebPartPageResource.GetString("VerticalAlignmentLabel");
			this.m_verticalAlignment.SelectedIndex = (int)this.m_imagePart.VerticalAlignment;
			this.Controls.Add(this.m_verticalAlignment);
			this.m_horizontalAlignment = new DropDownList();
			this.m_horizontalAlignment.Items.Add(new ListItem(WebPartPageResource.GetString("LeftLiteral"), "0"));
			this.m_horizontalAlignment.Items.Add(new ListItem(WebPartPageResource.GetString("CenterLiteral"), "1"));
			this.m_horizontalAlignment.Items.Add(new ListItem(WebPartPageResource.GetString("RightLiteral"), "2"));
			this.m_horizontalAlignment.Style["width"] = "180px";
			this.m_horizontalAlignment.ID = "MsoImageToolparthorizontalAlignment";
			this.m_horizontalAlignment.Attributes["title"] = WebPartPageResource.GetString("HorizontalAlignmentLabel");
			this.m_horizontalAlignment.SelectedIndex = (int)this.m_imagePart.HorizontalAlignment;
			this.Controls.Add(this.m_horizontalAlignment);
			if (this._downLevel)
			{
				this.m_downLevelBackgroundColor = new TextBox();
				this.m_downLevelBackgroundColor.Text = this.m_imagePart.BackgroundColor;
				this.m_downLevelBackgroundColor.CssClass = "UserInput";
				this.m_downLevelBackgroundColor.Style["width"] = "180px";
				this.m_downLevelBackgroundColor.ID = "MsoImageToolpartm_downLevelBackgroundColor";
				this.m_downLevelBackgroundColor.ToolTip = WebPartPageResource.GetString("BackgroundColorLabel");
				this.Controls.Add(this.m_downLevelBackgroundColor);
			}
			base.CreateChildControls();
		}

		// Token: 0x0601C97A RID: 117114 RVA: 0x009C23A4 File Offset: 0x009C05A4
		public override void ApplyChanges()
		{
			this.EnsureChildControls();
			if (this.m_alternativeText.Text != null && this.m_alternativeText.Text.Length > 0)
			{
				this.m_imagePart.AlternativeText = this.m_alternativeText.Text;
			}
			else
			{
				this.m_imagePart.AlternativeText = string.Empty;
			}
			if (Enum.IsDefined(typeof(VerticalAlignment), this.m_verticalAlignment.SelectedIndex))
			{
				this.m_imagePart.VerticalAlignment = (VerticalAlignment)this.m_verticalAlignment.SelectedIndex;
			}
			if (Enum.IsDefined(typeof(HorizontalAlignment), this.m_horizontalAlignment.SelectedIndex))
			{
				this.m_imagePart.HorizontalAlignment = (HorizontalAlignment)this.m_horizontalAlignment.SelectedIndex;
			}
			try
			{
				if (this._downLevel)
				{
					this.m_imagePart.BackgroundColor = this.m_downLevelBackgroundColor.Text;
				}
				else
				{
					string value = SPRequestParameterUtility.GetValue<string>(this.Page.Request, "MsoImageToolpartBackgroundColorValue", SPRequestParameterSource.Form);
					if (value != null)
					{
						this.m_imagePart.BackgroundColor = value;
					}
				}
			}
			catch (Exception ex)
			{
				this.m_colorError = FrameworkClassesToolPart.CreateErrorMessage(WebPartPageResource.GetString("InvalidColorError"));
				if (ex is WebPartPageUserException)
				{
					throw;
				}
				throw new WebPartPageUserException(WebPartPageResource.GetString("GenericErrorText"));
			}
			if (!this.m_imagePart.IsConnected)
			{
				if (base.IsLinkValueEmpty(this.m_imageLink.Text))
				{
					this.m_imageLink.Text = string.Empty;
				}
				try
				{
					this.m_imagePart.ImageLink = this.m_imageLink.Text;
				}
				catch (Exception ex2)
				{
					this.m_error = FrameworkClassesToolPart.CreateErrorMessage(WebPartPageResource.GetString("GenericPathError", new object[] { WebPartPageResource.GetString("ImageLinkLiteral") }));
					if (ex2 is WebPartPageUserException)
					{
						throw;
					}
					throw new WebPartPageUserException(WebPartPageResource.GetString("GenericErrorText"));
				}
			}
		}

		// Token: 0x0601C97B RID: 117115 RVA: 0x009C2594 File Offset: 0x009C0794
		protected override void RenderToolPart(HtmlTextWriter output)
		{
			this.m_backgroundColorValue = SPRequestParameterUtility.GetValue<string>(this.Page.Request, "MsoImageToolpartBackgroundColorValue", SPRequestParameterSource.Form) ?? this.m_imagePart.BackgroundColor;
			SPPageContentManager.RegisterHiddenField(this.Page, "MsoImageToolpartBackgroundColorValue", SPHttpUtility.NoEncode(this.m_backgroundColorValue));
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserGeneric", false);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			if (this.m_imagePart.IsConnected)
			{
				output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionHead", false);
				output.RenderBeginTag(HtmlTextWriterTag.Div);
				output.WriteLine(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("ImagePartConnectedMessage")));
				output.RenderEndTag();
				base.RenderSeperator(output);
			}
			else
			{
				if (this.m_imageLink.Text.Length == 0)
				{
					this.m_imageLink.Text = "http://";
				}
				output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionHead ms-bold", false);
				output.RenderBeginTag(HtmlTextWriterTag.Div);
				output.WriteLine(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("ImageLinkLiteral")));
				output.RenderEndTag();
				output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionBody", false);
				output.RenderBeginTag(HtmlTextWriterTag.Div);
				if (Utility.CheckForCustomToolpane(this.Page))
				{
					output.WriteLine(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("ImageLinkInstructionCustomToolPane")));
				}
				else
				{
					output.WriteLine(string.Format(CultureInfo.InvariantCulture, SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("ImageLinkInstruction")) + "&#160;" + SPHttpUtility.NoEncode(this.m_previewButton), new object[0]));
				}
				output.AddAttribute(HtmlTextWriterAttribute.Class, "UserControlGroup", false);
				output.RenderBeginTag(HtmlTextWriterTag.Div);
				base.CreateLinkTextBoxAndBuilder(this.m_imageLink, output);
				output.WriteLine("<br/>");
				if (this.m_error != null)
				{
					this.m_error.RenderControl(output);
					output.WriteLine("<br/>");
				}
				output.RenderEndTag();
				output.RenderEndTag();
			}
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionHead ms-bold", false);
			output.AddAttribute(HtmlTextWriterAttribute.Title, SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("AlternativeTextToolTip")), false);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			output.WriteLine(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("AlternativeTextLiteral")));
			output.RenderEndTag();
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionBody", false);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserControlGroup", false);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			base.CreateStringTextBoxAndBuilder(this.m_alternativeText, output);
			output.RenderEndTag();
			output.RenderEndTag();
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionHead ms-bold", false);
			output.AddAttribute(HtmlTextWriterAttribute.Title, SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("VerticalAlignmentToolTip")), false);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			output.WriteLine(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("VerticalAlignmentLabel")));
			output.RenderEndTag();
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionBody", false);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserControlGroup", false);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			this.m_verticalAlignment.RenderControl(output);
			output.RenderEndTag();
			output.RenderEndTag();
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionHead ms-bold", false);
			output.AddAttribute(HtmlTextWriterAttribute.Title, SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("HorizontalAlignmentToolTip")), false);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			output.WriteLine(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("HorizontalAlignmentLabel")));
			output.RenderEndTag();
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionBody", false);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserControlGroup", false);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			this.m_horizontalAlignment.RenderControl(output);
			output.RenderEndTag();
			output.RenderEndTag();
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionHead ms-bold", false);
			output.AddAttribute(HtmlTextWriterAttribute.Title, SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("BackgroundColorToolTip")), false);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			output.WriteLine(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("BackgroundColorLabel")));
			output.RenderEndTag();
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionBody", false);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserControlGroup", false);
			output.AddAttribute(HtmlTextWriterAttribute.Style, "padding-bottom:2px");
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			if (this._downLevel)
			{
				this.m_downLevelBackgroundColor.RenderControl(output);
			}
			else
			{
				output.WriteLine(SPHttpUtility.NoEncode(this.BackgroundColorBuilderButtons));
			}
			if (this.m_colorError != null)
			{
				this.m_colorError.RenderControl(output);
			}
			output.RenderEndTag();
			output.RenderEndTag();
			output.RenderEndTag();
		}

		// Token: 0x04017E49 RID: 97865
		private const string ToolpartQualifier = "MsoImageToolpart";

		// Token: 0x04017E4A RID: 97866
		private const string FileButtonID = "MsoImageToolpartFilePicker";

		// Token: 0x04017E4B RID: 97867
		private const string BackgroundColorBuilderButtonKeyEventHandler = "javascript:if(event.keyCode==32 || event.keyCode==13) {this.click(); event.returnValue=false; event.cancelBubble=true;}";

		// Token: 0x04017E4C RID: 97868
		private const string BackgroundColorValue = "MsoImageToolpartBackgroundColorValue";

		// Token: 0x04017E4D RID: 97869
		private const string backgroundColorDisplayID = "MsoImageToolpartbackgroundColorDisplay";

		// Token: 0x04017E4E RID: 97870
		private const string backgroundColorButtonID = "MsoImageToolpartbackgroundColorBuilderButton";

		// Token: 0x04017E4F RID: 97871
		private const string backgroundColorButtonTemplate = "<table cellspacing=\"0\" cellpadding=\"0\"><tr onselectstart=\"javascript:event.returnValue=false; event.cancelBubble=true;\"><td title=\"{7}\" onclick=\"{2}\" onkeydown=\"{5}\" style=\"border-style:solid;border-width:1px;border-color:inactivecaption;background-color:window;cursor:hand\"><a id=\"{1}\" href=\"#\" title=\"{7}\" onclick=\"{2}\" onkeydown=\"{5}\" style=\"display:inline-block;background-color:{0};height:16px;width:150px;text-align:center;border-style:solid;border-width:2px;border-color:window\">{6}</a></td><td>&#160;</td><td><img alt=\"{8}\" title=\"{8}\" id=\"{3}\" src=\"{4}\" onkeydown=\"{5}\" onclick=\"{2}\"style=\"position:relative;top:0;border-style:solid;border-width:1;border-color:inactivecaption;background-color:buttonface;width:20;height:20;\" /></td></tr></table>";

		// Token: 0x04017E50 RID: 97872
		private TextBox m_imageLink;

		// Token: 0x04017E51 RID: 97873
		private TextBox m_alternativeText;

		// Token: 0x04017E52 RID: 97874
		private DropDownList m_verticalAlignment;

		// Token: 0x04017E53 RID: 97875
		private DropDownList m_horizontalAlignment;

		// Token: 0x04017E54 RID: 97876
		private TextBox m_downLevelBackgroundColor;

		// Token: 0x04017E55 RID: 97877
		private Literal m_error;

		// Token: 0x04017E56 RID: 97878
		private Literal m_colorError;

		// Token: 0x04017E57 RID: 97879
		private string m_previewButton;

		// Token: 0x04017E58 RID: 97880
		private ImageWebPart m_imagePart;

		// Token: 0x04017E59 RID: 97881
		private string m_backgroundColorValue;
	}
}
