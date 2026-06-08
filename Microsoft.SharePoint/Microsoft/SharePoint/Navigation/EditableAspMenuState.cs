using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Navigation
{
	// Token: 0x02001D24 RID: 7460
	[ClientCallableType(Name = "MenuState", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, SampleUrl = "{apiroot}/navigation/menustate", ServerTypeId = "{B85A901B-328E-4378-922F-4F9AE35B36E0}")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class EditableAspMenuState
	{
		// Token: 0x06012729 RID: 75561 RVA: 0x00715750 File Offset: 0x00713950
		[ClientCallable]
		public EditableAspMenuState()
		{
			this.Version = string.Empty;
			this.StartingNodeTitle = string.Empty;
			this.SPSitePrefix = string.Empty;
			this.SPWebPrefix = string.Empty;
			this.FriendlyUrlPrefix = string.Empty;
		}

		// Token: 0x1700598A RID: 22922
		// (get) Token: 0x0601272A RID: 75562 RVA: 0x007157A5 File Offset: 0x007139A5
		// (set) Token: 0x0601272B RID: 75563 RVA: 0x007157AD File Offset: 0x007139AD
		[ClientCallable]
		public string Version { get; set; }

		// Token: 0x1700598B RID: 22923
		// (get) Token: 0x0601272C RID: 75564 RVA: 0x007157B6 File Offset: 0x007139B6
		// (set) Token: 0x0601272D RID: 75565 RVA: 0x007157BE File Offset: 0x007139BE
		public int OmittedParentLevels { get; set; }

		// Token: 0x1700598C RID: 22924
		// (get) Token: 0x0601272E RID: 75566 RVA: 0x007157C7 File Offset: 0x007139C7
		// (set) Token: 0x0601272F RID: 75567 RVA: 0x007157CF File Offset: 0x007139CF
		[ClientCallable]
		public string StartingNodeKey { get; set; }

		// Token: 0x1700598D RID: 22925
		// (get) Token: 0x06012730 RID: 75568 RVA: 0x007157D8 File Offset: 0x007139D8
		// (set) Token: 0x06012731 RID: 75569 RVA: 0x007157E0 File Offset: 0x007139E0
		[ClientCallable]
		public string StartingNodeTitle { get; set; }

		// Token: 0x1700598E RID: 22926
		// (get) Token: 0x06012732 RID: 75570 RVA: 0x007157E9 File Offset: 0x007139E9
		// (set) Token: 0x06012733 RID: 75571 RVA: 0x007157F1 File Offset: 0x007139F1
		[ClientCallable]
		public string SPSitePrefix { get; set; }

		// Token: 0x1700598F RID: 22927
		// (get) Token: 0x06012734 RID: 75572 RVA: 0x007157FA File Offset: 0x007139FA
		// (set) Token: 0x06012735 RID: 75573 RVA: 0x00715802 File Offset: 0x00713A02
		[ClientCallable]
		public string SPWebPrefix { get; set; }

		// Token: 0x17005990 RID: 22928
		// (get) Token: 0x06012736 RID: 75574 RVA: 0x0071580B File Offset: 0x00713A0B
		// (set) Token: 0x06012737 RID: 75575 RVA: 0x00715813 File Offset: 0x00713A13
		[ClientCallable]
		public string FriendlyUrlPrefix { get; set; }

		// Token: 0x17005991 RID: 22929
		// (get) Token: 0x06012738 RID: 75576 RVA: 0x0071581C File Offset: 0x00713A1C
		// (set) Token: 0x06012739 RID: 75577 RVA: 0x00715824 File Offset: 0x00713A24
		[ClientCallable]
		public string SimpleUrl { get; set; }

		// Token: 0x17005992 RID: 22930
		// (get) Token: 0x0601273A RID: 75578 RVA: 0x0071582D File Offset: 0x00713A2D
		// (set) Token: 0x0601273B RID: 75579 RVA: 0x00715835 File Offset: 0x00713A35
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

		// Token: 0x0400C2AF RID: 49839
		private List<EditableAspMenuNode> nodes = new List<EditableAspMenuNode>();
	}
}
