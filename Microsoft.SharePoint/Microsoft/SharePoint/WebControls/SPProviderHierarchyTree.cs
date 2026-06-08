using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02000F7F RID: 3967
	[DataContract]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPProviderHierarchyTree : SPProviderHierarchyElement
	{
		// Token: 0x0600A1AA RID: 41386 RVA: 0x00416F1C File Offset: 0x0041511C
		private SPProviderHierarchyTree()
		{
			this.m_IsRoot = true;
		}

		// Token: 0x0600A1AB RID: 41387 RVA: 0x00416F2B File Offset: 0x0041512B
		public SPProviderHierarchyTree(string providerName)
			: this()
		{
			if (providerName == null)
			{
				throw new ArgumentNullException("providerName");
			}
			this.ProviderName = providerName;
			base.Name = providerName;
		}

		// Token: 0x0600A1AC RID: 41388 RVA: 0x00416F4F File Offset: 0x0041514F
		public SPProviderHierarchyTree(string providerName, string name, string hierarchyNodeID)
			: this(providerName)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (hierarchyNodeID == null)
			{
				throw new ArgumentNullException("hierarchyNodeID");
			}
			base.Name = name;
			this.HierarchyNodeID = hierarchyNodeID;
		}

		// Token: 0x1700315D RID: 12637
		// (get) Token: 0x0600A1AD RID: 41389 RVA: 0x00416F82 File Offset: 0x00415182
		// (set) Token: 0x0600A1AE RID: 41390 RVA: 0x00416F8A File Offset: 0x0041518A
		[DataMember(Name = "Id")]
		public override string HierarchyNodeID
		{
			get
			{
				return base.HierarchyNodeID;
			}
			set
			{
				if (value == null)
				{
					this.m_IsRoot = true;
				}
				else
				{
					this.m_IsRoot = false;
				}
				base.HierarchyNodeID = value;
			}
		}

		// Token: 0x1700315E RID: 12638
		// (get) Token: 0x0600A1AF RID: 41391 RVA: 0x00416FA6 File Offset: 0x004151A6
		// (set) Token: 0x0600A1B0 RID: 41392 RVA: 0x00416FAE File Offset: 0x004151AE
		[DataMember(Name = "Ir")]
		public bool IsRoot
		{
			get
			{
				return this.m_IsRoot;
			}
			set
			{
				this.m_IsRoot = value;
			}
		}

		// Token: 0x04005CF6 RID: 23798
		private bool m_IsRoot;
	}
}
