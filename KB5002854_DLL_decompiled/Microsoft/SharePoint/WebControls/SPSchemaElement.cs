using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[DataContract]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPSchemaElement
{
	private string m_Name;

	private string m_DisplayName;

	private SPSchemaElementType m_Type;

	[DataMember]
	public string Name
	{
		get
		{
			return m_Name;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			m_Name = value;
		}
	}

	[DataMember]
	public string DisplayName
	{
		get
		{
			return m_DisplayName;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			m_DisplayName = value;
		}
	}

	[DataMember]
	public SPSchemaElementType Type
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

	private SPSchemaElement()
	{
		m_Name = string.Empty;
		m_DisplayName = string.Empty;
		m_Type = SPSchemaElementType.None;
	}

	public SPSchemaElement(string name, string displayName, SPSchemaElementType type)
	{
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		if (displayName == null)
		{
			throw new ArgumentNullException("displayName");
		}
		m_Name = name;
		m_DisplayName = displayName;
		m_Type = type;
	}
}
