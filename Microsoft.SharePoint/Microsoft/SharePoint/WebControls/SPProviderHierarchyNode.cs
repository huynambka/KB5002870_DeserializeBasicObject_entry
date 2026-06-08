using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02000F80 RID: 3968
	[DataContract]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPProviderHierarchyNode : SPProviderHierarchyElement
	{
		// Token: 0x0600A1B1 RID: 41393 RVA: 0x00416FB7 File Offset: 0x004151B7
		private SPProviderHierarchyNode()
		{
			this.m_Parent = null;
		}

		// Token: 0x0600A1B2 RID: 41394 RVA: 0x00416FC8 File Offset: 0x004151C8
		public SPProviderHierarchyNode(string providerName, string name, string hierarchyNodeID, bool isLeaf)
			: this()
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (providerName == null)
			{
				throw new ArgumentNullException("providerName");
			}
			if (hierarchyNodeID == null)
			{
				throw new ArgumentNullException("hierarchyNodeID");
			}
			this.ProviderName = providerName;
			base.Name = name;
			this.HierarchyNodeID = hierarchyNodeID;
			base.IsLeaf = isLeaf;
		}

		// Token: 0x1700315F RID: 12639
		// (get) Token: 0x0600A1B3 RID: 41395 RVA: 0x00417022 File Offset: 0x00415222
		// (set) Token: 0x0600A1B4 RID: 41396 RVA: 0x0041702A File Offset: 0x0041522A
		internal SPProviderHierarchyElement Parent
		{
			get
			{
				return this.m_Parent;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.m_Parent = value;
			}
		}

		// Token: 0x04005CF7 RID: 23799
		private SPProviderHierarchyElement m_Parent;
	}
}
