using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002303 RID: 8963
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPRibbonMenu : IRibbonMenu
	{
		// Token: 0x06016025 RID: 90149 RVA: 0x0086ACFA File Offset: 0x00868EFA
		public SPRibbonMenu(string menuId)
		{
			if (string.IsNullOrEmpty(menuId))
			{
				throw new ArgumentNullException("menuId");
			}
			this.m_Id = menuId;
			this.m_Sections = new List<SPRibbonMenuSection>();
		}

		// Token: 0x17006907 RID: 26887
		// (get) Token: 0x06016026 RID: 90150 RVA: 0x0086AD27 File Offset: 0x00868F27
		public string Id
		{
			get
			{
				return this.m_Id;
			}
		}

		// Token: 0x17006908 RID: 26888
		// (get) Token: 0x06016027 RID: 90151 RVA: 0x0086AD2F File Offset: 0x00868F2F
		public List<SPRibbonMenuSection> Sections
		{
			get
			{
				return this.m_Sections;
			}
		}

		// Token: 0x06016028 RID: 90152 RVA: 0x0086AD38 File Offset: 0x00868F38
		void IRibbonMenu.Render(XmlWriter writer)
		{
			writer.WriteStartElement("Menu");
			writer.WriteAttributeString("Id", this.m_Id);
			int num = 0;
			foreach (SPRibbonMenuSection spribbonMenuSection in this.m_Sections)
			{
				num++;
				string text = this.m_Id + ".Section" + num.ToString(CultureInfo.InvariantCulture);
				spribbonMenuSection.Render(writer, text);
			}
			writer.WriteEndElement();
		}

		// Token: 0x0400E1D8 RID: 57816
		private string m_Id;

		// Token: 0x0400E1D9 RID: 57817
		private List<SPRibbonMenuSection> m_Sections;
	}
}
