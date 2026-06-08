using System;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages;

internal sealed class PageViewerToolpart : FrameworkClassesToolPart
{
	private const string ToolpartQualifier = "MsoPageViewerToolpart";

	private const string OptionGroupID = "MsoPageViewerToolpartOptionGroup";

	private const string previewButtonEventHandler = "MsoFrameworkPageViewerToolpartPreview";

	private const string previewButtonDownLevelEventHandler = "MsoFrameworkPageViewerToolpartDLPreview";

	private const string BrowseOnClickEventHandler = "javascript:MsoPageViewerToolpartBrowseOnClick('{0}')";

	private TextBox _contentLink;

	private Literal _error;

	private string _previewButton;

	private RadioButton[] _optionButtons;

	private PageViewerWebPart _pageViewerPart;

	private string OptionButtonEventHandler = "javascript:MsoPageViewerToolpartOptionsEventHandler({0}, document.forms[MSOWebPartPageFormName].{1});";

	public PageViewerToolpart()
	{
		Title = WebPartPageResource.GetString("PageViewerToolPartCaption");
	}

	private string CreatePageViewerPreviewButton()
	{
		if (_downLevel)
		{
			return "<a id=\"MsoPageViewerToolpartTestLink\" href=\"#\" title=\"" + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("TestLinkNewWindow")) + "\" onclick=\"javascript:MsoFrameworkPageViewerToolpartDLPreview(document.forms[MSOWebPartPageFormName]." + _contentLink.ClientID + ".value);\" >(" + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("TestLink")) + ")</a>";
		}
		return "<a id=\"MsoPageViewerToolpartTestLink\" href=\"#\" title=\"" + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("TestLinkNewWindow")) + "\" onclick=\"javascript:MsoFrameworkPageViewerToolpartPreview(document.forms[MSOWebPartPageFormName]." + _contentLink.ClientID + ".value,document.getElementById('" + _optionButtons[0].ClientID + "').name);\" >(" + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("TestLink")) + ")</a>";
	}

	private RadioButton[] CreateOptionGroupButtons()
	{
		RadioButton radioButton = new RadioButton();
		radioButton.GroupName = "MsoPageViewerToolpartOptionGroup";
		radioButton.Text = SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("OptionWebPage"));
		radioButton.ID = "MsoPageViewerToolpart" + SPHttpUtility.HtmlEncode("OptionWebPage");
		RadioButton radioButton2 = new RadioButton();
		radioButton2.GroupName = "MsoPageViewerToolpartOptionGroup";
		radioButton2.Text = WebPartPageResource.GetString("OptionFolder");
		radioButton2.ID = "MsoPageViewerToolpartOptionFolder";
		RadioButton radioButton3 = new RadioButton();
		radioButton3.GroupName = "MsoPageViewerToolpartOptionGroup";
		radioButton3.Text = WebPartPageResource.GetString("OptionFile");
		radioButton3.ID = "MsoPageViewerToolpartOptionFile";
		if ((_pageViewerPart.SourceType & PathPattern.File) != PathPattern.None)
		{
			radioButton3.Checked = true;
		}
		else if ((_pageViewerPart.SourceType & PathPattern.Folder) != PathPattern.None)
		{
			radioButton2.Checked = true;
		}
		else
		{
			radioButton.Checked = true;
		}
		return new RadioButton[3] { radioButton, radioButton2, radioButton3 };
	}

	protected override void CreateChildControls()
	{
		ScriptLink.Register(this, Page, "cvtp.js", SPUtility.ContextCompatibilityLevel < 15);
		_pageViewerPart = (PageViewerWebPart)base.ParentToolPane.SelectedAspWebPart;
		_contentLink = new TextBox();
		_contentLink.Text = _pageViewerPart.ContentLink;
		_contentLink.CssClass = "UserInput";
		int num = (Utility.IsToolPaneMaximized(Page) ? (175 + Utility.ChangeInToolPaneWidthWhenMaximized) : 175);
		_contentLink.Style["width"] = num + "px";
		_contentLink.Style["direction"] = "ltr";
		_contentLink.ID = "MsoPageViewerToolpartcontentlink";
		_contentLink.ToolTip = WebPartPageResource.GetString("LinkLiteral");
		_contentLink.Attributes.Add(Utility.ToolpaneWidenAttribute, "true");
		Controls.Add(_contentLink);
		if (!_downLevel)
		{
			_optionButtons = CreateOptionGroupButtons();
			Controls.Add(_optionButtons[0]);
			Controls.Add(_optionButtons[1]);
			Controls.Add(_optionButtons[2]);
		}
		if (!Utility.CheckForCustomToolpane(Page))
		{
			_previewButton = CreatePageViewerPreviewButton();
		}
		base.CreateChildControls();
	}

	public sealed override void ApplyChanges()
	{
		EnsureChildControls();
		string text;
		if ((text = _contentLink.Text).Length > 0)
		{
			if (_downLevel)
			{
				PathPattern pathPattern = PathPattern.None;
				if (IsLinkValueEmpty(text))
				{
					text = string.Empty;
				}
				else if ((pathPattern = Utility.CheckPath(text, PathPattern.All)) == PathPattern.None)
				{
					_error = FrameworkClassesToolPart.CreateErrorMessage(WebPartPageResource.GetString("InvalidPath", WebPartPageResource.GetString("LinkLiteral")));
				}
				try
				{
					_pageViewerPart.SourceType = (((pathPattern & (PathPattern.File | PathPattern.Folder)) != (PathPattern.File | PathPattern.Folder)) ? pathPattern : (Path.HasExtension(text) ? PathPattern.File : PathPattern.Folder));
				}
				catch
				{
					_pageViewerPart.SourceType = pathPattern;
				}
			}
			else if (_optionButtons[0].Checked)
			{
				if (IsLinkValueEmpty(text))
				{
					text = string.Empty;
				}
				else if (Utility.CheckPath(text, PathPattern.URL | PathPattern.RelativeURL) == PathPattern.None)
				{
					_error = FrameworkClassesToolPart.CreateErrorMessage(WebPartPageResource.GetString("InvalidURLGeneral", WebPartPageResource.GetString("LinkLiteral")));
				}
				_pageViewerPart.SourceType = PathPattern.URL;
			}
			else if (_optionButtons[1].Checked)
			{
				if (Utility.CheckPath(text, PathPattern.Folder) == PathPattern.None)
				{
					_error = FrameworkClassesToolPart.CreateErrorMessage(WebPartPageResource.GetString("InvalidPath", WebPartPageResource.GetString("LinkLiteral")));
				}
				_pageViewerPart.SourceType = PathPattern.Folder;
			}
			else if (_optionButtons[2].Checked)
			{
				if (Utility.CheckPath(text, PathPattern.File) == PathPattern.None)
				{
					_error = FrameworkClassesToolPart.CreateErrorMessage(WebPartPageResource.GetString("InvalidFilePath", WebPartPageResource.GetString("LinkLiteral")));
				}
				_pageViewerPart.SourceType = PathPattern.File;
			}
			if (_error != null)
			{
				throw new ApplicationException();
			}
		}
		try
		{
			_pageViewerPart.ContentLink = text;
		}
		catch (WebPartPageUserException ex)
		{
			_error = FrameworkClassesToolPart.CreateErrorMessage(ex.Message);
			throw;
		}
	}

	protected override void RenderToolPart(HtmlTextWriter output)
	{
		if (_contentLink.Text.Length == 0 && !_downLevel && _optionButtons[0].Checked)
		{
			_contentLink.Text = "http://";
		}
		output.AddAttribute(HtmlTextWriterAttribute.Class, "UserGeneric", fEncode: false);
		output.RenderBeginTag(HtmlTextWriterTag.Div);
		if (!_downLevel)
		{
			_optionButtons[0].Attributes["onclick"] = string.Format(OptionButtonEventHandler, "0", _contentLink.ClientID);
			_optionButtons[1].Attributes["onclick"] = string.Format(OptionButtonEventHandler, "1", _contentLink.ClientID);
			_optionButtons[2].Attributes["onclick"] = string.Format(OptionButtonEventHandler, "2", _contentLink.ClientID);
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionHead", fEncode: false);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			output.WriteLine(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("PageViewerInstruction")));
			output.RenderEndTag();
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionBody", fEncode: false);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserControlGroup", fEncode: false);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			output.Write("<NOBR>");
			_optionButtons[0].RenderControl(output);
			output.Write("</NOBR><br/><NOBR>");
			_optionButtons[1].RenderControl(output);
			output.Write("</NOBR><br/><NOBR>");
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			_optionButtons[2].RenderControl(output);
			output.RenderEndTag();
			output.Write("</NOBR>");
			output.RenderEndTag();
			output.RenderEndTag();
		}
		output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionHead ms-bold", fEncode: false);
		output.RenderBeginTag(HtmlTextWriterTag.Div);
		output.WriteLine(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("LinkLiteral")));
		output.RenderEndTag();
		output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionBody", fEncode: false);
		output.RenderBeginTag(HtmlTextWriterTag.Div);
		output.WriteLine(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString(_downLevel ? "PageViewerLinkDownLevelInstruction" : "PageViewerLinkInstruction")) + _previewButton);
		output.AddAttribute(HtmlTextWriterAttribute.Class, "UserControlGroup", fEncode: false);
		output.AddAttribute(HtmlTextWriterAttribute.Style, "padding-bottom:2px", fEncode: false);
		output.RenderBeginTag(HtmlTextWriterTag.Div);
		CreateLinkTextBoxAndBuilder(_contentLink, output);
		output.WriteLine("<br/>");
		if (_error != null)
		{
			_error.RenderControl(output);
			output.WriteLine("<br/>");
		}
		output.RenderEndTag();
		output.RenderEndTag();
		output.RenderEndTag();
	}
}
