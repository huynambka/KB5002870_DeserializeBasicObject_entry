using System;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Sharing;

internal class SPSharingGroupProvider
{
	internal class SPSharingGroupCreationModule : ISPShareOperationsModule
	{
		public string Name => "SPSharingGroupCreationModule";

		public bool Process(SPSharePipelineWorkingObject pipelineWorkingObject)
		{
			SPGroup sPGroup = EnsureSharingGroup(pipelineWorkingObject.Share, pipelineWorkingObject.SystemWeb);
			if (sPGroup != null)
			{
				if (pipelineWorkingObject.Share.SharingGroupId == 0)
				{
					pipelineWorkingObject.Share.SharingGroup = sPGroup;
				}
				pipelineWorkingObject.Settings.Group = pipelineWorkingObject.Share.SharingGroup;
				return pipelineWorkingObject.Share.SharingGroupId != 0;
			}
			return false;
		}

		public bool RollBack(SPSharePipelineWorkingObject pipelineWorkingObject)
		{
			if (pipelineWorkingObject.Share != null)
			{
				RemoveSharingGroup(pipelineWorkingObject.Share, pipelineWorkingObject.SystemWeb);
			}
			return true;
		}
	}

	internal class SPSharingGroupRemovalModule : ISPShareOperationsModule
	{
		public string Name => "SPSharingGroupRemovalModule";

		public bool Process(SPSharePipelineWorkingObject pipelineWorkingObject)
		{
			if (pipelineWorkingObject.Share != null)
			{
				RemoveSharingGroup(pipelineWorkingObject.Share, pipelineWorkingObject.SystemWeb);
			}
			return true;
		}

		public bool RollBack(SPSharePipelineWorkingObject pipelineWorkingObject)
		{
			ULS.SendTraceTag(19523015u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Rollback of sharing group removal is not possible. Sharing group has been deleted permenantly.");
			return true;
		}
	}

	private const string SharingLinkGroupNamePrefix = "SharingLinks";

	private const char SharingLinkGroupNameSeparator = '.';

	internal static SPGroup EnsureSharingGroup(SPShare share, SPWeb systemWeb = null)
	{
		if (share == null)
		{
			throw new ArgumentNullException("share");
		}
		SPGroup sPGroup = null;
		sPGroup = GetSharingGroup(share, systemWeb);
		if (sPGroup == null && share.SharingGroupId == 0)
		{
			SPShareByLinkHelper.LogPerfTimeToULS("Start-EnsureHiddenGroup");
			string groupName = GetSharingLinkGroupName(share.ShareableObjectUniqueId, share.ShareKind, share.Id);
			string groupDescription = GetSharingLinkGroupDescription(share.SharedObject, share.ShareKind);
			if (systemWeb != null)
			{
				systemWeb.SiteGroups.EnsureHiddenGroup(groupName, groupDescription);
			}
			else
			{
				bool allowUnsafeUpdates = share.Web.AllowUnsafeUpdates;
				try
				{
					share.Web.AllowUnsafeUpdates = true;
					SPSecurity.RunWithSystemSiteAndWeb(share.Web, delegate(SPSite systemSite, SPWeb systemWebInternal)
					{
						systemWebInternal.SiteGroups.EnsureHiddenGroup(groupName, groupDescription);
					});
				}
				finally
				{
					share.Web.AllowUnsafeUpdates = allowUnsafeUpdates;
				}
			}
			sPGroup = share.Web.SiteGroups.GetByNameNoThrow(groupName);
			SPShareByLinkHelper.LogPerfTimeToULS("End-EnsureHiddenGroup");
		}
		return sPGroup;
	}

	internal static SPGroup GetSharingGroup(ISPShareableByLinkObject shareableObject, InternalSharingLinkInfo linkInfo, SPWeb systemWeb = null)
	{
		if (shareableObject == null || linkInfo == null)
		{
			return null;
		}
		SPGroup sPGroup = null;
		SharingLinkKind linkKind = linkInfo.LinkKind;
		if (linkInfo.GroupId > 0)
		{
			sPGroup = shareableObject.Web.SiteGroups.GetByIDNoThrow(linkInfo.GroupId);
		}
		else
		{
			string oldFormatSharingLinkGroupName = GetOldFormatSharingLinkGroupName(shareableObject, linkKind);
			sPGroup = shareableObject.Web.SiteGroups.GetByNameNoThrow(oldFormatSharingLinkGroupName);
			if (linkInfo.ShareId != Guid.Empty)
			{
				string sharingLinkGroupName = GetSharingLinkGroupName(shareableObject.UniqueId, linkKind, linkInfo.ShareId);
				if (sPGroup != null)
				{
					if (linkInfo.ShareIdIsRecorded)
					{
						RenameSharingGroupToNewFormat(shareableObject, linkKind, linkInfo.ShareId, systemWeb);
						sPGroup = shareableObject.Web.SiteGroups.GetByNameNoThrow(sharingLinkGroupName);
						if (sPGroup == null)
						{
							sPGroup = shareableObject.Web.SiteGroups.GetByNameNoThrow(oldFormatSharingLinkGroupName);
						}
					}
				}
				else
				{
					sPGroup = shareableObject.Web.SiteGroups.GetByNameNoThrow(sharingLinkGroupName);
				}
			}
		}
		return sPGroup;
	}

	private static SPGroup GetSharingGroup(SPShare share, SPWeb systemWeb = null)
	{
		if (share == null)
		{
			throw new ArgumentNullException("share");
		}
		SPGroup sPGroup = null;
		if (share.SharingGroupId > 0)
		{
			sPGroup = share.Web.SiteGroups.GetByIDNoThrow(share.SharingGroupId);
		}
		else
		{
			string oldFormatSharingLinkGroupName = GetOldFormatSharingLinkGroupName(share.SharedObject, share.ShareKind);
			string sharingLinkGroupName = GetSharingLinkGroupName(share.ShareableObjectUniqueId, share.ShareKind, share.Id);
			sPGroup = share.Web.SiteGroups.GetByNameNoThrow(oldFormatSharingLinkGroupName);
			if (sPGroup != null)
			{
				RenameSharingGroupToNewFormat(share.SharedObject, share.ShareKind, share.Id, systemWeb);
				sPGroup = share.Web.SiteGroups.GetByNameNoThrow(sharingLinkGroupName);
				if (sPGroup == null)
				{
					sPGroup = share.Web.SiteGroups.GetByNameNoThrow(oldFormatSharingLinkGroupName);
				}
			}
			else
			{
				sPGroup = share.Web.SiteGroups.GetByNameNoThrow(sharingLinkGroupName);
			}
		}
		return sPGroup;
	}

	private static void RenameSharingGroupToNewFormat(ISPShareableByLinkObject shareableObject, SharingLinkKind linkKind, Guid shareId, SPWeb systemWeb = null)
	{
		if (systemWeb != null)
		{
			string oldFormatSharingLinkGroupName = GetOldFormatSharingLinkGroupName(shareableObject, linkKind);
			SPGroup byNameNoThrow = systemWeb.SiteGroups.GetByNameNoThrow(oldFormatSharingLinkGroupName);
			if (byNameNoThrow != null)
			{
				string sharingLinkGroupName = GetSharingLinkGroupName(shareableObject.UniqueId, linkKind, shareId);
				byNameNoThrow.Name = sharingLinkGroupName;
				byNameNoThrow.Update();
			}
			return;
		}
		bool allowUnsafeUpdates = shareableObject.Web.AllowUnsafeUpdates;
		try
		{
			shareableObject.Web.AllowUnsafeUpdates = true;
			SPSecurity.RunWithSystemSiteAndWeb(shareableObject.Web, delegate(SPSite systemSite, SPWeb systemWebInternal)
			{
				string oldFormatSharingLinkGroupName2 = GetOldFormatSharingLinkGroupName(shareableObject, linkKind);
				SPGroup byNameNoThrow2 = systemWebInternal.SiteGroups.GetByNameNoThrow(oldFormatSharingLinkGroupName2);
				if (byNameNoThrow2 != null)
				{
					string sharingLinkGroupName2 = GetSharingLinkGroupName(shareableObject.UniqueId, linkKind, shareId);
					byNameNoThrow2.Name = sharingLinkGroupName2;
					byNameNoThrow2.Update();
				}
			});
		}
		finally
		{
			shareableObject.Web.AllowUnsafeUpdates = allowUnsafeUpdates;
		}
	}

	internal static string GetOldFormatSharingLinkGroupName(ISPShareableByLinkObject shareableObject, SharingLinkKind linkKind)
	{
		if (shareableObject == null)
		{
			throw new ArgumentNullException("shareableObject");
		}
		SPListItem item = shareableObject.Item;
		if (item == null)
		{
			return null;
		}
		return "SharingLinks" + '.' + linkKind.ToString() + '.' + item.UniqueId.ToString();
	}

	internal static string GetSharingLinkGroupPartialName(Guid shareableObjectId)
	{
		if (shareableObjectId == Guid.Empty)
		{
			return null;
		}
		return "SharingLinks" + '.' + shareableObjectId.ToString() + '.';
	}

	internal static string GetSharingLinkGroupPartialName()
	{
		return "SharingLinks" + '.';
	}

	internal static bool GetSharingLinkDetailsFromSPGroupName(string groupName, out Guid sharedObjectId, out Guid shareId, out SharingLinkKind linkKind)
	{
		bool result = false;
		sharedObjectId = Guid.Empty;
		linkKind = SharingLinkKind.Uninitialized;
		shareId = Guid.Empty;
		if (!string.IsNullOrEmpty(groupName))
		{
			string[] array = groupName.Split('.');
			if (array.Length == 3)
			{
				if (Guid.TryParse(array[1], out sharedObjectId) && Enum.TryParse<SharingLinkKind>(array[2], ignoreCase: true, out linkKind))
				{
					result = true;
				}
			}
			else if (array.Length == 4 && Guid.TryParse(array[1], out sharedObjectId) && Enum.TryParse<SharingLinkKind>(array[2], ignoreCase: true, out linkKind) && Guid.TryParse(array[3], out shareId))
			{
				result = true;
			}
		}
		return result;
	}

	internal static string GetSharingLinkGroupName(Guid shareableObjectId, SharingLinkKind linkKind, Guid sharingLinkId)
	{
		if (shareableObjectId == Guid.Empty || sharingLinkId == Guid.Empty)
		{
			return null;
		}
		return "SharingLinks" + '.' + shareableObjectId.ToString() + '.' + linkKind.ToString() + '.' + sharingLinkId.ToString();
	}

	internal static string GetSharingLinkGroupDescription(ISPShareableByLinkObject shareableObject, SharingLinkKind linkKind)
	{
		if (shareableObject == null)
		{
			throw new ArgumentNullException("shareableObject");
		}
		SPListItem item = shareableObject.Item;
		if (item == null)
		{
			return null;
		}
		return SPResource.GetString(CultureInfo.CurrentCulture, "SharingLinksGroup_DescriptionText", linkKind.ToString(), item.Url);
	}

	internal static string GetSharingLinkTypeFromGroupName(string groupName)
	{
		if (string.IsNullOrEmpty(groupName))
		{
			return null;
		}
		string[] array = groupName.Split(new char[1] { '.' }, StringSplitOptions.None);
		if (array != null && array.Length == 3)
		{
			ULS.SendTraceTag(19523008u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHelper.GetSharingLinkTypeFromGroupName: Successfully found the group link type in the given group name '{0}'", groupName);
			return array[1];
		}
		if (array != null && array.Length == 4)
		{
			ULS.SendTraceTag(19523009u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHelper.GetSharingLinkTypeFromGroupName: Successfully found the group link type in the given group name '{0}'", groupName);
			return array[2];
		}
		ULS.SendTraceTag(19523010u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHelper.GetSharingLinkTypeFromGroupName: Did not find the expected group link type token in the given group name '{0}'", groupName);
		return null;
	}

	internal static string GetSecuredObjectFromSharingLinkGroupName(SPWeb web, string groupName)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		if (string.IsNullOrEmpty(groupName))
		{
			return null;
		}
		string text = string.Empty;
		string[] array = groupName.Split(new char[1] { '.' }, StringSplitOptions.None);
		if (array != null && array.Length == 3)
		{
			ULS.SendTraceTag(19523011u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHelper.GetSecuredObjectFromSharingLinkGroupName: Successfully found the group link secured object identifier in the given group name '{0}'", groupName);
			text = array[2];
		}
		else if (array != null && array.Length == 4)
		{
			ULS.SendTraceTag(19523012u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHelper.GetSecuredObjectFromSharingLinkGroupName: Successfully found the group link secured object identifier in the given group name '{0}'", groupName);
			text = array[1];
		}
		if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out var result))
		{
			return web.GetServerRelativeUrlFromUniqueId(result);
		}
		ULS.SendTraceTag(19523013u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHelper.GetSecuredObjectFromSharingLinkGroupName: Did not find the expected group link secured object identifier token in the given group name '{0}'", groupName);
		return null;
	}

	internal static void RemoveSharingGroup(SPShare share, SPWeb systemWeb = null)
	{
		if (share == null)
		{
			throw new ArgumentNullException("share");
		}
		if (systemWeb != null)
		{
			RemoveSharingGroupInternal(share, systemWeb);
			return;
		}
		bool allowUnsafeUpdates = share.Web.AllowUnsafeUpdates;
		try
		{
			share.Web.AllowUnsafeUpdates = true;
			SPSecurity.RunWithSystemSiteAndWeb(share.Web, delegate(SPSite systemSite, SPWeb systemWebInternal)
			{
				RemoveSharingGroupInternal(share, systemWebInternal);
			});
		}
		finally
		{
			share.Web.AllowUnsafeUpdates = allowUnsafeUpdates;
		}
	}

	private static void RemoveSharingGroupInternal(SPShare share, SPWeb systemWeb = null)
	{
		SPGroup sPGroup = ((share.SharingGroup != null) ? systemWeb.SiteGroups.GetByIDNoThrow(share.SharingGroup.ID) : null);
		if (sPGroup == null)
		{
			return;
		}
		string name = sPGroup.Name;
		int num = 0;
		int num2 = 1;
		bool flag = false;
		bool flag2 = false;
		while (num++ <= num2 && !flag && !flag2)
		{
			try
			{
				ISPShareableByLinkObject iSPShareableByLinkObject = null;
				if (share.SharedObjectType == SPSharedObjectType.File)
				{
					iSPShareableByLinkObject = systemWeb.GetFile(share.ShareableObjectUniqueId);
				}
				else if (share.SharedObjectType == SPSharedObjectType.Folder)
				{
					iSPShareableByLinkObject = systemWeb.GetFolder(share.ShareableObjectUniqueId);
				}
				if (iSPShareableByLinkObject == null)
				{
					ULS.SendTraceTag(20726498u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "RemoveSharingGroup: Shareable object {0} was not found.", share.ShareableObjectUniqueId);
					break;
				}
				ULS.SendTraceTag(21778958u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "RemoveSharingGroup: Shareable object {0} found.", share.ShareableObjectUniqueId);
				if (iSPShareableByLinkObject.Securable.HasUniqueRoleAssignments)
				{
					if (share.NoGroupLifecyleManagement)
					{
						ULS.SendTraceTag(21778959u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "RemoveSharingGroup: Removing sharing group '{0}' from the ACL.", name);
						if (iSPShareableByLinkObject.Securable.RoleAssignments.TryGetByPrincipalId(sPGroup.ID) != null)
						{
							iSPShareableByLinkObject.Securable.RoleAssignments.Remove(sPGroup);
							flag = true;
							ULS.SendTraceTag(20726499u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "RemoveSharingGroup: Successfully removed sharing group '{0}' from the ACL.", name);
						}
						else
						{
							ULS.SendTraceTag(21778960u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "RemoveSharingGroup: Sharing group '{0}' was not on the ACL.", name);
							flag = true;
						}
					}
					else
					{
						flag = true;
					}
				}
				else
				{
					ULS.SendTraceTag(21778961u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "RemoveSharingGroup: Shareable object {0} does not have unique permissions.", share.ShareableObjectUniqueId);
					flag = true;
				}
				if (!share.NoGroupLifecyleManagement)
				{
					ULS.SendTraceTag(21778962u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "RemoveSharingGroup: Attempting to remove the sharing group '{0}' from the web.", name);
					if (systemWeb.SiteGroups.GetByIDNoThrow(sPGroup.ID) != null)
					{
						systemWeb.SiteGroups.Remove(sPGroup.LoginName);
						flag2 = true;
						ULS.SendTraceTag(20726528u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "RemoveSharingGroup: Successfully removed sharing group '{0}' from the web.", name);
					}
					else
					{
						ULS.SendTraceTag(21778963u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "RemoveSharingGroup: Sharing group not found '{0}' on the web.", name);
						flag2 = true;
					}
				}
				else
				{
					flag2 = true;
				}
			}
			catch (Exception ex)
			{
				if (num <= num2)
				{
					systemWeb.SiteGroups.Undirty();
					ULS.SendTraceTag(20726529u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "RemoveSharingGroup: Exception occurred while attempting to remove sharing group '{0}' from the ACL/web, retrying. Exception: {1}", name, ex);
					continue;
				}
				ULS.SendTraceTag(20726530u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "RemoveSharingGroup: Exception occurred while attempting to remove sharing group '{0}' from the ACL/web repeatedly, exiting. Exception: {1}", name, ex);
				throw;
			}
		}
	}
}
