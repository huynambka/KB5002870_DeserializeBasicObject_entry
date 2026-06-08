using System;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002DA2 RID: 11682
	internal sealed class PageViewerToolpart : FrameworkClassesToolPart
	{
		// Token: 0x0601C55B RID: 116059 RVA: 0x009A83B6 File Offset: 0x009A65B6
		public PageViewerToolpart()
		{
			this.Title = WebPartPageResource.GetString("PageViewerToolPartCaption");
		}

		// Token: 0x0601C55C RID: 116060 RVA: 0x009A83DC File Offset: 0x009A65DC
		private string CreatePageViewerPreviewButton()
		{
			if (this._downLevel)
			{
				return string.Concat(new string[]
				{
					"<a id=\"MsoPageViewerToolpartTestLink\" href=\"#\" title=\"",
					SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("TestLinkNewWindow")),
					"\" onclick=\"javascript:MsoFrameworkPageViewerToolpartDLPreview(document.forms[MSOWebPartPageFormName].",
					this._contentLink.ClientID,
					".value);\" >(",
					SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("TestLink")),
					")</a>"
				});
			}
			return string.Concat(new string[]
			{
				"<a id=\"MsoPageViewerToolpartTestLink\" href=\"#\" title=\"",
				SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("TestLinkNewWindow")),
				"\" onclick=\"javascript:MsoFrameworkPageViewerToolpartPreview(document.forms[MSOWebPartPageFormName].",
				this._contentLink.ClientID,
				".value,document.getElementById('",
				this._optionButtons[0].ClientID,
				"').name);\" >(",
				SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("TestLink")),
				")</a>"
			});
		}

		// Token: 0x0601C55D RID: 116061 RVA: 0x009A84CC File Offset: 0x009A66CC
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
			if ((this._pageViewerPart.SourceType & PathPattern.File) != PathPattern.None)
			{
				radioButton3.Checked = true;
			}
			else if ((this._pageViewerPart.SourceType & PathPattern.Folder) != PathPattern.None)
			{
				radioButton2.Checked = true;
			}
			else
			{
				radioButton.Checked = true;
			}
			return new RadioButton[] { radioButton, radioButton2, radioButton3 };
		}

		// Token: 0x0601C55E RID: 116062 RVA: 0x009A85BC File Offset: 0x009A67BC
		protected override void CreateChildControls()
		{
			ScriptLink.Register(this, this.Page, "cvtp.js", SPUtility.ContextCompatibilityLevel < 15);
			this._pageViewerPart = (PageViewerWebPart)base.ParentToolPane.SelectedAspWebPart;
			this._contentLink = new TextBox();
			this._contentLink.Text = this._pageViewerPart.ContentLink;
			this._contentLink.CssClass = "UserInput";
			int num = (Utility.IsToolPaneMaximized(this.Page) ? (175 + Utility.ChangeInToolPaneWidthWhenMaximized) : 175);
			this._contentLink.Style["width"] = num + "px";
			this._contentLink.Style["direction"] = "ltr";
			this._contentLink.ID = "MsoPageViewerToolpartcontentlink";
			this._contentLink.ToolTip = WebPartPageResource.GetString("LinkLiteral");
			this._contentLink.Attributes.Add(Utility.ToolpaneWidenAttribute, "true");
			this.Controls.Add(this._contentLink);
			if (!this._downLevel)
			{
				this._optionButtons = this.CreateOptionGroupButtons();
				this.Controls.Add(this._optionButtons[0]);
				this.Controls.Add(this._optionButtons[1]);
				this.Controls.Add(this._optionButtons[2]);
			}
			if (!Utility.CheckForCustomToolpane(this.Page))
			{
				this._previewButton = this.CreatePageViewerPreviewButton();
			}
			base.CreateChildControls();
		}

		// Token: 0x0601C55F RID: 116063 RVA: 0x009A8748 File Offset: 0x009A6948
		public sealed override void ApplyChanges()
		{
			this.EnsureChildControls();
			string text;
			if ((text = this._contentLink.Text).Length > 0)
			{
				if (this._downLevel)
				{
					PathPattern pathPattern = PathPattern.None;
					if (base.IsLinkValueEmpty(text))
					{
						text = string.Empty;
					}
					else if ((pathPattern = Utility.CheckPath(text, PathPattern.All)) == PathPattern.None)
					{
						this._error = FrameworkClassesToolPart.CreateErrorMessage(WebPartPageResource.GetString("InvalidPath", new object[] { WebPartPageResource.GetString("LinkLiteral") }));
					}
					try
					{
						this._pageViewerPart.SourceType = (((pathPattern & (PathPattern.File | PathPattern.Folder)) == (PathPattern.File | PathPattern.Folder)) ? (Path.HasExtension(text) ? PathPattern.File : PathPattern.Folder) : pathPattern);
						goto IL_01B5;
					}
					catch
					{
						this._pageViewerPart.SourceType = pathPattern;
						goto IL_01B5;
					}
				}
				if (this._optionButtons[0].Checked)
				{
					if (base.IsLinkValueEmpty(text))
					{
						text = string.Empty;
					}
					else if (Utility.CheckPath(text, PathPattern.URL | PathPattern.RelativeURL) == PathPattern.None)
					{
						this._error = FrameworkClassesToolPart.CreateErrorMessage(WebPartPageResource.GetString("InvalidURLGeneral", new object[] { WebPartPageResource.GetString("LinkLiteral") }));
					}
					this._pageViewerPart.SourceType = PathPattern.URL;
				}
				else if (this._optionButtons[1].Checked)
				{
					if (Utility.CheckPath(text, PathPattern.Folder) == PathPattern.None)
					{
						this._error = FrameworkClassesToolPart.CreateErrorMessage(WebPartPageResource.GetString("InvalidPath", new object[] { WebPartPageResource.GetString("LinkLiteral") }));
					}
					this._pageViewerPart.SourceType = PathPattern.Folder;
				}
				else if (this._optionButtons[2].Checked)
				{
					if (Utility.CheckPath(text, PathPattern.File) == PathPattern.None)
					{
						this._error = FrameworkClassesToolPart.CreateErrorMessage(WebPartPageResource.GetString("InvalidFilePath", new object[] { WebPartPageResource.GetString("LinkLiteral") }));
					}
					this._pageViewerPart.SourceType = PathPattern.File;
				}
				IL_01B5:
				if (this._error != null)
				{
					throw new ApplicationException();
				}
			}
			try
			{
				this._pageViewerPart.ContentLink = text;
			}
			catch (WebPartPageUserException ex)
			{
				this._error = FrameworkClassesToolPart.CreateErrorMessage(ex.Message);
				throw;
			}
		}

		// Token: 0x0601C560 RID: 116064 RVA: 0x009A8958 File Offset: 0x009A6B58
		protected override void RenderToolPart(HtmlTextWriter output)
		{
			if (this._contentLink.Text.Length == 0 && !this._downLevel && this._optionButtons[0].Checked)
			{
				this._contentLink.Text = "http://";
			}
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserGeneric", false);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			if (!this._downLevel)
			{
				this._optionButtons[0].Attributes["onclick"] = string.Format(this.OptionButtonEventHandler, "0", this._contentLink.ClientID);
				this._optionButtons[1].Attributes["onclick"] = string.Format(this.OptionButtonEventHandler, "1", this._contentLink.ClientID);
				this._optionButtons[2].Attributes["onclick"] = string.Format(this.OptionButtonEventHandler, "2", this._contentLink.ClientID);
				output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionHead", false);
				output.RenderBeginTag(HtmlTextWriterTag.Div);
				output.WriteLine(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("PageViewerInstruction")));
				output.RenderEndTag();
				output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionBody", false);
				output.RenderBeginTag(HtmlTextWriterTag.Div);
				output.AddAttribute(HtmlTextWriterAttribute.Class, "UserControlGroup", false);
				output.RenderBeginTag(HtmlTextWriterTag.Div);
				output.Write("<NOBR>");
				this._optionButtons[0].RenderControl(output);
				output.Write("</NOBR><br/><NOBR>");
				this._optionButtons[1].RenderControl(output);
				output.Write("</NOBR><br/><NOBR>");
				output.RenderBeginTag(HtmlTextWriterTag.Div);
				this._optionButtons[2].RenderControl(output);
				output.RenderEndTag();
				output.Write("</NOBR>");
				output.RenderEndTag();
				output.RenderEndTag();
			}
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionHead ms-bold", false);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			output.WriteLine(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("LinkLiteral")));
			output.RenderEndTag();
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionBody", false);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			output.WriteLine(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString(this._downLevel ? "PageViewerLinkDownLevelInstruction" : "PageViewerLinkInstruction")) + this._previewButton);
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserControlGroup", false);
			output.AddAttribute(HtmlTextWriterAttribute.Style, "padding-bottom:2px", false);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			base.CreateLinkTextBoxAndBuilder(this._contentLink, output);
			output.WriteLine("<br/>");
			if (this._error != null)
			{
				this._error.RenderControl(output);
				output.WriteLine("<br/>");
			}
			output.RenderEndTag();
			output.RenderEndTag();
			output.RenderEndTag();
		}

		// Token: 0x0401791C RID: 96540
		private const string ToolpartQualifier = "MsoPageViewerToolpart";

		// Token: 0x0401791D RID: 96541
		private const string OptionGroupID = "MsoPageViewerToolpartOptionGroup";

		// Token: 0x0401791E RID: 96542
		private const string previewButtonEventHandler = "MsoFrameworkPageViewerToolpartPreview";

		// Token: 0x0401791F RID: 96543
		private const string previewButtonDownLevelEventHandler = "MsoFrameworkPageViewerToolpartDLPreview";

		// Token: 0x04017920 RID: 96544
		private const string BrowseOnClickEventHandler = "javascript:MsoPageViewerToolpartBrowseOnClick('{0}')";

		// Token: 0x04017921 RID: 96545
		private TextBox _contentLink;

		// Token: 0x04017922 RID: 96546
		private Literal _error;

		// Token: 0x04017923 RID: 96547
		private string _previewButton;

		// Token: 0x04017924 RID: 96548
		private RadioButton[] _optionButtons;

		// Token: 0x04017925 RID: 96549
		private PageViewerWebPart _pageViewerPart;

		// Token: 0x04017926 RID: 96550
		private string OptionButtonEventHandler = "javascript:MsoPageViewerToolpartOptionsEventHandler({0}, document.forms[MSOWebPartPageFormName].{1});";
	}
}
