using System.Threading;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages;

internal sealed class SimpleFormToolPart : FrameworkClassesToolPart
{
	private TextBox _downLevelContentField;

	private string _editContentSourceViewButton;

	private SimpleFormWebPart _simpleFormPart;

	public static string ToolpartQualifier = "MsoSimpleFormToolpartBasic";

	public static string ContentField = ToolpartQualifier + "ContentProperty";

	private string EditButtonSourceViewEventHandler = "javascript:" + ToolpartQualifier + "Edit('" + SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.UrlPathEncodeEx(Utility.MakeLayoutsServerRelative("zoombldr.aspx"), allowHashParameter: true)) + "?culture=" + Thread.CurrentThread.CurrentUICulture.Name + "',{0}, null)";

	public SimpleFormToolPart()
	{
		Title = WebPartPageResource.GetString("SimpleFormToolPartCaption");
	}

	private string CreateEditButton(string buttonText, string editButtonEventHandler)
	{
		return "<input type=\"button\" class=\"UserButton\" style=\"width:" + SPHttpUtility.EcmaScriptStringLiteralEncode(WebPartPageResource.GetString("SimpleFormToolPartButtonWidth")) + "px;\" value=\"" + SPHttpUtility.HtmlEncode(buttonText) + "\" onclick=\"" + SPHttpUtility.NoEncode(string.Format(editButtonEventHandler, ContentField, _simpleFormPart.ClientName)) + "\" />";
	}

	protected override void CreateChildControls()
	{
		ScriptLink.Register(this, Page, "ctp.js", SPUtility.ContextCompatibilityLevel < 15);
		_simpleFormPart = (SimpleFormWebPart)base.ParentToolPane.SelectedAspWebPart;
		if (_downLevel)
		{
			_downLevelContentField = new TextBox();
			_downLevelContentField.TextMode = TextBoxMode.MultiLine;
			_downLevelContentField.Text = _simpleFormPart.Content;
			_downLevelContentField.Style["width"] = "180px";
			_downLevelContentField.ID = ToolpartQualifier + "_downLevelContentField";
			_downLevelContentField.ToolTip = WebPartPageResource.GetString("ContentLiteral");
			Controls.Add(_downLevelContentField);
		}
		else
		{
			_editContentSourceViewButton = CreateEditButton(WebPartPageResource.GetString("SourceViewLiteral"), EditButtonSourceViewEventHandler);
		}
		base.CreateChildControls();
	}

	public sealed override void ApplyChanges()
	{
		EnsureChildControls();
		if (_downLevel)
		{
			_simpleFormPart.Content = _downLevelContentField.Text;
			return;
		}
		string value = SPRequestParameterUtility.GetValue<string>(Page.Request, ContentField, SPRequestParameterSource.Form);
		_simpleFormPart.Content = value;
	}

	protected override void RenderToolPart(HtmlTextWriter output)
	{
		SPPageContentManager.RegisterHiddenField(Page, ContentField, SPHttpUtility.NoEncode(_simpleFormPart.Content));
		if (Utility.CheckForCustomToolpane(Page))
		{
			return;
		}
		output.AddAttribute(HtmlTextWriterAttribute.Class, "UserGeneric", fEncode: false);
		output.RenderBeginTag(HtmlTextWriterTag.Div);
		if (!ShouldHideProperty(typeof(SimpleFormToolPart), "Content"))
		{
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionHead", fEncode: false);
			output.AddStyleAttribute(HtmlTextWriterStyle.FontWeight, "bold");
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			output.WriteLine(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("FormEditorLiteral")));
			output.RenderEndTag();
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionBody", fEncode: false);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			output.WriteLine(SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(WebPartPageResource.GetString(_downLevel ? "ContentDownLevelInstruction" : "SimpleFormInstruction")));
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserControlGroup", fEncode: false);
			if (_downLevel)
			{
				output.RenderBeginTag(HtmlTextWriterTag.Div);
				_downLevelContentField.RenderControl(output);
			}
			else
			{
				output.WriteLine("<br/>");
				output.AddStyleAttribute("padding-top", "5px");
				output.RenderBeginTag(HtmlTextWriterTag.Div);
				output.WriteLine(SPHttpUtility.NoEncode(_editContentSourceViewButton));
			}
			output.RenderEndTag();
			output.RenderEndTag();
		}
		output.RenderEndTag();
	}
}
