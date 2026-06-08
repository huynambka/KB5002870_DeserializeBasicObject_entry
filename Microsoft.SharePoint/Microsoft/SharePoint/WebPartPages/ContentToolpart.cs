using System;
using System.Globalization;
using System.Threading;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002DA4 RID: 11684
	internal sealed class ContentToolpart : FrameworkClassesToolPart
	{
		// Token: 0x0601C572 RID: 116082 RVA: 0x009A9138 File Offset: 0x009A7338
		public ContentToolpart()
		{
			this.Title = WebPartPageResource.GetString("ContentToolPartCaption");
			this.AlternativeRichTextEditorJS = SPWebService.ContentService.AlternateContentEditorScript;
			this.ExistAlternativeEditor = !string.IsNullOrEmpty(this.AlternativeRichTextEditorJS);
			if (SPContext.Current != null)
			{
				this.WebUrl = SPContext.Current.Web.ServerRelativeUrl;
			}
		}

		// Token: 0x0601C573 RID: 116083 RVA: 0x009A9264 File Offset: 0x009A7464
		private string CreateEditButton(string buttonText, string editButtonEventHandler, string buttonID)
		{
			return string.Concat(new string[]
			{
				"<input id=\"",
				ContentToolpart.ToolpartQualifier,
				buttonID,
				"\" type=\"button\" class=\"UserButton\" style=\"width:",
				SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("ContentToolPartButtonWidth")),
				"px;\" value=\"",
				SPHttpUtility.HtmlEncode(buttonText),
				"\" onclick=\"",
				editButtonEventHandler,
				"\" />"
			});
		}

		// Token: 0x0601C574 RID: 116084 RVA: 0x009A92D4 File Offset: 0x009A74D4
		protected override void CreateChildControls()
		{
			ScriptLink.Register(this, this.Page, "ctp.js", SPUtility.ContextCompatibilityLevel < 15);
			this._contentPart = (ContentEditorWebPart)base.ParentToolPane.SelectedAspWebPart;
			if (!base.ShouldHideProperty(typeof(ContentEditorWebPart), "ContentLink"))
			{
				this._contentLink = new TextBox();
				this._contentLink.Text = this._contentPart.ContentLink;
				this._contentLink.Style["width"] = (Utility.IsToolPaneMaximized(this.Page) ? "295px" : "175px");
				this._contentLink.Style["direction"] = "ltr";
				this._contentLink.CssClass = "UserInput";
				this._contentLink.ID = ContentToolpart.ToolpartQualifier + "contentlink";
				this._contentLink.ToolTip = WebPartPageResource.GetString("ContentLinkLiteral");
				this._contentLink.Attributes.Add(Utility.ToolpaneWidenAttribute, "true");
				this.Controls.Add(this._contentLink);
				if (!Utility.CheckForCustomToolpane(this.Page))
				{
					this._testContentLinkButton = base.CreatePreviewButton(WebPartPageResource.GetString("TestLink"), this._contentLink.ClientID, WebPartPageResource.GetString("InvalidURLGeneral", new object[] { WebPartPageResource.GetString("ContentLinkLiteral") }), "12", ContentToolpart.ToolpartQualifier + "TestLink");
				}
			}
			if (this._downLevel)
			{
				if (!base.ShouldHideProperty(typeof(ContentEditorWebPart), "Content"))
				{
					this._downLevelContentField = new TextBox();
					this._downLevelContentField.TextMode = TextBoxMode.MultiLine;
					this._downLevelContentField.Text = this._contentPart.Content.InnerText;
					this._downLevelContentField.Style["width"] = "180px";
					this._downLevelContentField.Rows = 3;
					this._downLevelContentField.ID = ContentToolpart.ToolpartQualifier + "_downLevelContentField";
					this._downLevelContentField.ToolTip = WebPartPageResource.GetString("ContentLiteral");
					this.Controls.Add(this._downLevelContentField);
				}
			}
			else if (SPContext.Current.Web.UIVersion <= 3 && !base.ShouldHideProperty(typeof(ContentEditorWebPart), "Content"))
			{
				this._editContentDesignViewButton = this.CreateEditButton(WebPartPageResource.GetString("DesignViewLiteral"), "WP_DetectAndLaunchEditor()", "DesignViewLiteral");
				this._editContentSourceViewButton = this.CreateEditButton(WebPartPageResource.GetString("SourceViewLiteral"), string.Format(CultureInfo.InvariantCulture, this.EditButtonSourceViewEventHandler, new object[]
				{
					ContentToolpart.ContentField,
					this._contentPart.ClientName,
					1033
				}), "SourceViewLiteral");
				SPPageContentManager.RegisterClientScriptBlock(this.Page, typeof(ContentToolpart), "BaseRichTextEditorJS", this._contentPart.ReplaceTokens(string.Format(CultureInfo.InvariantCulture, this.BaseRichTextEditorJS, new object[]
				{
					ContentToolpart.ContentField,
					this._contentPart.ClientName,
					SPEncode.ScriptEncode(this.WebUrl),
					this.ExistAlternativeEditor
				})));
				SPPageContentManager.RegisterClientScriptBlock(this.Page, typeof(ContentToolpart), "StandardRichTextEditorJS", this.StandardRichTextEditorJS);
				if (this.ExistAlternativeEditor)
				{
					ScriptManager.RegisterClientScriptBlock(this.Page, typeof(ContentToolpart), "AlternativeRichTextEditorJS", this._contentPart.ReplaceTokens(this.AlternativeRichTextEditorJS), false);
				}
			}
			base.CreateChildControls();
		}

		// Token: 0x0601C575 RID: 116085 RVA: 0x009A9690 File Offset: 0x009A7890
		public sealed override void ApplyChanges()
		{
			this.EnsureChildControls();
			try
			{
				if (this._contentLink != null)
				{
					this._contentPart.ContentLink = this._contentLink.Text;
				}
			}
			catch (Exception ex)
			{
				this._contentLinkError = FrameworkClassesToolPart.CreateErrorMessage(WebPartPageResource.GetString("InvalidURLGeneral", new object[] { WebPartPageResource.GetString("ContentLinkLiteral") }));
				if (ex is WebPartPageUserException)
				{
					throw;
				}
				throw new WebPartPageUserException(WebPartPageResource.GetString("GenericErrorText"));
			}
			if (this._downLevel)
			{
				this._contentPart.Content = FrameworkClassesToolPart.GetDataAsXmlElement("Content", "http://schemas.microsoft.com/WebPart/v2/ContentEditor", this._downLevelContentField.Text);
			}
		}

		// Token: 0x0601C576 RID: 116086 RVA: 0x009A9748 File Offset: 0x009A7948
		protected override void RenderToolPart(HtmlTextWriter output)
		{
			SPPageContentManager.RegisterHiddenField(this.Page, ContentToolpart.ContentField, SPHttpUtility.NoEncode(this._contentPart.Content.InnerText));
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserGeneric", false);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			if (!Utility.CheckForCustomToolpane(this.Page) && SPContext.Current.Web.UIVersion <= 3)
			{
				output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionHead ms-bold", false);
				output.RenderBeginTag(HtmlTextWriterTag.Div);
				output.WriteLine(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("ContentEditorLiteral")));
				output.RenderEndTag();
				output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionBody", false);
				output.RenderBeginTag(HtmlTextWriterTag.Div);
				if (this._downLevel)
				{
					output.WriteLine(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("ContentDownLevelInstruction")));
					output.AddAttribute(HtmlTextWriterAttribute.Class, "UserControlGroup", false);
					output.RenderBeginTag(HtmlTextWriterTag.Div);
					this._downLevelContentField.RenderControl(output);
				}
				else
				{
					output.WriteLine(SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(WebPartPageResource.GetString("ContentInstruction")));
					output.WriteLine("<br/>");
					output.AddAttribute(HtmlTextWriterAttribute.Class, "UserControlGroup", false);
					output.AddStyleAttribute("padding-top", "5px");
					output.RenderBeginTag(HtmlTextWriterTag.Div);
					output.WriteLine(SPHttpUtility.NoEncode(this._editContentDesignViewButton));
					output.WriteLine("<br/>");
					output.RenderEndTag();
					output.WriteLine(SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(WebPartPageResource.GetString("ContentSourceInstruction")));
					output.WriteLine("<br/>");
					output.AddAttribute(HtmlTextWriterAttribute.Class, "UserControlGroup", false);
					output.AddStyleAttribute("padding-top", "5px");
					output.RenderBeginTag(HtmlTextWriterTag.Div);
					output.WriteLine(SPHttpUtility.NoEncode(this._editContentSourceViewButton));
					output.WriteLine("<br/>");
				}
				output.RenderEndTag();
				output.RenderEndTag();
			}
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionHead ms-bold", false);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			output.WriteLine(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("ContentLinkLiteral")));
			output.RenderEndTag();
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionBody", false);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			output.WriteLine(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("ContentLinkInstruction")));
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserControlGroup", false);
			output.AddAttribute(HtmlTextWriterAttribute.Style, "padding-bottom:2px", false);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			base.CreateLinkTextBoxAndBuilder(this._contentLink, output);
			output.WriteLine("<br/>");
			output.WriteLine(SPHttpUtility.NoEncode(this._testContentLinkButton));
			if (this._contentLinkError != null)
			{
				this._contentLinkError.RenderControl(output);
				output.WriteLine("<br/>");
			}
			output.RenderEndTag();
			output.RenderEndTag();
			output.RenderEndTag();
		}

		// Token: 0x0401792A RID: 96554
		private TextBox _contentLink;

		// Token: 0x0401792B RID: 96555
		private Literal _contentLinkError;

		// Token: 0x0401792C RID: 96556
		private TextBox _downLevelContentField;

		// Token: 0x0401792D RID: 96557
		private string _editContentDesignViewButton;

		// Token: 0x0401792E RID: 96558
		private string _editContentSourceViewButton;

		// Token: 0x0401792F RID: 96559
		private string _testContentLinkButton;

		// Token: 0x04017930 RID: 96560
		private ContentEditorWebPart _contentPart;

		// Token: 0x04017931 RID: 96561
		public static string ToolpartQualifier = "MsoContentToolpartBasic";

		// Token: 0x04017932 RID: 96562
		public static string ContentField = ContentToolpart.ToolpartQualifier + "ContentProperty";

		// Token: 0x04017933 RID: 96563
		private string EditButtonSourceViewEventHandler = string.Concat(new string[]
		{
			"javascript:",
			ContentToolpart.ToolpartQualifier,
			"Edit('",
			SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.UrlPathEncodeEx(Utility.MakeLayoutsServerRelative("zoombldr.aspx"), true)),
			"?culture=",
			Thread.CurrentThread.CurrentUICulture.Name,
			"',{0},{1},{2})"
		});

		// Token: 0x04017934 RID: 96564
		private string AlternativeRichTextEditorJS;

		// Token: 0x04017935 RID: 96565
		private bool ExistAlternativeEditor;

		// Token: 0x04017936 RID: 96566
		private string WebUrl = "";

		// Token: 0x04017937 RID: 96567
		private string StandardRichTextEditorJS = string.Concat(new string[]
		{
			"\r\n            function WP_LaunchStandardRichTextEditor(args)\r\n            {\r\n                ",
			ContentToolpart.ToolpartQualifier,
			"Edit('",
			SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.UrlPathEncodeEx(Utility.MakeLayoutsServerRelative("htmledit.aspx"), true)),
			"', args.hiddenField, args.webPart, args.lcid,args.webUrl);\r\n            }"
		});

		// Token: 0x04017938 RID: 96568
		private string BaseRichTextEditorJS = "\r\n            function WP_DetectAndLaunchEditor()\r\n            {{\r\n                var args = new Object();\r\n                args.hiddenField = document.getElementById('{0}');\r\n                args.webPart = {1};\r\n                args.lcid = _WebLocaleId_;\r\n                args.webUrl = '{2}';\r\n                args.existAlternativeRichTextEditor = '{3}';\r\n                WP_SetHtml(args);\r\n\r\n                if (args.existAlternativeRichTextEditor == 'False' \r\n                    || typeof WP_LaunchAlternativeRichTextEditor == 'undefined')\r\n                {{\r\n                    WP_LaunchStandardRichTextEditor(args);\r\n                }}\r\n                else\r\n                {{\r\n                    WP_LaunchAlternativeRichTextEditor(args);\r\n                }}\r\n            }}";
	}
}
