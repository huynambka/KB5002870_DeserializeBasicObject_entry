using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint
{
	// Token: 0x02001246 RID: 4678
	internal sealed class TaskCachedProperties
	{
		// Token: 0x17003785 RID: 14213
		// (get) Token: 0x0600B972 RID: 47474 RVA: 0x004B55F3 File Offset: 0x004B37F3
		// (set) Token: 0x0600B973 RID: 47475 RVA: 0x004B55FB File Offset: 0x004B37FB
		internal string RequestedByName { get; private set; }

		// Token: 0x17003786 RID: 14214
		// (get) Token: 0x0600B974 RID: 47476 RVA: 0x004B5604 File Offset: 0x004B3804
		// (set) Token: 0x0600B975 RID: 47477 RVA: 0x004B560C File Offset: 0x004B380C
		internal string RequestedByEmail { get; private set; }

		// Token: 0x17003787 RID: 14215
		// (get) Token: 0x0600B976 RID: 47478 RVA: 0x004B5615 File Offset: 0x004B3815
		// (set) Token: 0x0600B977 RID: 47479 RVA: 0x004B561D File Offset: 0x004B381D
		internal string RequestedForEmail { get; private set; }

		// Token: 0x17003788 RID: 14216
		// (get) Token: 0x0600B978 RID: 47480 RVA: 0x004B5626 File Offset: 0x004B3826
		// (set) Token: 0x0600B979 RID: 47481 RVA: 0x004B562E File Offset: 0x004B382E
		internal string InvitationId { get; private set; }

		// Token: 0x17003789 RID: 14217
		// (get) Token: 0x0600B97A RID: 47482 RVA: 0x004B5637 File Offset: 0x004B3837
		// (set) Token: 0x0600B97B RID: 47483 RVA: 0x004B563F File Offset: 0x004B383F
		internal int ReqByUserId { get; private set; }

		// Token: 0x1700378A RID: 14218
		// (get) Token: 0x0600B97C RID: 47484 RVA: 0x004B5648 File Offset: 0x004B3848
		// (set) Token: 0x0600B97D RID: 47485 RVA: 0x004B5650 File Offset: 0x004B3850
		internal Guid SiteId { get; private set; }

		// Token: 0x1700378B RID: 14219
		// (get) Token: 0x0600B97E RID: 47486 RVA: 0x004B5659 File Offset: 0x004B3859
		// (set) Token: 0x0600B97F RID: 47487 RVA: 0x004B5661 File Offset: 0x004B3861
		internal Guid WebId { get; private set; }

		// Token: 0x1700378C RID: 14220
		// (get) Token: 0x0600B980 RID: 47488 RVA: 0x004B566A File Offset: 0x004B386A
		// (set) Token: 0x0600B981 RID: 47489 RVA: 0x004B5672 File Offset: 0x004B3872
		internal Guid ListId { get; private set; }

		// Token: 0x1700378D RID: 14221
		// (get) Token: 0x0600B982 RID: 47490 RVA: 0x004B567B File Offset: 0x004B387B
		// (set) Token: 0x0600B983 RID: 47491 RVA: 0x004B5683 File Offset: 0x004B3883
		internal int ListItemId { get; private set; }

		// Token: 0x1700378E RID: 14222
		// (get) Token: 0x0600B984 RID: 47492 RVA: 0x004B568C File Offset: 0x004B388C
		// (set) Token: 0x0600B985 RID: 47493 RVA: 0x004B5694 File Offset: 0x004B3894
		internal string AnonymousLink { get; private set; }

		// Token: 0x1700378F RID: 14223
		// (get) Token: 0x0600B986 RID: 47494 RVA: 0x004B569D File Offset: 0x004B389D
		// (set) Token: 0x0600B987 RID: 47495 RVA: 0x004B56A5 File Offset: 0x004B38A5
		internal string ExtendedWelcomeEmailBody { get; private set; }

		// Token: 0x17003790 RID: 14224
		// (get) Token: 0x0600B988 RID: 47496 RVA: 0x004B56AE File Offset: 0x004B38AE
		// (set) Token: 0x0600B989 RID: 47497 RVA: 0x004B56B6 File Offset: 0x004B38B6
		internal Dictionary<string, string> TemplateDict { get; private set; }

		// Token: 0x17003791 RID: 14225
		// (get) Token: 0x0600B98A RID: 47498 RVA: 0x004B56BF File Offset: 0x004B38BF
		// (set) Token: 0x0600B98B RID: 47499 RVA: 0x004B56C7 File Offset: 0x004B38C7
		internal SharingLinkInfo SharingLinkInfo { get; private set; }

		// Token: 0x17003792 RID: 14226
		// (get) Token: 0x0600B98C RID: 47500 RVA: 0x004B56D0 File Offset: 0x004B38D0
		// (set) Token: 0x0600B98D RID: 47501 RVA: 0x004B56D8 File Offset: 0x004B38D8
		internal bool CanSendReminderIfEnabled { get; private set; }

		// Token: 0x0600B98E RID: 47502 RVA: 0x004B56E4 File Offset: 0x004B38E4
		internal TaskCachedProperties(SPCachedItemEventProperties properties)
		{
			this.SiteId = properties.Web.Site.ID;
			this.WebId = properties.Web.ID;
			this.ListId = properties.List.ID;
			this.ListItemId = properties.ListItem.ID;
			this.RequestedByEmail = ((properties.RequestedBy != null) ? properties.RequestedBy.Email : string.Empty);
			this.RequestedByName = ((properties.RequestedBy != null) ? properties.RequestedBy.Name : string.Empty);
			this.RequestedForEmail = properties.ListItem[SPAccessRequestsUtility.FieldIds.RequestedFor] as string;
			this.InvitationId = properties.ListItem[SPAccessRequestsUtility.FieldIds.RequestId] as string;
			this.ReqByUserId = (int)properties.ListItem[SPAccessRequestsUtility.FieldIds.RequestedByUserId];
			this.ExtendedWelcomeEmailBody = properties.ListItem[SPAccessRequestsUtility.FieldIds.ExtendedWelcomeEmailBody] as string;
			this.AnonymousLink = properties.AnonymousLink;
			this.TemplateDict = new Dictionary<string, string>();
			this.SharingLinkInfo = properties.SharingLinkInfo;
			this.CanSendReminderIfEnabled = properties.CanSendReminderIfEnabled;
		}
	}
}
