namespace Microsoft.SharePoint;

internal class TemplateInfo
{
	private string m_templateId;

	private string m_name;

	private string m_description;

	public string TemplateId
	{
		get
		{
			return m_templateId;
		}
		set
		{
			m_templateId = value;
		}
	}

	public string Description
	{
		get
		{
			return m_description;
		}
		set
		{
			m_description = value;
		}
	}

	public string Name
	{
		get
		{
			return m_name;
		}
		set
		{
			m_name = value;
		}
	}

	public TemplateInfo(string templateId, string templateName, string templateDescription)
	{
		m_templateId = templateId;
		m_name = templateName;
		m_description = templateDescription;
	}
}
