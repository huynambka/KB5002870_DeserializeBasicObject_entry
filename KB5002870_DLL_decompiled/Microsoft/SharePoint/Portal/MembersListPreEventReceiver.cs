using System;
using System.Globalization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Portal.WebControls;

namespace Microsoft.SharePoint.Portal;

public sealed class MembersListPreEventReceiver : SPItemEventReceiver
{
	public override void ItemUpdating(SPItemEventProperties properties)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected O, but got Unknown
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Expected O, but got Unknown
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Expected O, but got Unknown
		ULS.SendTraceTag(2889688u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "MembersListPreEventReceiver.ItemUpdating: begin");
		SPFieldLookupValue val = new SPFieldLookupValue(Convert.ToString(properties.ListItem[CommunitiesConstants.CommunityMembership_GiftedBadgeLookup_FieldId], CultureInfo.InvariantCulture));
		SPFieldLookupValue val2 = new SPFieldLookupValue(Convert.ToString(properties.AfterProperties["GiftedBadgeLookup"], CultureInfo.InvariantCulture));
		int lookupId = val.LookupId;
		int lookupId2 = val2.LookupId;
		if (lookupId != lookupId2 && lookupId2 > 0)
		{
			SPQuery val3 = new SPQuery();
			string text = "<Where><Eq><FieldRef LookupId='TRUE' Name='GiftedBadgeLookup' /><Value Type='Number'>" + lookupId2 + "</Value></Eq></Where>";
			SPField val4 = properties.List.Fields[CommunitiesConstants.CommunityMembership_GiftedBadgeLookup_FieldId];
			if (val4.Indexed)
			{
				text += "<OrderBy Override='TRUE' UseIndexForOrderBy='TRUE' />";
			}
			val3.Query = text;
			val3.ViewFields = "<FieldRef Name='ID' />";
			val3.ViewFieldsOnly = true;
			val3.RowLimit = checked((uint)CommunitiesConstants.MaxMembersPerGiftedBadge);
			SPListItemCollection items = properties.List.GetItems(val3);
			if (((SPBaseCollection)items).Count >= CommunitiesConstants.MaxMembersPerGiftedBadge)
			{
				((SPEventPropertiesBase)properties).Status = (SPEventReceiverStatus)2;
				((SPEventPropertiesBase)properties).ErrorMessage = StringResourceManager.GetString((LocStringId)8109);
				ULS.SendTraceTag(2889689u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Medium, "MembersListPreEventReceiver.ItemUpdating: Member Update Canceled");
			}
		}
		ULS.SendTraceTag(2889690u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "MembersListPreEventReceiver.ItemUpdating: end");
	}
}
