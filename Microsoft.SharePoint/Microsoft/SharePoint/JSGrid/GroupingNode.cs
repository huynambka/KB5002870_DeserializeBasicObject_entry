using System;
using System.Collections.Generic;
using System.Data;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.JSGrid
{
	// Token: 0x02001C36 RID: 7222
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class GroupingNode : HierarchyNode
	{
		// Token: 0x17005743 RID: 22339
		// (get) Token: 0x06011E2E RID: 73262 RVA: 0x006E5BA8 File Offset: 0x006E3DA8
		// (set) Token: 0x06011E2F RID: 73263 RVA: 0x006E5BB0 File Offset: 0x006E3DB0
		public object DataVal { get; set; }

		// Token: 0x17005744 RID: 22340
		// (get) Token: 0x06011E30 RID: 73264 RVA: 0x006E5BB9 File Offset: 0x006E3DB9
		// (set) Token: 0x06011E31 RID: 73265 RVA: 0x006E5BC1 File Offset: 0x006E3DC1
		public IList<GroupBy> Criteria { get; set; }

		// Token: 0x17005745 RID: 22341
		// (get) Token: 0x06011E32 RID: 73266 RVA: 0x006E5BCA File Offset: 0x006E3DCA
		// (set) Token: 0x06011E33 RID: 73267 RVA: 0x006E5BD2 File Offset: 0x006E3DD2
		public GroupingNode Parent { get; set; }

		// Token: 0x06011E34 RID: 73268 RVA: 0x006E5BDB File Offset: 0x006E3DDB
		public GroupingNode(DataRow row, object dataVal, IList<GroupBy> criteria, GroupingNode parent)
			: base(row)
		{
			this.DataVal = dataVal;
			this.Criteria = criteria;
			this.Parent = parent;
			if (parent != null)
			{
				parent.AddChild(this);
			}
		}
	}
}
