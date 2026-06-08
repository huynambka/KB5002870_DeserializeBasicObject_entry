using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Web;
using Microsoft.FileServices.Exceptions;
using Microsoft.Office.Server.Directory;
using Microsoft.SharePoint;
using Microsoft.SharePoint.ApplicationPages.ClientPickerQuery;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Sharing;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.FileServices;

internal class PermissionHelper
{
	private static readonly Guid RecipientKeyRefactorKillSwitch = Guid.Parse("bf1befaf-7f55-4a2e-80c0-bb19b15cca96");

	private static readonly Guid ExcludeDLFromSharingKillSwitch = Guid.Parse("74322C99-C7BD-4BEE-AA10-BFBB1F303818");

	private static readonly Guid DirectScopeKillSwitch = Guid.Parse("D8A53122-F8C5-469B-B01D-7CE528326193");

	private static readonly Guid ReviewTypeKillSwitch = Guid.Parse("6FE7DD10-EC51-48D3-8A90-76C567A4104F");

	private static readonly Guid GetScopeRefactorKillswitch = Guid.Parse("FBD97167-B1B0-4EDE-A2B2-D67A31F9FDC5");

	private static readonly Guid ProcessLinkInfoKillswitch = Guid.Parse("061660E9-EE67-415F-836A-D55560D92314");

	private static readonly Guid UseClientPickerQueryKillswitch = Guid.Parse("0699CF1F-1AD2-4FFF-B9E6-4D2759E8A699");

	public Role SimplifiedRole { get; set; }

	public string MaxRole { get; set; }

	public SharingLinkType LinkType { get; set; }

	internal static string CreatePeoplePickerInput(SPWeb web, Recipients[] recipients)
	{
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Expected O, but got Unknown
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Expected O, but got Unknown
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		//IL_0256: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Invalid comparison between Unknown and I4
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Invalid comparison between Unknown and I4
		//IL_0262: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Invalid comparison between Unknown and I4
		//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
		bool flag = FeatureHelper.Instance.IsKilled(RecipientKeyRefactorKillSwitch, "20171024", "RecipientKeyRefactorKillSwitch");
		bool flag2 = !FeatureHelper.Instance.IsKilled(UseClientPickerQueryKillswitch, "04/23/2018", "UseClientPickerQueryKillswitch");
		List<PeoplePickerEntity> list = new List<PeoplePickerEntity>();
		List<PickerEntity> list2 = new List<PickerEntity>();
		foreach (Recipients recipients2 in recipients)
		{
			int num = 0;
			bool flag3 = false;
			bool flag4 = false;
			string text = null;
			if (recipients2.Alias != null)
			{
				num++;
				if (text == null)
				{
					text = recipients2.Alias;
				}
			}
			if (recipients2.Email != null)
			{
				num++;
				if (text == null)
				{
					flag3 = true;
					text = recipients2.Email;
				}
			}
			if (recipients2.ObjectId != null)
			{
				num++;
				if (text == null)
				{
					flag4 = true;
					text = recipients2.ObjectId;
				}
			}
			if (num == 0 || (!flag && num > 1))
			{
				throw new BadArgumentFileServiceException(null, exposeMessageToClient: true, isExpected: true, null, flag ? "Either email or alias needs to be specified" : "One (and only one) of email, alias, or objectid must be specified");
			}
			if (flag2)
			{
				ClientPeoplePickerQueryParameters val = new ClientPeoplePickerQueryParameters();
				val.AllowEmailAddresses = true;
				val.PrincipalSource = (SPPrincipalSource)15;
				val.PrincipalType = (SPPrincipalType)13;
				val.QueryString = text;
				val.MaximumEntitySuggestions = 1;
				PeoplePickerQuerySettings val2 = new PeoplePickerQuerySettings();
				val2.IsSharing = true;
				val.QuerySettings = val2;
				val.Web = web;
				ClientPeoplePickerQueryParameters val3 = val;
				PickerEntity val4 = ClientPeoplePicker.ClientPeoplePickerResolveUser_Client(val3);
				if (val4.DisplayText.Contains("/sharepoint/2009/08/claims/farmid"))
				{
					throw new ItemNotFoundFileServiceException(null, exposeMessageToClient: true, isExpected: true, null, "One of the provided recipients could not be found");
				}
				list2.Add(val4);
				continue;
			}
			SPPrincipalInfo val5 = SPUtility.ResolvePrincipal(web, text, (SPPrincipalType)((!FeatureHelper.Instance.IsKilled(ExcludeDLFromSharingKillSwitch, "03/21/2018", "ExcludeDLFromSharingKillSwitch")) ? 13 : 15), (SPPrincipalSource)15, (SPUserCollection)null, !flag && flag3);
			PeoplePickerEntity peoplePickerEntity = null;
			if (val5 != null)
			{
				if (flag || !flag4 || !val5.DisplayName.Contains("/sharepoint/2009/08/claims/farmid"))
				{
					IdentitySet identitySet = new IdentitySet();
					identitySet.User = new Identity
					{
						Name = val5.DisplayName,
						Id = FileServiceHelper.GetDirectoryId(val5)
					};
					PeoplePickerEntity peoplePickerEntity2 = new PeoplePickerEntity();
					peoplePickerEntity2.AutoFillDisplayText = val5.DisplayName;
					peoplePickerEntity2.AutoFillKey = val5.LoginName;
					peoplePickerEntity2.DisplayText = val5.DisplayName;
					peoplePickerEntity2.IsResolved = true;
					peoplePickerEntity2.Key = val5.LoginName;
					peoplePickerEntity = peoplePickerEntity2;
					SPPrincipalType principalType = val5.PrincipalType;
					if ((int)principalType != 1)
					{
						if ((int)principalType != 4)
						{
							if ((int)principalType == 8)
							{
								peoplePickerEntity.EntityData = new EntityData
								{
									AccountName = val5.LoginName,
									PrincipalType = ((object)val5.PrincipalType).ToString(),
									SPGroupID = val5.PrincipalId.ToString()
								};
							}
						}
						else
						{
							peoplePickerEntity.EntityType = "SecGroup";
							peoplePickerEntity.EntityData = new EntityData
							{
								Email = val5.Email
							};
						}
					}
					else
					{
						peoplePickerEntity.EntityData = new EntityData
						{
							Email = val5.Email
						};
					}
				}
			}
			else if (flag || flag3)
			{
				IdentitySet identitySet2 = new IdentitySet();
				identitySet2.User = new Identity
				{
					Name = text
				};
				PeoplePickerEntity peoplePickerEntity3 = new PeoplePickerEntity();
				peoplePickerEntity3.AutoFillDisplayText = text;
				peoplePickerEntity3.AutoFillKey = text;
				peoplePickerEntity3.DisplayText = text;
				peoplePickerEntity3.EntityData = new EntityData
				{
					AccountName = text,
					Email = text,
					PrincipalType = "UNVALIDATED_EMAIL_ADDRESS",
					SPUserID = text
				};
				peoplePickerEntity3.IsResolved = false;
				peoplePickerEntity3.Key = text;
				peoplePickerEntity = peoplePickerEntity3;
			}
			if (peoplePickerEntity == null)
			{
				throw new ItemNotFoundFileServiceException(null, exposeMessageToClient: true, isExpected: true, null, "One of the provided recipients could not be found");
			}
			list.Add(peoplePickerEntity);
		}
		if (!flag2)
		{
			return JSONHelper.ConvertObjectToJSon(list);
		}
		return ClientPeoplePicker.SerializePickerEntityListJSON(list2, (ClientPeoplePickerQueryParameters)null);
	}

	internal static string[] GetCustomRoles(string customRoleNames)
	{
		string[] array = customRoleNames.Split(',');
		List<string> list = new List<string>();
		if (array.Length > 0)
		{
			for (int i = 0; i < array.Length; i++)
			{
				list.Add(FileServiceConstants.SPPrefix + array[i].Trim());
			}
		}
		if (list.Contains(FileServiceConstants.SPPrefix + "Full Control", StringComparer.OrdinalIgnoreCase))
		{
			list.Add(RoleType.write.ToString());
		}
		return Enumerable.ToArray(list);
	}

	internal static PermissionHelper Parse(string[] roles)
	{
		PermissionHelper permissionHelper = new PermissionHelper();
		if (roles.Contains(FileServiceConstants.SPPrefix + "Full Control", StringComparer.OrdinalIgnoreCase))
		{
			permissionHelper.MaxRole = "role:1073741829";
			permissionHelper.SimplifiedRole = (Role)3;
			permissionHelper.LinkType = SharingLinkType.edit;
		}
		else if (roles.Contains(FileServiceConstants.SPPrefix + "Design", StringComparer.OrdinalIgnoreCase))
		{
			permissionHelper.MaxRole = "role:1073741828";
			permissionHelper.SimplifiedRole = (Role)2;
			permissionHelper.LinkType = SharingLinkType.edit;
		}
		else if (roles.Contains(FileServiceConstants.SPPrefix + "Contribute", StringComparer.OrdinalIgnoreCase) || roles.Contains(RoleType.write.ToString(), StringComparer.OrdinalIgnoreCase))
		{
			permissionHelper.MaxRole = "role:1073741827";
			permissionHelper.SimplifiedRole = (Role)2;
			permissionHelper.LinkType = SharingLinkType.edit;
		}
		else if (roles.Contains(FileServiceConstants.SPPrefix + "Edit", StringComparer.OrdinalIgnoreCase))
		{
			permissionHelper.MaxRole = "role:1073741830";
			permissionHelper.SimplifiedRole = (Role)2;
			permissionHelper.LinkType = SharingLinkType.edit;
		}
		else
		{
			if (!roles.Contains(FileServiceConstants.SPPrefix + "View", StringComparer.OrdinalIgnoreCase) && !roles.Contains(RoleType.read.ToString(), StringComparer.OrdinalIgnoreCase))
			{
				throw new BadArgumentFileServiceException(null, exposeMessageToClient: true, isExpected: true, null, "Invalid value for role");
			}
			permissionHelper.MaxRole = "role:1073741826";
			permissionHelper.SimplifiedRole = (Role)1;
			permissionHelper.LinkType = SharingLinkType.view;
		}
		return permissionHelper;
	}

	internal static bool TryDetermineSharingLinkKind(string linkId, out SharingLinkKind linkKind)
	{
		bool result = false;
		linkKind = (SharingLinkKind)0;
		switch (linkId)
		{
		case "QTIwQjJBQ0YtMDI2Qi00QjM2LUE0QTMtRTYxMDJDM0JDNzYx":
			linkKind = (SharingLinkKind)4;
			result = true;
			break;
		case "OEJBNjA4Q0MtN0Q2MC00RjEzLUEyNzItOEIzQUI5M0ZCOEQ3":
			linkKind = (SharingLinkKind)5;
			result = true;
			break;
		case "N0JCQTQ2MzItRTAxQi00RDlBLUFEMkEtNEZCMTZDRkFDODM3":
			linkKind = (SharingLinkKind)2;
			result = true;
			break;
		case "QTBFQTRGRDItNURFMS00MjkyLUE1QTgtMjhBQUU3RTAzN0Iy":
			linkKind = (SharingLinkKind)3;
			result = true;
			break;
		}
		return result;
	}

	internal static SPListItem GetListItem(SPWeb web, FileSystemItem fileSystemItem)
	{
		if (fileSystemItem == null || web == null || fileSystemItem.IsRoot || fileSystemItem.Item == null)
		{
			return null;
		}
		SPList val = web.Lists[fileSystemItem.Item.ParentList.ID];
		return val.GetItemById(((SPItem)fileSystemItem.Item).ID);
	}

	internal static Permission ProcessPrincipalInfo(PrincipalInfo principalInfo, FileSystemItem fileSystemItem, bool isInherited)
	{
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Invalid comparison between Unknown and I4
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Expected O, but got Unknown
		Principal principal = principalInfo.Principal;
		IdentitySet identitySet = new IdentitySet();
		identitySet.User = new Identity
		{
			Name = principal.Name,
			Id = FileServiceHelper.GetDirectoryId(principal),
			Email = principal.Email
		};
		IdentitySet identitySet2 = identitySet;
		if (identitySet2.User.Id == null && (int)principal.PrincipalType == 4 && !string.IsNullOrEmpty(principal.Email) && ProfileProxyProvider.IsSpoDeployment)
		{
			try
			{
				ULS.SendTraceTag(36574161u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "GetDirectoryId returned null User.Id");
				string text = principal.Email.Split(new char[1] { '@' }, 2)[0];
				if (!string.IsNullOrEmpty(text))
				{
					DirectorySession val = new DirectorySession();
					Guid groupId = val.GetGroupId(DirectoryObject.BuiltInSchema.Properties.Alias, (object)text);
					if (groupId != Guid.Empty)
					{
						identitySet2.User.Id = groupId.ToString();
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(36574162u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Failed to resolve id for group. displayName: '{0}', email: '{1}', exception: {2}", new object[3] { principal.Name, principal.Email, ex });
			}
		}
		List<string> roles = GetRoles(principalInfo.Role);
		if (roles.Count == 0)
		{
			ULS.SendTraceTag(36574163u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Couldn't retrieve permissions for principal {0}.", new object[1] { principal.Name });
		}
		return new Permission(identitySet2, SPHttpUtility.Base64UrlEncode(principal.LoginName), roles.ToArray(), fileSystemItem, isInherited);
	}

	internal static Permission ProcessLinkData(string linkUrl, SharingLinkData linkData, FileSystemItem fileSystemItem, bool isInherited)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		if (linkData == null)
		{
			return null;
		}
		bool isWritable = linkData.IsWritable;
		ScopeType scope = GetScope(linkData);
		SharingLinkType linkType = GetLinkType(isWritable, linkData.IsReviewLink);
		return new Permission(isWritable ? RoleType.write : RoleType.read, new SharingLinkFacet(linkType, scope, linkUrl, linkData.LinkKind, () => fileSystemItem.Drive.SiteWrapper.SiteSubscriptionName), linkData.ShareId.ToString(), fileSystemItem, null, linkData.ExpirationDateTime, isInherited);
	}

	internal static Permission ProcessLinkInfo(SharingLinkInfo linkDetails, List<Principal> linkMembers, FileSystemItem fileSystemItem, bool isInherited)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Invalid comparison between Unknown and I4
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Invalid comparison between Unknown and I4
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Invalid comparison between Unknown and I4
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Invalid comparison between Unknown and I4
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		if (linkDetails == null || !linkDetails.IsActive || (FeatureHelper.Instance.IsKilled(FileServiceConstants.HonorFlexibleLinksKillSwitch, "03/12/2018", "HonorFlexibleLinksKillSwitch") && (int)linkDetails.LinkKind != 5 && (int)linkDetails.LinkKind != 4 && (int)linkDetails.LinkKind != 3 && (int)linkDetails.LinkKind != 2))
		{
			return null;
		}
		List<IdentitySet> list = null;
		if (linkMembers != null && linkMembers.Count > 0)
		{
			list = new List<IdentitySet>();
			foreach (Principal linkMember in linkMembers)
			{
				IdentitySet identitySet = new IdentitySet();
				identitySet.User = new Identity
				{
					Name = linkMember.Name,
					Id = FileServiceHelper.GetDirectoryId(linkMember),
					Email = linkMember.Email
				};
				IdentitySet item = identitySet;
				list.Add(item);
			}
		}
		if (linkDetails.Invitations != null && linkDetails.Invitations.Count > 0)
		{
			if (list == null)
			{
				list = new List<IdentitySet>();
			}
			foreach (LinkInvitation invitation in linkDetails.Invitations)
			{
				Principal invitee = invitation.Invitee;
				if (invitee != null && invitee.Id == -1)
				{
					IdentitySet identitySet2 = new IdentitySet();
					identitySet2.User = new Identity
					{
						Name = invitee.Name,
						Id = FileServiceHelper.GetDirectoryId(invitee),
						Email = invitee.Email
					};
					IdentitySet item2 = identitySet2;
					list.Add(item2);
				}
			}
		}
		if (!FeatureHelper.Instance.IsKilled(ProcessLinkInfoKillswitch, "4/2/2018", "ProcessLinkInfoKillswitch"))
		{
			bool isEditLink = linkDetails.IsEditLink;
			ScopeType scope = GetScope(linkDetails);
			SharingLinkType linkType = GetLinkType(linkDetails.IsEditLink, linkDetails.IsReviewLink);
			return new Permission(isEditLink ? RoleType.write : RoleType.read, new SharingLinkFacet(linkType, scope, linkDetails.Url, linkDetails.LinkKind, () => fileSystemItem.Drive.SiteWrapper.SiteSubscriptionName), linkDetails.ShareId.ToString(), fileSystemItem, list, linkDetails.ExpirationDateTime, isInherited);
		}
		bool isEditLink2 = linkDetails.IsEditLink;
		return new Permission(isEditLink2 ? RoleType.write : RoleType.read, new SharingLinkFacet(isEditLink2 ? SharingLinkType.edit : SharingLinkType.view, GetScope(linkDetails), linkDetails.Url, linkDetails.LinkKind, () => fileSystemItem.Drive.SiteWrapper.SiteSubscriptionName), linkDetails.ShareId.ToString(), fileSystemItem, list, linkDetails.ExpirationDateTime, isInherited);
	}

	internal static ScopeType GetScope(SharingLinkInfo linkDetails)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Invalid comparison between Unknown and I4
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Invalid comparison between Unknown and I4
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Invalid comparison between Unknown and I4
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Invalid comparison between Unknown and I4
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Invalid comparison between Unknown and I4
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Invalid comparison between Unknown and I4
		if (linkDetails != null)
		{
			if (!FeatureHelper.Instance.IsKilled(GetScopeRefactorKillswitch, "4/2/2018", "GetScopeRefactorKillswitch"))
			{
				return GetScope(linkDetails.LinkKind, linkDetails.AllowsAnonymousAccess, linkDetails.RestrictedShareMembership);
			}
			if (linkDetails.AllowsAnonymousAccess || (int)linkDetails.LinkKind == 5 || (int)linkDetails.LinkKind == 4)
			{
				return ScopeType.anonymous;
			}
			if ((int)linkDetails.LinkKind == 6 && linkDetails.RestrictedShareMembership)
			{
				return ScopeType.users;
			}
			if ((int)linkDetails.LinkKind == 3 || (int)linkDetails.LinkKind == 2)
			{
				return ScopeType.organization;
			}
			if (!FeatureHelper.Instance.IsKilled(DirectScopeKillSwitch, "3/30/2018", "DirectScopeKillSwitch") && (int)linkDetails.LinkKind == 1)
			{
				return ScopeType.existingAccess;
			}
		}
		return ScopeType.unknown;
	}

	internal static ScopeType GetScope(SharingLinkData linkDetails)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		if (linkDetails != null)
		{
			return GetScope(linkDetails.LinkKind, linkDetails.IsAnonymous, linkDetails.RestrictedShareMembership);
		}
		return ScopeType.unknown;
	}

	internal static ScopeType GetScope(SharingLinkKind linkKind, bool isAnonymous, bool restrictedShareMembership)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Invalid comparison between Unknown and I4
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Invalid comparison between Unknown and I4
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Invalid comparison between Unknown and I4
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Invalid comparison between Unknown and I4
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Invalid comparison between Unknown and I4
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Invalid comparison between Unknown and I4
		if (isAnonymous || (int)linkKind == 5 || (int)linkKind == 4)
		{
			return ScopeType.anonymous;
		}
		if ((int)linkKind == 6 && restrictedShareMembership)
		{
			return ScopeType.users;
		}
		if ((int)linkKind == 3 || (int)linkKind == 2)
		{
			return ScopeType.organization;
		}
		if (!FeatureHelper.Instance.IsKilled(DirectScopeKillSwitch, "3/30/2018", "DirectScopeKillSwitch") && (int)linkKind == 1)
		{
			return ScopeType.existingAccess;
		}
		return ScopeType.unknown;
	}

	internal static SharingLinkType GetLinkType(bool isEdit, bool isReview)
	{
		if (!FeatureHelper.Instance.IsKilled(ReviewTypeKillSwitch, "4/2/2018", "ReviewTypeKillSwitch") && isReview)
		{
			return SharingLinkType.review;
		}
		if (isEdit)
		{
			return SharingLinkType.edit;
		}
		return SharingLinkType.view;
	}

	internal static SharingLinkSpecification GetDefaultSharingLinkSpecification(SharingInformation info)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Invalid comparison between Unknown and I4
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Invalid comparison between Unknown and I4
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Invalid comparison between Unknown and I4
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Invalid comparison between Unknown and I4
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Invalid comparison between Unknown and I4
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Expected I4, but got Unknown
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		SharingLinkKind val = info.DefaultLinkKind;
		if (FeatureHelper.Instance.IsEnabled(ExpFeatureId.PeopleSharingLinks2) && FeatureHelper.Instance.IsEnabled(ExpFeatureId.SharingSupportsEmailAuthGuest) && (int)info.DefaultLinkKind == 1)
		{
			val = (SharingLinkKind)6;
		}
		SharingLinkKind val2 = val;
		if ((int)val2 == 5 && !info.SharingAbilities.AnonymousLinkAbilities.CanManageEditLink.Enabled)
		{
			val2 = (SharingLinkKind)4;
		}
		if ((int)val2 == 4 && !info.SharingAbilities.AnonymousLinkAbilities.CanManageReadLink.Enabled)
		{
			val2 = (SharingLinkKind)3;
		}
		if ((int)val2 == 3 && !info.SharingAbilities.OrganizationLinkAbilities.CanManageEditLink.Enabled)
		{
			val2 = (SharingLinkKind)2;
		}
		if ((int)val2 == 2 && !info.SharingAbilities.OrganizationLinkAbilities.CanManageReadLink.Enabled)
		{
			val2 = (SharingLinkKind)1;
		}
		val = val2;
		ScopeType scopeType = ScopeType.users;
		SharingLinkKind val3 = val;
		switch (val3 - 1)
		{
		case 3:
		case 4:
			scopeType = ScopeType.anonymous;
			break;
		case 1:
		case 2:
			scopeType = ScopeType.organization;
			break;
		default:
			scopeType = (((info.CanRequestAccessForGrantAccess || info.CanAddInternalPrincipal || info.PermissionsInformation.Links.Any((LinkInfo x) => !x.IsInherited)) && !info.BlockPeoplePickerAndSharing) ? ((!FeatureHelper.Instance.IsEnabled(ExpFeatureId.SharingSupportsEmailAuthGuest) || !FeatureHelper.Instance.IsEnabled(ExpFeatureId.PeopleSharingLinks2)) ? ScopeType.users : ((!info.SharingAbilities.PeopleSharingLinkAbilities.CanManageEditLink.Enabled && !info.SharingAbilities.PeopleSharingLinkAbilities.CanManageReadLink.Enabled) ? ScopeType.existingAccess : ScopeType.users)) : ScopeType.existingAccess);
			break;
		}
		bool flag;
		int num;
		switch (scopeType)
		{
		case ScopeType.anonymous:
			flag = info.SharingAbilities.AnonymousLinkAbilities.CanManageEditLink.Enabled;
			num = info.SharingAbilities.AnonymousLinkAbilities.LinkExpiration.DefaultExpirationInDays;
			break;
		case ScopeType.organization:
			flag = info.SharingAbilities.OrganizationLinkAbilities.CanManageEditLink.Enabled;
			num = info.SharingAbilities.OrganizationLinkAbilities.LinkExpiration.DefaultExpirationInDays;
			break;
		case ScopeType.users:
			flag = info.SharingAbilities.PeopleSharingLinkAbilities.CanManageEditLink.Enabled;
			num = info.SharingAbilities.PeopleSharingLinkAbilities.LinkExpiration.DefaultExpirationInDays;
			break;
		default:
			flag = true;
			num = 0;
			break;
		}
		SharingLinkType linkType = (flag ? SharingLinkType.edit : SharingLinkType.view);
		DateTime? linkExpiry = null;
		if (num > 0)
		{
			linkExpiry = DateTime.UtcNow.AddDays(num);
		}
		SharingLinkSpecification sharingLinkSpecification = new SharingLinkSpecification();
		sharingLinkSpecification.LinkScope = scopeType;
		sharingLinkSpecification.LinkType = linkType;
		sharingLinkSpecification.LinkExpiry = linkExpiry;
		return sharingLinkSpecification;
	}

	internal static List<string> CalculateEffectiveRole(FileSystemItem fileSystemItem)
	{
		string text = null;
		List<string> result = null;
		if (fileSystemItem.Item == null)
		{
			return null;
		}
		if (((SPSecurableObject)fileSystemItem.Item).DoesUserHavePermissions((SPBasePermissions)4))
		{
			text = "write";
		}
		else if (((SPSecurableObject)fileSystemItem.Item).DoesUserHavePermissions((SPBasePermissions)1))
		{
			text = "read";
		}
		if (!string.IsNullOrEmpty(text))
		{
			List<string> list = new List<string>();
			list.Add(text);
			result = list;
		}
		return result;
	}

	internal static string GetLocalizedLinkDescription(ScopeType scope, SharingLinkType type, string companyName)
	{
		string text = null;
		string text2 = null;
		switch (scope)
		{
		case ScopeType.anonymous:
			text = "Anyone with the link can ";
			break;
		case ScopeType.organization:
			if (string.IsNullOrEmpty(companyName))
			{
				companyName = "your organization";
			}
			text = $"Only people in {companyName} with the link can ";
			break;
		case ScopeType.users:
			text = "Only the people you specify will have access to ";
			break;
		case ScopeType.existingAccess:
			return "Only people who already have access can use this link.";
		default:
			return "Unknown type of link.";
		}
		switch (type)
		{
		case SharingLinkType.edit:
			text2 = "view and edit.";
			break;
		case SharingLinkType.view:
			text2 = "view.";
			break;
		case SharingLinkType.review:
			text2 = "review.";
			break;
		default:
			return "Unknown type of link.";
		}
		return text + text2;
	}

	internal static string GetLinkIconUrl(ScopeType scope)
	{
		return scope switch
		{
			ScopeType.anonymous => "https://static2.sharepointonline.com/files/fabric/assets/icons/sharing/anyone.svg", 
			ScopeType.organization => "https://static2.sharepointonline.com/files/fabric/assets/icons/sharing/companyonly.svg", 
			ScopeType.existingAccess => "https://static2.sharepointonline.com/files/fabric/assets/icons/sharing/existingaccess.svg", 
			ScopeType.users => "https://static2.sharepointonline.com/files/fabric/assets/icons/sharing/specificpeople.svg", 
			_ => "https://static2.sharepointonline.com/files/fabric/assets/icons/sharing/existingaccess.svg", 
		};
	}

	internal static string RemoveQueryStringByKey(string url, string key)
	{
		Uri uri = new Uri(url);
		NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(uri.Query);
		nameValueCollection.Remove(key);
		string leftPart = uri.GetLeftPart(UriPartial.Path);
		if (nameValueCollection.Count <= 0)
		{
			return leftPart;
		}
		return $"{leftPart}?{nameValueCollection}";
	}

	private static List<string> GetRoles(Role role)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Invalid comparison between Unknown and I4
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Invalid comparison between Unknown and I4
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Invalid comparison between Unknown and I4
		List<string> list = new List<string>();
		if ((int)role == 1 || (int)role == 4)
		{
			list.Add(RoleType.read.ToString());
		}
		if ((int)role == 2 || (int)role == 5)
		{
			list.Add(RoleType.write.ToString());
		}
		if ((int)role == 3)
		{
			list.Add(RoleType.owner.ToString());
		}
		return list;
	}
}
