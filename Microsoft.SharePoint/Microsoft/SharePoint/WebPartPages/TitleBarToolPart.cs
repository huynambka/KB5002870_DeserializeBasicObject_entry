using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002F5E RID: 12126
	internal class TitleBarToolPart : ToolPart
	{
		// Token: 0x0601D679 RID: 120441 RVA: 0x00A1CFEF File Offset: 0x00A1B1EF
		internal TitleBarToolPart(TitleBarWebPart parentTitleBar)
		{
			this._parentTitleBar = parentTitleBar;
		}

		// Token: 0x0601D67A RID: 120442 RVA: 0x00A1D000 File Offset: 0x00A1B200
		protected override void CreateChildControls()
		{
			this._titleTextBox = new TextBox();
			this._titleTextBox.ID = "TitleTextBox";
			this._titleTextBox.Text = this._parentTitleBar.HeaderTitle;
			this._titleTextBox.CssClass = "UserInput";
			int num = (Utility.IsToolPaneMaximized(this.Page) ? (215 + Utility.ChangeInToolPaneWidthWhenMaximized) : 215);
			this._titleTextBox.Style["width"] = num + "px";
			this._titleTextBox.Attributes.Add(Utility.ToolpaneWidenAttribute, "true");
			this._titleLabel = new LabelTagControl(this._titleTextBox, WebPartPageResource.GetString("TitlePartTitle"));
			this._captionTextBox = new TextBox();
			this._captionTextBox.ID = "CaptionTextBox";
			this._captionTextBox.Text = this._parentTitleBar.HeaderCaption;
			this._captionTextBox.CssClass = "UserInput";
			int num2 = (Utility.IsToolPaneMaximized(this.Page) ? (215 + Utility.ChangeInToolPaneWidthWhenMaximized) : 215);
			this._captionTextBox.Style["width"] = num2 + "px";
			this._captionTextBox.Attributes.Add(Utility.ToolpaneWidenAttribute, "true");
			this._captionLabel = new LabelTagControl(this._captionTextBox, WebPartPageResource.GetString("TitlePartCaption"));
			this._descriptionTextBox = new TextBox();
			this._descriptionTextBox.ID = "DescriptionTextBox";
			this._descriptionTextBox.TextMode = TextBoxMode.MultiLine;
			this._descriptionTextBox.Rows = 3;
			this._descriptionTextBox.Text = this._parentTitleBar.HeaderDescription;
			this._descriptionTextBox.CssClass = "UserInput";
			int num3 = (Utility.IsToolPaneMaximized(this.Page) ? (215 + Utility.ChangeInToolPaneWidthWhenMaximized) : 215);
			this._descriptionTextBox.Style["width"] = num3 + "px";
			this._descriptionTextBox.Attributes.Add(Utility.ToolpaneWidenAttribute, "true");
			this._descriptionTextBox.Attributes.Add("style", "overflow:auto;width:215px");
			this._descriptionLabel = new LabelTagControl(this._descriptionTextBox, WebPartPageResource.GetString("TitlePartToolTip"));
			this._imageTextBox = new TextBox();
			this._imageTextBox.ID = "ImageTextBox";
			this._imageTextBox.Text = this._parentTitleBar.Image;
			this._imageTextBox.CssClass = "UserInput";
			int num4 = (Utility.IsToolPaneMaximized(this.Page) ? (215 + Utility.ChangeInToolPaneWidthWhenMaximized) : 215);
			this._imageTextBox.Style["width"] = num4 + "px";
			this._imageTextBox.Style["direction"] = "ltr";
			this._imageTextBox.Attributes.Add(Utility.ToolpaneWidenAttribute, "true");
			this._imageLabel = new LabelTagControl(this._imageTextBox, WebPartPageResource.GetString("TitlePartImage"));
			this.Controls.Add(this._titleTextBox);
			this.Controls.Add(this._titleLabel);
			this.Controls.Add(this._captionTextBox);
			this.Controls.Add(this._captionLabel);
			this.Controls.Add(this._descriptionTextBox);
			this.Controls.Add(this._descriptionLabel);
			this.Controls.Add(this._imageTextBox);
			this.Controls.Add(this._imageLabel);
			base.ChildControlsCreated = true;
		}

		// Token: 0x0601D67B RID: 120443 RVA: 0x00A1D3D4 File Offset: 0x00A1B5D4
		protected override void RenderToolPart(HtmlTextWriter output)
		{
			output.AddAttribute(HtmlTextWriterAttribute.Border, "0", false);
			output.AddAttribute(HtmlTextWriterAttribute.Cellpadding, "0", false);
			output.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "2", false);
			output.AddAttribute(HtmlTextWriterAttribute.Width, "100%", false);
			output.RenderBeginTag(HtmlTextWriterTag.Table);
			output.RenderBeginTag(HtmlTextWriterTag.Tr);
			output.RenderBeginTag(HtmlTextWriterTag.Td);
			this.RenderPropertyRows(output, WebPartPageResource.GetString("TitlePartTitleDescription"), this._titleLabel, this._titleTextBox, null);
			this.RenderPropertyRows(output, WebPartPageResource.GetString("TitlePartCaptionDescription"), this._captionLabel, this._captionTextBox, null);
			this.RenderPropertyRows(output, WebPartPageResource.GetString("TitlePartToolTipDescription"), this._descriptionLabel, this._descriptionTextBox, null);
			this.RenderPropertyRows(output, WebPartPageResource.GetString("TitlePartImageDescription"), this._imageLabel, this._imageTextBox, WebPartPageResource.GetString("ImageLinkInstruction"));
			output.RenderEndTag();
			output.RenderEndTag();
			output.RenderEndTag();
		}

		// Token: 0x0601D67C RID: 120444 RVA: 0x00A1D4C4 File Offset: 0x00A1B6C4
		private void RenderPropertyRows(HtmlTextWriter output, string toolTip, LabelTagControl labelControl, Control inputControl, string captionText)
		{
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionHead ms-bold", false);
			output.AddAttribute(HtmlTextWriterAttribute.Title, SPHttpUtility.HtmlEncode(toolTip), false);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			labelControl.RenderControl(output);
			output.RenderEndTag();
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionBody", false);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			if (captionText != null)
			{
				output.WriteLine(SPHttpUtility.HtmlEncode(captionText));
			}
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserControlGroup", false);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			inputControl.RenderControl(output);
			output.RenderEndTag();
			output.RenderEndTag();
		}

		// Token: 0x0601D67D RID: 120445 RVA: 0x00A1D554 File Offset: 0x00A1B754
		public override void ApplyChanges()
		{
			this._parentTitleBar.HeaderTitle = this._titleTextBox.Text;
			this._parentTitleBar.HeaderCaption = this._captionTextBox.Text;
			this._parentTitleBar.HeaderDescription = this._descriptionTextBox.Text;
			this._parentTitleBar.Image = this._imageTextBox.Text;
		}

		// Token: 0x04018A38 RID: 100920
		private TitleBarWebPart _parentTitleBar;

		// Token: 0x04018A39 RID: 100921
		private TextBox _titleTextBox;

		// Token: 0x04018A3A RID: 100922
		private TextBox _captionTextBox;

		// Token: 0x04018A3B RID: 100923
		private TextBox _descriptionTextBox;

		// Token: 0x04018A3C RID: 100924
		private TextBox _imageTextBox;

		// Token: 0x04018A3D RID: 100925
		private LabelTagControl _titleLabel;

		// Token: 0x04018A3E RID: 100926
		private LabelTagControl _captionLabel;

		// Token: 0x04018A3F RID: 100927
		private LabelTagControl _descriptionLabel;

		// Token: 0x04018A40 RID: 100928
		private LabelTagControl _imageLabel;
	}
}
