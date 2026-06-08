using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002DC6 RID: 11718
	internal sealed class DataViewToolPart : FrameworkClassesToolPart
	{
		// Token: 0x0601C69C RID: 116380 RVA: 0x009B1FFC File Offset: 0x009B01FC
		public DataViewToolPart()
		{
			this.Title = WebPartPageResource.GetString("DataViewToolPartCaption");
		}

		// Token: 0x0601C69D RID: 116381 RVA: 0x009B206C File Offset: 0x009B026C
		private string CreateEditButton(string buttonText, string editButtonEventHandler, bool dirNeeded, string buttonID, string field)
		{
			string text = "'ltr'";
			if (dirNeeded && Utility.IsBidiLocale(base.Web.Language))
			{
				text = "'rtl'";
			}
			return string.Concat(new string[]
			{
				"<input id=\"",
				DataViewToolPart.ToolpartQualifier,
				buttonID,
				"\" type=\"button\" class=\"UserButton\" style=\"width:",
				SPHttpUtility.EcmaScriptStringLiteralEncode(WebPartPageResource.GetString("ContentToolPartButtonWidth")),
				"px;\" value=\"",
				SPHttpUtility.HtmlEncode(buttonText),
				"\" onclick=\"",
				SPHttpUtility.NoEncode(string.Format(editButtonEventHandler, field, text)),
				"\" />"
			});
		}

		// Token: 0x0601C69E RID: 116382 RVA: 0x009B210C File Offset: 0x009B030C
		private string CreateBuilderButton(TextBox parentTextBox, string editButtonEventHandler)
		{
			return string.Concat(new string[]
			{
				"&#160;<input type=\"button\" value=\"...\" id=\"",
				parentTextBox.ClientID,
				"Builder\" title=\"",
				SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("BuilderToolTip")),
				"\" class=\"ms-PropGridBuilderButton\" style=\"display:inline\" onclick=\"",
				SPHttpUtility.NoEncode(string.Format(editButtonEventHandler, parentTextBox.ClientID, false)),
				";\" />"
			});
		}

		// Token: 0x0601C69F RID: 116383 RVA: 0x009B217C File Offset: 0x009B037C
		protected override void CreateChildControls()
		{
			bool flag = Utility.CheckForCustomToolpane(this.Page);
			ScriptLink.Register(this, this.Page, "ctp.js", SPUtility.ContextCompatibilityLevel < 15);
			this._dataViewPart = (DataViewWebPart)base.ParentToolPane.SelectedAspWebPart;
			if (this._downLevel || flag)
			{
				this._downLevelXslField = new TextBox();
				this._downLevelXslField.TextMode = TextBoxMode.MultiLine;
				this._downLevelXslField.Text = this._dataViewPart.Xsl;
				this._downLevelXslField.Style["width"] = "180px";
				this._downLevelXslField.ID = DataViewToolPart.ToolpartQualifier + "_downLevelXslField";
				this._downLevelXslField.ToolTip = WebPartPageResource.GetString("ContentLiteral");
				this.Controls.Add(this._downLevelXslField);
				this._downLevelDataQueryField = new TextBox();
				this._downLevelDataQueryField.TextMode = TextBoxMode.MultiLine;
				this._downLevelDataQueryField.Text = this._dataViewPart.DataQuery;
				this._downLevelDataQueryField.Style["width"] = "180px";
				this._downLevelDataQueryField.ID = DataViewToolPart.ToolpartQualifier + "_downLevelDataQueryField";
				this._downLevelDataQueryField.ToolTip = WebPartPageResource.GetString("ContentLiteral");
				this.Controls.Add(this._downLevelDataQueryField);
				this._downLevelParamBindingsField = new TextBox();
				this._downLevelParamBindingsField.TextMode = TextBoxMode.MultiLine;
				this._downLevelParamBindingsField.Text = this._dataViewPart.ParameterBindings;
				this._downLevelParamBindingsField.Style["width"] = "180px";
				this._downLevelParamBindingsField.ID = DataViewToolPart.ToolpartQualifier + "_downLevelParamBindingsField";
				this._downLevelParamBindingsField.ToolTip = WebPartPageResource.GetString("ContentLiteral");
				this.Controls.Add(this._downLevelParamBindingsField);
				if (flag)
				{
					this._editXslSourceViewButton = this.CreateBuilderButton(this._downLevelXslField, this.EditButtonSourceViewEventHandler);
					this._editDataQuerySourceViewButton = this.CreateBuilderButton(this._downLevelDataQueryField, this.EditButtonSourceViewEventHandler);
					this._editParamBindingsSourceViewButton = this.CreateBuilderButton(this._downLevelParamBindingsField, this.EditButtonSourceViewEventHandler);
				}
			}
			else
			{
				this._editXslSourceViewButton = this.CreateEditButton(WebPartPageResource.GetString("SourceViewLiteral"), this.EditButtonSourceViewEventHandler, false, "a", DataViewToolPart.XslField);
				this._editDataQuerySourceViewButton = this.CreateEditButton(WebPartPageResource.GetString("DataQueryEditor"), this.EditButtonSourceViewEventHandler, false, "b", DataViewToolPart.DataQueryField);
				this._editParamBindingsSourceViewButton = this.CreateEditButton(WebPartPageResource.GetString("ParamBindingsEditor"), this.EditButtonSourceViewEventHandler, false, "c", DataViewToolPart.ParamBindingsField);
			}
			base.CreateChildControls();
		}

		// Token: 0x0601C6A0 RID: 116384 RVA: 0x009B2434 File Offset: 0x009B0634
		public sealed override void ApplyChanges()
		{
			this.EnsureChildControls();
			if (this._downLevel || Utility.CheckForCustomToolpane(this.Page))
			{
				this._dataViewPart.Xsl = this._downLevelXslField.Text;
				this._dataViewPart.DataQuery = this._downLevelDataQueryField.Text;
				this._dataViewPart.ParameterBindings = this._downLevelParamBindingsField.Text;
				return;
			}
			string value = SPRequestParameterUtility.GetValue<string>(this.Page.Request, DataViewToolPart.XslField, SPRequestParameterSource.Form);
			if (value != null)
			{
				this._dataViewPart.Xsl = value;
			}
			string value2 = SPRequestParameterUtility.GetValue<string>(this.Page.Request, DataViewToolPart.DataQueryField, SPRequestParameterSource.Form);
			if (value2 != null)
			{
				this._dataViewPart.DataQuery = value2;
			}
			string value3 = SPRequestParameterUtility.GetValue<string>(this.Page.Request, DataViewToolPart.ParamBindingsField, SPRequestParameterSource.Form);
			if (value3 != null)
			{
				this._dataViewPart.ParameterBindings = value3;
			}
		}

		// Token: 0x0601C6A1 RID: 116385 RVA: 0x009B2514 File Offset: 0x009B0714
		protected override void RenderToolPart(HtmlTextWriter output)
		{
			bool flag = Utility.CheckForCustomToolpane(this.Page);
			SPPageContentManager.RegisterHiddenField(this.Page, DataViewToolPart.XslField, SPHttpUtility.NoEncode(this._dataViewPart.Xsl));
			SPPageContentManager.RegisterHiddenField(this.Page, DataViewToolPart.DataQueryField, SPHttpUtility.NoEncode(this._dataViewPart.DataQuery));
			SPPageContentManager.RegisterHiddenField(this.Page, DataViewToolPart.ParamBindingsField, SPHttpUtility.NoEncode(this._dataViewPart.ParameterBindings));
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserGeneric", false);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			if (!base.ShouldHideProperty(typeof(DataViewWebPart), "Xsl"))
			{
				output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionHead ms-bold", false);
				output.RenderBeginTag(HtmlTextWriterTag.Div);
				output.WriteLine(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("XslEditorLiteral")));
				output.RenderEndTag();
				output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionBody", false);
				output.RenderBeginTag(HtmlTextWriterTag.Div);
				if (this._downLevel || flag)
				{
					output.WriteLine(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("XslDownLevelInstruction")));
					output.AddAttribute(HtmlTextWriterAttribute.Class, "UserControlGroup", false);
					output.AddStyleAttribute("direction", "ltr");
					output.RenderBeginTag(HtmlTextWriterTag.Div);
					this.RenderBuildableTextBoxDownlevel(output, this._downLevelXslField, this._editXslSourceViewButton, flag);
				}
				else
				{
					output.WriteLine(SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(WebPartPageResource.GetString("XslInstruction")));
					output.WriteLine("<br/>");
					output.AddAttribute(HtmlTextWriterAttribute.Class, "UserControlGroup", false);
					output.RenderBeginTag(HtmlTextWriterTag.Div);
					output.WriteLine(SPHttpUtility.NoEncode(this._editXslSourceViewButton));
					output.WriteLine("<br/><br/>");
				}
				output.RenderEndTag();
				output.RenderEndTag();
			}
			if (!base.ShouldHideProperty(typeof(DataViewWebPart), "DataQuery"))
			{
				output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionHead ms-bold", false);
				output.RenderBeginTag(HtmlTextWriterTag.Div);
				output.WriteLine(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("DataQueryEditorLiteral")));
				output.RenderEndTag();
				output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionBody", false);
				output.RenderBeginTag(HtmlTextWriterTag.Div);
				if (this._downLevel || flag)
				{
					output.WriteLine(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("DataQueryDownLevelInstruction")));
					output.AddAttribute(HtmlTextWriterAttribute.Class, "UserControlGroup", false);
					output.AddStyleAttribute("direction", "ltr");
					output.RenderBeginTag(HtmlTextWriterTag.Div);
					this.RenderBuildableTextBoxDownlevel(output, this._downLevelDataQueryField, this._editDataQuerySourceViewButton, flag);
				}
				else
				{
					output.WriteLine(SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(WebPartPageResource.GetString("DataQueryInstruction")));
					output.WriteLine("<br/>");
					output.AddAttribute(HtmlTextWriterAttribute.Class, "UserControlGroup", false);
					output.RenderBeginTag(HtmlTextWriterTag.Div);
					output.WriteLine(SPHttpUtility.NoEncode(this._editDataQuerySourceViewButton));
					output.WriteLine("<br/><br/>");
				}
				output.RenderEndTag();
				output.RenderEndTag();
			}
			if (!base.ShouldHideProperty(typeof(DataViewWebPart), "ParameterBindings"))
			{
				output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionHead ms-bold", false);
				output.RenderBeginTag(HtmlTextWriterTag.Div);
				output.WriteLine(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("ParamBindingsEditorLiteral")));
				output.RenderEndTag();
				output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionBody", false);
				output.RenderBeginTag(HtmlTextWriterTag.Div);
				if (this._downLevel || Utility.CheckForCustomToolpane(this.Page))
				{
					output.WriteLine(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("ParamBindingsDownLevelInstruction")));
					output.AddAttribute(HtmlTextWriterAttribute.Class, "UserControlGroup", false);
					output.AddStyleAttribute("direction", "ltr");
					output.RenderBeginTag(HtmlTextWriterTag.Div);
					this.RenderBuildableTextBoxDownlevel(output, this._downLevelParamBindingsField, this._editParamBindingsSourceViewButton, flag);
				}
				else
				{
					output.WriteLine(SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(WebPartPageResource.GetString("ParamBindingsInstruction")));
					output.WriteLine("<br/>");
					output.AddAttribute(HtmlTextWriterAttribute.Class, "UserControlGroup", false);
					output.RenderBeginTag(HtmlTextWriterTag.Div);
					output.WriteLine(SPHttpUtility.NoEncode(this._editParamBindingsSourceViewButton));
					output.WriteLine("<br/><br/>");
				}
				output.RenderEndTag();
				output.RenderEndTag();
			}
			output.RenderEndTag();
		}

		// Token: 0x0601C6A2 RID: 116386 RVA: 0x009B2904 File Offset: 0x009B0B04
		private void RenderBuildableTextBoxDownlevel(HtmlTextWriter output, TextBox textBox, string builderSource, bool inCustomToolpane)
		{
			if (inCustomToolpane)
			{
				output.AddAttribute(HtmlTextWriterAttribute.Border, "0", false);
				output.AddAttribute(HtmlTextWriterAttribute.Cellpadding, "0", false);
				output.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "0", false);
				output.AddAttribute(HtmlTextWriterAttribute.Width, "100%", false);
				output.RenderBeginTag(HtmlTextWriterTag.Table);
				output.AddAttribute(HtmlTextWriterAttribute.Valign, "top", false);
				output.RenderBeginTag(HtmlTextWriterTag.Tr);
				output.RenderBeginTag(HtmlTextWriterTag.Td);
			}
			textBox.RenderControl(output);
			if (inCustomToolpane)
			{
				output.RenderEndTag();
				output.AddAttribute(HtmlTextWriterAttribute.Width, "100%", false);
				output.AddAttribute(HtmlTextWriterAttribute.Align, "left", false);
				output.RenderBeginTag(HtmlTextWriterTag.Td);
				output.WriteLine(SPHttpUtility.NoEncode(builderSource));
				output.RenderEndTag();
				output.RenderEndTag();
				output.RenderEndTag();
			}
		}

		// Token: 0x040179FB RID: 96763
		public static string ToolpartQualifier = "MsoDataViewToolpartBasic";

		// Token: 0x040179FC RID: 96764
		public static string XslField = DataViewToolPart.ToolpartQualifier + "XslProperty";

		// Token: 0x040179FD RID: 96765
		public static string DataQueryField = DataViewToolPart.ToolpartQualifier + "DataQueryProperty";

		// Token: 0x040179FE RID: 96766
		public static string ParamBindingsField = DataViewToolPart.ToolpartQualifier + "ParamBindingsProperty";

		// Token: 0x040179FF RID: 96767
		private TextBox _downLevelXslField;

		// Token: 0x04017A00 RID: 96768
		private TextBox _downLevelDataQueryField;

		// Token: 0x04017A01 RID: 96769
		private TextBox _downLevelParamBindingsField;

		// Token: 0x04017A02 RID: 96770
		private string _editXslSourceViewButton;

		// Token: 0x04017A03 RID: 96771
		private string _editDataQuerySourceViewButton;

		// Token: 0x04017A04 RID: 96772
		private string _editParamBindingsSourceViewButton;

		// Token: 0x04017A05 RID: 96773
		private DataViewWebPart _dataViewPart;

		// Token: 0x04017A06 RID: 96774
		private string EditButtonSourceViewEventHandler = string.Concat(new string[]
		{
			"javascript:",
			ContentToolpart.ToolpartQualifier,
			"Edit('",
			SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.UrlPathEncodeEx(Utility.MakeLayoutsServerRelative("zoombldr.aspx"), true)),
			"',{0})"
		});
	}
}
