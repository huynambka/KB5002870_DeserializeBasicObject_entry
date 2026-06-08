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

namespace Microsoft.SharePoint.Activities;

internal static class ActivityNotificationUtils
{
	private const int NewsPromotedState = 2;

	private static readonly Guid CommentOnItemFilterSystemAccountKSId = new Guid("8025CD17-4C9D-4725-9CD4-EFEED2A482BC");

	internal static List<ActivityIdentity> CreateRecentEditorsRecipientsList(AzureAdActivityIdentityBase actor, SPListItem item)
	{
		List<ActivityIdentity> list = new List<ActivityIdentity>();
		IList<SPUser> editors = ItemEditorsHelper.GetEditors(item, DateTime.UtcNow.AddDays(-30.0), checkPermissions: true);
		foreach (SPUser item2 in editors)
		{
			SharePointIdentity val = ConvertSpUserToODIdentity(item2);
			if (!SameIdentity(actor, (AzureAdActivityIdentityBase)(object)val))
			{
				list.Add((ActivityIdentity)(object)val);
				continue;
			}
			ULS.SendTraceTag(21353413u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "CreateRecipientsList: Editor is the same as the actor. Skipping it. UserId = {0}. User email = {1}.", ((ActivityIdentity)val).Id, ((AzureAdActivityIdentityBase)val).Email);
		}
		return list;
	}

	internal static List<ActivityIdentity> ConvertSpUsersToODIdentities(List<SPUser> spUser)
	{
		List<ActivityIdentity> list = new List<ActivityIdentity>();
		if (spUser != null)
		{
			foreach (SPUser item2 in spUser)
			{
				SharePointIdentity item = ConvertSpUserToODIdentity(item2);
				list.Add((ActivityIdentity)(object)item);
			}
		}
		return list;
	}

	internal static SharePointIdentity ConvertSpUserToODIdentity(SPUser spUser)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		string userPrincipalName = SPUtility.EnsureDecodedUserLoginName(spUser.LoginName);
		bool flag = spUser.IsShareByEmailGuestUser | spUser.IsShareByLinkGuestUser;
		SharePointIdentity val = new SharePointIdentity();
		((AzureAdActivityIdentityBase)val).Email = spUser.Email;
		((ActivityIdentity)val).FriendlyName = spUser.Name;
		((AzureAdUserActivityIdentity)val).UserType = (UserType)(flag ? 1 : 0);
		val.IsAnonymous = spUser.IsShareByLinkGuestUser;
		((AzureAdActivityIdentityBase)val).ObjectId = string.Empty;
		((AzureAdActivityIdentityBase)val).TenantId = string.Empty;
		((AzureAdActivityIdentityBase)val).TenantUrl = string.Empty;
		((AzureAdUserActivityIdentity)val).UserPrincipalName = userPrincipalName;
		return val;
	}

	internal static ActivityIdentity ODIdentityFromActivityUser(ISPActivityUser activityUser)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected O, but got Unknown
		if (activityUser.LoginName != null)
		{
			string userPrincipalName = SPUtility.EnsureDecodedUserLoginName(activityUser.LoginName);
			bool flag = activityUser.IsShareByEmailGuestUser | activityUser.IsShareByLinkGuestUser;
			SharePointIdentity val = new SharePointIdentity();
			((AzureAdActivityIdentityBase)val).Email = activityUser.Email;
			((ActivityIdentity)val).FriendlyName = activityUser.Title;
			((AzureAdUserActivityIdentity)val).UserType = (UserType)(flag ? 1 : 0);
			val.IsAnonymous = activityUser.IsShareByLinkGuestUser;
			((AzureAdActivityIdentityBase)val).ObjectId = string.Empty;
			((AzureAdActivityIdentityBase)val).TenantId = string.Empty;
			((AzureAdActivityIdentityBase)val).TenantUrl = string.Empty;
			((AzureAdUserActivityIdentity)val).UserPrincipalName = userPrincipalName;
			return (ActivityIdentity)(object)val;
		}
		if (activityUser.Email != null)
		{
			EmailIdentity val2 = new EmailIdentity();
			val2.Email = activityUser.Email;
			return (ActivityIdentity)(object)val2;
		}
		ULS.SendTraceTag(23873347u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Do not have sufficient user information to create a ActivityIdentity");
		return null;
	}

	internal static List<ActivityIdentity> ListIdentitiesFromActivityUsers(IEnumerable<ISPActivityUser> users)
	{
		List<ActivityIdentity> list = new List<ActivityIdentity>();
		if (users != null)
		{
			foreach (ISPActivityUser user in users)
			{
				ActivityIdentity val = ODIdentityFromActivityUser(user);
				if (val != null)
				{
					list.Add(val);
				}
			}
		}
		return list;
	}

	internal static bool SameIdentity(AzureAdActivityIdentityBase actor, AzureAdActivityIdentityBase participantIdentity)
	{
		if (!string.IsNullOrEmpty(((ActivityIdentity)actor).Id) && string.Compare(((ActivityIdentity)actor).Id, ((ActivityIdentity)participantIdentity).Id, StringComparison.InvariantCultureIgnoreCase) == 0)
		{
			return true;
		}
		if (!string.IsNullOrEmpty(actor.Email) && string.Compare(actor.Email, participantIdentity.Email, StringComparison.InvariantCultureIgnoreCase) == 0)
		{
			return true;
		}
		return false;
	}

	internal static OfficeItemType GetOfficeType(string url)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return NotificationServiceUtils.GetDocumentOfficeTypeFromUrl(url);
	}

	internal static StorageItemType GetStorageItemType(ActivityResource resource)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		StorageItemType result = (StorageItemType)(resource.IsFolder ? 2 : 3);
		if (resource is ActivityResourceListItem { Item: not null } activityResourceListItem)
		{
			result = DeterminStorageItemType(activityResourceListItem.Item);
		}
		return result;
	}

	internal static StorageItemType DeterminStorageItemType(SPListItem item)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		StorageItemType result = (StorageItemType)3;
		if (item.FileSystemObjectType == SPFileSystemObjectType.Folder)
		{
			result = (StorageItemType)2;
		}
		else if (item.ParentList.BaseTemplate == SPListTemplateType.WebPageLibrary)
		{
			result = (StorageItemType)7;
			if (item.ParentList.Fields.GetFieldById(SPSitePageResourcesFeatureReceiver.PromotedStateFieldId, bThrowException: false) != null)
			{
				int? num = item.GetValue(SPSitePageResourcesFeatureReceiver.PromotedStateFieldId, bThrowException: false) as int?;
				if (num.HasValue && num.Value == 2)
				{
					result = (StorageItemType)10;
				}
			}
		}
		return result;
	}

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
		if (hashSet.Any())
		{
			using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.EnumeratePermissions))
			{
				bool flag = false;
				SPUserCollection collectionCore = item.Web.SiteUsers.GetCollectionCore(hashSet.ToArray(), SPUserCollectionFlags.UCF_FetchExtToken | SPUserCollectionFlags.UCF_FetchSTSToken | SPUserCollectionFlags.UCF_IgnoreNonNormalizedUser);
				foreach (SPUser item2 in collectionCore)
				{
					SharePointIdentity val = ConvertSpUserToODIdentity(item2);
					if (!flag && item2.LoginName.Equals(text, StringComparison.OrdinalIgnoreCase))
					{
						flag = true;
						itemAuthorIdentity = (ActivityIdentity)(object)val;
					}
					if (SameIdentity(actor, (AzureAdActivityIdentityBase)(object)val))
					{
						ULS.SendTraceTag(24470720u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "GetRecipientsForCommentsOnItem: Recipient is the same as the actor. Skipping it. UserId = {0}. User email = {1}.", ((ActivityIdentity)val).Id, ((AzureAdActivityIdentityBase)val).Email);
					}
					else if (item2.ID == 1073741823 && !SPKillSwitch.IsActivated(CommentOnItemFilterSystemAccountKSId, "04/11/2018", "Do not include system account in recipients list"))
					{
						ULS.SendTraceTag(36844553u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "GetRecipientsForCommentsOnItem: User is system account. Skipping it. User = {0}.", item2.LoginName);
					}
					else if (SPSharingPermissionsHelper.DoesUserHavePermissions(item2, item, SPBasePermissions.ViewListItems | SPBasePermissions.Open))
					{
						list.Add((ActivityIdentity)(object)val);
					}
					else
					{
						ULS.SendTraceTag(24470721u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "GetRecipientsForCommentsOnItem: User doesn't have enough permissions to open the commented item, skipping. User = {0}.", item2.LoginName);
					}
				}
			}
		}
		return list;
	}
}
