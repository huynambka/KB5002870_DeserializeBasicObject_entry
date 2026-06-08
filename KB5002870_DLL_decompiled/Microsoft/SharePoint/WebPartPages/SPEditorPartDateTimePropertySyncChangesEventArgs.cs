using System;

namespace Microsoft.SharePoint.WebPartPages;

internal sealed class SPEditorPartDateTimePropertySyncChangesEventArgs : SPEditorPartPropertySyncChangesEventArgs
{
	private DateTime m_value;

	public override object Value
	{
		get
		{
			return m_value;
		}
		set
		{
			DateTimeValue = (DateTime)value;
		}
	}

	public DateTime DateTimeValue
	{
		get
		{
			return m_value;
		}
		set
		{
			m_value = value;
		}
	}

	internal SPEditorPartDateTimePropertySyncChangesEventArgs()
	{
	}
}
