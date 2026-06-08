using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPRibbonMenuSection
{
	private List<SPRibbonMenuItem> m_MenuItems;

	public List<SPRibbonMenuItem> MenuItems => m_MenuItems;

	public SPRibbonMenuSection()
	{
		m_MenuItems = new List<SPRibbonMenuItem>();
	}

	internal void Render(XmlWriter writer, string sectionId)
	{
		writer.WriteStartElement("MenuSection");
		writer.WriteAttributeString("Id", sectionId);
		writer.WriteAttributeString("DisplayMode", "Menu16");
		writer.WriteStartElement("Controls");
		writer.WriteAttributeString("Id", sectionId + ".Controls");
		int num = 0;
		foreach (SPRibbonMenuItem menuItem in m_MenuItems)
		{
			num++;
			string menuItemId = sectionId + ".MenuItem" + num.ToString(CultureInfo.InvariantCulture);
			menuItem.Render(writer, menuItemId);
		}
		writer.WriteEndElement();
		writer.WriteEndElement();
	}
}
