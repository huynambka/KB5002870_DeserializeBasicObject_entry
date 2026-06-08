using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002DAE RID: 11694
	internal sealed class DataFormToolPart : FrameworkClassesToolPart
	{
		// Token: 0x0601C5DB RID: 116187 RVA: 0x009AB44C File Offset: 0x009A964C
		public DataFormToolPart(bool shouldShowXslEditor, bool shouldShowDataSourceID, bool shouldShowParameterBindings)
		{
			this.Title = WebPartPageResource.GetString("DataFormToolPartCaption");
			this._shouldShowXslEditor = shouldShowXslEditor;
			this._shouldShowDataSourceID = shouldShowDataSourceID;
			this._shouldShowParameterBindings = shouldShowParameterBindings;
		}

		// Token: 0x0601C5DC RID: 116188 RVA: 0x009AB4D0 File Offset: 0x009A96D0
		public sealed override void ApplyChanges()
		{
			this.EnsureChildControls();
			if (this._downLevel || Utility.CheckForCustomToolpane(this.Page))
			{
				this._dataFormPart.Xsl = this._downLevelXslField.Text;
				this._dataFormPart.DataSourceID = this._downLevelDataSourceIDField.Text;
				this._dataFormPart.ParameterBindings = this._downLevelParamBindingsField.Text;
				return;
			}
			string value = SPRequestParameterUtility.GetValue<string>(this.Page.Request, DataFormToolPart._xslField, SPRequestParameterSource.Form);
			if (value != null)
			{
				this._dataFormPart.Xsl = value;
			}
			string value2 = SPRequestParameterUtility.GetValue<string>(this.Page.Request, DataFormToolPart._dataSourceIDField, SPRequestParameterSource.Form);
			if (value2 != null)
			{
				this._dataFormPart.DataSourceID = value2;
			}
			string value3 = SPRequestParameterUtility.GetValue<string>(this.Page.Request, DataFormToolPart._paramBindingsField, SPRequestParameterSource.Form);
			if (value3 != null)
			{
				this._dataFormPart.ParameterBindings = value3;
			}
		}

		// Token: 0x0601C5DD RID: 116189 RVA: 0x009AB5B0 File Offset: 0x009A97B0
		protected override void CreateChildControls()
		{
			this._shouldShowXslEditor &= !base.ShouldHideProperty(typeof(DataFormWebPart), "Xsl");
			this._shouldShowDataSourceID &= !base.ShouldHideProperty(typeof(DataFormWebPart), "DataSourceID");
			this._shouldShowParameterBindings &= !base.ShouldHideProperty(typeof(DataFormWebPart), "ParameterBindings");
			bool flag = Utility.CheckForCustomToolpane(this.Page);
			ScriptLink.Register(this, this.Page, "ctp.js", SPUtility.ContextCompatibilityLevel < 15);
			this._dataFormPart = (DataFormWebPart)base.ParentToolPane.SelectedAspWebPart;
			if (this._downLevel || flag)
			{
				this._downLevelXslField = new TextBox();
				this._downLevelXslField.TextMode = TextBoxMode.MultiLine;
				this._downLevelXslField.Text = this._dataFormPart.Xsl;
				this._downLevelXslField.Style["width"] = "180px";
				this._downLevelXslField.ID = DataFormToolPart._toolpartQualifier + "downLevelXslField";
				this._downLevelXslField.ToolTip = WebPartPageResource.GetString("ContentLiteral");
				if (this._shouldShowXslEditor)
				{
					this.Controls.Add(this._downLevelXslField);
				}
				this._downLevelDataSourceIDField = new TextBox();
				this._downLevelDataSourceIDField.TextMode = TextBoxMode.SingleLine;
				this._downLevelDataSourceIDField.Text = this._dataFormPart.DataSourceID;
				this._downLevelDataSourceIDField.Style["width"] = "180px";
				this._downLevelDataSourceIDField.ID = DataFormToolPart._toolpartQualifier + "downLevelDataSourceIDField";
				this._downLevelDataSourceIDField.ToolTip = WebPartPageResource.GetString("ContentLiteral");
				if (this._shouldShowDataSourceID)
				{
					this.Controls.Add(this._downLevelDataSourceIDField);
				}
				this._downLevelParamBindingsField = new TextBox();
				this._downLevelParamBindingsField.TextMode = TextBoxMode.MultiLine;
				this._downLevelParamBindingsField.Text = this._dataFormPart.ParameterBindings;
				this._downLevelParamBindingsField.Style["width"] = "180px";
				this._downLevelParamBindingsField.ID = DataFormToolPart._toolpartQualifier + "downLevelParamBindingsField";
				this._downLevelParamBindingsField.ToolTip = WebPartPageResource.GetString("ContentLiteral");
				if (this._shouldShowParameterBindings)
				{
					this.Controls.Add(this._downLevelParamBindingsField);
				}
				if (flag)
				{
					this._editXslSourceViewButton = this.CreateBuilderButton(this._downLevelXslField, this._editButtonSourceViewEventHandler);
					this._editDataSourceIDSourceViewButton = this.CreateBuilderButton(this._downLevelDataSourceIDField, this._editButtonSourceViewEventHandler);
					this._editParamBindingsSourceViewButton = this.CreateBuilderButton(this._downLevelParamBindingsField, this._editButtonSourceViewEventHandler);
				}
			}
			else
			{
				this._editXslSourceViewButton = this.CreateEditButton(WebPartPageResource.GetString("AddXsl"), this._editButtonSourceViewEventHandler, false, "a", DataFormToolPart._xslField);
				this._editDataSourceIDSourceViewButton = this.CreateEditButton(WebPartPageResource.GetString("DataSourceIDEditor"), this._editButtonSourceViewEventHandler, false, "b", DataFormToolPart._dataSourceIDField);
				this._editParamBindingsSourceViewButton = this.CreateEditButton(WebPartPageResource.GetString("ParamBindingsEditor"), this._editButtonSourceViewEventHandler, false, "c", DataFormToolPart._paramBindingsField);
			}
			base.CreateChildControls();
		}

		// Token: 0x0601C5DE RID: 116190 RVA: 0x009AB8F0 File Offset: 0x009A9AF0
		protected override void RenderToolPart(HtmlTextWriter output)
		{
			bool flag = Utility.CheckForCustomToolpane(this.Page);
			SPPageContentManager.RegisterHiddenField(this.Page, DataFormToolPart._xslField, SPHttpUtility.NoEncode(this._dataFormPart.Xsl));
			SPPageContentManager.RegisterHiddenField(this.Page, DataFormToolPart._dataSourceIDField, SPHttpUtility.NoEncode(this._dataFormPart.DataSourceID));
			SPPageContentManager.RegisterHiddenField(this.Page, DataFormToolPart._paramBindingsField, SPHttpUtility.NoEncode(this._dataFormPart.ParameterBindings));
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserGeneric", false);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			if (this._shouldShowXslEditor)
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
			if (this._shouldShowDataSourceID)
			{
				output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionHead ms-bold", false);
				output.RenderBeginTag(HtmlTextWriterTag.Div);
				output.WriteLine(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("DataSourceIDEditorLiteral")));
				output.RenderEndTag();
				output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionBody", false);
				output.RenderBeginTag(HtmlTextWriterTag.Div);
				if (this._downLevel || flag)
				{
					output.WriteLine(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("DataSourceIDDownLevelInstruction")));
					output.AddAttribute(HtmlTextWriterAttribute.Class, "UserControlGroup", false);
					output.AddStyleAttribute("direction", "ltr");
					output.RenderBeginTag(HtmlTextWriterTag.Div);
					this.RenderBuildableTextBoxDownlevel(output, this._downLevelDataSourceIDField, this._editDataSourceIDSourceViewButton, flag);
				}
				else
				{
					output.WriteLine(SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(WebPartPageResource.GetString("DataSourceIDInstruction")));
					output.WriteLine("<br/>");
					output.AddAttribute(HtmlTextWriterAttribute.Class, "UserControlGroup", false);
					output.RenderBeginTag(HtmlTextWriterTag.Div);
					output.WriteLine(SPHttpUtility.NoEncode(this._editDataSourceIDSourceViewButton));
					output.WriteLine("<br/><br/>");
				}
				output.RenderEndTag();
				output.RenderEndTag();
			}
			if (this._shouldShowParameterBindings)
			{
				output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionHead ms-bold", false);
				output.RenderBeginTag(HtmlTextWriterTag.Div);
				output.WriteLine(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("ParamBindingsEditorLiteral")));
				output.RenderEndTag();
				output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionBody", false);
				output.RenderBeginTag(HtmlTextWriterTag.Div);
				if (this._downLevel || flag)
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

		// Token: 0x0601C5DF RID: 116191 RVA: 0x009ABCAC File Offset: 0x009A9EAC
		private void RenderBuildableTextBoxDownlevel(HtmlTextWriter output, TextBox textBox, string builderSource, bool isInCustomToolpane)
		{
			if (isInCustomToolpane)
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
			if (isInCustomToolpane)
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

		// Token: 0x0601C5E0 RID: 116192 RVA: 0x009ABD6C File Offset: 0x009A9F6C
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
				DataFormToolPart._toolpartQualifier,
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

		// Token: 0x0601C5E1 RID: 116193 RVA: 0x009ABE0C File Offset: 0x009AA00C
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

		// Token: 0x04017961 RID: 96609
		private static string _toolpartQualifier = "MsoDataFormToolpartBasic";

		// Token: 0x04017962 RID: 96610
		private static string _xslField = DataFormToolPart._toolpartQualifier + "XslProperty";

		// Token: 0x04017963 RID: 96611
		private static string _dataSourceIDField = DataFormToolPart._toolpartQualifier + "DataSourceID";

		// Token: 0x04017964 RID: 96612
		private static string _paramBindingsField = DataFormToolPart._toolpartQualifier + "ParamBindingsProperty";

		// Token: 0x04017965 RID: 96613
		private bool _shouldShowXslEditor;

		// Token: 0x04017966 RID: 96614
		private bool _shouldShowDataSourceID;

		// Token: 0x04017967 RID: 96615
		private bool _shouldShowParameterBindings;

		// Token: 0x04017968 RID: 96616
		private TextBox _downLevelXslField;

		// Token: 0x04017969 RID: 96617
		private TextBox _downLevelDataSourceIDField;

		// Token: 0x0401796A RID: 96618
		private TextBox _downLevelParamBindingsField;

		// Token: 0x0401796B RID: 96619
		private string _editXslSourceViewButton;

		// Token: 0x0401796C RID: 96620
		private string _editDataSourceIDSourceViewButton;

		// Token: 0x0401796D RID: 96621
		private string _editParamBindingsSourceViewButton;

		// Token: 0x0401796E RID: 96622
		private DataFormWebPart _dataFormPart;

		// Token: 0x0401796F RID: 96623
		private string _editButtonSourceViewEventHandler = string.Concat(new string[]
		{
			"javascript:",
			ContentToolpart.ToolpartQualifier,
			"Edit('",
			SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.UrlPathEncodeEx(Utility.MakeLayoutsServerRelative("zoombldr.aspx"), true)),
			"',{0})"
		});
	}
}
