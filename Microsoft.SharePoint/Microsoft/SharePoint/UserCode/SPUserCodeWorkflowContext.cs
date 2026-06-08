using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.UserCode
{
	// Token: 0x02001F74 RID: 8052
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	public class SPUserCodeWorkflowContext
	{
		// Token: 0x17005FD0 RID: 24528
		// (get) Token: 0x06013DE0 RID: 81376 RVA: 0x007B28E0 File Offset: 0x007B0AE0
		// (set) Token: 0x06013DE1 RID: 81377 RVA: 0x007B28E8 File Offset: 0x007B0AE8
		public string SiteUrl { get; set; }

		// Token: 0x17005FD1 RID: 24529
		// (get) Token: 0x06013DE2 RID: 81378 RVA: 0x007B28F1 File Offset: 0x007B0AF1
		// (set) Token: 0x06013DE3 RID: 81379 RVA: 0x007B28F9 File Offset: 0x007B0AF9
		public string WebUrl { get; set; }

		// Token: 0x17005FD2 RID: 24530
		// (get) Token: 0x06013DE4 RID: 81380 RVA: 0x007B2902 File Offset: 0x007B0B02
		// (set) Token: 0x06013DE5 RID: 81381 RVA: 0x007B290A File Offset: 0x007B0B0A
		public Guid ListId { get; set; }

		// Token: 0x17005FD3 RID: 24531
		// (get) Token: 0x06013DE6 RID: 81382 RVA: 0x007B2913 File Offset: 0x007B0B13
		// (set) Token: 0x06013DE7 RID: 81383 RVA: 0x007B291B File Offset: 0x007B0B1B
		public int ItemId { get; set; }

		// Token: 0x17005FD4 RID: 24532
		// (get) Token: 0x06013DE8 RID: 81384 RVA: 0x007B2924 File Offset: 0x007B0B24
		// (set) Token: 0x06013DE9 RID: 81385 RVA: 0x007B292C File Offset: 0x007B0B2C
		public int AssociatorUserId { get; set; }

		// Token: 0x17005FD5 RID: 24533
		// (get) Token: 0x06013DEA RID: 81386 RVA: 0x007B2935 File Offset: 0x007B0B35
		// (set) Token: 0x06013DEB RID: 81387 RVA: 0x007B293D File Offset: 0x007B0B3D
		public int InitiatorUserId { get; set; }

		// Token: 0x17005FD6 RID: 24534
		// (get) Token: 0x06013DEC RID: 81388 RVA: 0x007B2946 File Offset: 0x007B0B46
		// (set) Token: 0x06013DED RID: 81389 RVA: 0x007B294E File Offset: 0x007B0B4E
		public string AssociationCategoryName { get; set; }

		// Token: 0x17005FD7 RID: 24535
		// (get) Token: 0x06013DEE RID: 81390 RVA: 0x007B2957 File Offset: 0x007B0B57
		// (set) Token: 0x06013DEF RID: 81391 RVA: 0x007B295F File Offset: 0x007B0B5F
		public string AssociationTitle { get; set; }

		// Token: 0x17005FD8 RID: 24536
		// (get) Token: 0x06013DF0 RID: 81392 RVA: 0x007B2968 File Offset: 0x007B0B68
		// (set) Token: 0x06013DF1 RID: 81393 RVA: 0x007B2970 File Offset: 0x007B0B70
		public DateTime LastRunDateTime { get; set; }

		// Token: 0x17005FD9 RID: 24537
		// (get) Token: 0x06013DF2 RID: 81394 RVA: 0x007B2979 File Offset: 0x007B0B79
		// (set) Token: 0x06013DF3 RID: 81395 RVA: 0x007B2981 File Offset: 0x007B0B81
		public DateTime StartedDateTime { get; set; }

		// Token: 0x17005FDA RID: 24538
		// (get) Token: 0x06013DF4 RID: 81396 RVA: 0x007B298A File Offset: 0x007B0B8A
		// (set) Token: 0x06013DF5 RID: 81397 RVA: 0x007B2992 File Offset: 0x007B0B92
		public Guid WorkflowInstanceId { get; set; }

		// Token: 0x17005FDB RID: 24539
		// (get) Token: 0x06013DF6 RID: 81398 RVA: 0x007B299B File Offset: 0x007B0B9B
		// (set) Token: 0x06013DF7 RID: 81399 RVA: 0x007B29A3 File Offset: 0x007B0BA3
		public string WorkflowStatusUrl { get; set; }

		// Token: 0x17005FDC RID: 24540
		// (get) Token: 0x06013DF8 RID: 81400 RVA: 0x007B29AC File Offset: 0x007B0BAC
		// (set) Token: 0x06013DF9 RID: 81401 RVA: 0x007B29B4 File Offset: 0x007B0BB4
		public string ItemName { get; set; }

		// Token: 0x17005FDD RID: 24541
		// (get) Token: 0x06013DFA RID: 81402 RVA: 0x007B29BD File Offset: 0x007B0BBD
		// (set) Token: 0x06013DFB RID: 81403 RVA: 0x007B29C5 File Offset: 0x007B0BC5
		public bool AllowManual { get; set; }

		// Token: 0x17005FDE RID: 24542
		// (get) Token: 0x06013DFC RID: 81404 RVA: 0x007B29CE File Offset: 0x007B0BCE
		// (set) Token: 0x06013DFD RID: 81405 RVA: 0x007B29D6 File Offset: 0x007B0BD6
		public bool PermissionsManual { get; set; }

		// Token: 0x17005FDF RID: 24543
		// (get) Token: 0x06013DFE RID: 81406 RVA: 0x007B29DF File Offset: 0x007B0BDF
		// (set) Token: 0x06013DFF RID: 81407 RVA: 0x007B29E7 File Offset: 0x007B0BE7
		public bool AutoStartCreate { get; set; }

		// Token: 0x17005FE0 RID: 24544
		// (get) Token: 0x06013E00 RID: 81408 RVA: 0x007B29F0 File Offset: 0x007B0BF0
		// (set) Token: 0x06013E01 RID: 81409 RVA: 0x007B29F8 File Offset: 0x007B0BF8
		public bool AutoStartChange { get; set; }

		// Token: 0x17005FE1 RID: 24545
		// (get) Token: 0x06013E02 RID: 81410 RVA: 0x007B2A01 File Offset: 0x007B0C01
		// (set) Token: 0x06013E03 RID: 81411 RVA: 0x007B2A09 File Offset: 0x007B0C09
		public bool AllowDefaultContentApproval { get; set; }

		// Token: 0x17005FE2 RID: 24546
		// (get) Token: 0x06013E04 RID: 81412 RVA: 0x007B2A12 File Offset: 0x007B0C12
		// (set) Token: 0x06013E05 RID: 81413 RVA: 0x007B2A1A File Offset: 0x007B0C1A
		public string CurrentWebUrl { get; set; }

		// Token: 0x17005FE3 RID: 24547
		// (get) Token: 0x06013E06 RID: 81414 RVA: 0x007B2A23 File Offset: 0x007B0C23
		// (set) Token: 0x06013E07 RID: 81415 RVA: 0x007B2A2B File Offset: 0x007B0C2B
		public string CurrentItemUrl { get; set; }
	}
}
