using System;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages;

internal class ManualBuilderOnlyPropertyRow : PropertySheetRow
{
	private const string _qualifier = "MSO_ManualBuilderOnlyPropertyRow";

	private WebControl _editControl;

	private SPEditorPartStringProperty m_SPEditorPartStringProperty;

	private string _editHiddenField;

	private string _editValue;

	protected override bool HasBuilder => false;

	public ManualBuilderOnlyPropertyRow(SPEditorPartStringProperty psp, WebControl editControl, string builderDialogFeatures)
		: base(psp)
	{
		m_SPEditorPartStringProperty = psp;
		_editControl = editControl;
		_editHiddenField = "MSO_ManualBuilderOnlyPropertyRow" + psp.Name;
		base.DialogFeatures = builderDialogFeatures;
	}

	protected override void OnInit(EventArgs e)
	{
		_editValue = SPRequestParameterUtility.GetValue<string>(Page.Request, _editHiddenField, SPRequestParameterSource.Form);
		base.OnInit(e);
	}

	protected override void OnPreRender(EventArgs e)
	{
		SPPageContentManager.RegisterHiddenField(Page, _editHiddenField, SPHttpUtility.NoEncode(_editValue));
	}

	protected override WebControl CreateEditor()
	{
		_editControl.Attributes["onclick"] = CustomBuilderFunctionCall();
		return _editControl;
	}

	private string CustomBuilderFunctionCall()
	{
		return BuilderButton.GetBuilderFunctionCall(Utility.MakeLayoutsServerRelative(base.BuilderUrl), _editHiddenField, base.DialogFeatures);
	}

	protected override SPEditorPartPropertyApplyChangesEventArgs ControlToProperty()
	{
		return new SPEditorPartStringPropertyApplyChangesEventArgs(_editValue);
	}

	protected override void PropertyToControl(SPEditorPartPropertySyncChangesEventArgs SPEditorPartPropertySyncChangesEventArgs)
	{
		_editValue = (string)SPEditorPartPropertySyncChangesEventArgs.Value;
	}
}
