using System.Collections.Generic;
using System.Xml;

namespace Microsoft.SharePoint.Help;

internal class HelpItem
{
	private Dictionary<string, int> m_Children;

	private List<string> m_SeeAlso;

	private XmlDocument m_MetadataDoc;

	private string m_ContextKey;

	public Dictionary<string, int> Children
	{
		get
		{
			return m_Children;
		}
		set
		{
			m_Children = value;
		}
	}

	public List<string> SeeAlso
	{
		get
		{
			return m_SeeAlso;
		}
		set
		{
			m_SeeAlso = value;
		}
	}

	public XmlDocument MetadataDoc
	{
		get
		{
			return m_MetadataDoc;
		}
		set
		{
			m_MetadataDoc = value;
		}
	}

	public string ContextKey
	{
		get
		{
			return m_ContextKey;
		}
		set
		{
			m_ContextKey = value;
		}
	}

	public HelpItem()
	{
		m_Children = new Dictionary<string, int>();
		m_SeeAlso = new List<string>();
		m_ContextKey = "";
	}
}
