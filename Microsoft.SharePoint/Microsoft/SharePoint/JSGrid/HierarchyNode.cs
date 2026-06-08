using System;
using System.Collections.Generic;
using System.Data;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.JSGrid
{
	// Token: 0x02001C34 RID: 7220
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class HierarchyNode
	{
		// Token: 0x17005741 RID: 22337
		// (get) Token: 0x06011E28 RID: 73256 RVA: 0x006E5B56 File Offset: 0x006E3D56
		// (set) Token: 0x06011E29 RID: 73257 RVA: 0x006E5B5E File Offset: 0x006E3D5E
		public List<HierarchyNode> Children { get; set; }

		// Token: 0x17005742 RID: 22338
		// (get) Token: 0x06011E2A RID: 73258 RVA: 0x006E5B67 File Offset: 0x006E3D67
		// (set) Token: 0x06011E2B RID: 73259 RVA: 0x006E5B6F File Offset: 0x006E3D6F
		public DataRow Row { get; set; }

		// Token: 0x06011E2C RID: 73260 RVA: 0x006E5B78 File Offset: 0x006E3D78
		public HierarchyNode(DataRow row)
		{
			this.Row = row;
		}

		// Token: 0x06011E2D RID: 73261 RVA: 0x006E5B87 File Offset: 0x006E3D87
		public void AddChild(HierarchyNode child)
		{
			if (this.Children == null)
			{
				this.Children = new List<HierarchyNode>();
			}
			this.Children.Add(child);
		}
	}
}
