using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages;

internal sealed class DataViewToolPart : FrameworkClassesToolPart
{
	public static string ToolpartQualifier = "MsoDataViewToolpartBasic";

	public static string XslField = ToolpartQualifier + "XslProperty";

	public static string DataQueryField = ToolpartQualifier + "DataQueryProperty";

	public static string ParamBindingsField = ToolpartQualifier + "ParamBindingsProperty";

	private TextBox _downLevelXslField;

	private TextBox _downLevelDataQueryField;

	private TextBox _downLevelParamBindingsField;

	private string _editXslSourceViewButton;

	private string _editDataQuerySourceViewButton;

	private string _editParamBindingsSourceViewButton;

	private DataViewWebPart _dataViewPart;

	private string EditButtonSourceViewEventHandler = "javascript:" + ContentToolpart.ToolpartQualifier + "Edit('" + SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.UrlPathEncodeEx(Utility.MakeLayoutsServerRelative("zoombldr.aspx"), allowHashParameter: true)) + "',{0})";

	public DataViewToolPart()
	{
		Title = WebPartPageResource.GetString("DataViewToolPartCaption");
	}

	private string CreateEditButton(string buttonText, string editButtonEventHandler, bool dirNeeded, string buttonID, string field)
	{
		string arg = "'ltr'";
		if (dirNeeded && Utility.IsBidiLocale(base.Web.Language))
		{
			arg = "'rtl'";
		}
		return "<input id=\"" + ToolpartQualifier + buttonID + "\" type=\"button\" class=\"UserButton\" style=\"width:" + SPHttpUtility.EcmaScriptStringLiteralEncode(WebPartPageResource.GetString("ContentToolPartButtonWidth")) + "px;\" value=\"" + SPHttpUtility.HtmlEncode(buttonText) + "\" onclick=\"" + SPHttpUtility.NoEncode(string.Format(editButtonEventHandler, field, arg)) + "\" />";
	}

	private string CreateBuilderButton(TextBox parentTextBox, string editButtonEventHandler)
	{
		return "&#160;<input type=\"button\" value=\"...\" id=\"" + parentTextBox.ClientID + "Builder\" title=\"" + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("BuilderToolTip")) + "\" class=\"ms-PropGridBuilderButton\" style=\"display:inline\" onclick=\"" + SPHttpUtility.NoEncode(string.Format(editButtonEventHandler, parentTextBox.ClientID, false)) + ";\" />";
	}

	protected override void CreateChildControls()
	{
		bool flag = Utility.CheckForCustomToolpane(Page);
		ScriptLink.Register(this, Page, "ctp.js", SPUtility.ContextCompatibilityLevel < 15);
		_dataViewPart = (DataViewWebPart)base.ParentToolPane.SelectedAspWebPart;
		if (_downLevel || flag)
		{
			_downLevelXslField = new TextBox();
			_downLevelXslField.TextMode = TextBoxMode.MultiLine;
			_downLevelXslField.Text = _dataViewPart.Xsl;
			_downLevelXslField.Style["width"] = "180px";
			_downLevelXslField.ID = ToolpartQualifier + "_downLevelXslField";
			_downLevelXslField.ToolTip = WebPartPageResource.GetString("ContentLiteral");
			Controls.Add(_downLevelXslField);
			_downLevelDataQueryField = new TextBox();
			_downLevelDataQueryField.TextMode = TextBoxMode.MultiLine;
			_downLevelDataQueryField.Text = _dataViewPart.DataQuery;
			_downLevelDataQueryField.Style["width"] = "180px";
			_downLevelDataQueryField.ID = ToolpartQualifier + "_downLevelDataQueryField";
			_downLevelDataQueryField.ToolTip = WebPartPageResource.GetString("ContentLiteral");
			Controls.Add(_downLevelDataQueryField);
			_downLevelParamBindingsField = new TextBox();
			_downLevelParamBindingsField.TextMode = TextBoxMode.MultiLine;
			_downLevelParamBindingsField.Text = _dataViewPart.ParameterBindings;
			_downLevelParamBindingsField.Style["width"] = "180px";
			_downLevelParamBindingsField.ID = ToolpartQualifier + "_downLevelParamBindingsField";
			_downLevelParamBindingsField.ToolTip = WebPartPageResource.GetString("ContentLiteral");
			Controls.Add(_downLevelParamBindingsField);
			if (flag)
			{
				_editXslSourceViewButton = CreateBuilderButton(_downLevelXslField, EditButtonSourceViewEventHandler);
				_editDataQuerySourceViewButton = CreateBuilderButton(_downLevelDataQueryField, EditButtonSourceViewEventHandler);
				_editParamBindingsSourceViewButton = CreateBuilderButton(_downLevelParamBindingsField, EditButtonSourceViewEventHandler);
			}
		}
		else
		{
			_editXslSourceViewButton = CreateEditButton(WebPartPageResource.GetString("SourceViewLiteral"), EditButtonSourceViewEventHandler, dirNeeded: false, "a", XslField);
			_editDataQuerySourceViewButton = CreateEditButton(WebPartPageResource.GetString("DataQueryEditor"), EditButtonSourceViewEventHandler, dirNeeded: false, "b", DataQueryField);
			_editParamBindingsSourceViewButton = CreateEditButton(WebPartPageResource.GetString("ParamBindingsEditor"), EditButtonSourceViewEventHandler, dirNeeded: false, "c", ParamBindingsField);
		}
		base.CreateChildControls();
	}

	public sealed override void ApplyChanges()
	{
		EnsureChildControls();
		if (_downLevel || Utility.CheckForCustomToolpane(Page))
		{
			_dataViewPart.Xsl = _downLevelXslField.Text;
			_dataViewPart.DataQuery = _downLevelDataQueryField.Text;
			_dataViewPart.ParameterBindings = _downLevelParamBindingsField.Text;
			return;
		}
		string value = SPRequestParameterUtility.GetValue<string>(Page.Request, XslField, SPRequestParameterSource.Form);
		if (value != null)
		{
			_dataViewPart.Xsl = value;
		}
		string value2 = SPRequestParameterUtility.GetValue<string>(Page.Request, DataQueryField, SPRequestParameterSource.Form);
		if (value2 != null)
		{
			_dataViewPart.DataQuery = value2;
		}
		string value3 = SPRequestParameterUtility.GetValue<string>(Page.Request, ParamBindingsField, SPRequestParameterSource.Form);
		if (value3 != null)
		{
			_dataViewPart.ParameterBindings = value3;
		}
	}

	protected override void RenderToolPart(HtmlTextWriter output)
	{
		bool flag = Utility.CheckForCustomToolpane(Page);
		SPPageContentManager.RegisterHiddenField(Page, XslField, SPHttpUtility.NoEncode(_dataViewPart.Xsl));
		SPPageContentManager.RegisterHiddenField(Page, DataQueryField, SPHttpUtility.NoEncode(_dataViewPart.DataQuery));
		SPPageContentManager.RegisterHiddenField(Page, ParamBindingsField, SPHttpUtility.NoEncode(_dataViewPart.ParameterBindings));
		output.AddAttribute(HtmlTextWriterAttribute.Class, "UserGeneric", fEncode: false);
		output.RenderBeginTag(HtmlTextWriterTag.Div);
		if (!ShouldHideProperty(typeof(DataViewWebPart), "Xsl"))
		{
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionHead ms-bold", fEncode: false);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			output.WriteLine(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("XslEditorLiteral")));
			output.RenderEndTag();
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionBody", fEncode: false);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			if (_downLevel || flag)
			{
				output.WriteLine(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("XslDownLevelInstruction")));
				output.AddAttribute(HtmlTextWriterAttribute.Class, "UserControlGroup", fEncode: false);
				output.AddStyleAttribute("direction", "ltr");
				output.RenderBeginTag(HtmlTextWriterTag.Div);
				RenderBuildableTextBoxDownlevel(output, _downLevelXslField, _editXslSourceViewButton, flag);
			}
			else
			{
				output.WriteLine(SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(WebPartPageResource.GetString("XslInstruction")));
				output.WriteLine("<br/>");
				output.AddAttribute(HtmlTextWriterAttribute.Class, "UserControlGroup", fEncode: false);
				output.RenderBeginTag(HtmlTextWriterTag.Div);
				output.WriteLine(SPHttpUtility.NoEncode(_editXslSourceViewButton));
				output.WriteLine("<br/><br/>");
			}
			output.RenderEndTag();
			output.RenderEndTag();
		}
		if (!ShouldHideProperty(typeof(DataViewWebPart), "DataQuery"))
		{
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionHead ms-bold", fEncode: false);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			output.WriteLine(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("DataQueryEditorLiteral")));
			output.RenderEndTag();
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionBody", fEncode: false);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			if (_downLevel || flag)
			{
				output.WriteLine(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("DataQueryDownLevelInstruction")));
				output.AddAttribute(HtmlTextWriterAttribute.Class, "UserControlGroup", fEncode: false);
				output.AddStyleAttribute("direction", "ltr");
				output.RenderBeginTag(HtmlTextWriterTag.Div);
				RenderBuildableTextBoxDownlevel(output, _downLevelDataQueryField, _editDataQuerySourceViewButton, flag);
			}
			else
			{
				output.WriteLine(SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(WebPartPageResource.GetString("DataQueryInstruction")));
				output.WriteLine("<br/>");
				output.AddAttribute(HtmlTextWriterAttribute.Class, "UserControlGroup", fEncode: false);
				output.RenderBeginTag(HtmlTextWriterTag.Div);
				output.WriteLine(SPHttpUtility.NoEncode(_editDataQuerySourceViewButton));
				output.WriteLine("<br/><br/>");
			}
			output.RenderEndTag();
			output.RenderEndTag();
		}
		if (!ShouldHideProperty(typeof(DataViewWebPart), "ParameterBindings"))
		{
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionHead ms-bold", fEncode: false);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			output.WriteLine(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("ParamBindingsEditorLiteral")));
			output.RenderEndTag();
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionBody", fEncode: false);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			if (_downLevel || Utility.CheckForCustomToolpane(Page))
			{
				output.WriteLine(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("ParamBindingsDownLevelInstruction")));
				output.AddAttribute(HtmlTextWriterAttribute.Class, "UserControlGroup", fEncode: false);
				output.AddStyleAttribute("direction", "ltr");
				output.RenderBeginTag(HtmlTextWriterTag.Div);
				RenderBuildableTextBoxDownlevel(output, _downLevelParamBindingsField, _editParamBindingsSourceViewButton, flag);
			}
			else
			{
				output.WriteLine(SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(WebPartPageResource.GetString("ParamBindingsInstruction")));
				output.WriteLine("<br/>");
				output.AddAttribute(HtmlTextWriterAttribute.Class, "UserControlGroup", fEncode: false);
				output.RenderBeginTag(HtmlTextWriterTag.Div);
				output.WriteLine(SPHttpUtility.NoEncode(_editParamBindingsSourceViewButton));
				output.WriteLine("<br/><br/>");
			}
			output.RenderEndTag();
			output.RenderEndTag();
		}
		output.RenderEndTag();
	}

	private void RenderBuildableTextBoxDownlevel(HtmlTextWriter output, TextBox textBox, string builderSource, bool inCustomToolpane)
	{
		if (inCustomToolpane)
		{
			output.AddAttribute(HtmlTextWriterAttribute.Border, "0", fEncode: false);
			output.AddAttribute(HtmlTextWriterAttribute.Cellpadding, "0", fEncode: false);
			output.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "0", fEncode: false);
			output.AddAttribute(HtmlTextWriterAttribute.Width, "100%", fEncode: false);
			output.RenderBeginTag(HtmlTextWriterTag.Table);
			output.AddAttribute(HtmlTextWriterAttribute.Valign, "top", fEncode: false);
			output.RenderBeginTag(HtmlTextWriterTag.Tr);
			output.RenderBeginTag(HtmlTextWriterTag.Td);
		}
		textBox.RenderControl(output);
		if (inCustomToolpane)
		{
			output.RenderEndTag();
			output.AddAttribute(HtmlTextWriterAttribute.Width, "100%", fEncode: false);
			output.AddAttribute(HtmlTextWriterAttribute.Align, "left", fEncode: false);
			output.RenderBeginTag(HtmlTextWriterTag.Td);
			output.WriteLine(SPHttpUtility.NoEncode(builderSource));
			output.RenderEndTag();
			output.RenderEndTag();
			output.RenderEndTag();
		}
	}
}
