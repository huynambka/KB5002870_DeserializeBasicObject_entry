using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.MicroService;
using Microsoft.SharePoint.Utilities;
using OneDrive.Activity;
using OneDrive.Activity.Identity;
using OneDrive.Activity.Objects;

namespace Microsoft.SharePoint.Activities
{
	// Token: 0x02000232 RID: 562
	internal static class ActivityNotificationUtils
	{
		// Token: 0x06001D95 RID: 7573 RVA: 0x001C8048 File Offset: 0x001C6248
		internal static List<ActivityIdentity> CreateRecentEditorsRecipientsList(AzureAdActivityIdentityBase actor, SPListItem item)
		{
			List<ActivityIdentity> list = new List<ActivityIdentity>();
			IList<SPUser> editors = ItemEditorsHelper.GetEditors(item, DateTime.UtcNow.AddDays(-30.0), true);
			foreach (SPUser spuser in editors)
			{
				SharePointIdentity sharePointIdentity = ActivityNotificationUtils.ConvertSpUserToODIdentity(spuser);
				if (!ActivityNotificationUtils.SameIdentity(actor, sharePointIdentity))
				{
					list.Add(sharePointIdentity);
				}
				else
				{
					ULS.SendTraceTag(21353413U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "CreateRecipientsList: Editor is the same as the actor. Skipping it. UserId = {0}. User email = {1}.", new object[] { sharePointIdentity.Id, sharePointIdentity.Email });
				}
			}
			return list;
		}

		// Token: 0x06001D96 RID: 7574 RVA: 0x001C8104 File Offset: 0x001C6304
		internal static List<ActivityIdentity> ConvertSpUsersToODIdentities(List<SPUser> spUser)
		{
			List<ActivityIdentity> list = new List<ActivityIdentity>();
			if (spUser != null)
			{
				foreach (SPUser spuser in spUser)
				{
					SharePointIdentity sharePointIdentity = ActivityNotificationUtils.ConvertSpUserToODIdentity(spuser);
					list.Add(sharePointIdentity);
				}
			}
			return list;
		}

		// Token: 0x06001D97 RID: 7575 RVA: 0x001C8164 File Offset: 0x001C6364
		internal static SharePointIdentity ConvertSpUserToODIdentity(SPUser spUser)
		{
			string text = SPUtility.EnsureDecodedUserLoginName(spUser.LoginName);
			bool flag = spUser.IsShareByEmailGuestUser | spUser.IsShareByLinkGuestUser;
			return new SharePointIdentity
			{
				Email = spUser.Email,
				FriendlyName = spUser.Name,
				UserType = (flag ? UserType.Guest : UserType.Member),
				IsAnonymous = spUser.IsShareByLinkGuestUser,
				ObjectId = string.Empty,
				TenantId = string.Empty,
				TenantUrl = string.Empty,
				UserPrincipalName = text
			};
		}

		// Token: 0x06001D98 RID: 7576 RVA: 0x001C81F0 File Offset: 0x001C63F0
		internal static ActivityIdentity ODIdentityFromActivityUser(ISPActivityUser activityUser)
		{
			if (activityUser.LoginName != null)
			{
				string text = SPUtility.EnsureDecodedUserLoginName(activityUser.LoginName);
				bool flag = activityUser.IsShareByEmailGuestUser | activityUser.IsShareByLinkGuestUser;
				return new SharePointIdentity
				{
					Email = activityUser.Email,
					FriendlyName = activityUser.Title,
					UserType = (flag ? UserType.Guest : UserType.Member),
					IsAnonymous = activityUser.IsShareByLinkGuestUser,
					ObjectId = string.Empty,
					TenantId = string.Empty,
					TenantUrl = string.Empty,
					UserPrincipalName = text
				};
			}
			if (activityUser.Email != null)
			{
				return new EmailIdentity
				{
					Email = activityUser.Email
				};
			}
			ULS.SendTraceTag(23873347U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Do not have sufficient user information to create a ActivityIdentity");
			return null;
		}

		// Token: 0x06001D99 RID: 7577 RVA: 0x001C82BC File Offset: 0x001C64BC
		internal static List<ActivityIdentity> ListIdentitiesFromActivityUsers(IEnumerable<ISPActivityUser> users)
		{
			List<ActivityIdentity> list = new List<ActivityIdentity>();
			if (users != null)
			{
				foreach (ISPActivityUser ispactivityUser in users)
				{
					ActivityIdentity activityIdentity = ActivityNotificationUtils.ODIdentityFromActivityUser(ispactivityUser);
					if (activityIdentity != null)
					{
						list.Add(activityIdentity);
					}
				}
			}
			return list;
		}

		// Token: 0x06001D9A RID: 7578 RVA: 0x001C8318 File Offset: 0x001C6518
		internal static bool SameIdentity(AzureAdActivityIdentityBase actor, AzureAdActivityIdentityBase participantIdentity)
		{
			return (!string.IsNullOrEmpty(actor.Id) && string.Compare(actor.Id, participantIdentity.Id, StringComparison.InvariantCultureIgnoreCase) == 0) || (!string.IsNullOrEmpty(actor.Email) && string.Compare(actor.Email, participantIdentity.Email, StringComparison.InvariantCultureIgnoreCase) == 0);
		}

		// Token: 0x06001D9B RID: 7579 RVA: 0x001C836C File Offset: 0x001C656C
		internal static OfficeItemType GetOfficeType(string url)
		{
			return NotificationServiceUtils.GetDocumentOfficeTypeFromUrl(url);
		}

		// Token: 0x06001D9C RID: 7580 RVA: 0x001C8374 File Offset: 0x001C6574
		internal static StorageItemType GetStorageItemType(ActivityResource resource)
		{
			StorageItemType storageItemType = (resource.IsFolder ? StorageItemType.Folder : StorageItemType.Document);
			ActivityResourceListItem activityResourceListItem = resource as ActivityResourceListItem;
			if (activityResourceListItem != null && activityResourceListItem.Item != null)
			{
				storageItemType = ActivityNotificationUtils.DeterminStorageItemType(activityResourceListItem.Item);
			}
			return storageItemType;
		}

		// Token: 0x06001D9D RID: 7581 RVA: 0x001C83B0 File Offset: 0x001C65B0
		internal static StorageItemType DeterminStorageItemType(SPListItem item)
		{
			StorageItemType storageItemType = StorageItemType.Document;
			if (item.FileSystemObjectType == SPFileSystemObjectType.Folder)
			{
				storageItemType = StorageItemType.Folder;
			}
			else if (item.ParentList.BaseTemplate == SPListTemplateType.WebPageLibrary)
			{
				storageItemType = StorageItemType.Page;
				if (item.ParentList.Fields.GetFieldById(SPSitePageResourcesFeatureReceiver.PromotedStateFieldId, false) != null)
				{
					int? num = item.GetValue(SPSitePageResourcesFeatureReceiver.PromotedStateFieldId, false) as int?;
					if (num != null && num.Value == 2)
					{
						storageItemType = StorageItemType.News;
					}
				}
			}
			return storageItemType;
		}

		// Token: 0x06001D9E RID: 7582 RVA: 0x001C8424 File Offset: 0x001C6624
		internal static List<ActivityIdentity> GetRecipientsForCommentsOnItem(ISPActivity activity, AzureAdActivityIdentityBase actor, SPListItem item, out ActivityIdentity itemAuthorIdentity)
		{
			itemAuthorIdentity = null;
			HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			string text = (string)activity.GetOutputProperties(SPActivityType.AddCommentOnItem)("CommentItemAuthorLoginName");
			if (!string.IsNullOrEmpty(text))
			{
				hashSet.Add(text);
			}
			string text2 = (string)activity.GetOutputProperties(SPActivityType.AddCommentOnItem)("CommentParentAuthor");
			if (!string.IsNullOrEmpty(text2))
			{
				hashSet.Add(text2);
			}
			List<ActivityIdentity> list = new List<ActivityIdentity>();
			if (hashSet.Any<string>())
			{
				using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.EnumeratePermissions))
				{
					bool flag = false;
					SPUserCollection collectionCore = item.Web.SiteUsers.GetCollectionCore(hashSet.ToArray<string>(), SPUserCollectionFlags.UCF_FetchExtToken | SPUserCollectionFlags.UCF_FetchSTSToken | SPUserCollectionFlags.UCF_IgnoreNonNormalizedUser);
					foreach (object obj in collectionCore)
					{
						SPUser spuser = (SPUser)obj;
						SharePointIdentity sharePointIdentity = ActivityNotificationUtils.ConvertSpUserToODIdentity(spuser);
						if (!flag && spuser.LoginName.Equals(text, StringComparison.OrdinalIgnoreCase))
						{
							flag = true;
							itemAuthorIdentity = sharePointIdentity;
						}
						if (ActivityNotificationUtils.SameIdentity(actor, sharePointIdentity))
						{
							ULS.SendTraceTag(24470720U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "GetRecipientsForCommentsOnItem: Recipient is the same as the actor. Skipping it. UserId = {0}. User email = {1}.", new object[] { sharePointIdentity.Id, sharePointIdentity.Email });
						}
						else if (spuser.ID == 1073741823 && !SPKillSwitch.IsActivated(ActivityNotificationUtils.CommentOnItemFilterSystemAccountKSId, "04/11/2018", "Do not include system account in recipients list"))
						{
							ULS.SendTraceTag(36844553U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "GetRecipientsForCommentsOnItem: User is system account. Skipping it. User = {0}.", new object[] { spuser.LoginName });
						}
						else if (SPSharingPermissionsHelper.DoesUserHavePermissions(spuser, item, SPBasePermissions.ViewListItems | SPBasePermissions.Open))
						{
							list.Add(sharePointIdentity);
						}
						else
						{
							ULS.SendTraceTag(24470721U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "GetRecipientsForCommentsOnItem: User doesn't have enough permissions to open the commented item, skipping. User = {0}.", new object[] { spuser.LoginName });
						}
					}
				}
			}
			return list;
		}

		// Token: 0x0400141C RID: 5148
		private const int NewsPromotedState = 2;

		// Token: 0x0400141D RID: 5149
		private static readonly Guid CommentOnItemFilterSystemAccountKSId = new Guid("8025CD17-4C9D-4725-9CD4-EFEED2A482BC");
	}
}
