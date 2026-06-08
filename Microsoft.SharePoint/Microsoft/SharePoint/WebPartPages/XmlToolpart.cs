using System;
using System.Threading;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002FE3 RID: 12259
	internal sealed class XmlToolpart : FrameworkClassesToolPart
	{
		// Token: 0x0601DA9E RID: 121502 RVA: 0x00A3A850 File Offset: 0x00A38A50
		public XmlToolpart()
		{
			this.Title = WebPartPageResource.GetString("XmlToolPartCaption");
		}

		// Token: 0x0601DA9F RID: 121503 RVA: 0x00A3A8C8 File Offset: 0x00A38AC8
		private string CreateEditButton(string buttonText, string targetProperty, string editButtonEventHandler, string buttonID)
		{
			return string.Concat(new string[]
			{
				"<input id=\"",
				XmlToolpart.ToolpartQualifier,
				buttonID,
				"\" type=\"button\" class=\"UserButton\" value=\"",
				SPHttpUtility.HtmlEncode(buttonText),
				"\" onclick=\"",
				SPHttpUtility.NoEncode(string.Format(editButtonEventHandler, (targetProperty == "XML") ? XmlToolpart.XmlField : XmlToolpart.XslField)),
				"\" />"
			});
		}

		// Token: 0x0601DAA0 RID: 121504 RVA: 0x00A3A940 File Offset: 0x00A38B40
		protected override void CreateChildControls()
		{
			ScriptLink.Register(this, this.Page, "xtp.js", SPUtility.ContextCompatibilityLevel < 15);
			this._xmlPart = (XmlWebPart)base.ParentToolPane.SelectedAspWebPart;
			this._xmlLink = new TextBox();
			this._xmlLink.Text = this._xmlPart.XmlLink;
			int num = (Utility.IsToolPaneMaximized(this.Page) ? (175 + Utility.ChangeInToolPaneWidthWhenMaximized) : 175);
			this._xmlLink.Style["width"] = num + "px";
			this._xmlLink.Style["direction"] = "ltr";
			this._xmlLink.CssClass = "UserInput";
			this._xmlLink.ID = XmlToolpart.ToolpartQualifier + "xmllink";
			this._xmlLink.ToolTip = WebPartPageResource.GetString("XmlLinkLiteral");
			this._xmlLink.Attributes.Add(Utility.ToolpaneWidenAttribute, "true");
			this.Controls.Add(this._xmlLink);
			this._xslLink = new TextBox();
			this._xslLink.Text = this._xmlPart.XslLink;
			int num2 = (Utility.IsToolPaneMaximized(this.Page) ? (175 + Utility.ChangeInToolPaneWidthWhenMaximized) : 175);
			this._xslLink.Style["width"] = num2 + "px";
			this._xslLink.Style["direction"] = "ltr";
			this._xslLink.CssClass = "UserInput";
			this._xslLink.ID = XmlToolpart.ToolpartQualifier + "xsllink";
			this._xslLink.ToolTip = WebPartPageResource.GetString("XslLinkLiteral");
			this._xslLink.Attributes.Add(Utility.ToolpaneWidenAttribute, "true");
			this.Controls.Add(this._xslLink);
			if (!Utility.CheckForCustomToolpane(this.Page))
			{
				this._testXmlLinkButton = base.CreatePreviewButton(WebPartPageResource.GetString("TestLink"), this._xmlLink.ClientID, WebPartPageResource.GetString("InvalidURLGeneral", new object[] { WebPartPageResource.GetString("XmlLinkLiteral") }), "12", XmlToolpart.ToolpartQualifier + "TestLink_xml");
				this._testXslLinkButton = base.CreatePreviewButton(WebPartPageResource.GetString("TestLink"), this._xslLink.ClientID, WebPartPageResource.GetString("InvalidURLGeneral", new object[] { WebPartPageResource.GetString("XslLinkLiteral") }), "12", XmlToolpart.ToolpartQualifier + "TestLink_xsl");
			}
			if (this._downLevel)
			{
				this._downLevelXmlField = new TextBox();
				this._downLevelXmlField.TextMode = TextBoxMode.MultiLine;
				this._downLevelXmlField.Text = this._xmlPart.Xml.InnerText;
				this._downLevelXmlField.Style["width"] = "180px";
				this._downLevelXmlField.ID = XmlToolpart.ToolpartQualifier + "_downLevelXmlField";
				this._downLevelXmlField.ToolTip = WebPartPageResource.GetString("XmlLinkLiteral");
				this.Controls.Add(this._downLevelXmlField);
				this._downLevelXslField = new TextBox();
				this._downLevelXslField.TextMode = TextBoxMode.MultiLine;
				this._downLevelXslField.Text = this._xmlPart.Xsl.InnerText;
				this._downLevelXslField.Style["width"] = "180px";
				this._downLevelXslField.ID = XmlToolpart.ToolpartQualifier + "_downLevelXslField";
				this._downLevelXslField.ToolTip = WebPartPageResource.GetString("XslLinkLiteral");
				this.Controls.Add(this._downLevelXslField);
			}
			else
			{
				this._editXmlButton = this.CreateEditButton(WebPartPageResource.GetString("AddXml"), "XML", this.EditButtonEventHandler, "AddXml");
				this._editXslButton = this.CreateEditButton(WebPartPageResource.GetString("AddXsl"), "XSL", this.EditButtonEventHandler, "AddXsl");
			}
			base.CreateChildControls();
		}

		// Token: 0x0601DAA1 RID: 121505 RVA: 0x00A3AD80 File Offset: 0x00A38F80
		public sealed override void ApplyChanges()
		{
			this.EnsureChildControls();
			try
			{
				this._xmlPart.XmlLink = this._xmlLink.Text;
			}
			catch (Exception)
			{
				this._xmlLinkError = FrameworkClassesToolPart.CreateErrorMessage(WebPartPageResource.GetString("InvalidURLGeneral", new object[] { WebPartPageResource.GetString("XmlLinkLiteral") }));
			}
			try
			{
				this._xmlPart.XslLink = this._xslLink.Text;
			}
			catch (Exception)
			{
				this._xslLinkError = FrameworkClassesToolPart.CreateErrorMessage(WebPartPageResource.GetString("InvalidURLGeneral", new object[] { WebPartPageResource.GetString("XslLinkLiteral") }));
			}
			if (this._xmlLinkError != null || this._xslLinkError != null)
			{
				throw new WebPartPageUserException();
			}
			if (this._downLevel)
			{
				this._xmlPart.Xml = FrameworkClassesToolPart.GetDataAsXmlElement("XML", "http://schemas.microsoft.com/WebPart/v2/Xml", this._downLevelXmlField.Text);
				this._xmlPart.Xsl = FrameworkClassesToolPart.GetDataAsXmlElement("XSL", "http://schemas.microsoft.com/WebPart/v2/Xml", this._downLevelXslField.Text);
				return;
			}
			string value;
			if ((value = SPRequestParameterUtility.GetValue<string>(this.Page.Request, XmlToolpart.XmlField, SPRequestParameterSource.Form)) != null)
			{
				this._xmlPart.Xml = FrameworkClassesToolPart.GetDataAsXmlElement("XML", "http://schemas.microsoft.com/WebPart/v2/Xml", value);
			}
			string value2;
			if ((value2 = SPRequestParameterUtility.GetValue<string>(this.Page.Request, XmlToolpart.XslField, SPRequestParameterSource.Form)) != null)
			{
				this._xmlPart.Xsl = FrameworkClassesToolPart.GetDataAsXmlElement("XSL", "http://schemas.microsoft.com/WebPart/v2/Xml", value2);
			}
		}

		// Token: 0x0601DAA2 RID: 121506 RVA: 0x00A3AF0C File Offset: 0x00A3910C
		protected override void RenderToolPart(HtmlTextWriter output)
		{
			SPPageContentManager.RegisterHiddenField(this.Page, XmlToolpart.XmlField, SPHttpUtility.NoEncode(this._xmlPart.Xml.InnerText));
			SPPageContentManager.RegisterHiddenField(this.Page, XmlToolpart.XslField, SPHttpUtility.NoEncode(this._xmlPart.Xsl.InnerText));
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserGeneric", false);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			if (!base.ShouldHideProperty(typeof(XmlWebPart), "Xml"))
			{
				output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionHead ms-bold", false);
				output.RenderBeginTag(HtmlTextWriterTag.Div);
				output.WriteLine(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("XmlEditorLiteral")));
				output.RenderEndTag();
				output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionBody", false);
				output.RenderBeginTag(HtmlTextWriterTag.Div);
				output.WriteLine(SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(WebPartPageResource.GetString(this._downLevel ? "XmlDownLevelInstruction" : "XmlInstruction")));
				output.AddAttribute(HtmlTextWriterAttribute.Class, "UserControlGroup", false);
				if (this._downLevel)
				{
					output.RenderBeginTag(HtmlTextWriterTag.Div);
					this._downLevelXmlField.RenderControl(output);
				}
				else
				{
					output.WriteLine("<br/>");
					output.AddStyleAttribute("padding-top", "5px");
					output.RenderBeginTag(HtmlTextWriterTag.Div);
					output.WriteLine(SPHttpUtility.NoEncode(this._editXmlButton));
				}
				output.RenderEndTag();
				output.RenderEndTag();
			}
			if (!base.ShouldHideProperty(typeof(XmlWebPart), "XmlLink"))
			{
				output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionHead ms-bold", false);
				output.RenderBeginTag(HtmlTextWriterTag.Div);
				output.WriteLine(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("XmlLinkLiteral")));
				output.RenderEndTag();
				output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionBody", false);
				output.RenderBeginTag(HtmlTextWriterTag.Div);
				output.WriteLine(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("XmlLinkInstruction")));
				output.AddAttribute(HtmlTextWriterAttribute.Class, "UserControlGroup", false);
				output.RenderBeginTag(HtmlTextWriterTag.Div);
				base.CreateLinkTextBoxAndBuilder(this._xmlLink, output);
				output.WriteLine("<br/>");
				output.WriteLine(SPHttpUtility.NoEncode(this._testXmlLinkButton));
				if (this._xmlLinkError != null)
				{
					this._xmlLinkError.RenderControl(output);
					output.WriteLine("<br/>");
				}
				output.RenderEndTag();
				output.RenderEndTag();
				base.RenderSeperator(output);
			}
			if (!base.ShouldHideProperty(typeof(XmlWebPart), "Xsl"))
			{
				output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionHead ms-bold", false);
				output.RenderBeginTag(HtmlTextWriterTag.Div);
				output.WriteLine(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("XslEditorLiteral")));
				output.RenderEndTag();
				output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionBody", false);
				output.RenderBeginTag(HtmlTextWriterTag.Div);
				output.WriteLine(SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(WebPartPageResource.GetString(this._downLevel ? "XslDownLevelInstruction" : "XslInstruction")));
				output.AddAttribute(HtmlTextWriterAttribute.Class, "UserControlGroup", false);
				if (this._downLevel)
				{
					output.RenderBeginTag(HtmlTextWriterTag.Div);
					this._downLevelXslField.RenderControl(output);
				}
				else
				{
					output.WriteLine("<br/>");
					output.AddStyleAttribute("padding-top", "5px");
					output.RenderBeginTag(HtmlTextWriterTag.Div);
					output.WriteLine(SPHttpUtility.NoEncode(this._editXslButton));
				}
				output.RenderEndTag();
				output.RenderEndTag();
			}
			if (!base.ShouldHideProperty(typeof(XmlWebPart), "XslLink"))
			{
				output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionHead ms-bold", false);
				output.RenderBeginTag(HtmlTextWriterTag.Div);
				output.WriteLine(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("XslLinkLiteral")));
				output.RenderEndTag();
				output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionBody", false);
				output.RenderBeginTag(HtmlTextWriterTag.Div);
				output.WriteLine(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("XslLinkInstruction")));
				output.AddAttribute(HtmlTextWriterAttribute.Class, "UserControlGroup", false);
				output.AddAttribute(HtmlTextWriterAttribute.Style, "padding-bottom:2px");
				output.RenderBeginTag(HtmlTextWriterTag.Div);
				base.CreateLinkTextBoxAndBuilder(this._xslLink, output);
				output.WriteLine("<br/>");
				output.WriteLine(SPHttpUtility.NoEncode(this._testXslLinkButton));
				if (this._xslLinkError != null)
				{
					this._xslLinkError.RenderControl(output);
					output.WriteLine("<br/>");
				}
				output.RenderEndTag();
				output.RenderEndTag();
			}
			output.RenderEndTag();
		}

		// Token: 0x04018D71 RID: 101745
		private TextBox _xmlLink;

		// Token: 0x04018D72 RID: 101746
		private TextBox _xslLink;

		// Token: 0x04018D73 RID: 101747
		private Literal _xmlLinkError;

		// Token: 0x04018D74 RID: 101748
		private Literal _xslLinkError;

		// Token: 0x04018D75 RID: 101749
		private TextBox _downLevelXmlField;

		// Token: 0x04018D76 RID: 101750
		private TextBox _downLevelXslField;

		// Token: 0x04018D77 RID: 101751
		private string _editXslButton;

		// Token: 0x04018D78 RID: 101752
		private string _editXmlButton;

		// Token: 0x04018D79 RID: 101753
		private string _testXslLinkButton;

		// Token: 0x04018D7A RID: 101754
		private string _testXmlLinkButton;

		// Token: 0x04018D7B RID: 101755
		private XmlWebPart _xmlPart;

		// Token: 0x04018D7C RID: 101756
		private static string ToolpartQualifier = "MsoXmlToolpartBasic";

		// Token: 0x04018D7D RID: 101757
		private static string XmlField = XmlToolpart.ToolpartQualifier + "XmlProperty";

		// Token: 0x04018D7E RID: 101758
		private static string XslField = XmlToolpart.ToolpartQualifier + "XslProperty";

		// Token: 0x04018D7F RID: 101759
		private string EditButtonEventHandler = string.Concat(new string[]
		{
			"javascript:MsoXmlToolpartSourceEdit('",
			SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.UrlPathEncodeEx(Utility.MakeLayoutsServerRelative("zoombldr.aspx"), true)),
			"?culture=",
			Thread.CurrentThread.CurrentUICulture.Name,
			"',{0})"
		});
	}
}
