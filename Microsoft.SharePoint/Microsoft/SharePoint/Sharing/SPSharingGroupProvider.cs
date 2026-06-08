using System;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Sharing
{
	// Token: 0x02001EC3 RID: 7875
	internal class SPSharingGroupProvider
	{
		// Token: 0x060137ED RID: 79853 RVA: 0x0078A770 File Offset: 0x00788970
		internal static SPGroup EnsureSharingGroup(SPShare share, SPWeb systemWeb = null)
		{
			if (share == null)
			{
				throw new ArgumentNullException("share");
			}
			SPGroup spgroup = SPSharingGroupProvider.GetSharingGroup(share, systemWeb);
			if (spgroup == null && share.SharingGroupId == 0)
			{
				SPShareByLinkHelper.LogPerfTimeToULS("Start-EnsureHiddenGroup");
				string groupName = SPSharingGroupProvider.GetSharingLinkGroupName(share.ShareableObjectUniqueId, share.ShareKind, share.Id);
				string groupDescription = SPSharingGroupProvider.GetSharingLinkGroupDescription(share.SharedObject, share.ShareKind);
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
				spgroup = share.Web.SiteGroups.GetByNameNoThrow(groupName);
				SPShareByLinkHelper.LogPerfTimeToULS("End-EnsureHiddenGroup");
			}
			return spgroup;
		}

		// Token: 0x060137EE RID: 79854 RVA: 0x0078A880 File Offset: 0x00788A80
		internal static SPGroup GetSharingGroup(ISPShareableByLinkObject shareableObject, InternalSharingLinkInfo linkInfo, SPWeb systemWeb = null)
		{
			if (shareableObject == null || linkInfo == null)
			{
				return null;
			}
			SharingLinkKind linkKind = linkInfo.LinkKind;
			SPGroup spgroup;
			if (linkInfo.GroupId > 0)
			{
				spgroup = shareableObject.Web.SiteGroups.GetByIDNoThrow(linkInfo.GroupId);
			}
			else
			{
				string oldFormatSharingLinkGroupName = SPSharingGroupProvider.GetOldFormatSharingLinkGroupName(shareableObject, linkKind);
				spgroup = shareableObject.Web.SiteGroups.GetByNameNoThrow(oldFormatSharingLinkGroupName);
				if (linkInfo.ShareId != Guid.Empty)
				{
					string sharingLinkGroupName = SPSharingGroupProvider.GetSharingLinkGroupName(shareableObject.UniqueId, linkKind, linkInfo.ShareId);
					if (spgroup != null)
					{
						if (linkInfo.ShareIdIsRecorded)
						{
							SPSharingGroupProvider.RenameSharingGroupToNewFormat(shareableObject, linkKind, linkInfo.ShareId, systemWeb);
							spgroup = shareableObject.Web.SiteGroups.GetByNameNoThrow(sharingLinkGroupName);
							if (spgroup == null)
							{
								spgroup = shareableObject.Web.SiteGroups.GetByNameNoThrow(oldFormatSharingLinkGroupName);
							}
						}
					}
					else
					{
						spgroup = shareableObject.Web.SiteGroups.GetByNameNoThrow(sharingLinkGroupName);
					}
				}
			}
			return spgroup;
		}

		// Token: 0x060137EF RID: 79855 RVA: 0x0078A958 File Offset: 0x00788B58
		private static SPGroup GetSharingGroup(SPShare share, SPWeb systemWeb = null)
		{
			if (share == null)
			{
				throw new ArgumentNullException("share");
			}
			SPGroup spgroup;
			if (share.SharingGroupId > 0)
			{
				spgroup = share.Web.SiteGroups.GetByIDNoThrow(share.SharingGroupId);
			}
			else
			{
				string oldFormatSharingLinkGroupName = SPSharingGroupProvider.GetOldFormatSharingLinkGroupName(share.SharedObject, share.ShareKind);
				string sharingLinkGroupName = SPSharingGroupProvider.GetSharingLinkGroupName(share.ShareableObjectUniqueId, share.ShareKind, share.Id);
				spgroup = share.Web.SiteGroups.GetByNameNoThrow(oldFormatSharingLinkGroupName);
				if (spgroup != null)
				{
					SPSharingGroupProvider.RenameSharingGroupToNewFormat(share.SharedObject, share.ShareKind, share.Id, systemWeb);
					spgroup = share.Web.SiteGroups.GetByNameNoThrow(sharingLinkGroupName);
					if (spgroup == null)
					{
						spgroup = share.Web.SiteGroups.GetByNameNoThrow(oldFormatSharingLinkGroupName);
					}
				}
				else
				{
					spgroup = share.Web.SiteGroups.GetByNameNoThrow(sharingLinkGroupName);
				}
			}
			return spgroup;
		}

		// Token: 0x060137F0 RID: 79856 RVA: 0x0078AA94 File Offset: 0x00788C94
		private static void RenameSharingGroupToNewFormat(ISPShareableByLinkObject shareableObject, SharingLinkKind linkKind, Guid shareId, SPWeb systemWeb = null)
		{
			if (systemWeb != null)
			{
				string oldFormatSharingLinkGroupName = SPSharingGroupProvider.GetOldFormatSharingLinkGroupName(shareableObject, linkKind);
				SPGroup byNameNoThrow = systemWeb.SiteGroups.GetByNameNoThrow(oldFormatSharingLinkGroupName);
				if (byNameNoThrow != null)
				{
					string sharingLinkGroupName = SPSharingGroupProvider.GetSharingLinkGroupName(shareableObject.UniqueId, linkKind, shareId);
					byNameNoThrow.Name = sharingLinkGroupName;
					byNameNoThrow.Update();
					return;
				}
			}
			else
			{
				bool allowUnsafeUpdates = shareableObject.Web.AllowUnsafeUpdates;
				try
				{
					shareableObject.Web.AllowUnsafeUpdates = true;
					SPSecurity.RunWithSystemSiteAndWeb(shareableObject.Web, delegate(SPSite systemSite, SPWeb systemWebInternal)
					{
						string oldFormatSharingLinkGroupName2 = SPSharingGroupProvider.GetOldFormatSharingLinkGroupName(shareableObject, linkKind);
						SPGroup byNameNoThrow2 = systemWebInternal.SiteGroups.GetByNameNoThrow(oldFormatSharingLinkGroupName2);
						if (byNameNoThrow2 != null)
						{
							string sharingLinkGroupName2 = SPSharingGroupProvider.GetSharingLinkGroupName(shareableObject.UniqueId, linkKind, shareId);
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
		}

		// Token: 0x060137F1 RID: 79857 RVA: 0x0078AB8C File Offset: 0x00788D8C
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
			return string.Concat(new object[]
			{
				"SharingLinks",
				'.',
				linkKind.ToString(),
				'.',
				item.UniqueId.ToString()
			});
		}

		// Token: 0x060137F2 RID: 79858 RVA: 0x0078AC04 File Offset: 0x00788E04
		internal static string GetSharingLinkGroupPartialName(Guid shareableObjectId)
		{
			if (shareableObjectId == Guid.Empty)
			{
				return null;
			}
			return string.Concat(new object[]
			{
				"SharingLinks",
				'.',
				shareableObjectId.ToString(),
				'.'
			});
		}

		// Token: 0x060137F3 RID: 79859 RVA: 0x0078AC59 File Offset: 0x00788E59
		internal static string GetSharingLinkGroupPartialName()
		{
			return "SharingLinks" + '.';
		}

		// Token: 0x060137F4 RID: 79860 RVA: 0x0078AC6C File Offset: 0x00788E6C
		internal static bool GetSharingLinkDetailsFromSPGroupName(string groupName, out Guid sharedObjectId, out Guid shareId, out SharingLinkKind linkKind)
		{
			bool flag = false;
			sharedObjectId = Guid.Empty;
			linkKind = SharingLinkKind.Uninitialized;
			shareId = Guid.Empty;
			if (!string.IsNullOrEmpty(groupName))
			{
				string[] array = groupName.Split(new char[] { '.' });
				if (array.Length == 3)
				{
					if (Guid.TryParse(array[1], out sharedObjectId) && Enum.TryParse<SharingLinkKind>(array[2], true, out linkKind))
					{
						flag = true;
					}
				}
				else if (array.Length == 4 && Guid.TryParse(array[1], out sharedObjectId) && Enum.TryParse<SharingLinkKind>(array[2], true, out linkKind) && Guid.TryParse(array[3], out shareId))
				{
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x060137F5 RID: 79861 RVA: 0x0078ACFC File Offset: 0x00788EFC
		internal static string GetSharingLinkGroupName(Guid shareableObjectId, SharingLinkKind linkKind, Guid sharingLinkId)
		{
			if (shareableObjectId == Guid.Empty || sharingLinkId == Guid.Empty)
			{
				return null;
			}
			return string.Concat(new object[]
			{
				"SharingLinks",
				'.',
				shareableObjectId.ToString(),
				'.',
				linkKind.ToString(),
				'.',
				sharingLinkId.ToString()
			});
		}

		// Token: 0x060137F6 RID: 79862 RVA: 0x0078AD88 File Offset: 0x00788F88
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
			return SPResource.GetString(CultureInfo.CurrentCulture, "SharingLinksGroup_DescriptionText", new object[]
			{
				linkKind.ToString(),
				item.Url
			});
		}

		// Token: 0x060137F7 RID: 79863 RVA: 0x0078ADE0 File Offset: 0x00788FE0
		internal static string GetSharingLinkTypeFromGroupName(string groupName)
		{
			if (string.IsNullOrEmpty(groupName))
			{
				return null;
			}
			string[] array = groupName.Split(new char[] { '.' }, StringSplitOptions.None);
			if (array != null && array.Length == 3)
			{
				ULS.SendTraceTag(19523008U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHelper.GetSharingLinkTypeFromGroupName: Successfully found the group link type in the given group name '{0}'", new object[] { groupName });
				return array[1];
			}
			if (array != null && array.Length == 4)
			{
				ULS.SendTraceTag(19523009U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHelper.GetSharingLinkTypeFromGroupName: Successfully found the group link type in the given group name '{0}'", new object[] { groupName });
				return array[2];
			}
			ULS.SendTraceTag(19523010U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHelper.GetSharingLinkTypeFromGroupName: Did not find the expected group link type token in the given group name '{0}'", new object[] { groupName });
			return null;
		}

		// Token: 0x060137F8 RID: 79864 RVA: 0x0078AE90 File Offset: 0x00789090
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
			string[] array = groupName.Split(new char[] { '.' }, StringSplitOptions.None);
			if (array != null && array.Length == 3)
			{
				ULS.SendTraceTag(19523011U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHelper.GetSecuredObjectFromSharingLinkGroupName: Successfully found the group link secured object identifier in the given group name '{0}'", new object[] { groupName });
				text = array[2];
			}
			else if (array != null && array.Length == 4)
			{
				ULS.SendTraceTag(19523012U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHelper.GetSecuredObjectFromSharingLinkGroupName: Successfully found the group link secured object identifier in the given group name '{0}'", new object[] { groupName });
				text = array[1];
			}
			Guid guid;
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out guid))
			{
				return web.GetServerRelativeUrlFromUniqueId(guid);
			}
			ULS.SendTraceTag(19523013U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHelper.GetSecuredObjectFromSharingLinkGroupName: Did not find the expected group link secured object identifier token in the given group name '{0}'", new object[] { groupName });
			return null;
		}

		// Token: 0x060137F9 RID: 79865 RVA: 0x0078AF94 File Offset: 0x00789194
		internal static void RemoveSharingGroup(SPShare share, SPWeb systemWeb = null)
		{
			if (share == null)
			{
				throw new ArgumentNullException("share");
			}
			if (systemWeb != null)
			{
				SPSharingGroupProvider.RemoveSharingGroupInternal(share, systemWeb);
				return;
			}
			bool allowUnsafeUpdates = share.Web.AllowUnsafeUpdates;
			try
			{
				share.Web.AllowUnsafeUpdates = true;
				SPSecurity.RunWithSystemSiteAndWeb(share.Web, delegate(SPSite systemSite, SPWeb systemWebInternal)
				{
					SPSharingGroupProvider.RemoveSharingGroupInternal(share, systemWebInternal);
				});
			}
			finally
			{
				share.Web.AllowUnsafeUpdates = allowUnsafeUpdates;
			}
		}

		// Token: 0x060137FA RID: 79866 RVA: 0x0078B03C File Offset: 0x0078923C
		private static void RemoveSharingGroupInternal(SPShare share, SPWeb systemWeb = null)
		{
			SPGroup spgroup = ((share.SharingGroup != null) ? systemWeb.SiteGroups.GetByIDNoThrow(share.SharingGroup.ID) : null);
			if (spgroup != null)
			{
				string name = spgroup.Name;
				int num = 0;
				int num2 = 1;
				bool flag = false;
				bool flag2 = false;
				while (num++ <= num2 && !flag && !flag2)
				{
					try
					{
						ISPShareableByLinkObject ispshareableByLinkObject = null;
						if (share.SharedObjectType == SPSharedObjectType.File)
						{
							ispshareableByLinkObject = systemWeb.GetFile(share.ShareableObjectUniqueId);
						}
						else if (share.SharedObjectType == SPSharedObjectType.Folder)
						{
							ispshareableByLinkObject = systemWeb.GetFolder(share.ShareableObjectUniqueId);
						}
						if (ispshareableByLinkObject == null)
						{
							ULS.SendTraceTag(20726498U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "RemoveSharingGroup: Shareable object {0} was not found.", new object[] { share.ShareableObjectUniqueId });
							break;
						}
						ULS.SendTraceTag(21778958U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "RemoveSharingGroup: Shareable object {0} found.", new object[] { share.ShareableObjectUniqueId });
						if (ispshareableByLinkObject.Securable.HasUniqueRoleAssignments)
						{
							if (share.NoGroupLifecyleManagement)
							{
								ULS.SendTraceTag(21778959U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "RemoveSharingGroup: Removing sharing group '{0}' from the ACL.", new object[] { name });
								if (ispshareableByLinkObject.Securable.RoleAssignments.TryGetByPrincipalId(spgroup.ID) != null)
								{
									ispshareableByLinkObject.Securable.RoleAssignments.Remove(spgroup);
									flag = true;
									ULS.SendTraceTag(20726499U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "RemoveSharingGroup: Successfully removed sharing group '{0}' from the ACL.", new object[] { name });
								}
								else
								{
									ULS.SendTraceTag(21778960U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "RemoveSharingGroup: Sharing group '{0}' was not on the ACL.", new object[] { name });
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
							ULS.SendTraceTag(21778961U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "RemoveSharingGroup: Shareable object {0} does not have unique permissions.", new object[] { share.ShareableObjectUniqueId });
							flag = true;
						}
						if (!share.NoGroupLifecyleManagement)
						{
							ULS.SendTraceTag(21778962U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "RemoveSharingGroup: Attempting to remove the sharing group '{0}' from the web.", new object[] { name });
							if (systemWeb.SiteGroups.GetByIDNoThrow(spgroup.ID) != null)
							{
								systemWeb.SiteGroups.Remove(spgroup.LoginName);
								flag2 = true;
								ULS.SendTraceTag(20726528U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "RemoveSharingGroup: Successfully removed sharing group '{0}' from the web.", new object[] { name });
							}
							else
							{
								ULS.SendTraceTag(21778963U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "RemoveSharingGroup: Sharing group not found '{0}' on the web.", new object[] { name });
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
						if (num > num2)
						{
							ULS.SendTraceTag(20726530U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "RemoveSharingGroup: Exception occurred while attempting to remove sharing group '{0}' from the ACL/web repeatedly, exiting. Exception: {1}", new object[] { name, ex });
							throw;
						}
						systemWeb.SiteGroups.Undirty();
						ULS.SendTraceTag(20726529U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "RemoveSharingGroup: Exception occurred while attempting to remove sharing group '{0}' from the ACL/web, retrying. Exception: {1}", new object[] { name, ex });
					}
				}
			}
		}

		// Token: 0x0400CBAA RID: 52138
		private const string SharingLinkGroupNamePrefix = "SharingLinks";

		// Token: 0x0400CBAB RID: 52139
		private const char SharingLinkGroupNameSeparator = '.';

		// Token: 0x02001EC4 RID: 7876
		internal class SPSharingGroupCreationModule : ISPShareOperationsModule
		{
			// Token: 0x17005E80 RID: 24192
			// (get) Token: 0x060137FC RID: 79868 RVA: 0x0078B36C File Offset: 0x0078956C
			public string Name
			{
				get
				{
					return "SPSharingGroupCreationModule";
				}
			}

			// Token: 0x060137FD RID: 79869 RVA: 0x0078B374 File Offset: 0x00789574
			public bool Process(SPSharePipelineWorkingObject pipelineWorkingObject)
			{
				SPGroup spgroup = SPSharingGroupProvider.EnsureSharingGroup(pipelineWorkingObject.Share, pipelineWorkingObject.SystemWeb);
				if (spgroup != null)
				{
					if (pipelineWorkingObject.Share.SharingGroupId == 0)
					{
						pipelineWorkingObject.Share.SharingGroup = spgroup;
					}
					pipelineWorkingObject.Settings.Group = pipelineWorkingObject.Share.SharingGroup;
					return pipelineWorkingObject.Share.SharingGroupId != 0;
				}
				return false;
			}

			// Token: 0x060137FE RID: 79870 RVA: 0x0078B3D8 File Offset: 0x007895D8
			public bool RollBack(SPSharePipelineWorkingObject pipelineWorkingObject)
			{
				if (pipelineWorkingObject.Share != null)
				{
					SPSharingGroupProvider.RemoveSharingGroup(pipelineWorkingObject.Share, pipelineWorkingObject.SystemWeb);
				}
				return true;
			}
		}

		// Token: 0x02001EC5 RID: 7877
		internal class SPSharingGroupRemovalModule : ISPShareOperationsModule
		{
			// Token: 0x17005E81 RID: 24193
			// (get) Token: 0x06013800 RID: 79872 RVA: 0x0078B3FC File Offset: 0x007895FC
			public string Name
			{
				get
				{
					return "SPSharingGroupRemovalModule";
				}
			}

			// Token: 0x06013801 RID: 79873 RVA: 0x0078B403 File Offset: 0x00789603
			public bool Process(SPSharePipelineWorkingObject pipelineWorkingObject)
			{
				if (pipelineWorkingObject.Share != null)
				{
					SPSharingGroupProvider.RemoveSharingGroup(pipelineWorkingObject.Share, pipelineWorkingObject.SystemWeb);
				}
				return true;
			}

			// Token: 0x06013802 RID: 79874 RVA: 0x0078B41F File Offset: 0x0078961F
			public bool RollBack(SPSharePipelineWorkingObject pipelineWorkingObject)
			{
				ULS.SendTraceTag(19523015U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Rollback of sharing group removal is not possible. Sharing group has been deleted permenantly.");
				return true;
			}
		}
	}
}
