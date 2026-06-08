using System;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Portal.WebControls;

namespace Microsoft.SharePoint.Portal;

internal class MembersListCommunityEventHandler : BaseCommunityEventHandler
{
	internal override Guid[] RequiredFields => new Guid[2]
	{
		CommunitiesConstants.CommunityMembership_GiftedBadgeLookup_FieldId,
		CommunitiesConstants.CommunityMembership_GiftedBadgeText_FieldId
	};

	internal override int HandledTemplateType => CommunitiesConstants.MembersList_TemplateType;

	internal override void HandleEvent(SPItemEventProperties properties, EventChangeRecord record)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Invalid comparison between Unknown and I4
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("Update Member Badge", TaggingUtilities.ReserveTag(5247190u), TaggingUtilities.ReserveTag(5247191u), TaggingUtilities.ReserveTag(5247194u), properties.UserLoginName, (properties.Site.SiteSubscription != null) ? SPSiteSubscriptionIdentifier.op_Implicit(properties.Site.SiteSubscription.Id) : Guid.Empty, null, null, (SPLogType)0);
		try
		{
			if ((int)((SPEventPropertiesBase)properties).EventType != 10002)
			{
				ULS.SendTraceTag(3465303u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "MembersListCommunityEventHandler.HandleEvent: No items updated or deleted");
				sPReliabilityMonitor.Success();
			}
			else if (!UpdateBadges(properties, record))
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(5247192u), "Member does not have a badge to update");
				ULS.SendTraceTag(3465304u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Medium, "MembersListCommunityEventHandler.HandleEvent: Member does not have a badge to update");
			}
			else
			{
				sPReliabilityMonitor.Success();
			}
		}
		catch (Exception ex)
		{
			string text = "Unexpected exception when updating member badge: " + ex.Message;
			sPReliabilityMonitor.UnexpectedFailure(text);
			ULS.SendTraceTag(5247195u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Unexpected, text);
			throw;
		}
	}

	private static bool UpdateBadges(SPItemEventProperties properties, EventChangeRecord record)
	{
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Expected O, but got Unknown
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		SPList list = record.GetList("properties");
		SPList list2 = record.GetList("badges", () => FunctionalityEnablers.GetCommunityList(record.Web, FunctionalityEnablers.CommunityListType.BadgesList));
		if (list2 == null)
		{
			ULS.SendTraceTag(3465306u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Medium, "MembersListCommunityEventHandler.HandleEvent: BadgeList is null");
			throw new SPException(StringResourceManager.GetString((LocStringId)8108));
		}
		SPFieldLookupValue val = new SPFieldLookupValue(BaseCommunityEventHandler.ParseAsString(record[CommunitiesConstants.CommunityMembership_GiftedBadgeLookup_FieldId]).Value);
		int lookupId = val.LookupId;
		string text = string.Empty;
		if (lookupId != 0)
		{
			try
			{
				SPListItem listItem = record.GetListItem(list2, lookupId);
				text = (string)listItem[SPBuiltInFieldId.Title];
			}
			catch (ArgumentException)
			{
			}
		}
		string value = BaseCommunityEventHandler.ParseAsString(record[CommunitiesConstants.CommunityMembership_GiftedBadgeText_FieldId]).Value;
		if (!value.Equals(text))
		{
			SPListItem listItem2 = record.GetListItem(list, properties.ListItemId);
			listItem2[CommunitiesConstants.CommunityMembership_GiftedBadgeText_FieldId] = text;
			record.AddDirtyItem(listItem2);
		}
		return lookupId != 0;
	}
}
