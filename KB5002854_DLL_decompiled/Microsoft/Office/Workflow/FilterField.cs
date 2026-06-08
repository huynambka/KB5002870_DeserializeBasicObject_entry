namespace Microsoft.Office.Workflow;

internal struct FilterField
{
	private string m_strDisplayName;

	private string m_strValue;

	private string m_strType;

	internal string DisplayName => m_strDisplayName;

	internal string Value => m_strValue;

	internal string Type => m_strType;

	internal FilterField(string strDisplayName, string strValue, string strType)
	{
		m_strDisplayName = strDisplayName;
		m_strValue = strValue;
		m_strType = strType;
	}
}
