using System;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Portal.WebControls;

namespace Microsoft.SharePoint.Portal;

internal class BadgesListCommunityEventHandler : BaseCommunityEventHandler
{
	internal override Guid[] RequiredFields => new Guid[1] { SPBuiltInFieldId.Title };

	internal override int HandledTemplateType => 100;

	internal override void HandleEvent(SPItemEventProperties properties, EventChangeRecord record)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Invalid comparison between Unknown and I4
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Invalid comparison between Unknown and I4
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Expected O, but got Unknown
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Expected O, but got Unknown
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("Update Badge properties", TaggingUtilities.ReserveTag(5247196u), TaggingUtilities.ReserveTag(5247197u), TaggingUtilities.ReserveTag(5247199u), (SPLogType)0);
		try
		{
			if ((int)((SPEventPropertiesBase)properties).EventType != 10002 && (int)((SPEventPropertiesBase)properties).EventType != 10003)
			{
				ULS.SendTraceTag(3465308u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "BadgesListCommunityEventHandler.HandleEvent: No items updated or deleted");
				sPReliabilityMonitor.Success();
				return;
			}
			SPList list = record.GetList("members", () => FunctionalityEnablers.GetCommunityList(record.Web, FunctionalityEnablers.CommunityListType.MembersList));
			if (list == null)
			{
				ULS.SendTraceTag(3465309u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Medium, "BadgesListCommunityEventHandler.HandleEvent: Members list is null");
				throw new SPException(StringResourceManager.GetString((LocStringId)8105));
			}
			string value = BaseCommunityEventHandler.ParseAsString(record[SPBuiltInFieldId.Title]).Value;
			SPQuery val = new SPQuery();
			string text = "<Where><Eq><FieldRef LookupId='TRUE' Name='GiftedBadgeLookup' /><Value Type='Number'>" + properties.ListItemId + "</Value></Eq></Where>";
			SPField val2 = list.Fields[CommunitiesConstants.CommunityMembership_GiftedBadgeLookup_FieldId];
			if (val2.Indexed)
			{
				text += "<OrderBy Override='TRUE' UseIndexForOrderBy='TRUE' />";
			}
			val.Query = text;
			val.RowLimit = checked((uint)CommunitiesConstants.MaxMembersPerGiftedBadge);
			SPListItemCollection items = list.GetItems(val);
			foreach (SPListItem item in (SPBaseCollection)items)
			{
				SPListItem val3 = item;
				val3[CommunitiesConstants.CommunityMembership_GiftedBadgeText_FieldId] = value;
				record.AddDirtyItem(val3);
			}
			sPReliabilityMonitor.Success();
		}
		catch (Exception ex)
		{
			string text2 = "Unexpected exception when updating badge properties: " + ex.Message;
			sPReliabilityMonitor.UnexpectedFailure(text2);
			ULS.SendTraceTag(5247200u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Unexpected, text2);
			throw;
		}
	}
}
