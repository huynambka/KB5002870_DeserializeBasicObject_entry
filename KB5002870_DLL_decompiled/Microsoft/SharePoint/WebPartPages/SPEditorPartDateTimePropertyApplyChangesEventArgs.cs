using System;

namespace Microsoft.SharePoint.WebPartPages;

internal sealed class SPEditorPartDateTimePropertyApplyChangesEventArgs : SPEditorPartPropertyApplyChangesEventArgs
{
	private DateTime m_value;

	public override object Value => m_value;

	public DateTime DateTimeValue => m_value;

	internal SPEditorPartDateTimePropertyApplyChangesEventArgs(DateTime value)
	{
		m_value = value;
	}
}
