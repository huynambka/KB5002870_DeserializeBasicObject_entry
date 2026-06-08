using System;
using System.Threading;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002ED8 RID: 11992
	internal sealed class SimpleFormToolPart : FrameworkClassesToolPart
	{
		// Token: 0x0601CFE6 RID: 118758 RVA: 0x009EBA2C File Offset: 0x009E9C2C
		public SimpleFormToolPart()
		{
			this.Title = WebPartPageResource.GetString("SimpleFormToolPartCaption");
		}

		// Token: 0x0601CFE7 RID: 118759 RVA: 0x009EBAB4 File Offset: 0x009E9CB4
		private string CreateEditButton(string buttonText, string editButtonEventHandler)
		{
			return string.Concat(new string[]
			{
				"<input type=\"button\" class=\"UserButton\" style=\"width:",
				SPHttpUtility.EcmaScriptStringLiteralEncode(WebPartPageResource.GetString("SimpleFormToolPartButtonWidth")),
				"px;\" value=\"",
				SPHttpUtility.HtmlEncode(buttonText),
				"\" onclick=\"",
				SPHttpUtility.NoEncode(string.Format(editButtonEventHandler, SimpleFormToolPart.ContentField, this._simpleFormPart.ClientName)),
				"\" />"
			});
		}

		// Token: 0x0601CFE8 RID: 118760 RVA: 0x009EBB28 File Offset: 0x009E9D28
		protected override void CreateChildControls()
		{
			ScriptLink.Register(this, this.Page, "ctp.js", SPUtility.ContextCompatibilityLevel < 15);
			this._simpleFormPart = (SimpleFormWebPart)base.ParentToolPane.SelectedAspWebPart;
			if (this._downLevel)
			{
				this._downLevelContentField = new TextBox();
				this._downLevelContentField.TextMode = TextBoxMode.MultiLine;
				this._downLevelContentField.Text = this._simpleFormPart.Content;
				this._downLevelContentField.Style["width"] = "180px";
				this._downLevelContentField.ID = SimpleFormToolPart.ToolpartQualifier + "_downLevelContentField";
				this._downLevelContentField.ToolTip = WebPartPageResource.GetString("ContentLiteral");
				this.Controls.Add(this._downLevelContentField);
			}
			else
			{
				this._editContentSourceViewButton = this.CreateEditButton(WebPartPageResource.GetString("SourceViewLiteral"), this.EditButtonSourceViewEventHandler);
			}
			base.CreateChildControls();
		}

		// Token: 0x0601CFE9 RID: 118761 RVA: 0x009EBC1C File Offset: 0x009E9E1C
		public sealed override void ApplyChanges()
		{
			this.EnsureChildControls();
			if (this._downLevel)
			{
				this._simpleFormPart.Content = this._downLevelContentField.Text;
				return;
			}
			string value = SPRequestParameterUtility.GetValue<string>(this.Page.Request, SimpleFormToolPart.ContentField, SPRequestParameterSource.Form);
			this._simpleFormPart.Content = value;
		}

		// Token: 0x0601CFEA RID: 118762 RVA: 0x009EBC74 File Offset: 0x009E9E74
		protected override void RenderToolPart(HtmlTextWriter output)
		{
			SPPageContentManager.RegisterHiddenField(this.Page, SimpleFormToolPart.ContentField, SPHttpUtility.NoEncode(this._simpleFormPart.Content));
			if (!Utility.CheckForCustomToolpane(this.Page))
			{
				output.AddAttribute(HtmlTextWriterAttribute.Class, "UserGeneric", false);
				output.RenderBeginTag(HtmlTextWriterTag.Div);
				if (!base.ShouldHideProperty(typeof(SimpleFormToolPart), "Content"))
				{
					output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionHead", false);
					output.AddStyleAttribute(HtmlTextWriterStyle.FontWeight, "bold");
					output.RenderBeginTag(HtmlTextWriterTag.Div);
					output.WriteLine(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("FormEditorLiteral")));
					output.RenderEndTag();
					output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionBody", false);
					output.RenderBeginTag(HtmlTextWriterTag.Div);
					output.WriteLine(SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(WebPartPageResource.GetString(this._downLevel ? "ContentDownLevelInstruction" : "SimpleFormInstruction")));
					output.AddAttribute(HtmlTextWriterAttribute.Class, "UserControlGroup", false);
					if (this._downLevel)
					{
						output.RenderBeginTag(HtmlTextWriterTag.Div);
						this._downLevelContentField.RenderControl(output);
					}
					else
					{
						output.WriteLine("<br/>");
						output.AddStyleAttribute("padding-top", "5px");
						output.RenderBeginTag(HtmlTextWriterTag.Div);
						output.WriteLine(SPHttpUtility.NoEncode(this._editContentSourceViewButton));
					}
					output.RenderEndTag();
					output.RenderEndTag();
				}
				output.RenderEndTag();
			}
		}

		// Token: 0x040181F7 RID: 98807
		private TextBox _downLevelContentField;

		// Token: 0x040181F8 RID: 98808
		private string _editContentSourceViewButton;

		// Token: 0x040181F9 RID: 98809
		private SimpleFormWebPart _simpleFormPart;

		// Token: 0x040181FA RID: 98810
		public static string ToolpartQualifier = "MsoSimpleFormToolpartBasic";

		// Token: 0x040181FB RID: 98811
		public static string ContentField = SimpleFormToolPart.ToolpartQualifier + "ContentProperty";

		// Token: 0x040181FC RID: 98812
		private string EditButtonSourceViewEventHandler = string.Concat(new string[]
		{
			"javascript:",
			SimpleFormToolPart.ToolpartQualifier,
			"Edit('",
			SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.UrlPathEncodeEx(Utility.MakeLayoutsServerRelative("zoombldr.aspx"), true)),
			"?culture=",
			Thread.CurrentThread.CurrentUICulture.Name,
			"',{0}, null)"
		});
	}
}
