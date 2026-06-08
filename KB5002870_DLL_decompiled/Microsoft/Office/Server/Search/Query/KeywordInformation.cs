using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Query;

[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2008/08")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class KeywordInformation
{
	private string m_Keyword;

	private string m_Definition;

	[DataMember]
	public string Keyword
	{
		get
		{
			return m_Keyword;
		}
		set
		{
			m_Keyword = value;
		}
	}

	[DataMember]
	public string Definition
	{
		get
		{
			return m_Definition;
		}
		set
		{
			m_Definition = value;
		}
	}

	public KeywordInformation()
	{
		m_Keyword = string.Empty;
		m_Definition = string.Empty;
	}
}
