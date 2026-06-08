using System;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;

namespace Microsoft.SharePoint.WebPartPages;

internal class ManualIToolPaneControlPropertyRow : PropertySheetRow
{
	private const string _qualifier = "MSO_ManualIToolPaneControlPropertyRow";

	private WebControl _editControl;

	protected override bool HasBuilder => false;

	public ManualIToolPaneControlPropertyRow(SPEditorPartStringProperty psp, WebControl editControl)
		: base(psp)
	{
		if (psp == null)
		{
			throw new ArgumentNullException();
		}
		if (editControl == null)
		{
			throw new ArgumentNullException();
		}
		_editControl = editControl;
	}

	protected internal override void SetBuilderData(System.Web.UI.WebControls.WebParts.WebPart targetPart, ExtendedPropertyInfo propInfo)
	{
	}

	protected override WebControl CreateEditor()
	{
		return _editControl;
	}

	protected override SPEditorPartPropertyApplyChangesEventArgs ControlToProperty()
	{
		return new SPEditorPartStringPropertyApplyChangesEventArgs(((IToolPaneControl)_editControl).Text);
	}

	protected override void PropertyToControl(SPEditorPartPropertySyncChangesEventArgs SPEditorPartPropertySyncChangesEventArgs)
	{
		((IToolPaneControl)_editControl).Text = (string)SPEditorPartPropertySyncChangesEventArgs.Value;
	}
}
