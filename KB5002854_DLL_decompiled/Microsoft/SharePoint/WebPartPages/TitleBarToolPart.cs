using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages;

internal class TitleBarToolPart : ToolPart
{
	private TitleBarWebPart _parentTitleBar;

	private TextBox _titleTextBox;

	private TextBox _captionTextBox;

	private TextBox _descriptionTextBox;

	private TextBox _imageTextBox;

	private LabelTagControl _titleLabel;

	private LabelTagControl _captionLabel;

	private LabelTagControl _descriptionLabel;

	private LabelTagControl _imageLabel;

	internal TitleBarToolPart(TitleBarWebPart parentTitleBar)
	{
		_parentTitleBar = parentTitleBar;
	}

	protected override void CreateChildControls()
	{
		_titleTextBox = new TextBox();
		_titleTextBox.ID = "TitleTextBox";
		_titleTextBox.Text = _parentTitleBar.HeaderTitle;
		_titleTextBox.CssClass = "UserInput";
		int num = (Utility.IsToolPaneMaximized(Page) ? (215 + Utility.ChangeInToolPaneWidthWhenMaximized) : 215);
		_titleTextBox.Style["width"] = num + "px";
		_titleTextBox.Attributes.Add(Utility.ToolpaneWidenAttribute, "true");
		_titleLabel = new LabelTagControl(_titleTextBox, WebPartPageResource.GetString("TitlePartTitle"));
		_captionTextBox = new TextBox();
		_captionTextBox.ID = "CaptionTextBox";
		_captionTextBox.Text = _parentTitleBar.HeaderCaption;
		_captionTextBox.CssClass = "UserInput";
		int num2 = (Utility.IsToolPaneMaximized(Page) ? (215 + Utility.ChangeInToolPaneWidthWhenMaximized) : 215);
		_captionTextBox.Style["width"] = num2 + "px";
		_captionTextBox.Attributes.Add(Utility.ToolpaneWidenAttribute, "true");
		_captionLabel = new LabelTagControl(_captionTextBox, WebPartPageResource.GetString("TitlePartCaption"));
		_descriptionTextBox = new TextBox();
		_descriptionTextBox.ID = "DescriptionTextBox";
		_descriptionTextBox.TextMode = TextBoxMode.MultiLine;
		_descriptionTextBox.Rows = 3;
		_descriptionTextBox.Text = _parentTitleBar.HeaderDescription;
		_descriptionTextBox.CssClass = "UserInput";
		int num3 = (Utility.IsToolPaneMaximized(Page) ? (215 + Utility.ChangeInToolPaneWidthWhenMaximized) : 215);
		_descriptionTextBox.Style["width"] = num3 + "px";
		_descriptionTextBox.Attributes.Add(Utility.ToolpaneWidenAttribute, "true");
		_descriptionTextBox.Attributes.Add("style", "overflow:auto;width:215px");
		_descriptionLabel = new LabelTagControl(_descriptionTextBox, WebPartPageResource.GetString("TitlePartToolTip"));
		_imageTextBox = new TextBox();
		_imageTextBox.ID = "ImageTextBox";
		_imageTextBox.Text = _parentTitleBar.Image;
		_imageTextBox.CssClass = "UserInput";
		int num4 = (Utility.IsToolPaneMaximized(Page) ? (215 + Utility.ChangeInToolPaneWidthWhenMaximized) : 215);
		_imageTextBox.Style["width"] = num4 + "px";
		_imageTextBox.Style["direction"] = "ltr";
		_imageTextBox.Attributes.Add(Utility.ToolpaneWidenAttribute, "true");
		_imageLabel = new LabelTagControl(_imageTextBox, WebPartPageResource.GetString("TitlePartImage"));
		Controls.Add(_titleTextBox);
		Controls.Add(_titleLabel);
		Controls.Add(_captionTextBox);
		Controls.Add(_captionLabel);
		Controls.Add(_descriptionTextBox);
		Controls.Add(_descriptionLabel);
		Controls.Add(_imageTextBox);
		Controls.Add(_imageLabel);
		base.ChildControlsCreated = true;
	}

	protected override void RenderToolPart(HtmlTextWriter output)
	{
		output.AddAttribute(HtmlTextWriterAttribute.Border, "0", fEncode: false);
		output.AddAttribute(HtmlTextWriterAttribute.Cellpadding, "0", fEncode: false);
		output.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "2", fEncode: false);
		output.AddAttribute(HtmlTextWriterAttribute.Width, "100%", fEncode: false);
		output.RenderBeginTag(HtmlTextWriterTag.Table);
		output.RenderBeginTag(HtmlTextWriterTag.Tr);
		output.RenderBeginTag(HtmlTextWriterTag.Td);
		RenderPropertyRows(output, WebPartPageResource.GetString("TitlePartTitleDescription"), _titleLabel, _titleTextBox, null);
		RenderPropertyRows(output, WebPartPageResource.GetString("TitlePartCaptionDescription"), _captionLabel, _captionTextBox, null);
		RenderPropertyRows(output, WebPartPageResource.GetString("TitlePartToolTipDescription"), _descriptionLabel, _descriptionTextBox, null);
		RenderPropertyRows(output, WebPartPageResource.GetString("TitlePartImageDescription"), _imageLabel, _imageTextBox, WebPartPageResource.GetString("ImageLinkInstruction"));
		output.RenderEndTag();
		output.RenderEndTag();
		output.RenderEndTag();
	}

	private void RenderPropertyRows(HtmlTextWriter output, string toolTip, LabelTagControl labelControl, Control inputControl, string captionText)
	{
		output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionHead ms-bold", fEncode: false);
		output.AddAttribute(HtmlTextWriterAttribute.Title, SPHttpUtility.HtmlEncode(toolTip), fEncode: false);
		output.RenderBeginTag(HtmlTextWriterTag.Div);
		labelControl.RenderControl(output);
		output.RenderEndTag();
		output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionBody", fEncode: false);
		output.RenderBeginTag(HtmlTextWriterTag.Div);
		if (captionText != null)
		{
			output.WriteLine(SPHttpUtility.HtmlEncode(captionText));
		}
		output.AddAttribute(HtmlTextWriterAttribute.Class, "UserControlGroup", fEncode: false);
		output.RenderBeginTag(HtmlTextWriterTag.Div);
		inputControl.RenderControl(output);
		output.RenderEndTag();
		output.RenderEndTag();
	}

	public override void ApplyChanges()
	{
		_parentTitleBar.HeaderTitle = _titleTextBox.Text;
		_parentTitleBar.HeaderCaption = _captionTextBox.Text;
		_parentTitleBar.HeaderDescription = _descriptionTextBox.Text;
		_parentTitleBar.Image = _imageTextBox.Text;
	}
}
