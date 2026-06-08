using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint;

internal sealed class TaskCachedProperties
{
	internal string RequestedByName { get; private set; }

	internal string RequestedByEmail { get; private set; }

	internal string RequestedForEmail { get; private set; }

	internal string InvitationId { get; private set; }

	internal int ReqByUserId { get; private set; }

	internal Guid SiteId { get; private set; }

	internal Guid WebId { get; private set; }

	internal Guid ListId { get; private set; }

	internal int ListItemId { get; private set; }

	internal string AnonymousLink { get; private set; }

	internal string ExtendedWelcomeEmailBody { get; private set; }

	internal Dictionary<string, string> TemplateDict { get; private set; }

	internal SharingLinkInfo SharingLinkInfo { get; private set; }

	internal bool CanSendReminderIfEnabled { get; private set; }

	internal TaskCachedProperties(SPCachedItemEventProperties properties)
	{
		SiteId = properties.Web.Site.ID;
		WebId = properties.Web.ID;
		ListId = properties.List.ID;
		ListItemId = properties.ListItem.ID;
		RequestedByEmail = ((properties.RequestedBy != null) ? properties.RequestedBy.Email : string.Empty);
		RequestedByName = ((properties.RequestedBy != null) ? properties.RequestedBy.Name : string.Empty);
		RequestedForEmail = properties.ListItem[SPAccessRequestsUtility.FieldIds.RequestedFor] as string;
		InvitationId = properties.ListItem[SPAccessRequestsUtility.FieldIds.RequestId] as string;
		ReqByUserId = (int)properties.ListItem[SPAccessRequestsUtility.FieldIds.RequestedByUserId];
		ExtendedWelcomeEmailBody = properties.ListItem[SPAccessRequestsUtility.FieldIds.ExtendedWelcomeEmailBody] as string;
		AnonymousLink = properties.AnonymousLink;
		TemplateDict = new Dictionary<string, string>();
		SharingLinkInfo = properties.SharingLinkInfo;
		CanSendReminderIfEnabled = properties.CanSendReminderIfEnabled;
	}
}
