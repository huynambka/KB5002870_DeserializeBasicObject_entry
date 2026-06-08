using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002304 RID: 8964
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPRibbonMenuSection
	{
		// Token: 0x06016029 RID: 90153 RVA: 0x0086ADD4 File Offset: 0x00868FD4
		public SPRibbonMenuSection()
		{
			this.m_MenuItems = new List<SPRibbonMenuItem>();
		}

		// Token: 0x17006909 RID: 26889
		// (get) Token: 0x0601602A RID: 90154 RVA: 0x0086ADE7 File Offset: 0x00868FE7
		public List<SPRibbonMenuItem> MenuItems
		{
			get
			{
				return this.m_MenuItems;
			}
		}

		// Token: 0x0601602B RID: 90155 RVA: 0x0086ADF0 File Offset: 0x00868FF0
		internal void Render(XmlWriter writer, string sectionId)
		{
			writer.WriteStartElement("MenuSection");
			writer.WriteAttributeString("Id", sectionId);
			writer.WriteAttributeString("DisplayMode", "Menu16");
			writer.WriteStartElement("Controls");
			writer.WriteAttributeString("Id", sectionId + ".Controls");
			int num = 0;
			foreach (SPRibbonMenuItem spribbonMenuItem in this.m_MenuItems)
			{
				num++;
				string text = sectionId + ".MenuItem" + num.ToString(CultureInfo.InvariantCulture);
				spribbonMenuItem.Render(writer, text);
			}
			writer.WriteEndElement();
			writer.WriteEndElement();
		}

		// Token: 0x0400E1DA RID: 57818
		private List<SPRibbonMenuItem> m_MenuItems;
	}
}
