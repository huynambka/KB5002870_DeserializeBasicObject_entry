using System;
using System.Web.UI.WebControls;

namespace Microsoft.SharePoint.WebPartPages;

internal class DateTimePropertyRow : PropertySheetRow
{
	private SPEditorPartDateTimeProperty m_SPEditorPartDateTimeProperty;

	private TextBox m_Editor;

	public DateTimePropertyRow(SPEditorPartDateTimeProperty psp)
		: base(psp)
	{
		m_SPEditorPartDateTimeProperty = psp;
	}

	protected override WebControl CreateEditor()
	{
		m_Editor = CreateTextBoxEditor();
		return m_Editor;
	}

	protected override SPEditorPartPropertyApplyChangesEventArgs ControlToProperty()
	{
		try
		{
			return new SPEditorPartDateTimePropertyApplyChangesEventArgs(DateTime.Parse(m_Editor.Text));
		}
		catch (FormatException)
		{
			throw new WebPartPageUserException(WebPartPageResource.GetString("FriendlyDateTimeFormatException"));
		}
	}

	protected override void PropertyToControl(SPEditorPartPropertySyncChangesEventArgs SPEditorPartPropertySyncChangesEventArgs)
	{
		DateTime dateTime = (DateTime)SPEditorPartPropertySyncChangesEventArgs.Value;
		m_Editor.Text = dateTime.ToString("G");
	}
}
