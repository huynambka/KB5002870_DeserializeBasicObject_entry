using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Navigation
{
	// Token: 0x02001D26 RID: 7462
	[ClientCallableType(Name = "MenuNode", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, ServerTypeId = "{B85A901B-328E-4378-922F-4F9AE35B36E1}")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class EditableAspMenuNode
	{
		// Token: 0x0601273C RID: 75580 RVA: 0x00715840 File Offset: 0x00713A40
		[ClientCallable]
		public EditableAspMenuNode()
		{
			this.NodeType = EditableAspMenuNodeType.SimpleLink;
			this.Key = null;
			this.Title = string.Empty;
			this.SimpleUrl = string.Empty;
			this.FriendlyUrlSegment = string.Empty;
		}

		// Token: 0x17005993 RID: 22931
		// (get) Token: 0x0601273D RID: 75581 RVA: 0x0071588D File Offset: 0x00713A8D
		// (set) Token: 0x0601273E RID: 75582 RVA: 0x00715895 File Offset: 0x00713A95
		[ClientCallable]
		public EditableAspMenuNodeType NodeType { get; set; }

		// Token: 0x17005994 RID: 22932
		// (get) Token: 0x0601273F RID: 75583 RVA: 0x0071589E File Offset: 0x00713A9E
		// (set) Token: 0x06012740 RID: 75584 RVA: 0x007158A6 File Offset: 0x00713AA6
		[ClientCallable]
		public string Key { get; set; }

		// Token: 0x17005995 RID: 22933
		// (get) Token: 0x06012741 RID: 75585 RVA: 0x007158AF File Offset: 0x00713AAF
		// (set) Token: 0x06012742 RID: 75586 RVA: 0x007158B7 File Offset: 0x00713AB7
		[ClientCallable]
		public string Title { get; set; }

		// Token: 0x17005996 RID: 22934
		// (get) Token: 0x06012743 RID: 75587 RVA: 0x007158C0 File Offset: 0x00713AC0
		// (set) Token: 0x06012744 RID: 75588 RVA: 0x007158C8 File Offset: 0x00713AC8
		[ClientCallable]
		public string SimpleUrl { get; set; }

		// Token: 0x17005997 RID: 22935
		// (get) Token: 0x06012745 RID: 75589 RVA: 0x007158D1 File Offset: 0x00713AD1
		// (set) Token: 0x06012746 RID: 75590 RVA: 0x007158D9 File Offset: 0x00713AD9
		[ClientCallable]
		public string FriendlyUrlSegment { get; set; }

		// Token: 0x17005998 RID: 22936
		// (get) Token: 0x06012747 RID: 75591 RVA: 0x007158E2 File Offset: 0x00713AE2
		// (set) Token: 0x06012748 RID: 75592 RVA: 0x007158EA File Offset: 0x00713AEA
		[ClientCallable]
		public bool IsDeleted { get; set; }

		// Token: 0x17005999 RID: 22937
		// (get) Token: 0x06012749 RID: 75593 RVA: 0x007158F3 File Offset: 0x00713AF3
		// (set) Token: 0x0601274A RID: 75594 RVA: 0x007158FB File Offset: 0x00713AFB
		public bool DisallowDelete { get; set; }

		// Token: 0x1700599A RID: 22938
		// (get) Token: 0x0601274B RID: 75595 RVA: 0x00715904 File Offset: 0x00713B04
		// (set) Token: 0x0601274C RID: 75596 RVA: 0x0071590C File Offset: 0x00713B0C
		public bool DisallowEdit { get; set; }

		// Token: 0x1700599B RID: 22939
		// (get) Token: 0x0601274D RID: 75597 RVA: 0x00715915 File Offset: 0x00713B15
		// (set) Token: 0x0601274E RID: 75598 RVA: 0x0071591D File Offset: 0x00713B1D
		public bool DisallowChangeParent { get; set; }

		// Token: 0x1700599C RID: 22940
		// (get) Token: 0x0601274F RID: 75599 RVA: 0x00715926 File Offset: 0x00713B26
		// (set) Token: 0x06012750 RID: 75600 RVA: 0x0071592E File Offset: 0x00713B2E
		public bool DisallowAddChildren { get; set; }

		// Token: 0x1700599D RID: 22941
		// (get) Token: 0x06012751 RID: 75601 RVA: 0x00715937 File Offset: 0x00713B37
		// (set) Token: 0x06012752 RID: 75602 RVA: 0x0071593F File Offset: 0x00713B3F
		[ClientCallable]
		public bool IsHidden { get; set; }

		// Token: 0x1700599E RID: 22942
		// (get) Token: 0x06012753 RID: 75603 RVA: 0x00715948 File Offset: 0x00713B48
		// (set) Token: 0x06012754 RID: 75604 RVA: 0x00715950 File Offset: 0x00713B50
		public bool AllowHide { get; set; }

		// Token: 0x1700599F RID: 22943
		// (get) Token: 0x06012755 RID: 75605 RVA: 0x00715959 File Offset: 0x00713B59
		// (set) Token: 0x06012756 RID: 75606 RVA: 0x00715961 File Offset: 0x00713B61
		public bool IsTrimmed { get; set; }

		// Token: 0x170059A0 RID: 22944
		// (get) Token: 0x06012757 RID: 75607 RVA: 0x0071596A File Offset: 0x00713B6A
		// (set) Token: 0x06012758 RID: 75608 RVA: 0x00715972 File Offset: 0x00713B72
		public int OmittedChildren { get; set; }

		// Token: 0x170059A1 RID: 22945
		// (get) Token: 0x06012759 RID: 75609 RVA: 0x0071597B File Offset: 0x00713B7B
		// (set) Token: 0x0601275A RID: 75610 RVA: 0x00715983 File Offset: 0x00713B83
		[ClientCallable]
		public Dictionary<string, string> CustomProperties { get; set; }

		// Token: 0x170059A2 RID: 22946
		// (get) Token: 0x0601275B RID: 75611 RVA: 0x0071598C File Offset: 0x00713B8C
		// (set) Token: 0x0601275C RID: 75612 RVA: 0x00715994 File Offset: 0x00713B94
		[ClientCallable]
		public List<EditableAspMenuNode> Nodes
		{
			get
			{
				return this.nodes;
			}
			set
			{
				this.nodes = value;
			}
		}

		// Token: 0x0400C2BB RID: 49851
		private List<EditableAspMenuNode> nodes = new List<EditableAspMenuNode>();
	}
}
