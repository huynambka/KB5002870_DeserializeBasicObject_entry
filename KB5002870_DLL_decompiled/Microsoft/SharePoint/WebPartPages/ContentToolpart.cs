using System;
using System.Globalization;
using System.Threading;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages;

internal sealed class ContentToolpart : FrameworkClassesToolPart
{
	private TextBox _contentLink;

	private Literal _contentLinkError;

	private TextBox _downLevelContentField;

	private string _editContentDesignViewButton;

	private string _editContentSourceViewButton;

	private string _testContentLinkButton;

	private ContentEditorWebPart _contentPart;

	public static string ToolpartQualifier = "MsoContentToolpartBasic";

	public static string ContentField = ToolpartQualifier + "ContentProperty";

	private string EditButtonSourceViewEventHandler = "javascript:" + ToolpartQualifier + "Edit('" + SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.UrlPathEncodeEx(Utility.MakeLayoutsServerRelative("zoombldr.aspx"), allowHashParameter: true)) + "?culture=" + Thread.CurrentThread.CurrentUICulture.Name + "',{0},{1},{2})";

	private string AlternativeRichTextEditorJS;

	private bool ExistAlternativeEditor;

	private string WebUrl = "";

	private string StandardRichTextEditorJS = "\r\n            function WP_LaunchStandardRichTextEditor(args)\r\n            {\r\n                " + ToolpartQualifier + "Edit('" + SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.UrlPathEncodeEx(Utility.MakeLayoutsServerRelative("htmledit.aspx"), allowHashParameter: true)) + "', args.hiddenField, args.webPart, args.lcid,args.webUrl);\r\n            }";

	private string BaseRichTextEditorJS = "\r\n            function WP_DetectAndLaunchEditor()\r\n            {{\r\n                var args = new Object();\r\n                args.hiddenField = document.getElementById('{0}');\r\n                args.webPart = {1};\r\n                args.lcid = _WebLocaleId_;\r\n                args.webUrl = '{2}';\r\n                args.existAlternativeRichTextEditor = '{3}';\r\n                WP_SetHtml(args);\r\n\r\n                if (args.existAlternativeRichTextEditor == 'False' \r\n                    || typeof WP_LaunchAlternativeRichTextEditor == 'undefined')\r\n                {{\r\n                    WP_LaunchStandardRichTextEditor(args);\r\n                }}\r\n                else\r\n                {{\r\n                    WP_LaunchAlternativeRichTextEditor(args);\r\n                }}\r\n            }}";

	public ContentToolpart()
	{
		Title = WebPartPageResource.GetString("ContentToolPartCaption");
		AlternativeRichTextEditorJS = SPWebService.ContentService.AlternateContentEditorScript;
		ExistAlternativeEditor = !string.IsNullOrEmpty(AlternativeRichTextEditorJS);
		if (SPContext.Current != null)
		{
			WebUrl = SPContext.Current.Web.ServerRelativeUrl;
		}
	}

	private string CreateEditButton(string buttonText, string editButtonEventHandler, string buttonID)
	{
		return "<input id=\"" + ToolpartQualifier + buttonID + "\" type=\"button\" class=\"UserButton\" style=\"width:" + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("ContentToolPartButtonWidth")) + "px;\" value=\"" + SPHttpUtility.HtmlEncode(buttonText) + "\" onclick=\"" + editButtonEventHandler + "\" />";
	}

	protected override void CreateChildControls()
	{
		ScriptLink.Register(this, Page, "ctp.js", SPUtility.ContextCompatibilityLevel < 15);
		_contentPart = (ContentEditorWebPart)base.ParentToolPane.SelectedAspWebPart;
		if (!ShouldHideProperty(typeof(ContentEditorWebPart), "ContentLink"))
		{
			_contentLink = new TextBox();
			_contentLink.Text = _contentPart.ContentLink;
			_contentLink.Style["width"] = (Utility.IsToolPaneMaximized(Page) ? "295px" : "175px");
			_contentLink.Style["direction"] = "ltr";
			_contentLink.CssClass = "UserInput";
			_contentLink.ID = ToolpartQualifier + "contentlink";
			_contentLink.ToolTip = WebPartPageResource.GetString("ContentLinkLiteral");
			_contentLink.Attributes.Add(Utility.ToolpaneWidenAttribute, "true");
			Controls.Add(_contentLink);
			if (!Utility.CheckForCustomToolpane(Page))
			{
				_testContentLinkButton = CreatePreviewButton(WebPartPageResource.GetString("TestLink"), _contentLink.ClientID, WebPartPageResource.GetString("InvalidURLGeneral", WebPartPageResource.GetString("ContentLinkLiteral")), "12", ToolpartQualifier + "TestLink");
			}
		}
		if (_downLevel)
		{
			if (!ShouldHideProperty(typeof(ContentEditorWebPart), "Content"))
			{
				_downLevelContentField = new TextBox();
				_downLevelContentField.TextMode = TextBoxMode.MultiLine;
				_downLevelContentField.Text = _contentPart.Content.InnerText;
				_downLevelContentField.Style["width"] = "180px";
				_downLevelContentField.Rows = 3;
				_downLevelContentField.ID = ToolpartQualifier + "_downLevelContentField";
				_downLevelContentField.ToolTip = WebPartPageResource.GetString("ContentLiteral");
				Controls.Add(_downLevelContentField);
			}
		}
		else if (SPContext.Current.Web.UIVersion <= 3 && !ShouldHideProperty(typeof(ContentEditorWebPart), "Content"))
		{
			_editContentDesignViewButton = CreateEditButton(WebPartPageResource.GetString("DesignViewLiteral"), "WP_DetectAndLaunchEditor()", "DesignViewLiteral");
			_editContentSourceViewButton = CreateEditButton(WebPartPageResource.GetString("SourceViewLiteral"), string.Format(CultureInfo.InvariantCulture, EditButtonSourceViewEventHandler, new object[3] { ContentField, _contentPart.ClientName, 1033 }), "SourceViewLiteral");
			SPPageContentManager.RegisterClientScriptBlock(Page, typeof(ContentToolpart), "BaseRichTextEditorJS", _contentPart.ReplaceTokens(string.Format(CultureInfo.InvariantCulture, BaseRichTextEditorJS, ContentField, _contentPart.ClientName, SPEncode.ScriptEncode(WebUrl), ExistAlternativeEditor)));
			SPPageContentManager.RegisterClientScriptBlock(Page, typeof(ContentToolpart), "StandardRichTextEditorJS", StandardRichTextEditorJS);
			if (ExistAlternativeEditor)
			{
				ScriptManager.RegisterClientScriptBlock(Page, typeof(ContentToolpart), "AlternativeRichTextEditorJS", _contentPart.ReplaceTokens(AlternativeRichTextEditorJS), addScriptTags: false);
			}
		}
		base.CreateChildControls();
	}

	public sealed override void ApplyChanges()
	{
		EnsureChildControls();
		try
		{
			if (_contentLink != null)
			{
				_contentPart.ContentLink = _contentLink.Text;
			}
		}
		catch (Exception ex)
		{
			_contentLinkError = FrameworkClassesToolPart.CreateErrorMessage(WebPartPageResource.GetString("InvalidURLGeneral", WebPartPageResource.GetString("ContentLinkLiteral")));
			if (ex is WebPartPageUserException)
			{
				throw;
			}
			throw new WebPartPageUserException(WebPartPageResource.GetString("GenericErrorText"));
		}
		if (_downLevel)
		{
			_contentPart.Content = FrameworkClassesToolPart.GetDataAsXmlElement("Content", "http://schemas.microsoft.com/WebPart/v2/ContentEditor", _downLevelContentField.Text);
		}
	}

	protected override void RenderToolPart(HtmlTextWriter output)
	{
		SPPageContentManager.RegisterHiddenField(Page, ContentField, SPHttpUtility.NoEncode(_contentPart.Content.InnerText));
		output.AddAttribute(HtmlTextWriterAttribute.Class, "UserGeneric", fEncode: false);
		output.RenderBeginTag(HtmlTextWriterTag.Div);
		if (!Utility.CheckForCustomToolpane(Page) && SPContext.Current.Web.UIVersion <= 3)
		{
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionHead ms-bold", fEncode: false);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			output.WriteLine(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("ContentEditorLiteral")));
			output.RenderEndTag();
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionBody", fEncode: false);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			if (_downLevel)
			{
				output.WriteLine(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("ContentDownLevelInstruction")));
				output.AddAttribute(HtmlTextWriterAttribute.Class, "UserControlGroup", fEncode: false);
				output.RenderBeginTag(HtmlTextWriterTag.Div);
				_downLevelContentField.RenderControl(output);
			}
			else
			{
				output.WriteLine(SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(WebPartPageResource.GetString("ContentInstruction")));
				output.WriteLine("<br/>");
				output.AddAttribute(HtmlTextWriterAttribute.Class, "UserControlGroup", fEncode: false);
				output.AddStyleAttribute("padding-top", "5px");
				output.RenderBeginTag(HtmlTextWriterTag.Div);
				output.WriteLine(SPHttpUtility.NoEncode(_editContentDesignViewButton));
				output.WriteLine("<br/>");
				output.RenderEndTag();
				output.WriteLine(SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(WebPartPageResource.GetString("ContentSourceInstruction")));
				output.WriteLine("<br/>");
				output.AddAttribute(HtmlTextWriterAttribute.Class, "UserControlGroup", fEncode: false);
				output.AddStyleAttribute("padding-top", "5px");
				output.RenderBeginTag(HtmlTextWriterTag.Div);
				output.WriteLine(SPHttpUtility.NoEncode(_editContentSourceViewButton));
				output.WriteLine("<br/>");
			}
			output.RenderEndTag();
			output.RenderEndTag();
		}
		output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionHead ms-bold", fEncode: false);
		output.RenderBeginTag(HtmlTextWriterTag.Div);
		output.WriteLine(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("ContentLinkLiteral")));
		output.RenderEndTag();
		output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionBody", fEncode: false);
		output.RenderBeginTag(HtmlTextWriterTag.Div);
		output.WriteLine(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("ContentLinkInstruction")));
		output.AddAttribute(HtmlTextWriterAttribute.Class, "UserControlGroup", fEncode: false);
		output.AddAttribute(HtmlTextWriterAttribute.Style, "padding-bottom:2px", fEncode: false);
		output.RenderBeginTag(HtmlTextWriterTag.Div);
		CreateLinkTextBoxAndBuilder(_contentLink, output);
		output.WriteLine("<br/>");
		output.WriteLine(SPHttpUtility.NoEncode(_testContentLinkButton));
		if (_contentLinkError != null)
		{
			_contentLinkError.RenderControl(output);
			output.WriteLine("<br/>");
		}
		output.RenderEndTag();
		output.RenderEndTag();
		output.RenderEndTag();
	}
}
