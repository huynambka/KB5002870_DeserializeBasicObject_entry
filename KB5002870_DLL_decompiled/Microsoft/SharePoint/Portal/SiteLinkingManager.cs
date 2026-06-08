using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Directory;
using Microsoft.Office.Server.Utilities;
using Microsoft.Office.Server.Utilities.Security;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Groups;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal;

[ClientCallableType(ServerTypeId = "{65F5DC48-9A2E-4A44-AD21-B24768CBAA8B}")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SiteLinkingManager
{
	[ClientCallable]
	public SiteLinkingManager()
	{
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.RESTful, OperationType = OperationType.Read)]
	public LinkedSitesListContract GetSiteLinks()
	{
		//IL_0108: Expected O, but got Unknown
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("GetSiteLinks", TaggingUtilities.ReserveTag(9050051u), TaggingUtilities.ReserveTag(9050052u), TaggingUtilities.ReserveTag(9050053u), (SPLogType)0);
		try
		{
			if (SPContext.Current == null || SPContext.Current.Web == null)
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9050054u), "Either current SPContext or current web is null.");
				return null;
			}
			if (!VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.GroupsAndSitesLinking))
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(9050055u), "Group and Site linking flight is off.");
				throw new NotImplementedException();
			}
			SPWeb web = SPContext.Current.Web;
			SPList listAndEnsureColumns = GetListAndEnsureColumns(web);
			if (listAndEnsureColumns == null)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(9050056u), "List doesn't exist, returning empty list");
				return new LinkedSitesListContract();
			}
			SPListItemCollection items = listAndEnsureColumns.GetItems(new string[0]);
			if (items == null)
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9050057u), "Items in the list equal to null.");
				return null;
			}
			LinkedSitesListContract result = ConvertToLinkedSitesContract(items);
			sPReliabilityMonitor.Success();
			return result;
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			if (ex2.ErrorCode == -2130575342)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(17671766u), "List is being created by someone else.");
			}
			else if (ex2.ErrorCode == -2130575305)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(17671767u), "List fields are being created by someone else.");
			}
			else
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(17671768u), ((object)ex2).ToString());
			}
			throw;
		}
		catch (Exception ex3)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9050058u), ex3.ToString());
			throw;
		}
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	public bool LinkGroup(Guid groupId)
	{
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Expected O, but got Unknown
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("LinkGroup", TaggingUtilities.ReserveTag(9050059u), TaggingUtilities.ReserveTag(9050060u), TaggingUtilities.ReserveTag(9050061u), (SPLogType)0);
		SPWeb val = null;
		SPSite val2 = null;
		SPWeb val3 = null;
		Group val4 = null;
		try
		{
			if (SPContext.Current == null || SPContext.Current.Web == null)
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9050062u), "Either current SPContext or current web is null.");
				return false;
			}
			if (!VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.GroupsAndSitesLinking))
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(9050063u), "Group and Site linking flight is off.");
				throw new NotImplementedException();
			}
			val3 = SPContext.Current.Web;
			if (!((SPSecurableObject)val3).DoesUserHavePermissions((SPBasePermissions)1073741824))
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(9050065u), "Current user doesn't have manage web permissions.");
				return false;
			}
			val4 = GroupsUtility.TryGetGroup(groupId, createIfNecessary: false);
			if (val4 == null)
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9050066u), "Can't get group from Federated Directory.");
				return false;
			}
			try
			{
				val2 = new SPSite(val4.SiteUrl);
			}
			catch (FileNotFoundException ex)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(9050067u), ex.ToString());
				throw;
			}
			val = val2.RootWeb;
			if (val == null)
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9050068u), "Can't get group's SPWeb.");
				return false;
			}
			if (!GroupsUtility.IsCurrentUserGroupOwner(val3, groupId))
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(9050069u), "Current user is not an owner of the group.");
				return false;
			}
			if (!LinkGroupAndSite(val, val3, val4))
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9050070u), "Linking group and site didn't work.");
				return false;
			}
			EnsureConnectedGroupsNavFeatureEnabled(val3);
			sPReliabilityMonitor.Success();
			return true;
		}
		catch (Exception ex2)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9050071u), ex2.ToString());
			if (val != null && val3 != null)
			{
				UnlinkGroupAndSite(val, val3, val4);
			}
			throw;
		}
		finally
		{
			if (val != null)
			{
				val.Dispose();
			}
			if (val2 != null)
			{
				val2.Dispose();
			}
		}
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	public bool UnlinkGroup(Guid groupId)
	{
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Expected O, but got Unknown
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("UnlinkGroup", TaggingUtilities.ReserveTag(9050072u), TaggingUtilities.ReserveTag(9050073u), TaggingUtilities.ReserveTag(9050074u), (SPLogType)0);
		SPWeb val = null;
		SPSite val2 = null;
		SPWeb val3 = null;
		Group val4 = null;
		try
		{
			if (SPContext.Current == null || SPContext.Current.Web == null)
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9050075u), "Either current SPContext or current web is null.");
				return false;
			}
			if (!VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.GroupsAndSitesLinking))
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(9050076u), "Group and Site linking flight is off.");
				throw new NotImplementedException();
			}
			val3 = SPContext.Current.Web;
			if (!((SPSecurableObject)val3).DoesUserHavePermissions((SPBasePermissions)1073741824))
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(9050077u), "Current user doesn't have manage web permissions.");
				return false;
			}
			val4 = GroupsUtility.TryGetGroup(groupId, createIfNecessary: false);
			if (val4 == null)
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9050078u), "Can't get group from Federated Directory.");
				return false;
			}
			try
			{
				val2 = new SPSite(val4.SiteUrl);
			}
			catch (FileNotFoundException ex)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(9050079u), ex.ToString());
				throw;
			}
			val = val2.RootWeb;
			if (val == null)
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9050080u), "Can't get group's SPWeb.");
				return false;
			}
			if (!GroupsUtility.IsCurrentUserGroupOwner(val3, groupId))
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(9050081u), "Current user is not an owner of the group.");
				return false;
			}
			if (!UnlinkGroupAndSite(val, val3, val4))
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9050082u), "Unlinking group and site didn't work.");
				return false;
			}
			sPReliabilityMonitor.Success();
			return true;
		}
		catch (Exception ex2)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9050083u), ex2.ToString());
			throw;
		}
		finally
		{
			if (val != null)
			{
				val.Dispose();
			}
			if (val2 != null)
			{
				val2.Dispose();
			}
		}
	}

	public static string GetSiteUrl(Guid siteId, Guid webId)
	{
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected O, but got Unknown
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("GetSiteUrl", TaggingUtilities.ReserveTag(16778633u), TaggingUtilities.ReserveTag(16778634u), TaggingUtilities.ReserveTag(16778635u), (SPLogType)0);
		SPWeb val = null;
		SPSite val2 = null;
		try
		{
			if (SPContext.Current == null || SPContext.Current.Web == null)
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(16778636u), "Either current SPContext or current web is null.");
				return null;
			}
			if (!VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.GroupsAndSitesLinking))
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(16778637u), "Group and Site linking flight is off.");
				throw new NotImplementedException();
			}
			try
			{
				val2 = new SPSite(siteId);
			}
			catch (FileNotFoundException ex)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(16778638u), ex.ToString());
				throw;
			}
			try
			{
				val = val2.OpenWeb(webId);
			}
			catch (FileNotFoundException ex2)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(16778639u), ex2.ToString());
				throw;
			}
			sPReliabilityMonitor.Success();
			return val.Url;
		}
		catch (Exception ex3)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(16778640u), ex3.ToString());
			throw;
		}
		finally
		{
			if (val != null)
			{
				val.Dispose();
			}
			if (val2 != null)
			{
				val2.Dispose();
			}
		}
	}

	private static bool LinkGroupAndSite(SPWeb groupWeb, SPWeb siteWeb, Group group)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected O, but got Unknown
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("LinkGroupAndSite", TaggingUtilities.ReserveTag(9050112u), TaggingUtilities.ReserveTag(9050113u), TaggingUtilities.ReserveTag(9050114u), (SPLogType)0);
		GrantAdditionalPermissionsInScope val = new GrantAdditionalPermissionsInScope((SPBasePermissions)long.MaxValue);
		try
		{
			SPList val2 = EnsureListOfLinkedSites(siteWeb);
			if (val2 == null)
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9050115u), "Linked groups list in a site couldn't be retrieved.");
				return false;
			}
			SPList val3 = EnsureListOfLinkedSites(groupWeb);
			if (val3 == null)
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9050116u), "Linked sites list in a group couldn't be retrieved.");
				return false;
			}
			try
			{
				if (SiteLinkExistsAndComplete(val2, groupWeb.Site.ID, groupWeb.ID) && SiteLinkExistsAndComplete(val3, siteWeb.Site.ID, siteWeb.ID))
				{
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(9050117u), "Links exists and correct.");
					return true;
				}
				SPListItem val4 = EnsureAddLinkToList(val2, groupWeb.Site.ID, groupWeb.ID, group.DisplayName, group.PictureUrl, ((DirectoryObject)group).Id);
				if (val4 == null)
				{
					UnlinkGroupAndSite(groupWeb, siteWeb, group);
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9050118u), "Adding group link to site failed. Undoing actions.");
					return false;
				}
				string text = siteWeb.SiteLogoUrl;
				if (text == null)
				{
					text = SPUrlUtility.CombineUrl(SPContext.Current.Web.Url, "/_layouts/images/siteIcon.png");
				}
				SPListItem item = EnsureAddLinkToList(val3, siteWeb.Site.ID, siteWeb.ID, siteWeb.Title, text, Guid.Empty);
				if (val4 == null)
				{
					UnlinkGroupAndSite(groupWeb, siteWeb, group);
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9050119u), "Adding site link to group failed. Undoing actions.");
					return false;
				}
				if (EnsureAddGroupToSiteMembers(siteWeb, group))
				{
					UpdateColumnInLinkedSiteItem(val4, "Completed", 1.ToString());
					UpdateColumnInLinkedSiteItem(item, "Completed", 1.ToString());
					sPReliabilityMonitor.Success();
					return true;
				}
				UnlinkGroupAndSite(groupWeb, siteWeb, group);
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9050120u), "Adding group claim to SharePointSite failed. Undoing actions.");
				return false;
			}
			catch (Exception ex)
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9050121u), ex.ToString());
				throw;
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private static bool UnlinkGroupAndSite(SPWeb groupWeb, SPWeb siteWeb, Group group)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected O, but got Unknown
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("UnlinkGroupAndSite", TaggingUtilities.ReserveTag(9050122u), TaggingUtilities.ReserveTag(9050123u), TaggingUtilities.ReserveTag(9050124u), (SPLogType)0);
		bool result = false;
		GrantAdditionalPermissionsInScope val = new GrantAdditionalPermissionsInScope((SPBasePermissions)long.MaxValue);
		try
		{
			SPList val2 = EnsureListOfLinkedSites(siteWeb);
			if (val2 == null)
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9050125u), "Linked groups list in a site couldn't be retrieved.");
				return result;
			}
			SPList val3 = EnsureListOfLinkedSites(groupWeb);
			if (val3 == null)
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9050126u), "Linked sites list in a group couldn't be retrieved.");
				return result;
			}
			bool flag = RemoveGroupFromSiteMembers(siteWeb, group);
			bool flag2 = RemoveLinkFromList(val3, siteWeb.Site.ID, siteWeb.ID);
			if (RemoveLinkFromList(val2, groupWeb.Site.ID, groupWeb.ID) && flag2 && flag)
			{
				sPReliabilityMonitor.Success();
				result = true;
			}
			else
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9050127u), "Either group link removal from site, site link from group, or membership update failed.");
			}
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9050128u), ex.ToString());
			throw;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		return result;
	}

	private static SPListItem EnsureAddLinkToList(SPList linkedSitesList, Guid siteId, Guid siteWebId, string displayName, string pictureUrl, Guid groupId)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("EnsureAddLinkToList", TaggingUtilities.ReserveTag(9050129u), TaggingUtilities.ReserveTag(9050130u), TaggingUtilities.ReserveTag(9050131u), (SPLogType)0);
		try
		{
			SPListItem defaultListItem = null;
			if (siteId == Guid.Empty || siteWebId == Guid.Empty)
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9050132u), "Either site id, web id or group id is empty.");
				return defaultListItem;
			}
			if (linkedSitesList == null)
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9050133u), "Linked Sites list is null.");
				return defaultListItem;
			}
			defaultListItem = FindSiteLink(linkedSitesList, siteId, siteWebId);
			if (defaultListItem != null)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(9050134u), "Site link already exists.");
				return defaultListItem;
			}
			if (pictureUrl == null)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(16778641u), "Picture url is missing.");
				pictureUrl = "/";
			}
			string url = GroupsUtility.GetAbsoluteLinkedSiteUrl(siteId, siteWebId);
			SecurityUtilities.RunWithAllowUnsafeUpdates(linkedSitesList.ParentWeb, delegate
			{
				defaultListItem = linkedSitesList.AddItem();
				((SPItem)defaultListItem)["SpSiteId"] = siteId;
				((SPItem)defaultListItem)["SpWebId"] = siteWebId;
				((SPItem)defaultListItem)["DisplayName"] = displayName;
				((SPItem)defaultListItem)["Url"] = url;
				((SPItem)defaultListItem)["PictureUrl"] = pictureUrl;
				((SPItem)defaultListItem)["GroupId"] = groupId;
				((SPItem)defaultListItem)["Completed"] = 0.ToString();
				((SPItem)defaultListItem).Update();
			});
			sPReliabilityMonitor.Success();
			return defaultListItem;
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9050135u), ex.ToString());
			throw;
		}
	}

	private static bool RemoveLinkFromList(SPList linkedSitesList, Guid siteId, Guid siteWebId)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("RemoveLinkFromList", TaggingUtilities.ReserveTag(9050136u), TaggingUtilities.ReserveTag(9050137u), TaggingUtilities.ReserveTag(9050138u), (SPLogType)0);
		try
		{
			if (siteId == Guid.Empty || siteWebId == Guid.Empty)
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9050139u), "Either site id or web id is empty.");
				return false;
			}
			if (linkedSitesList == null)
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9050140u), "Linked Sites list is null.");
				return false;
			}
			SPListItem itemToDelete = FindSiteLink(linkedSitesList, siteId, siteWebId);
			if (itemToDelete == null)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(9050141u), "Site link doesn't exist in linked sites");
				return true;
			}
			SecurityUtilities.RunWithAllowUnsafeUpdates(linkedSitesList.ParentWeb, delegate
			{
				((SPItem)itemToDelete).Delete();
			});
			sPReliabilityMonitor.Success();
			return true;
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9050142u), ex.ToString());
			throw;
		}
	}

	private static bool EnsureAddGroupToSiteMembers(SPWeb currentWeb, Group group)
	{
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Expected O, but got Unknown
		ElevatedSiteAndWebProcessor val = null;
		SPReliabilityMonitor monitor = new SPReliabilityMonitor("EnsureAddGroupToSiteMembers", TaggingUtilities.ReserveTag(9050143u), TaggingUtilities.ReserveTag(9050144u), TaggingUtilities.ReserveTag(9050145u), (SPLogType)0);
		try
		{
			if (currentWeb == null)
			{
				monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9050146u), "SPWeb is null.");
				return false;
			}
			if (group == null || group.Alias == null || ((DirectoryObject)group).Id == Guid.Empty)
			{
				monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9050147u), "Either group object, group alias or group id property is null.");
				return false;
			}
			string groupLinkLoginName = SPUnifiedGroup.GetGroupLinkLoginName((UserToGroupLinkType)0, ((DirectoryObject)group).Id);
			if (string.IsNullOrEmpty(groupLinkLoginName))
			{
				monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9050176u), "Group members claim is null.");
				return false;
			}
			if (currentWeb.AssociatedMemberGroup == null)
			{
				SPSite site = currentWeb.Site;
				SPWeb obj = currentWeb;
				if (val == null)
				{
					val = (ElevatedSiteAndWebProcessor)delegate(SPSite elevatedSite, SPWeb elevatedWeb, bool refreshSite)
					{
						try
						{
							elevatedWeb.CreateDefaultAssociatedGroups((string)null, (string)null, elevatedWeb.Title);
						}
						catch (Exception ex2)
						{
							monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(17671769u), ex2.ToString());
							throw;
						}
					};
				}
				CommonUtilities.RunWithElevatedSiteAndWebEx(site, obj, true, false, val);
				currentWeb = currentWeb.Site.OpenWeb(currentWeb.ID);
			}
			if (currentWeb.AssociatedMemberGroup.Users.GetByLoginNoThrow(groupLinkLoginName) != null)
			{
				monitor.ExpectedFailure(TaggingUtilities.ReserveTag(9050177u), "Unified group is already a member of SharePoint site.");
				return true;
			}
			currentWeb.AssociatedMemberGroup.AddUser(groupLinkLoginName, string.Empty, group.Alias, string.Empty);
			currentWeb.AssociatedMemberGroup.Update();
			monitor.Success();
			return true;
		}
		catch (Exception ex)
		{
			monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9050178u), ex.ToString());
			throw;
		}
		finally
		{
			if (monitor != null)
			{
				((IDisposable)monitor).Dispose();
			}
		}
	}

	private static bool RemoveGroupFromSiteMembers(SPWeb currentWeb, Group group)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("RemoveGroupFromSiteMembers", TaggingUtilities.ReserveTag(9050179u), TaggingUtilities.ReserveTag(9050180u), TaggingUtilities.ReserveTag(9050181u), (SPLogType)0);
		try
		{
			if (currentWeb == null)
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9050182u), "SPWeb is null.");
				return false;
			}
			if (group == null || ((DirectoryObject)group).Id == Guid.Empty)
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9050183u), "Either group object or group id is null.");
				return false;
			}
			string groupLinkLoginName = SPUnifiedGroup.GetGroupLinkLoginName((UserToGroupLinkType)0, ((DirectoryObject)group).Id);
			if (string.IsNullOrEmpty(groupLinkLoginName))
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9050184u), "Group members claim is null.");
				return false;
			}
			if (currentWeb.AssociatedMemberGroup == null)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(17671770u), "Members group doesn't exist on the site.");
				return true;
			}
			SPUser byLoginNoThrow = currentWeb.AssociatedMemberGroup.Users.GetByLoginNoThrow(groupLinkLoginName);
			if (byLoginNoThrow == null)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(9050185u), "Unified group is not a member of SharePoint site.");
				return true;
			}
			currentWeb.AssociatedMemberGroup.RemoveUser(byLoginNoThrow);
			currentWeb.AssociatedMemberGroup.Update();
			sPReliabilityMonitor.Success();
			return true;
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9050186u), ex.ToString());
			throw;
		}
	}

	private static void UpdateColumnInLinkedSiteItem(SPListItem item, string columnName, string value)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("UpdateColumnInLinkedSiteItem", TaggingUtilities.ReserveTag(9050195u), TaggingUtilities.ReserveTag(9050196u), TaggingUtilities.ReserveTag(9050197u), (SPLogType)0);
		try
		{
			if (item == null)
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9050198u), "Item is null.");
				return;
			}
			SecurityUtilities.RunWithAllowUnsafeUpdates(item.ParentList.ParentWeb, delegate
			{
				((SPItem)item)[columnName] = value;
				((SPItem)item).Update();
			});
			sPReliabilityMonitor.Success();
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9050199u), ex.ToString());
			throw;
		}
	}

	private static bool SiteLinkExistsAndComplete(SPList linkedSitesList, Guid siteId, Guid webId)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SiteLinkExistsAndComplete", TaggingUtilities.ReserveTag(9050200u), TaggingUtilities.ReserveTag(9050201u), TaggingUtilities.ReserveTag(9050202u), (SPLogType)0);
		try
		{
			SPListItem val = FindSiteLink(linkedSitesList, siteId, webId);
			if (val == null)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(9050203u), "Site link doesn't exist.");
				return false;
			}
			if (((SPItem)val)["Completed"] == null)
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9050204u), "Completed column doesn't exist.");
				return false;
			}
			EnsureStatusSyncedWithAAD(val);
			if (((SPItem)val)["Completed"].ToString() != 2.ToString())
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(9050205u), "Completed status is not ready yet.");
				return false;
			}
			sPReliabilityMonitor.Success();
			return true;
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9050206u), ex.ToString());
			throw;
		}
	}

	private static SPListItem FindSiteLink(SPList linkedSitesList, Guid siteId, Guid webId)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected O, but got Unknown
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("FindSiteLink", TaggingUtilities.ReserveTag(9050207u), TaggingUtilities.ReserveTag(9050208u), TaggingUtilities.ReserveTag(9050209u), (SPLogType)0);
		try
		{
			SPListItemCollection items = linkedSitesList.GetItems(new string[0]);
			foreach (SPListItem item in (SPBaseCollection)items)
			{
				SPListItem val = item;
				string empty = string.Empty;
				string empty2 = string.Empty;
				if (((SPItem)val)["SpSiteId"] != null)
				{
					empty = ((SPItem)val)["SpSiteId"].ToString();
					if (((SPItem)val)["SpWebId"] != null)
					{
						empty2 = ((SPItem)val)["SpWebId"].ToString();
						if (!string.IsNullOrEmpty(empty) && Guid.TryParse(empty, out var result) && result == siteId && !string.IsNullOrEmpty(empty2) && Guid.TryParse(empty2, out var result2) && result2 == webId)
						{
							sPReliabilityMonitor.Success();
							return val;
						}
						continue;
					}
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9050211u), "Column web id is missing value.");
					return null;
				}
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9050210u), "Column site id is missing value.");
				return null;
			}
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(9050240u), "Site doesn't exist in linked sites");
			return null;
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9050241u), ex.ToString());
			throw;
		}
	}

	private static SPList GetListAndEnsureColumns(SPWeb web)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("GetListAndEnsureColumns", TaggingUtilities.ReserveTag(17671771u), TaggingUtilities.ReserveTag(17671772u), TaggingUtilities.ReserveTag(17671773u), (SPLogType)0);
		try
		{
			if (web == null || web.Lists == null)
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(17671774u), "Either web or web.Lists is null.");
				return null;
			}
			SPList val = web.Lists.TryGetList("SiteLinking-54063E2E-AEA0-4865-BD0A-785FA4288ACF");
			if (val != null)
			{
				EnsureAllListColumns(web, val);
			}
			sPReliabilityMonitor.Success();
			return val;
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(17671775u), ex.ToString());
			throw;
		}
	}

	private static SPList EnsureListOfLinkedSites(SPWeb web)
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Expected O, but got Unknown
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("EnsureListOfLinkedSites", TaggingUtilities.ReserveTag(9050242u), TaggingUtilities.ReserveTag(9050243u), TaggingUtilities.ReserveTag(9050244u), (SPLogType)0);
		try
		{
			SPList list = GetListAndEnsureColumns(web);
			if (list == null)
			{
				GrantAdditionalPermissionsInScope val = new GrantAdditionalPermissionsInScope((SPBasePermissions)2048);
				try
				{
					SecurityUtilities.RunWithAllowUnsafeUpdates(web, delegate
					{
						Guid guid = web.Lists.Add("SiteLinking-54063E2E-AEA0-4865-BD0A-785FA4288ACF", string.Empty, (SPListTemplateType)100);
						list = web.Lists.GetList(guid, true);
						list.Hidden = true;
						list.Fields.Add("SpSiteId", (SPFieldType)14, true);
						list.Fields.Add("SpWebId", (SPFieldType)14, true);
						list.Fields.Add("DisplayName", (SPFieldType)2, true);
						list.Fields.Add("Url", (SPFieldType)2, true);
						list.Fields.Add("PictureUrl", (SPFieldType)2, true);
						list.Fields.Add("GroupId", (SPFieldType)14, true);
						list.Fields.Add("Completed", (SPFieldType)1, true);
						list.Update();
					});
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
			sPReliabilityMonitor.Success();
			return list;
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9050246u), ex.ToString());
			throw;
		}
	}

	private static void EnsureAllListColumns(SPWeb web, SPList list)
	{
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Expected O, but got Unknown
		SPReliabilityMonitor monitor = new SPReliabilityMonitor("EnsureAllListColumns", TaggingUtilities.ReserveTag(16778642u), TaggingUtilities.ReserveTag(16778643u), TaggingUtilities.ReserveTag(16778644u), (SPLogType)0);
		try
		{
			if (web == null || list == null)
			{
				monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(16778645u), "Either web or list is null.");
				return;
			}
			bool needsUpdate = false;
			GrantAdditionalPermissionsInScope val = new GrantAdditionalPermissionsInScope((SPBasePermissions)2048);
			try
			{
				SecurityUtilities.RunWithAllowUnsafeUpdates(web, delegate
				{
					//IL_0113: Unknown result type (might be due to invalid IL or missing references)
					//IL_0119: Invalid comparison between Unknown and I4
					//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
					//IL_01f0: Invalid comparison between Unknown and I4
					//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
					//IL_02c7: Invalid comparison between Unknown and I4
					//IL_03d9: Unknown result type (might be due to invalid IL or missing references)
					//IL_03df: Invalid comparison between Unknown and I4
					if (!list.Fields.ContainsField("SpSiteId"))
					{
						list.Fields.Add("SpSiteId", (SPFieldType)14, true);
						needsUpdate = true;
					}
					if (!list.Fields.ContainsField("SpWebId"))
					{
						list.Fields.Add("SpWebId", (SPFieldType)14, true);
						needsUpdate = true;
					}
					if (!list.Fields.ContainsField("DisplayName"))
					{
						list.Fields.Add("DisplayName", (SPFieldType)2, true);
						needsUpdate = true;
					}
					if (!SPKillSwitch.IsActivated(new Guid("c5759f6e-6986-452e-af1d-f9fd421055d6"), "01/08/2016", "STS Site Linking Switch") && list.Fields.ContainsField("DisplayName") && (int)list.Fields.GetField("DisplayName").Type != 2)
					{
						list.Fields.Delete("DisplayName");
						list.Fields.Add("DisplayName", (SPFieldType)2, true);
						needsUpdate = true;
					}
					if (!list.Fields.ContainsField("Url"))
					{
						list.Fields.Add("Url", (SPFieldType)2, true);
						needsUpdate = true;
					}
					if (!SPKillSwitch.IsActivated(new Guid("c5759f6e-6986-452e-af1d-f9fd421055d6"), "01/08/2016", "STS Site Linking Switch") && list.Fields.ContainsField("Url") && (int)list.Fields.GetField("Url").Type != 2)
					{
						list.Fields.Delete("Url");
						list.Fields.Add("Url", (SPFieldType)2, true);
						needsUpdate = true;
					}
					if (!list.Fields.ContainsField("PictureUrl"))
					{
						list.Fields.Add("PictureUrl", (SPFieldType)2, true);
						needsUpdate = true;
					}
					if (!SPKillSwitch.IsActivated(new Guid("c5759f6e-6986-452e-af1d-f9fd421055d6"), "01/08/2016", "STS Site Linking Switch") && list.Fields.ContainsField("PictureUrl") && (int)list.Fields.GetField("PictureUrl").Type != 2)
					{
						list.Fields.Delete("PictureUrl");
						list.Fields.Add("PictureUrl", (SPFieldType)2, true);
						needsUpdate = true;
					}
					if (!list.Fields.ContainsField("GroupId"))
					{
						list.Fields.Add("GroupId", (SPFieldType)14, true);
						needsUpdate = true;
					}
					if (!list.Fields.ContainsField("Completed"))
					{
						list.Fields.Add("Completed", (SPFieldType)1, true);
						needsUpdate = true;
					}
					if (!SPKillSwitch.IsActivated(new Guid("c5759f6e-6986-452e-af1d-f9fd421055d6"), "01/08/2016", "STS Site Linking Switch") && list.Fields.ContainsField("Completed") && (int)list.Fields.GetField("Completed").Type != 1)
					{
						list.Fields.Delete("Completed");
						list.Fields.Add("Completed", (SPFieldType)1, true);
						needsUpdate = true;
					}
					if (needsUpdate)
					{
						list.Update();
						monitor.ExpectedFailure(TaggingUtilities.ReserveTag(17671776u), "Site columns were fixed.");
					}
				});
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			if (!needsUpdate)
			{
				monitor.Success();
			}
		}
		catch (Exception ex)
		{
			monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(16778646u), ex.ToString());
			throw;
		}
		finally
		{
			if (monitor != null)
			{
				((IDisposable)monitor).Dispose();
			}
		}
	}

	private static LinkedSitesListContract ConvertToLinkedSitesContract(SPListItemCollection items)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected O, but got Unknown
		List<LinkedSiteContract> list = new List<LinkedSiteContract>();
		foreach (SPListItem item3 in (SPBaseCollection)items)
		{
			SPListItem item = item3;
			if (EnsureStatusSyncedWithAAD(item))
			{
				LinkedSiteContract item2 = new LinkedSiteContract(item);
				list.Add(item2);
			}
		}
		return new LinkedSitesListContract(list);
	}

	private static bool EnsureStatusSyncedWithAAD(SPListItem item)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("EnsureStatusSyncedWithAAD", TaggingUtilities.ReserveTag(9050247u), TaggingUtilities.ReserveTag(9050248u), TaggingUtilities.ReserveTag(9050249u), (SPLogType)0);
		try
		{
			string value = ((SPItem)item)["Completed"].ToString();
			switch ((LinkingStatus)Convert.ToInt32(value))
			{
			case LinkingStatus.ClaimsSaved:
				UpdateColumnInLinkedSiteItem(item, "Completed", 2.ToString());
				break;
			case LinkingStatus.LinkCreated:
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9050250u), "Incomplete linking found.");
				return false;
			}
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9050251u), ex.ToString());
			throw;
		}
		sPReliabilityMonitor.Success();
		return true;
	}

	private static void EnsureConnectedGroupsNavFeatureEnabled(SPWeb web)
	{
		if (web != null && web.Features != null)
		{
			SPFeatureCollection features = web.Features;
			Guid guid = new Guid("0702B62D-CEAA-4C1A-8F06-A72A0D4C792A");
			if (features[guid] == null)
			{
				GroupsUtility.AddFeatureToSite(web, guid, isSiteScoped: false);
			}
		}
	}
}
