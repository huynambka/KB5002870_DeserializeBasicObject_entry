namespace Microsoft.SharePoint.Deployment;

internal sealed class SPLoggerObject
{
	private string m_Name;

	private string m_Type;

	private ushort m_Indention;

	private SPImportObject m_DeplObject;

	public string Name
	{
		get
		{
			return m_Name;
		}
		set
		{
			m_Name = value;
		}
	}

	public string Type
	{
		get
		{
			return m_Type;
		}
		set
		{
			m_Type = value;
		}
	}

	public ushort Indention
	{
		get
		{
			return m_Indention;
		}
		set
		{
			m_Indention = value;
		}
	}

	public SPImportObject DeploymentObject
	{
		get
		{
			return m_DeplObject;
		}
		set
		{
			m_DeplObject = value;
		}
	}

	public SPLoggerObject(string type, string name)
	{
		m_Name = name;
		m_Type = type;
	}
}
