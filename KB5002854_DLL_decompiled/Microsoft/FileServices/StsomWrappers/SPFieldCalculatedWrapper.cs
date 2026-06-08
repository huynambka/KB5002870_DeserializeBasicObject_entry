using Microsoft.SharePoint;

namespace Microsoft.FileServices.StsomWrappers;

internal class SPFieldCalculatedWrapper : SPFieldWrapper, ISPFieldCalculatedWrapper, ISPFieldWrapper
{
	private readonly SPFieldCalculated m_field;

	public SPDateTimeFieldFormatType DateFormat
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return m_field.DateFormat;
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			m_field.DateFormat = value;
		}
	}

	public string Formula
	{
		get
		{
			return m_field.Formula;
		}
		set
		{
			m_field.Formula = value;
		}
	}

	public SPFieldType OutputType
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return m_field.OutputType;
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			m_field.OutputType = value;
		}
	}

	public SPFieldCalculatedWrapper(SPFieldCalculated field)
		: base((SPField)(object)field)
	{
		m_field = field;
	}

	public object GetCalculatedFieldValue(string value)
	{
		return ((SPField)m_field).GetFieldValueForEdit((object)value);
	}
}
