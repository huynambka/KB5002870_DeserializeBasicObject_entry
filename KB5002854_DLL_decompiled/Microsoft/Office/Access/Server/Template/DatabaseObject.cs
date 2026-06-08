namespace Microsoft.Office.Access.Server.Template;

internal abstract class DatabaseObject
{
	private string m_name;

	private AccessServerObjectType m_type;

	internal AccessServerObjectType Type
	{
		get
		{
			return m_type;
		}
		set
		{
			m_type = value;
		}
	}

	internal string Name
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

	protected DatabaseObject(string name, AccessServerObjectType type)
	{
		m_name = name;
		m_type = type;
	}

	internal abstract void Publish(MSysAso systemTable);
}
