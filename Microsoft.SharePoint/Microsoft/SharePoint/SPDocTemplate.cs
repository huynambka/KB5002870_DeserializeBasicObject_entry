using System;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x02001354 RID: 4948
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPDocTemplate
	{
		// Token: 0x0600C5D8 RID: 50648 RVA: 0x004FC23D File Offset: 0x004FA43D
		internal SPDocTemplate(SPDocTemplateCollection templates, int iIndex)
		{
			this.m_DocTemplates = templates;
			this.m_node = this.m_DocTemplates.XmlDoc.DocumentElement.ChildNodes.Item(iIndex);
			this.m_iType = -1;
		}

		// Token: 0x17003BA3 RID: 15267
		// (get) Token: 0x0600C5D9 RID: 50649 RVA: 0x004FC274 File Offset: 0x004FA474
		internal SPDocTemplateCollection DocTemplates
		{
			get
			{
				return this.m_DocTemplates;
			}
		}

		// Token: 0x17003BA4 RID: 15268
		// (get) Token: 0x0600C5DA RID: 50650 RVA: 0x004FC27C File Offset: 0x004FA47C
		public string Description
		{
			get
			{
				if (this.m_strDescription == null)
				{
					this.m_strDescription = SPGlobal.GetNamedStringItem(this.m_node, "Description");
				}
				return this.m_strDescription;
			}
		}

		// Token: 0x17003BA5 RID: 15269
		// (get) Token: 0x0600C5DB RID: 50651 RVA: 0x004FC2A2 File Offset: 0x004FA4A2
		public string Name
		{
			get
			{
				if (this.m_strName == null)
				{
					this.m_strName = SPGlobal.GetNamedStringItem(this.m_node, "DisplayName");
				}
				return this.m_strName;
			}
		}

		// Token: 0x17003BA6 RID: 15270
		// (get) Token: 0x0600C5DC RID: 50652 RVA: 0x004FC2C8 File Offset: 0x004FA4C8
		public int Type
		{
			get
			{
				if (this.m_iType == -1)
				{
					this.m_iType = Convert.ToInt32(SPGlobal.GetNamedStringItem(this.m_node, "Type"));
				}
				return this.m_iType;
			}
		}

		// Token: 0x17003BA7 RID: 15271
		// (get) Token: 0x0600C5DD RID: 50653 RVA: 0x004FC2F4 File Offset: 0x004FA4F4
		public bool DefaultTemplate
		{
			get
			{
				if (!this.m_bDefault)
				{
					this.m_bDefault = SPGlobal.GetNamedBoolItem(this.m_node, "Default");
				}
				return this.m_bDefault;
			}
		}

		// Token: 0x17003BA8 RID: 15272
		// (get) Token: 0x0600C5DE RID: 50654 RVA: 0x004FC31A File Offset: 0x004FA51A
		public string SchemaXml
		{
			get
			{
				return this.m_node.OuterXml;
			}
		}

		// Token: 0x0400747F RID: 29823
		private SPDocTemplateCollection m_DocTemplates;

		// Token: 0x04007480 RID: 29824
		private XmlNode m_node;

		// Token: 0x04007481 RID: 29825
		private string m_strName;

		// Token: 0x04007482 RID: 29826
		private int m_iType;

		// Token: 0x04007483 RID: 29827
		private bool m_bDefault;

		// Token: 0x04007484 RID: 29828
		private string m_strDescription;
	}
}
