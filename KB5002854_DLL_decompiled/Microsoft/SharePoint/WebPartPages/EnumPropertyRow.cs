using System.Web.UI.WebControls;

namespace Microsoft.SharePoint.WebPartPages;

internal class EnumPropertyRow : PropertySheetRow
{
	private ListControl valueEdit;

	private bool m_showAsRadioButtonList;

	private SPEditorPartChoiceProperty _property;

	public EnumPropertyRow(SPEditorPartChoiceProperty psp)
		: this(psp, showAsRadioButtonList: false)
	{
	}

	internal EnumPropertyRow(SPEditorPartChoiceProperty psp, bool showAsRadioButtonList)
		: base(psp)
	{
		_property = psp;
		m_showAsRadioButtonList = showAsRadioButtonList;
	}

	protected override WebControl CreateEditor()
	{
		if (m_showAsRadioButtonList)
		{
			valueEdit = new RadioButtonList();
		}
		else
		{
			valueEdit = new DropDownList();
			valueEdit.CssClass = "UserSelect";
		}
		if (_property.SPEditorPartChoicePropertyItems != null)
		{
			SPEditorPartChoicePropertyItem[] sPEditorPartChoicePropertyItems = _property.SPEditorPartChoicePropertyItems;
			foreach (SPEditorPartChoicePropertyItem sPEditorPartChoicePropertyItem in sPEditorPartChoicePropertyItems)
			{
				ListItem item = new ListItem(sPEditorPartChoicePropertyItem.DisplayName, sPEditorPartChoicePropertyItem.Value);
				valueEdit.Items.Add(item);
			}
		}
		return valueEdit;
	}

	protected override SPEditorPartPropertyApplyChangesEventArgs ControlToProperty()
	{
		return new SPEditorPartChoicePropertyApplyChangesEventArgs(valueEdit.SelectedIndex);
	}

	protected override void PropertyToControl(SPEditorPartPropertySyncChangesEventArgs SPEditorPartPropertySyncChangesEventArgs)
	{
		valueEdit.SelectedIndex = (int)SPEditorPartPropertySyncChangesEventArgs.Value;
	}
}
