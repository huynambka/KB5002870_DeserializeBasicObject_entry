using Microsoft.SharePoint;

namespace Microsoft.FileServices.StsomWrappers;

internal class SPFieldDateTimeWrapper : SPFieldWrapper, ISPFieldDateTimeWrapper, ISPFieldWrapper
{
	private readonly SPFieldDateTime m_field;

	public SPDateTimeFieldFormatType DisplayFormat
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return m_field.DisplayFormat;
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			m_field.DisplayFormat = value;
		}
	}

	public SPDateTimeFieldFriendlyFormatType FriendlyDisplayFormat
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return m_field.FriendlyDisplayFormat;
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			m_field.FriendlyDisplayFormat = value;
		}
	}

	public SPFieldDateTimeWrapper(SPFieldDateTime field)
		: base((SPField)(object)field)
	{
		m_field = field;
	}
}
