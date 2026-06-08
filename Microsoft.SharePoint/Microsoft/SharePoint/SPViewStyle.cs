using System;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x02001700 RID: 5888
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPViewStyle
	{
		// Token: 0x0600F0B2 RID: 61618 RVA: 0x005E3824 File Offset: 0x005E1A24
		internal SPViewStyle(SPViewStyleCollection viewstyles, int iIndex)
		{
			this.m_ViewStyles = viewstyles;
			this.m_node = this.m_ViewStyles.XmlDoc.DocumentElement.ChildNodes.Item(iIndex);
			string namedStringItem = SPGlobal.GetNamedStringItem(this.m_node, "BaseType");
			if (namedStringItem != null)
			{
				this.m_bHasBaseType = true;
				this.m_spBaseType = (SPBaseType)Convert.ToInt32(namedStringItem);
			}
			string namedStringItem2 = SPGlobal.GetNamedStringItem(this.m_node, "Type");
			if (namedStringItem2 != null)
			{
				this.m_bHasTemplateType = true;
				this.m_spBaseTemplateType = (SPListTemplateType)Convert.ToInt32(namedStringItem2);
			}
		}

		// Token: 0x170049C8 RID: 18888
		// (get) Token: 0x0600F0B3 RID: 61619 RVA: 0x005E38AD File Offset: 0x005E1AAD
		internal SPViewStyleCollection ViewStyles
		{
			get
			{
				return this.m_ViewStyles;
			}
		}

		// Token: 0x170049C9 RID: 18889
		// (get) Token: 0x0600F0B4 RID: 61620 RVA: 0x005E38B5 File Offset: 0x005E1AB5
		public SPViewFieldCollection ViewFields
		{
			get
			{
				return new SPViewFieldCollection(this, this.m_node);
			}
		}

		// Token: 0x170049CA RID: 18890
		// (get) Token: 0x0600F0B5 RID: 61621 RVA: 0x005E38C3 File Offset: 0x005E1AC3
		public string Title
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

		// Token: 0x170049CB RID: 18891
		// (get) Token: 0x0600F0B6 RID: 61622 RVA: 0x005E38E9 File Offset: 0x005E1AE9
		public int ID
		{
			get
			{
				if (this.m_iID == 0)
				{
					this.m_iID = Convert.ToInt32(SPGlobal.GetNamedStringItem(this.m_node, "ID"));
				}
				return this.m_iID;
			}
		}

		// Token: 0x170049CC RID: 18892
		// (get) Token: 0x0600F0B7 RID: 61623 RVA: 0x005E3914 File Offset: 0x005E1B14
		public string Script
		{
			get
			{
				if (this.m_strScript == null)
				{
					XmlNodeList childNodes = this.m_node.ChildNodes;
					for (int i = 0; i < childNodes.Count; i++)
					{
						if (childNodes.Item(i).Name == "Script")
						{
							this.m_strScript = childNodes.Item(i).InnerXml;
						}
					}
				}
				return this.m_strScript;
			}
		}

		// Token: 0x170049CD RID: 18893
		// (get) Token: 0x0600F0B8 RID: 61624 RVA: 0x005E3976 File Offset: 0x005E1B76
		public SPBaseType BaseType
		{
			get
			{
				return this.m_spBaseType;
			}
		}

		// Token: 0x170049CE RID: 18894
		// (get) Token: 0x0600F0B9 RID: 61625 RVA: 0x005E397E File Offset: 0x005E1B7E
		public bool HasBaseType
		{
			get
			{
				return this.m_bHasBaseType;
			}
		}

		// Token: 0x170049CF RID: 18895
		// (get) Token: 0x0600F0BA RID: 61626 RVA: 0x005E3986 File Offset: 0x005E1B86
		public SPListTemplateType BaseTemplate
		{
			get
			{
				return this.m_spBaseTemplateType;
			}
		}

		// Token: 0x170049D0 RID: 18896
		// (get) Token: 0x0600F0BB RID: 61627 RVA: 0x005E398E File Offset: 0x005E1B8E
		public bool HasTemplateType
		{
			get
			{
				return this.m_bHasTemplateType;
			}
		}

		// Token: 0x04009636 RID: 38454
		private SPViewStyleCollection m_ViewStyles;

		// Token: 0x04009637 RID: 38455
		private XmlNode m_node;

		// Token: 0x04009638 RID: 38456
		private string m_strName;

		// Token: 0x04009639 RID: 38457
		private int m_iID;

		// Token: 0x0400963A RID: 38458
		private string m_strScript;

		// Token: 0x0400963B RID: 38459
		private SPBaseType m_spBaseType;

		// Token: 0x0400963C RID: 38460
		private bool m_bHasBaseType;

		// Token: 0x0400963D RID: 38461
		private SPListTemplateType m_spBaseTemplateType;

		// Token: 0x0400963E RID: 38462
		private bool m_bHasTemplateType;
	}
}
