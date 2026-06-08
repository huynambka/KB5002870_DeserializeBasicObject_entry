using System;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Directory;
using Microsoft.Office.Server.Directory.SharePoint.Provider;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Publishing;

namespace Microsoft.SharePoint.Portal;

internal static class GroupPropertiesManager
{
	private static readonly Guid SyncGroupPrivacyKillSwitch = new Guid("0D5FF531-C402-46D1-A9AF-2985DD6582A9");

	public static void SyncGroupProperties(SPWeb groupWeb)
	{
		Guid groupId = groupWeb.Site.GroupId;
		Group directoryGroup = FetchPropertiesFromFederatedDirectory(groupId, (DirectorySessionOptions)0);
		StorePropertiesToSharePoint(groupWeb, directoryGroup);
	}

	private static Group FetchPropertiesFromFederatedDirectory(Guid groupId, DirectorySessionOptions directorySessionOptions = (DirectorySessionOptions)0, bool includeCreationOptions = false)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected O, but got Unknown
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected O, but got Unknown
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("GroupPropertiesManager:FetchPropertiesFromFederatedDirectory", TaggingUtilities.ReserveTag(19251726u), TaggingUtilities.ReserveTag(19251727u), TaggingUtilities.ReserveTag(19251728u), (SPLogType)0);
		ULS.SendTraceTag(19251729u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.Verbose, "GroupPropertiesManager.FetchPropertiesFromFederatedDirectory: Start");
		DirectorySession val = new DirectorySession(ClientType.SharePointGroupPropertiesManager, directorySessionOptions, (string)null);
		GroupRequestSchema val2 = new GroupRequestSchema();
		((RequestSchema)val2).Properties.Add(((BuiltInProperties)Group.BuiltInSchema.Properties).DisplayName);
		((RequestSchema)val2).Properties.Add(Group.BuiltInSchema.Properties.Description);
		((RequestSchema)val2).Properties.Add(Group.BuiltInSchema.Properties.IsPublic);
		((RequestSchema)val2).Properties.Add(Group.BuiltInSchema.Properties.Classification);
		if (includeCreationOptions)
		{
			((RequestSchema)val2).Properties.Add(Group.BuiltInSchema.Properties.CreationOptions);
		}
		Group result;
		try
		{
			result = val.GetGroup(groupId, val2);
			ULS.SendTraceTag(19251730u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.Medium, "GroupPropertiesManager.FetchPropertiesFromFederatedDirectory: Successfully fetched properties");
			sPReliabilityMonitor.Success();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(19251731u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.High, "GroupPropertiesManager.FetchPropertiesFromFederatedDirectory: Failed to fetch properties. Exception - " + ex.Message);
			result = null;
			sPReliabilityMonitor.UnexpectedFailure(ex);
			throw;
		}
		return result;
	}

	private static void StorePropertiesToSharePoint(SPWeb groupWeb, Group directoryGroup)
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected O, but got Unknown
		ElevatedSiteAndWebProcessor val = null;
		SPReliabilityMonitor monitor = new SPReliabilityMonitor("GroupPropertiesManager:StorePropertiesToSharePoint", TaggingUtilities.ReserveTag(19251732u), TaggingUtilities.ReserveTag(19251733u), TaggingUtilities.ReserveTag(19251734u), (SPLogType)0);
		try
		{
			ULS.SendTraceTag(19251735u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.Verbose, "GroupPropertiesManager.StorePropertiesToSharePoint: Start");
			SPSite site = groupWeb.Site;
			if (val == null)
			{
				val = (ElevatedSiteAndWebProcessor)delegate(SPSite elevatedGroupSite, SPWeb elevatedWeb, bool refreshSite)
				{
					if (elevatedWeb.Title != directoryGroup.DisplayName && !string.IsNullOrEmpty(directoryGroup.DisplayName))
					{
						elevatedWeb.Title = directoryGroup.DisplayName;
						if (!SPKillSwitch.IsActivated(GroupAsyncFeatureReceiver.RenameDefaultAssociatedGroupsKillSwitch, "012/24/2017", "RenameDefaultAssociatedGroups"))
						{
							elevatedWeb.RenameDefaultAssociatedGroups((string)null);
						}
					}
					elevatedWeb.Description = directoryGroup.Description;
					elevatedGroupSite.Classification = directoryGroup.Classification;
					bool? isPrivateGroup = elevatedGroupSite.IsPrivateGroup;
					bool flag = false;
					if (SPKillSwitch.IsActivated(SyncGroupPrivacyKillSwitch, "03/08/2018", "SyncGroupPrivacy") ? (isPrivateGroup.HasValue && isPrivateGroup.Value == directoryGroup.IsPublic) : (!isPrivateGroup.HasValue || isPrivateGroup.Value == directoryGroup.IsPublic))
					{
						using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("GroupPropertiesManager:SyncGroupPrivacy", TaggingUtilities.ReserveTag(22577247u), TaggingUtilities.ReserveTag(22577248u), TaggingUtilities.ReserveTag(22577249u), (SPLogType)0);
						if (UnifiedGroupResourceManager.GetLastGroupSitePrivacyUpdated(elevatedGroupSite) > DateTime.UtcNow.AddMinutes(-5.0))
						{
							sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22577250u), "Update deferred.");
						}
						else
						{
							directoryGroup = FetchPropertiesFromFederatedDirectory(((DirectoryObject)directoryGroup).Id, (DirectorySessionOptions)256, includeCreationOptions: true);
							if (directoryGroup == null)
							{
								sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22577251u), "Group not found.");
							}
							else if (!isPrivateGroup.HasValue || isPrivateGroup.Value == directoryGroup.IsPublic)
							{
								ULS.SendTraceTag(22577280u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.High, "GroupPropertiesManager.StorePropertiesToSharePoint: Found mismatch on site {0}. Group.IsPublic: {0}. Site.IsPrivate: {0}.", elevatedGroupSite.ID, directoryGroup.IsPublic, isPrivateGroup.HasValue ? isPrivateGroup.Value.ToString() : "unknown");
								if (UnifiedGroupResourceManager.UpdateGroupSitePrivacy(elevatedGroupSite, directoryGroup.IsPublic, directoryGroup.CreationOptions))
								{
									sPReliabilityMonitor.Success();
								}
								else
								{
									sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22577281u), "Failed to update group privacy.");
								}
							}
							else
							{
								sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22577282u), "Cache out of sync.");
							}
						}
					}
					try
					{
						elevatedWeb.Update();
						ULS.SendTraceTag(19251736u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.Medium, "GroupPropertiesManager.StorePropertiesToSharePoint: Web successfully updated");
						monitor.Success();
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(19251737u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.High, "GroupPropertiesManager.StorePropertiesToSharePoint: Update failed. Exception - " + ex.Message);
						monitor.UnexpectedFailure(ex);
						throw;
					}
				};
			}
			CommonUtilities.RunWithElevatedSiteAndWebEx(site, groupWeb, true, false, val);
		}
		finally
		{
			if (monitor != null)
			{
				((IDisposable)monitor).Dispose();
			}
		}
	}
}
