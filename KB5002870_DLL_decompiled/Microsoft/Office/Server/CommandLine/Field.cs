namespace Microsoft.Office.Server.CommandLine;

internal class Field
{
	private string m_Value;

	private bool m_Required;

	public string Value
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

	public bool Required => m_Required;

	public Field(string value, bool required)
	{
		m_Value = value;
		m_Required = required;
	}
}
