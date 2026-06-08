using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Query;

[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2008/08")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class PropertyConstraint
{
	private string m_property;

	private string[] m_values;

	[DataMember]
	public string Property
	{
		get
		{
			return m_property;
		}
		internal set
		{
			m_property = value;
		}
	}

	[DataMember]
	public string[] Values
	{
		get
		{
			return m_values;
		}
		internal set
		{
			m_values = value;
		}
	}

	internal PropertyConstraint(string prop, string[] values)
	{
		m_property = prop;
		m_values = values;
	}
}
