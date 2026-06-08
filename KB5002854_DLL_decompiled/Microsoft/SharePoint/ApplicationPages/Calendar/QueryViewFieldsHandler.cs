using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Permissions;
using System.Xml;
using System.Xml.Linq;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.ApplicationPages.Calendar;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class QueryViewFieldsHandler
{
	private string m_viewFields = string.Empty;

	private XElement m_viewFieldsElement;

	private List<string> m_viewFieldNames = new List<string>();

	private XElement ViewFieldsElement
	{
		get
		{
			if (m_viewFieldsElement == null)
			{
				string s = "<ViewFields>" + m_viewFields + "</ViewFields>";
				m_viewFieldsElement = XElement.Load(new StringReader(s));
			}
			return m_viewFieldsElement;
		}
	}

	public List<string> ViewFieldNames => m_viewFieldNames;

	public QueryViewFieldsHandler(string viewFields)
	{
		if (!string.IsNullOrEmpty(viewFields))
		{
			m_viewFields = viewFields;
		}
		else
		{
			m_viewFields = string.Empty;
		}
	}

	public string ComplementViewFields()
	{
		foreach (string fieldName in ViewFieldNames)
		{
			IEnumerable<XElement> source = ViewFieldsElement.Elements();
			Func<XElement, bool> predicate = (XElement viewField) => viewField.Attribute("Name").Value == fieldName;
			if (source.Where(predicate).Count() <= 0)
			{
				ViewFieldsElement.Add(new XElement("FieldRef", new XAttribute("Name", fieldName)));
			}
		}
		XmlReader xmlReader = ViewFieldsElement.CreateReader();
		xmlReader.Read();
		return xmlReader.ReadInnerXml();
	}
}
