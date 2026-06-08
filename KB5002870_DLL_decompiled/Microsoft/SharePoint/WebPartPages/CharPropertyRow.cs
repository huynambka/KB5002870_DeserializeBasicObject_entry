using System;
using System.Web.UI.WebControls;

namespace Microsoft.SharePoint.WebPartPages;

internal class CharPropertyRow : PropertySheetRow
{
	private SPEditorPartCharProperty m_SPEditorPartCharProperty;

	private TextBox m_Editor;

	public CharPropertyRow(SPEditorPartCharProperty psp)
		: base(psp)
	{
		m_SPEditorPartCharProperty = psp;
		base.PreRender += CharPropertyRowPreRender;
	}

	private void CharPropertyRowPreRender(object sender, EventArgs eventArgs)
	{
		m_Editor.MaxLength = 1;
	}

	protected override WebControl CreateEditor()
	{
		m_Editor = CreateTextBoxEditor();
		return m_Editor;
	}

	protected override SPEditorPartPropertyApplyChangesEventArgs ControlToProperty()
	{
		char value = ((m_Editor.Text.Length > 0) ? m_Editor.Text[0] : '\0');
		return new SPEditorPartCharPropertyApplyChangesEventArgs(value);
	}

	protected override void PropertyToControl(SPEditorPartPropertySyncChangesEventArgs SPEditorPartPropertySyncChangesEventArgs)
	{
		object value = SPEditorPartPropertySyncChangesEventArgs.Value;
		if (value != null)
		{
			m_Editor.Text = value.ToString();
		}
		else
		{
			m_Editor.Text = "";
		}
	}
}
