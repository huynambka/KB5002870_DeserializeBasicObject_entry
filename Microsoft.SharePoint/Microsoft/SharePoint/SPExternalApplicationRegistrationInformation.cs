using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x02001040 RID: 4160
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPExternalApplicationRegistrationInformation
	{
		// Token: 0x17003339 RID: 13113
		// (get) Token: 0x0600A8CC RID: 43212 RVA: 0x00444893 File Offset: 0x00442A93
		// (set) Token: 0x0600A8CD RID: 43213 RVA: 0x0044489B File Offset: 0x00442A9B
		public string Description { get; set; }

		// Token: 0x1700333A RID: 13114
		// (get) Token: 0x0600A8CE RID: 43214 RVA: 0x004448A4 File Offset: 0x00442AA4
		// (set) Token: 0x0600A8CF RID: 43215 RVA: 0x004448AC File Offset: 0x00442AAC
		public string HyperlinkUrl { get; set; }

		// Token: 0x1700333B RID: 13115
		// (get) Token: 0x0600A8D0 RID: 43216 RVA: 0x004448B5 File Offset: 0x00442AB5
		// (set) Token: 0x0600A8D1 RID: 43217 RVA: 0x004448BD File Offset: 0x00442ABD
		public string HyperlinkText { get; set; }

		// Token: 0x1700333C RID: 13116
		// (get) Token: 0x0600A8D2 RID: 43218 RVA: 0x004448C6 File Offset: 0x00442AC6
		// (set) Token: 0x0600A8D3 RID: 43219 RVA: 0x004448CE File Offset: 0x00442ACE
		public int DialogWidth { get; set; }

		// Token: 0x1700333D RID: 13117
		// (get) Token: 0x0600A8D4 RID: 43220 RVA: 0x004448D7 File Offset: 0x00442AD7
		// (set) Token: 0x0600A8D5 RID: 43221 RVA: 0x004448DF File Offset: 0x00442ADF
		public int DialogHeight { get; set; }
	}
}
