namespace Microsoft.SharePoint.Deployment;

internal class XmlString
{
	private string m_innerString;

	private XmlStringType m_type;

	public string InnerString => m_innerString;

	public XmlStringType Type => m_type;

	private XmlString()
	{
	}

	public XmlString(string innerString, XmlStringType type)
	{
		m_innerString = innerString;
		m_type = type;
	}
}
