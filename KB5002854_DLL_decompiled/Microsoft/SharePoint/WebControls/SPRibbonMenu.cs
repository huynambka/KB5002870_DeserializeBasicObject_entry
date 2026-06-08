using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPRibbonMenu : IRibbonMenu
{
	private string m_Id;

	private List<SPRibbonMenuSection> m_Sections;

	public string Id => m_Id;

	public List<SPRibbonMenuSection> Sections => m_Sections;

	public SPRibbonMenu(string menuId)
	{
		if (string.IsNullOrEmpty(menuId))
		{
			throw new ArgumentNullException("menuId");
		}
		m_Id = menuId;
		m_Sections = new List<SPRibbonMenuSection>();
	}

	void IRibbonMenu.Render(XmlWriter writer)
	{
		writer.WriteStartElement("Menu");
		writer.WriteAttributeString("Id", m_Id);
		int num = 0;
		foreach (SPRibbonMenuSection section in m_Sections)
		{
			num++;
			string sectionId = m_Id + ".Section" + num.ToString(CultureInfo.InvariantCulture);
			section.Render(writer, sectionId);
		}
		writer.WriteEndElement();
	}
}
