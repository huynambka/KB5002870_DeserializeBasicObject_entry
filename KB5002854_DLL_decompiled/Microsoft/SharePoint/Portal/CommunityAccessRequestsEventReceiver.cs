using System;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.SharePoint.Portal;

internal sealed class CommunityAccessRequestsEventReceiver : SPItemEventReceiver
{
	public override void ItemUpdated(SPItemEventProperties properties)
	{
		//IL_012d: Expected O, but got Unknown
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected O, but got Unknown
		try
		{
			((SPEventReceiverBase)this).EventFiringEnabled = false;
			((SPItemEventReceiver)this).ItemUpdated(properties);
			int num = (int)properties.ListItem[CommunitiesConstants.AccessRequestsListStatusFieldId];
			if (num == CommunitiesConstants.AccessRequestsListStatusApprove)
			{
				string text = properties.ListItem[CommunitiesConstants.AccessRequestsListInheritingRequestedWebIdFieldId] as string;
				if (string.IsNullOrEmpty(text))
				{
					return;
				}
				Guid guid = new Guid(text);
				if (!(guid != Guid.Empty))
				{
					return;
				}
				SPSite val = new SPSite(((SPEventPropertiesBase)properties).SiteId);
				try
				{
					SPWeb val2 = val.OpenWeb(guid);
					try
					{
						EventChangeRecord eventChangeRecord = new EventChangeRecord(val2);
						if (val2.WebTemplate == CommunitiesConstants.CommunityTemplateName)
						{
							int num2 = (int)properties.ListItem[CommunitiesConstants.AccessRequestsListRequestedForUserIdFieldId];
							SPUser byID = val2.SiteUsers.GetByID(num2);
							CommunityUtils.EnsureUserInMembersList(eventChangeRecord, byID);
							eventChangeRecord.UpdateDirtyItems();
						}
						else
						{
							ULS.SendTraceTag(791829u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "CommunityAccessRequestsEventReceiver.ItemUpdated() The requested web {0} for this access request is not a community site. Skipping adding to members list.", val2);
						}
						return;
					}
					finally
					{
						((IDisposable)val2)?.Dispose();
					}
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
			ULS.SendTraceTag(791830u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "CommunityAccessRequestsEventReceiver.ItemUpdated() The status of the access request is not approved yet. Skipping adding to members list.");
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(791831u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Medium, "CommunityAccessRequestsEventReceiver.ItemUpdated() exception {0}", ((Exception)(object)ex2).Message);
		}
		catch (UnauthorizedAccessException ex3)
		{
			ULS.SendTraceTag(791832u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.High, "CommunityAccessRequestsEventReceiver.ItemUpdated() exception {0}", ex3.Message);
		}
		finally
		{
			((SPEventReceiverBase)this).EventFiringEnabled = true;
		}
	}
}
