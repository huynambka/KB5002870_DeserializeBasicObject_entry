using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Security.Permissions;
using System.Security.Principal;
using System.Threading;
using System.Web;
using System.Web.Script.Serialization;
using Microsoft.IdentityModel.Claims;
using Microsoft.Office.Server;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Directory;
using Microsoft.Office.Server.Directory.SharePoint;
using Microsoft.Office.Server.Directory.SharePoint.Provider;
using Microsoft.Office.Server.Directory.SharePoint.Utils;
using Microsoft.Office.Server.SiteProvisioning;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal;

[ClientCallableType(ServerTypeId = "{4C87139E-7565-48B4-A018-76A15AA0EB9B}", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class GroupSiteManager
{
	private const string PLCManifestName = "PLC";

	private const string OneNoteProgId = "OneNote.Notebook";

	private const string createAPI = "/_api/GroupSiteManager/Create?groupId='{0}'";

	private const int NotEnoughQuotaErrorCode = -2147023080;

	private const int ERROR_ALREADY_EXISTS = -2147024713;

	private const string CanUserCreateGroupCookieName = "cucg";

	private static string GroupSiteNotAtUrl = "Group {0} has a SiteUrl, but no site exists at that URL.";

	private static readonly Guid handleAADThrottleKillSwitch = new Guid("5A4D67E3-7BB2-42EB-BBEF-2B173D9C7C53");

	private static readonly Guid useCookiesForCanUserCreateGroupKillSwitch = new Guid("2740D8FF-5389-46E0-B0F3-6DA612FE94D1");

	private static readonly Guid checkSqlConstraintViolation = new Guid("A5A5850B-9BC9-4C56-A179-DA0FF7CE4EC9");

	private static readonly Guid checkRecycleBinKillSwitch = new Guid("D1CA7EDD-53BD-435D-9D4E-9CFFA7ADE4F4");

	private static readonly Guid duplicateCreateLoggingKillSwitch = new Guid("F467EADD-1659-4A8C-B888-E24663513701");

	private static readonly Guid duplicateCreateFixKillSwitch = new Guid("8F5023D2-8B8B-4003-8E50-946541F850BC");

	private static readonly Guid setTenantInstanceIdOnGroupifyKillSwitch = new Guid("E024683B-2F8C-481F-B9B7-C417A501EAE4");

	private static readonly Guid dontGroupifyRegionRestrictedSites = new Guid("0F28A826-3255-4DA1-B223-D701E832129F");

	private static readonly Guid allowTenantAdminsToGroupifyAlwaysKillSwitch = new Guid("12CD7C64-6ED9-4BCE-A320-FEE035E434EF");

	private static string RoleTemplateIdCompanyAdmin = "62e90394-69f5-4237-9190-012177145e10";

	[ClientCallableMethod(RequiredRight = ResourceRight.None)]
	public GroupSiteManager()
	{
	}

	[ClientCallableMethod(RequiredRight = ResourceRight.None)]
	public GroupSiteInfo Create(Guid groupId)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		throw new SPExperimentalFeatureException();
	}

	[ClientCallableMethod(OperationType = OperationType.Read, RequiredRight = ResourceRight.None)]
	public GroupSiteInfo GetSiteStatus(Guid groupId)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		throw new SPExperimentalFeatureException();
	}

	[ClientCallableMethod(OperationType = OperationType.Read, RequiredRight = ResourceRight.None)]
	public string Notebook(Guid groupId)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		throw new SPExperimentalFeatureException();
	}

	internal static string GetNotebookUrl(Group group)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		throw new SPExperimentalFeatureException();
	}

	[ClientCallableMethod(IsBeta = true)]
	public GroupSiteInfo CreateGroup(string displayName, string alias, bool isPublic, string[] ownerPrincipalNames = null, string description = null, string[] creationOptions = null)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		throw new SPExperimentalFeatureException();
	}

	[ClientCallableMethod(OperationType = OperationType.Read, IsBeta = true)]
	public GroupSiteConversionInfo GetGroupSiteConversionData()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		throw new SPExperimentalFeatureException();
	}

	[ClientCallableMethod(IsBeta = true)]
	public GroupSiteInfo CreateGroupForSite(string displayName, string alias, bool isPublic, GroupCreationParams optionalParams = null)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		throw new SPExperimentalFeatureException();
	}

	[ClientCallableMethod(IsBeta = true)]
	public GroupSiteInfo CreateGroupEx(string displayName, string alias, bool isPublic, GroupCreationParams optionalParams = null)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		throw new SPExperimentalFeatureException();
	}

	[ClientCallableMethod(OperationType = OperationType.Read, RequiredRight = ResourceRight.None, IsBeta = true)]
	public GroupCreationContext GetGroupCreationContext()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		throw new SPExperimentalFeatureException();
	}

	[ClientCallableMethod(OperationType = OperationType.Read, RequiredRight = ResourceRight.None, IsBeta = true)]
	public string GetValidSiteUrlFromAlias(string alias)
	{
		//IL_0064: Expected O, but got Unknown
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("GetValidSiteUrlFromAliasREST", TaggingUtilities.ReserveTag(20259588u), TaggingUtilities.ReserveTag(20259589u), TaggingUtilities.ReserveTag(20259590u), (SPLogType)0);
		if (string.IsNullOrEmpty(alias))
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20259591u), "Null parameter - alias");
			throw new ArgumentNullException("alias");
		}
		string text = "";
		try
		{
			text = UnifiedGroupResourceManager.TryEnsureSiteUrlHasValue(alias);
		}
		catch (ManagedPathConfigurationException ex)
		{
			ManagedPathConfigurationException ex2 = ex;
			ULS.SendExceptionTag(36475783u, ULSCat.msoulscat_SPS_UserProfiles, (Exception)(object)ex2, "No managed path set in Self Service Site Creation. Will impact self service site creation.");
			throw new SPException(SPUtility.GetLocalizedString("$Resources:spscore,SscManagedPathNullExceptionMessage", "core", checked((uint)CultureInfo.CurrentUICulture.LCID)));
		}
		if (text == string.Empty)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36475784u), "Invalid alias or managed path.");
			ULS.SendTraceTag(18642882u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Monitorable, "GetValidSiteUrlFromAlias - ValidateAndCorrectInvalidSpSiteUrl could not self-heal the generated URL.");
			return string.Empty;
		}
		SPDeletedSite outDeletedSite = null;
		Uri uri = new Uri(text);
		if (SPSite.Exists(uri) || (!SPKillSwitch.IsActivated(checkRecycleBinKillSwitch, "02/13/2018", "Don't provision sites over deleted sites") && SiteProvisioningUtility.DeletedSiteExists(SPContext.Current.Site, uri.ToString(), out outDeletedSite)))
		{
			try
			{
				string uriString = UnifiedGroupResourceManager.HandleUrlConflict(text);
				uri = new Uri(uriString);
			}
			catch (GroupSiteProvisioningException)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22550529u), "Site exists.");
				ULS.SendTraceTag(22550530u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Monitorable, "GetValidSiteUrlFromAlias - generated URL conflicts with existing site collection.");
				return string.Empty;
			}
			catch (Exception)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22550531u), "Error handling URL conflict.");
				ULS.SendTraceTag(22550532u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Monitorable, "GetValidSiteUrlFromAlias - could not generate unique URL.");
				return string.Empty;
			}
		}
		string absoluteUri = uri.AbsoluteUri;
		sPReliabilityMonitor.Success();
		return absoluteUri;
	}

	[ClientCallableMethod(OperationType = OperationType.Read, RequiredRight = ResourceRight.None, IsBeta = true)]
	public bool CanUserCreateGroup()
	{
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Expected O, but got Unknown
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Expected O, but got Unknown
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Expected O, but got Unknown
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Expected O, but got Unknown
		//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d0: Expected O, but got Unknown
		//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f9: Expected O, but got Unknown
		if (ServerApplication.IsSPO)
		{
			bool canUserCreateGroup = false;
			using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("CanUserCreateGroupRESTCookie", TaggingUtilities.ReserveTag(36259808u), TaggingUtilities.ReserveTag(36259809u), TaggingUtilities.ReserveTag(36259810u), (SPLogType)0))
			{
				if (TryGetCanUserCreateGroupCookie(out canUserCreateGroup))
				{
					sPReliabilityMonitor.Success();
					return canUserCreateGroup;
				}
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36259811u), "Cookie not found.");
			}
			using SPReliabilityMonitor sPReliabilityMonitor2 = new SPReliabilityMonitor("CanUserCreateGroupREST", TaggingUtilities.ReserveTag(20259594u), TaggingUtilities.ReserveTag(20259595u), TaggingUtilities.ReserveTag(20259596u), (SPLogType)0);
			try
			{
				SPUser currentUser = SPContext.Current.Web.CurrentUser;
				if (currentUser == null)
				{
					ULS.SendTraceTag(19994586u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Monitorable, "CanUserCreateGroup: can not find current user, return false");
					sPReliabilityMonitor2.ExpectedFailure(TaggingUtilities.ReserveTag(20259597u), "Invalid user.");
					return false;
				}
				bool isShareByEmailGuestUser = currentUser.IsShareByEmailGuestUser;
				bool isShareByLinkGuestUser = currentUser.IsShareByLinkGuestUser;
				DirectorySession val = new DirectorySession();
				TenantRequestSchema val2 = new TenantRequestSchema();
				((RequestSchema)val2).Properties.Add(Tenant.BuiltInSchema.Properties.EnableGroupCreation);
				((RequestSchema)val2).Properties.Add(Tenant.BuiltInSchema.Properties.GroupCreationAllowedGroupId);
				Tenant tenant = val.GetTenant(val2);
				bool flag = tenant.EnableGroupCreation;
				Guid groupCreationAllowedGroupId = tenant.GroupCreationAllowedGroupId;
				if (flag)
				{
					if (isShareByEmailGuestUser || isShareByLinkGuestUser)
					{
						flag = false;
						uint tagID = (isShareByEmailGuestUser ? TaggingUtilities.ReserveTag(19994587u) : TaggingUtilities.ReserveTag(19994588u));
						ULS.SendTraceTag(tagID, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Monitorable, "CanUserCreateGroup: EnableGroupCreation is " + flag + " for guestUser.");
					}
					else
					{
						ULS.SendTraceTag(23864148u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Monitorable, "CanUserCreateGroup: EnableGroupCreation is true");
					}
					canUserCreateGroup = flag;
				}
				else
				{
					UserRequestSchema val3 = new UserRequestSchema();
					bool flag2 = Guid.Empty != groupCreationAllowedGroupId;
					if (flag2)
					{
						ICollection<LinkRequestSchema> links = ((RequestSchema)val3).Links;
						LinkRequestSchema val4 = new LinkRequestSchema();
						val4.Name = User.BuiltInSchema.Links.MembershipExpanded;
						val4.DirectoryObjectSubType = 2;
						val4.LoadAllLinks = true;
						val4.IncludeTotalCount = true;
						links.Add(val4);
					}
					List<KeyValuePair<string, object>> list = new List<KeyValuePair<string, object>>();
					list.Add(new KeyValuePair<string, object>(DirectoryObject.BuiltInSchema.Properties.PrincipalName, ((SPPrincipal)currentUser).LoginName));
					IEnumerable<User> users = val.GetUsers((IEnumerable<KeyValuePair<string, object>>)list, (MatchOption)0, val3);
					if (users != null)
					{
						User val5 = users.FirstOrDefault();
						if (val5 != null)
						{
							if (flag2 && val5.MembershipExpanded != null && val5.MembershipExpanded.Contains(groupCreationAllowedGroupId))
							{
								if (isShareByEmailGuestUser || isShareByLinkGuestUser)
								{
									uint tagID2 = (isShareByEmailGuestUser ? TaggingUtilities.ReserveTag(19994589u) : TaggingUtilities.ReserveTag(19994590u));
									ULS.SendTraceTag(tagID2, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Monitorable, "CanUserCreateGroup: GuestUser is member of the security group with GroupCreationAllowedGroupId.");
								}
								canUserCreateGroup = true;
							}
							else
							{
								GroupRequestSchema val6 = new GroupRequestSchema((GroupType)32);
								((RequestSchema)val6).Properties.Add(Group.BuiltInSchema.Properties.RoleTemplateId);
								ICollection<LinkRequestSchema> links2 = ((RequestSchema)val6).Links;
								LinkRequestSchema val7 = new LinkRequestSchema();
								val7.Name = Group.BuiltInSchema.Links.Members;
								val7.Count = 100;
								links2.Add(val7);
								List<KeyValuePair<string, object>> list2 = new List<KeyValuePair<string, object>>();
								list2.Add(new KeyValuePair<string, object>(Group.BuiltInSchema.Properties.RoleTemplateId, RoleTemplateIdCompanyAdmin));
								IEnumerable<Group> groups = val.GetGroups((IEnumerable<KeyValuePair<string, object>>)list2, (MatchOption)0, val6);
								Group val8 = groups.FirstOrDefault();
								if (val8 != null && val8.Members != null && val8.Members.Contains(((DirectoryObject)val5).Id))
								{
									ULS.SendTraceTag(23864149u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Monitorable, "CanUserCreateGroup: Current user is company administrator.");
									canUserCreateGroup = true;
								}
							}
						}
					}
				}
				SetCanUserCreateGroupCookie(canUserCreateGroup);
				sPReliabilityMonitor2.Success();
				if (!canUserCreateGroup)
				{
					ULS.SendTraceTag(23864150u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Monitorable, "CanUserCreateGroup: Current user can not create group.");
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(19994591u, ULSCat.msoulscat_SPS_UserProfiles, ex, "CanUserCreateGroup: fail to get whether current user can create group.");
				sPReliabilityMonitor2.UnexpectedFailure(TaggingUtilities.ReserveTag(20259598u), ex);
			}
			return canUserCreateGroup;
		}
		return true;
	}

	private static bool TryGetCanUserCreateGroupCookie(out bool canUserCreateGroup)
	{
		canUserCreateGroup = false;
		if (!SPKillSwitch.IsActivated(useCookiesForCanUserCreateGroupKillSwitch, "02/09/2018", "UseCookiesForCanUserCreateGroup") && HttpContext.Current != null)
		{
			HttpRequest request = HttpContext.Current.Request;
			HttpCookie httpCookie = request.Cookies["cucg"];
			if (httpCookie != null)
			{
				canUserCreateGroup = httpCookie.Value == "1";
				return true;
			}
		}
		return false;
	}

	private static void SetCanUserCreateGroupCookie(bool canUserCreateGroup)
	{
		if (!SPKillSwitch.IsActivated(useCookiesForCanUserCreateGroupKillSwitch, "02/09/2018", "UseCookiesForCanUserCreateGroup") && HttpContext.Current != null)
		{
			HttpContext current = HttpContext.Current;
			HttpCookie httpCookie = new HttpCookie("cucg", canUserCreateGroup ? "1" : "0");
			httpCookie.HttpOnly = true;
			if (current.Request.IsSecureConnection)
			{
				httpCookie.Secure = true;
			}
			if (canUserCreateGroup)
			{
				httpCookie.Expires = DateTime.UtcNow.AddDays(1.0);
			}
			current.Response.Cookies.Add(httpCookie);
		}
	}

	private static GroupSiteInfo GetSiteStatusCore(Group group)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected O, but got Unknown
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		//IL_028c: Expected O, but got Unknown
		//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a8: Expected O, but got Unknown
		//IL_04cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d4: Expected O, but got Unknown
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("GetGroupSiteStatusREST", TaggingUtilities.ReserveTag(8235226u), TaggingUtilities.ReserveTag(8235227u), TaggingUtilities.ReserveTag(8235228u), (SPLogType)0);
		GrantAdditionalPermissionsInScope val = new GrantAdditionalPermissionsInScope((SPBasePermissions)137439019008L);
		try
		{
			if (string.IsNullOrEmpty(group.SiteUrl))
			{
				string empty = string.Empty;
				string documentsUrl = string.Empty;
				ISiteWithGroupProvisioningManager groupProvisioningManager = GetGroupProvisioningManager(((DirectoryObject)group).Id, group.CreationOptions);
				if (groupProvisioningManager == null)
				{
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9188632u), "Failed to create the UnifiedGroupProvisioningManager");
					GroupSiteInfo groupSiteInfo = new GroupSiteInfo();
					groupSiteInfo.SiteStatus = GroupSiteStatus.Error;
					groupSiteInfo.ErrorMessage = "Failed to get site status: SPContext was not fully initialized";
					return groupSiteInfo;
				}
				SiteSyncProvisioningState result = groupProvisioningManager.PollSiteState(ref empty);
				GroupSiteStatus groupSiteStatus = ConvertProvResultToSiteStatus(result);
				if (!string.IsNullOrEmpty(empty))
				{
					documentsUrl = CommonGroupsUtils.GetDocumentsUrl(empty);
					try
					{
						ULS.SendTraceTag(20820295u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "Group {0} has a site but the SiteUrl is not attached.", ((DirectoryObject)group).Id);
						SPSite val2 = null;
						groupProvisioningManager.SynchronouslyCreateSite(ref val2);
					}
					catch (Exception ex)
					{
						ULS.SendExceptionTag(20820296u, ULSCat.msoulscat_SPS_UserProfiles, ex, "Exception when trying to commit the URLs for group " + ((DirectoryObject)group).Id);
					}
				}
				if (!SPKillSwitch.IsActivated(duplicateCreateLoggingKillSwitch, "3/5/2018", "Add additional logging to find out why GroupSiteManager.Create is creating dupes."))
				{
					ULS.SendTraceTag(36492833u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "Group {0} had a null or empty siteurl and now we're returning a sitestatus of {1} and a siteUrl of {2}.", ((DirectoryObject)group).Id, groupSiteStatus.ToString(), empty);
				}
				sPReliabilityMonitor.Success();
				GroupSiteInfo groupSiteInfo2 = new GroupSiteInfo();
				groupSiteInfo2.SiteStatus = groupSiteStatus;
				groupSiteInfo2.SiteUrl = empty;
				groupSiteInfo2.DocumentsUrl = documentsUrl;
				return groupSiteInfo2;
			}
			if (!SPSite.Exists(new Uri(group.SiteUrl), true))
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8235229u), string.Concat("Group ", ((DirectoryObject)group).Id, " has SiteUrl but no site exists there"));
				GroupSiteInfo groupSiteInfo3 = new GroupSiteInfo();
				groupSiteInfo3.SiteStatus = GroupSiteStatus.Error;
				groupSiteInfo3.ErrorMessage = string.Format(GroupSiteNotAtUrl, ((DirectoryObject)group).Id);
				return groupSiteInfo3;
			}
			SPSite val3 = new SPSite(group.SiteUrl);
			try
			{
				CodeToRunElevated val4 = null;
				UnifiedGroupData val5 = new UnifiedGroupData();
				val5.Id = ((DirectoryObject)group).Id;
				val5.Alias = (((IDirectoryObjectAttribute)((DirectoryObject)group).GetProperty(((BuiltInProperties)Group.BuiltInSchema.Properties).Alias)).IsInitialized ? group.Alias : string.Empty);
				val5.DisplayName = (((IDirectoryObjectAttribute)((DirectoryObject)group).GetProperty(((BuiltInProperties)Group.BuiltInSchema.Properties).DisplayName)).IsInitialized ? group.DisplayName : string.Empty);
				val5.Description = (((IDirectoryObjectAttribute)((DirectoryObject)group).GetProperty(Group.BuiltInSchema.Properties.Description)).IsInitialized ? group.Description : string.Empty);
				val5.IsPublic = !((IDirectoryObjectAttribute)((DirectoryObject)group).GetProperty(Group.BuiltInSchema.Properties.IsPublic)).IsInitialized || group.IsPublic;
				val5.CreationOptions = (((IDirectoryObjectAttribute)((DirectoryObject)group).GetProperty(Group.BuiltInSchema.Properties.CreationOptions)).IsInitialized ? group.CreationOptions : null);
				UnifiedGroupData groupData = val5;
				string documentsUrl2 = group.DocumentsUrl;
				if (string.IsNullOrEmpty(documentsUrl2))
				{
					documentsUrl2 = CommonGroupsUtils.GetDocumentsUrl(group.SiteUrl);
				}
				if (UnifiedGroupResourceManager.SiteMatchesCurrentGroupAndCompleted(val3, groupData))
				{
					if (!SPKillSwitch.IsActivated(duplicateCreateLoggingKillSwitch, "3/5/2018", "Add additional logging to find out why GroupSiteManager.Create is creating dupes."))
					{
						ULS.SendTraceTag(36492834u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "Group {0} has a site that is setup correctly.", ((DirectoryObject)group).Id);
					}
					sPReliabilityMonitor.Success();
					GroupSiteInfo groupSiteInfo4 = new GroupSiteInfo();
					groupSiteInfo4.SiteStatus = GroupSiteStatus.Ready;
					groupSiteInfo4.SiteUrl = group.SiteUrl;
					groupSiteInfo4.DocumentsUrl = documentsUrl2;
					return groupSiteInfo4;
				}
				if (UnifiedGroupResourceManager.SiteMatchesCouldBeCurrentGroup(val3, groupData))
				{
					if (val4 == null)
					{
						val4 = (CodeToRunElevated)delegate
						{
							//IL_0010: Unknown result type (might be due to invalid IL or missing references)
							//IL_0016: Expected O, but got Unknown
							SPSite val6 = new SPSite(group.SiteUrl);
							try
							{
								bool allowUnsafeUpdates = false;
								bool allowUnsafeUpdates2 = false;
								try
								{
									allowUnsafeUpdates = val6.AllowUnsafeUpdates;
									val6.AllowUnsafeUpdates = true;
									allowUnsafeUpdates2 = val6.RootWeb.AllowUnsafeUpdates;
									val6.RootWeb.AllowUnsafeUpdates = true;
									UnifiedGroupResourceManager.SetupGroupSite(val6, groupData, (SPUser)null);
								}
								finally
								{
									val6.AllowUnsafeUpdates = allowUnsafeUpdates;
									val6.RootWeb.AllowUnsafeUpdates = allowUnsafeUpdates2;
								}
							}
							finally
							{
								((IDisposable)val6)?.Dispose();
							}
						};
					}
					SPSecurity.RunWithElevatedPrivileges(val4);
					if (!SPKillSwitch.IsActivated(duplicateCreateLoggingKillSwitch, "3/5/2018", "Add additional logging to find out why GroupSiteManager.Create is creating dupes."))
					{
						ULS.SendTraceTag(36492835u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "Group {0} has a site and we kicked off the process to set it up correctly.", ((DirectoryObject)group).Id);
					}
					sPReliabilityMonitor.Success();
					GroupSiteInfo groupSiteInfo5 = new GroupSiteInfo();
					groupSiteInfo5.SiteStatus = GroupSiteStatus.Ready;
					groupSiteInfo5.SiteUrl = group.SiteUrl;
					groupSiteInfo5.DocumentsUrl = documentsUrl2;
					return groupSiteInfo5;
				}
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8235230u), string.Concat("Group ", ((DirectoryObject)group).Id, " has a SiteUrl, but the site does not match"));
				GroupSiteInfo groupSiteInfo6 = new GroupSiteInfo();
				groupSiteInfo6.SiteStatus = GroupSiteStatus.Error;
				groupSiteInfo6.ErrorMessage = string.Concat("Group ", ((DirectoryObject)group).Id, " has a SiteUrl, but the site at that URL does not appear to be the correct site.");
				return groupSiteInfo6;
			}
			finally
			{
				((IDisposable)val3)?.Dispose();
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private static void AddUsersToGroup(string[] userStrings, DirectorySession session, Group directoryGroup, bool addToGroupOwners)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		UserRequestSchema val = new UserRequestSchema();
		((RequestSchema)val).Properties.Add(DirectoryObject.BuiltInSchema.Properties.Id);
		List<KeyValuePair<string, object>> list = new List<KeyValuePair<string, object>>();
		foreach (string value in userStrings)
		{
			list.Add(new KeyValuePair<string, object>(DirectoryObject.BuiltInSchema.Properties.PrincipalName, value));
		}
		IEnumerable<User> users = session.GetUsers((IEnumerable<KeyValuePair<string, object>>)list, (MatchOption)0, val);
		if (users != null && users.Count() == userStrings.Length)
		{
			foreach (User item in users)
			{
				if (addToGroupOwners)
				{
					directoryGroup.Owners.Add((DirectoryObject)(object)item);
				}
				directoryGroup.Members.Add((DirectoryObject)(object)item);
			}
			return;
		}
		throw new ArgumentException(SPUtility.GetLocalizedString("$Resources:spscore,UnifiedGroups_Error_InvalidOwner", "core", checked((uint)CultureInfo.CurrentUICulture.LCID)), "optionalParams");
	}

	private static ISiteWithGroupProvisioningManager GetGroupProvisioningManager(Guid groupId, Collection<string> creationOptions)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected O, but got Unknown
		Guid empty = Guid.Empty;
		if (SPContext.Current == null || SPContext.Current.Web == null)
		{
			ULS.SendTraceTag(9310795u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "GetGroupProvisioningManager: SPContext or current web is null.");
			return null;
		}
		empty = Guid.Empty;
		if (SPContext.Current.SiteSubscription != null)
		{
			empty = SPSiteSubscriptionIdentifier.op_Implicit(SPContext.Current.SiteSubscription.Id);
		}
		return (ISiteWithGroupProvisioningManager)new UnifiedGroupProvisioningManager(groupId, empty, (string)null);
	}

	internal static string GetCurrentThreadUserLogin()
	{
		if (Thread.CurrentPrincipal != null)
		{
			IIdentity identity = Thread.CurrentPrincipal.Identity;
			if (identity.IsAuthenticated)
			{
				IClaimsIdentity val = (IClaimsIdentity)((identity is IClaimsIdentity) ? identity : null);
				if (val != null)
				{
					return SPClaimProviderManager.Local.GetUserIdentifierEncodedClaim((IIdentity)val);
				}
				return identity.Name;
			}
		}
		return null;
	}

	private static GroupSiteStatus ConvertProvResultToSiteStatus(SiteSyncProvisioningState result)
	{
		switch (result)
		{
		case SiteSyncProvisioningState.Created:
			return GroupSiteStatus.Ready;
		case SiteSyncProvisioningState.Creating:
		case SiteSyncProvisioningState.ThresholdReached:
		case SiteSyncProvisioningState.NoSiteMaster:
			return GroupSiteStatus.Provisioning;
		case SiteSyncProvisioningState.NoWorkItemFound:
			return GroupSiteStatus.NotFound;
		default:
			return GroupSiteStatus.Error;
		}
	}

	private static void UpdateGroupNotebookUrl(Group group, string notebookUrl)
	{
		try
		{
			group.NotebookUrl = notebookUrl;
			IResource resource = ((DirectoryObject)group).GetResource("NotebookUrl");
			Resource val = (Resource)(object)((resource is Resource) ? resource : null);
			val.Provision((object)group.NotebookUrl);
			string siteUrl = group.SiteUrl;
			group.SiteUrl = siteUrl;
			group.DocumentsUrl = CommonGroupsUtils.GetDocumentsUrl(group.SiteUrl);
			((DirectoryObject)group).Commit();
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(9310796u, ULSCat.msoulscat_SPS_UserProfiles, ex, "Exception when updating the NotebookUrl for group " + ((DirectoryObject)group).Id);
		}
	}

	private static string ParseErrorCodeFromAADException(string exceptionMessage)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("ParseErrorCodeFromAADException", TaggingUtilities.ReserveTag(19994304u), TaggingUtilities.ReserveTag(19994305u), TaggingUtilities.ReserveTag(19994306u), (SPLogType)0);
		string result = "";
		try
		{
			ULS.SendTraceTag(19255822u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Monitorable, "The inner exception message: " + exceptionMessage);
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			if (javaScriptSerializer.DeserializeObject(exceptionMessage) is Dictionary<string, object> { Count: >0 } dictionary && dictionary["odata.error"] != null && dictionary["odata.error"] is Dictionary<string, object> { Count: >0 } dictionary2 && dictionary2["code"] != null)
			{
				string text = dictionary2["code"] as string;
				if (!string.IsNullOrEmpty(text))
				{
					result = text;
				}
			}
			sPReliabilityMonitor.Success();
			return result;
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19994307u), "Exception was thrown when parsing. The exception was: " + ex);
			return null;
		}
	}
}
