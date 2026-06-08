using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment;

[XmlType("Requirement")]
internal class SPRequirementObject
{
	private SPRequirementObjectType m_RequirementType;

	private string m_Name;

	private string m_Id;

	private string m_Data;

	[XmlAttribute(AttributeName = "Type")]
	public SPRequirementObjectType RequirementType
	{
		get
		{
			return m_RequirementType;
		}
		set
		{
			m_RequirementType = value;
		}
	}

	[XmlAttribute(AttributeName = "Name", DataType = "string")]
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

	[XmlAttribute(AttributeName = "Id", DataType = "string")]
	public string Id
	{
		get
		{
			return m_Id;
		}
		set
		{
			m_Id = value;
		}
	}

	[XmlAttribute(AttributeName = "Data", DataType = "string")]
	public string Data
	{
		get
		{
			return m_Data;
		}
		set
		{
			m_Data = value;
		}
	}

	public SPRequirementObject(SPRequirementObjectType type, string id, string name, string data)
	{
		m_RequirementType = type;
		m_Id = id;
		m_Name = name;
		m_Data = data;
	}

	public SPRequirementObject(SPRequirementObjectType type, string id, string name)
		: this(type, id, name, null)
	{
	}
}
