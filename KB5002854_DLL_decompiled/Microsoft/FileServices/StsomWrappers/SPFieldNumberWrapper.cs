using Microsoft.SharePoint;

namespace Microsoft.FileServices.StsomWrappers;

internal class SPFieldNumberWrapper : SPFieldWrapper, ISPFieldNumberWrapper, ISPFieldWrapper
{
	private readonly SPFieldNumber m_field;

	public SPNumberFormatTypes DisplayFormat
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

	public double MaximumValue
	{
		get
		{
			return m_field.MaximumValue;
		}
		set
		{
			m_field.MaximumValue = value;
		}
	}

	public double MinimumValue
	{
		get
		{
			return m_field.MinimumValue;
		}
		set
		{
			m_field.MinimumValue = value;
		}
	}

	public bool ShowAsPercentage
	{
		get
		{
			return m_field.ShowAsPercentage;
		}
		set
		{
			m_field.ShowAsPercentage = value;
		}
	}

	public SPFieldNumberWrapper(SPFieldNumber field)
		: base((SPField)(object)field)
	{
		m_field = field;
	}
}
