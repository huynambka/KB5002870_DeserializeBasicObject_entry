using System;
using System.Xml;

namespace Microsoft.Office.Access.Server;

internal sealed class ApplicationReader : IDisposable
{
	private const string ApplicationElementName = "Application";

	private const string PropertiesElementName = "Properties";

	private const string PropertyElementName = "Property";

	private const string NameAttribute = "Name";

	private const string DefaultViewPropertyName = "WebStartUpView";

	private const string WebDesignModePropertyName = "WebDesignMode";

	private XmlReader m_xmlReader;

	private string m_startupForm;

	private bool m_webDesignMode;

	internal string StartupForm => m_startupForm;

	internal bool WebDesignMode => m_webDesignMode;

	internal ApplicationReader(string dbpropsXml)
	{
		m_xmlReader = Axl.CreateAxlReader(dbpropsXml, validate: true);
		do
		{
			if (m_xmlReader == null || !m_xmlReader.Read())
			{
				throw new FormException(AccessServerMessageId.InternalError);
			}
		}
		while (m_xmlReader.NodeType == XmlNodeType.XmlDeclaration);
	}

	public void Dispose()
	{
		if (m_xmlReader != null)
		{
			m_xmlReader.Close();
			m_xmlReader = null;
		}
	}

	internal void Read()
	{
		if (!m_xmlReader.IsStartElement("Application", "http://schemas.microsoft.com/office/accessservices/2009/11/application"))
		{
			throw new FormException(AccessServerMessageId.InternalError);
		}
		m_xmlReader.Read();
		if (m_xmlReader.IsStartElement("Properties", "http://schemas.microsoft.com/office/accessservices/2009/11/application"))
		{
			while (m_xmlReader.Read())
			{
				if (m_xmlReader.IsStartElement("Property", "http://schemas.microsoft.com/office/accessservices/2009/11/application"))
				{
					string attribute = m_xmlReader.GetAttribute("Name");
					if (attribute == null)
					{
						throw new FormException(AccessServerMessageId.InternalError);
					}
					if (m_xmlReader.IsEmptyElement)
					{
						continue;
					}
					m_xmlReader.Read();
					if (m_xmlReader.NodeType == XmlNodeType.Text)
					{
						int result;
						if (attribute == "WebStartUpView")
						{
							m_startupForm = m_xmlReader.Value;
						}
						else if (attribute == "WebDesignMode" && int.TryParse(m_xmlReader.Value, out result))
						{
							m_webDesignMode = result == 1;
						}
						m_xmlReader.Read();
					}
					if (m_xmlReader.NodeType != XmlNodeType.EndElement || m_xmlReader.LocalName != "Property")
					{
						throw new FormException(AccessServerMessageId.InternalError);
					}
					continue;
				}
				if (m_xmlReader.NodeType == XmlNodeType.EndElement && m_xmlReader.LocalName == "Properties")
				{
					m_xmlReader.Read();
					break;
				}
				throw new FormException(AccessServerMessageId.InternalError);
			}
		}
		if (m_xmlReader.NodeType != XmlNodeType.EndElement || m_xmlReader.LocalName != "Application")
		{
			throw new FormException(AccessServerMessageId.InternalError);
		}
	}
}
