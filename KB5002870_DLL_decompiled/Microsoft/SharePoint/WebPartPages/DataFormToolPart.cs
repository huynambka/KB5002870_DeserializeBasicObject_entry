using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages;

internal sealed class DataFormToolPart : FrameworkClassesToolPart
{
	private static string _toolpartQualifier = "MsoDataFormToolpartBasic";

	private static string _xslField = _toolpartQualifier + "XslProperty";

	private static string _dataSourceIDField = _toolpartQualifier + "DataSourceID";

	private static string _paramBindingsField = _toolpartQualifier + "ParamBindingsProperty";

	private bool _shouldShowXslEditor;

	private bool _shouldShowDataSourceID;

	private bool _shouldShowParameterBindings;

	private TextBox _downLevelXslField;

	private TextBox _downLevelDataSourceIDField;

	private TextBox _downLevelParamBindingsField;

	private string _editXslSourceViewButton;

	private string _editDataSourceIDSourceViewButton;

	private string _editParamBindingsSourceViewButton;

	private DataFormWebPart _dataFormPart;

	private string _editButtonSourceViewEventHandler = "javascript:" + ContentToolpart.ToolpartQualifier + "Edit('" + SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.UrlPathEncodeEx(Utility.MakeLayoutsServerRelative("zoombldr.aspx"), allowHashParameter: true)) + "',{0})";

	public DataFormToolPart(bool shouldShowXslEditor, bool shouldShowDataSourceID, bool shouldShowParameterBindings)
	{
		Title = WebPartPageResource.GetString("DataFormToolPartCaption");
		_shouldShowXslEditor = shouldShowXslEditor;
		_shouldShowDataSourceID = shouldShowDataSourceID;
		_shouldShowParameterBindings = shouldShowParameterBindings;
	}

	public sealed override void ApplyChanges()
	{
		EnsureChildControls();
		if (_downLevel || Utility.CheckForCustomToolpane(Page))
		{
			_dataFormPart.Xsl = _downLevelXslField.Text;
			_dataFormPart.DataSourceID = _downLevelDataSourceIDField.Text;
			_dataFormPart.ParameterBindings = _downLevelParamBindingsField.Text;
			return;
		}
		string value = SPRequestParameterUtility.GetValue<string>(Page.Request, _xslField, SPRequestParameterSource.Form);
		if (value != null)
		{
			_dataFormPart.Xsl = value;
		}
		string value2 = SPRequestParameterUtility.GetValue<string>(Page.Request, _dataSourceIDField, SPRequestParameterSource.Form);
		if (value2 != null)
		{
			_dataFormPart.DataSourceID = value2;
		}
		string value3 = SPRequestParameterUtility.GetValue<string>(Page.Request, _paramBindingsField, SPRequestParameterSource.Form);
		if (value3 != null)
		{
			_dataFormPart.ParameterBindings = value3;
		}
	}

	protected override void CreateChildControls()
	{
		_shouldShowXslEditor &= !ShouldHideProperty(typeof(DataFormWebPart), "Xsl");
		_shouldShowDataSourceID &= !ShouldHideProperty(typeof(DataFormWebPart), "DataSourceID");
		_shouldShowParameterBindings &= !ShouldHideProperty(typeof(DataFormWebPart), "ParameterBindings");
		bool flag = Utility.CheckForCustomToolpane(Page);
		ScriptLink.Register(this, Page, "ctp.js", SPUtility.ContextCompatibilityLevel < 15);
		_dataFormPart = (DataFormWebPart)base.ParentToolPane.SelectedAspWebPart;
		if (_downLevel || flag)
		{
			_downLevelXslField = new TextBox();
			_downLevelXslField.TextMode = TextBoxMode.MultiLine;
			_downLevelXslField.Text = _dataFormPart.Xsl;
			_downLevelXslField.Style["width"] = "180px";
			_downLevelXslField.ID = _toolpartQualifier + "downLevelXslField";
			_downLevelXslField.ToolTip = WebPartPageResource.GetString("ContentLiteral");
			if (_shouldShowXslEditor)
			{
				Controls.Add(_downLevelXslField);
			}
			_downLevelDataSourceIDField = new TextBox();
			_downLevelDataSourceIDField.TextMode = TextBoxMode.SingleLine;
			_downLevelDataSourceIDField.Text = _dataFormPart.DataSourceID;
			_downLevelDataSourceIDField.Style["width"] = "180px";
			_downLevelDataSourceIDField.ID = _toolpartQualifier + "downLevelDataSourceIDField";
			_downLevelDataSourceIDField.ToolTip = WebPartPageResource.GetString("ContentLiteral");
			if (_shouldShowDataSourceID)
			{
				Controls.Add(_downLevelDataSourceIDField);
			}
			_downLevelParamBindingsField = new TextBox();
			_downLevelParamBindingsField.TextMode = TextBoxMode.MultiLine;
			_downLevelParamBindingsField.Text = _dataFormPart.ParameterBindings;
			_downLevelParamBindingsField.Style["width"] = "180px";
			_downLevelParamBindingsField.ID = _toolpartQualifier + "downLevelParamBindingsField";
			_downLevelParamBindingsField.ToolTip = WebPartPageResource.GetString("ContentLiteral");
			if (_shouldShowParameterBindings)
			{
				Controls.Add(_downLevelParamBindingsField);
			}
			if (flag)
			{
				_editXslSourceViewButton = CreateBuilderButton(_downLevelXslField, _editButtonSourceViewEventHandler);
				_editDataSourceIDSourceViewButton = CreateBuilderButton(_downLevelDataSourceIDField, _editButtonSourceViewEventHandler);
				_editParamBindingsSourceViewButton = CreateBuilderButton(_downLevelParamBindingsField, _editButtonSourceViewEventHandler);
			}
		}
		else
		{
			_editXslSourceViewButton = CreateEditButton(WebPartPageResource.GetString("AddXsl"), _editButtonSourceViewEventHandler, dirNeeded: false, "a", _xslField);
			_editDataSourceIDSourceViewButton = CreateEditButton(WebPartPageResource.GetString("DataSourceIDEditor"), _editButtonSourceViewEventHandler, dirNeeded: false, "b", _dataSourceIDField);
			_editParamBindingsSourceViewButton = CreateEditButton(WebPartPageResource.GetString("ParamBindingsEditor"), _editButtonSourceViewEventHandler, dirNeeded: false, "c", _paramBindingsField);
		}
		base.CreateChildControls();
	}

	protected override void RenderToolPart(HtmlTextWriter output)
	{
		bool flag = Utility.CheckForCustomToolpane(Page);
		SPPageContentManager.RegisterHiddenField(Page, _xslField, SPHttpUtility.NoEncode(_dataFormPart.Xsl));
		SPPageContentManager.RegisterHiddenField(Page, _dataSourceIDField, SPHttpUtility.NoEncode(_dataFormPart.DataSourceID));
		SPPageContentManager.RegisterHiddenField(Page, _paramBindingsField, SPHttpUtility.NoEncode(_dataFormPart.ParameterBindings));
		output.AddAttribute(HtmlTextWriterAttribute.Class, "UserGeneric", fEncode: false);
		output.RenderBeginTag(HtmlTextWriterTag.Div);
		if (_shouldShowXslEditor)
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
		if (_shouldShowDataSourceID)
		{
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionHead ms-bold", fEncode: false);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			output.WriteLine(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("DataSourceIDEditorLiteral")));
			output.RenderEndTag();
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionBody", fEncode: false);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			if (_downLevel || flag)
			{
				output.WriteLine(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("DataSourceIDDownLevelInstruction")));
				output.AddAttribute(HtmlTextWriterAttribute.Class, "UserControlGroup", fEncode: false);
				output.AddStyleAttribute("direction", "ltr");
				output.RenderBeginTag(HtmlTextWriterTag.Div);
				RenderBuildableTextBoxDownlevel(output, _downLevelDataSourceIDField, _editDataSourceIDSourceViewButton, flag);
			}
			else
			{
				output.WriteLine(SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(WebPartPageResource.GetString("DataSourceIDInstruction")));
				output.WriteLine("<br/>");
				output.AddAttribute(HtmlTextWriterAttribute.Class, "UserControlGroup", fEncode: false);
				output.RenderBeginTag(HtmlTextWriterTag.Div);
				output.WriteLine(SPHttpUtility.NoEncode(_editDataSourceIDSourceViewButton));
				output.WriteLine("<br/><br/>");
			}
			output.RenderEndTag();
			output.RenderEndTag();
		}
		if (_shouldShowParameterBindings)
		{
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionHead ms-bold", fEncode: false);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			output.WriteLine(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("ParamBindingsEditorLiteral")));
			output.RenderEndTag();
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionBody", fEncode: false);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			if (_downLevel || flag)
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

	private void RenderBuildableTextBoxDownlevel(HtmlTextWriter output, TextBox textBox, string builderSource, bool isInCustomToolpane)
	{
		if (isInCustomToolpane)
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
		if (isInCustomToolpane)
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

	private string CreateEditButton(string buttonText, string editButtonEventHandler, bool dirNeeded, string buttonID, string field)
	{
		string arg = "'ltr'";
		if (dirNeeded && Utility.IsBidiLocale(base.Web.Language))
		{
			arg = "'rtl'";
		}
		return "<input id=\"" + _toolpartQualifier + buttonID + "\" type=\"button\" class=\"UserButton\" style=\"width:" + SPHttpUtility.EcmaScriptStringLiteralEncode(WebPartPageResource.GetString("ContentToolPartButtonWidth")) + "px;\" value=\"" + SPHttpUtility.HtmlEncode(buttonText) + "\" onclick=\"" + SPHttpUtility.NoEncode(string.Format(editButtonEventHandler, field, arg)) + "\" />";
	}

	private string CreateBuilderButton(TextBox parentTextBox, string editButtonEventHandler)
	{
		return "&#160;<input type=\"button\" value=\"...\" id=\"" + parentTextBox.ClientID + "Builder\" title=\"" + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("BuilderToolTip")) + "\" class=\"ms-PropGridBuilderButton\" style=\"display:inline\" onclick=\"" + SPHttpUtility.NoEncode(string.Format(editButtonEventHandler, parentTextBox.ClientID, false)) + ";\" />";
	}
}
