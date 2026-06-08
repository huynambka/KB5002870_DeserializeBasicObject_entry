using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SchemaPropertyData
{
	private string m_schemaName;

	private string m_propertyName;

	private int m_nLength;

	private string m_strDataType;

	private string m_strDisplayName;

	public string SchemaName
	{
		get
		{
			return m_schemaName;
		}
		set
		{
			m_schemaName = value;
		}
	}

	public string Name
	{
		get
		{
			return m_propertyName;
		}
		set
		{
			m_propertyName = value;
		}
	}

	public int Length
	{
		get
		{
			return m_nLength;
		}
		set
		{
			m_nLength = value;
		}
	}

	public string Type
	{
		get
		{
			return m_strDataType;
		}
		set
		{
			m_strDataType = value;
		}
	}

	public string DisplayName
	{
		get
		{
			return m_strDisplayName;
		}
		set
		{
			m_strDisplayName = value;
		}
	}
}
