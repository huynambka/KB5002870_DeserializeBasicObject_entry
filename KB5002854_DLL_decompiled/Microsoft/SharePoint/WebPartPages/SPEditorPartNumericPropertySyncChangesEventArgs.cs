using System;
using System.Globalization;

namespace Microsoft.SharePoint.WebPartPages;

internal sealed class SPEditorPartNumericPropertySyncChangesEventArgs : SPEditorPartPropertySyncChangesEventArgs
{
	private object m_value;

	public override object Value
	{
		get
		{
			return m_value;
		}
		set
		{
			if (value == null || !ExtendedPropertyInfo.IsNumericType(value.GetType()))
			{
				string message = string.Format(CultureInfo.CurrentCulture, SPResource.GetString("InvalidArgumentText"), new object[1] { "value" });
				throw new ArgumentException(message, "value");
			}
			m_value = value;
		}
	}

	internal SPEditorPartNumericPropertySyncChangesEventArgs()
	{
	}
}
