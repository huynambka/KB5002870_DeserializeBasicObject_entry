namespace Microsoft.Search.Administration.CommandLine;

internal class Field
{
	private string m_Value;

	private bool m_Required;

	private bool isSpecified;

	internal string Value
	{
		get
		{
			return m_Value;
		}
		set
		{
			m_Value = value;
		}
	}

	internal bool Required
	{
		get
		{
			return m_Required;
		}
		set
		{
			m_Required = value;
		}
	}

	internal bool IsSpecified
	{
		get
		{
			return isSpecified;
		}
		set
		{
			isSpecified = value;
		}
	}

	internal Field(string value, bool required)
	{
		m_Value = value;
		m_Required = required;
	}
}
