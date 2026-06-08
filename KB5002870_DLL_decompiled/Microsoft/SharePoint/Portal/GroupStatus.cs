using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Directory;
using Microsoft.Office.Server.Directory.SharePoint.Provider;
using Microsoft.Office.Server.Directory.SharePoint.Utils;
using Microsoft.Office.Server.SiteProvisioning;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Navigation;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class GroupStatus : UnsecuredLayoutsPageBase
{
	internal struct CreateGroupCallBackParam
	{
		internal UnifiedGroupProvisioningManager ProvMgr;

		internal Group NewGroup;

		internal string UserLogin;

		internal Guid WorkItemType;

		internal SPWorkItemCollection WorkItemCollection;

		internal Guid WorkItemId;
	}

	internal class TeamsResponseInfo
	{
		public string id { get; set; }

		public string webUrl { get; set; }

		public TeamsMemberSettings memberSettings { get; set; }

		public TeamsGuestSettings guestSettings { get; set; }

		public TeamsMessagingSettings messagingSettings { get; set; }

		public TeamsFunSettings funSettings { get; set; }
	}

	internal class TeamsMemberSettings
	{
		public bool allowCreateUpdateChannels { get; set; }

		public bool allowDeleteChannels { get; set; }

		public bool allowAddRemoveApps { get; set; }

		public bool allowCreateUpdateRemoveTabs { get; set; }

		public bool allowCreateUpdateRemoveConnectors { get; set; }
	}

	internal class TeamsGuestSettings
	{
		public bool allowCreateUpdateChannels { get; set; }

		public bool allowDeleteChannels { get; set; }
	}

	internal class TeamsMessagingSettings
	{
		public bool allowUserEditMessages { get; set; }

		public bool allowUserDeleteMessages { get; set; }

		public bool allowOwnerDeleteMessages { get; set; }

		public bool allowTeamMentions { get; set; }

		public bool allowChannelMentions { get; set; }
	}

	internal class TeamsFunSettings
	{
		public bool allowGiphy { get; set; }

		public string giphyContentRating { get; set; }

		public bool allowStickersAndMemes { get; set; }

		public bool allowCustomMemes { get; set; }
	}

	internal const string GroupIdQueryStringParam = "Id";

	internal const string GroupAliasQueryStringParam = "Alias";

	internal const string SiteIdQueryStringParam = "SiteId";

	internal const string WebIdQueryStringParam = "WebId";

	internal const string TargetTypeQueryStringParam = "Target";

	internal const string SourceTypeQueryStringParam = "Source";

	internal const string CreateCommandQueryStringParam = "Create";

	internal const string YammerConversationsKey = "Yammer.FeedURL";

	internal const string QuickLaunchLabel = "QuickLaunch";

	internal const string YammerCreationOption = "yammerprovisioning";

	internal const string TargetTypeMailbox = "CONVERSATIONS";

	internal const string TargetTypeCalendar = "CALENDAR";

	internal const string TargetTypeDocuments = "DOCUMENTS";

	internal const string TargetTypeSite = "SITE";

	internal const string TargetTypePeople = "MEMBERS";

	internal const string TargetTypeDetails = "DETAILS";

	internal const string TargetTypeNotebook = "NOTEBOOK";

	internal const string TargetTypeHome = "HOME";

	internal const string TargetTypeProfile = "PROFILE";

	internal const string TargetTypeSiteUrl = "SITEURL";

	internal const string TargetTypePlanner = "PLANNER";

	internal const string TargetTypeTeam = "TEAM";

	private static readonly Guid SitePagesFeatureId = new Guid("B6917CB1-93A0-4B97-A84D-7CF49975D4EC");

	private static readonly Guid GroupHomepageFeatureId = new Guid("E3DC7334-CEC0-4D2C-8B90-E4857698FC4E");

	private static readonly Guid YammerResourceKillSwitch = new Guid("36949E93-DE77-43D7-B506-F0BD2742B3EA");

	private static readonly Guid AvoidExchangeNotificationForYammerGroupKillSwitch = new Guid("A1692B56-3858-4862-900C-B4073BBF5559");

	private static readonly Guid TemplateSixtyFourFixKillSwitch = new Guid("FBDDBE38-6B2B-49FA-87A7-0B76011905AF");

	private static readonly Guid GroupNotFoundKillSwitch = new Guid("374BFADE-29BE-417D-AC55-48AE1DA71B73");

	private static readonly Guid StopGuestMailboxRedirectKillSwitch = new Guid("334F96DD-2713-46C7-A1B5-5800CBFFC5EC");

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		//IL_03c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cb: Expected O, but got Unknown
		//IL_03cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d2: Expected O, but got Unknown
		//IL_037c: Unknown result type (might be due to invalid IL or missing references)
		((UnsecuredLayoutsPageBase)this).OnLoad(e);
		Guid guid = SPRequestParameterUtility.TryGetValue<Guid>(((Control)(object)this).Page.Request, "Id");
		string text = SPRequestParameterUtility.TryGetValue<string>(((Control)(object)this).Page.Request, "Alias");
		string targetType = SPRequestParameterUtility.TryGetValue<string>(((Control)(object)this).Page.Request, "Target");
		string a = SPRequestParameterUtility.TryGetValue<string>(((Control)(object)this).Page.Request, "Source");
		SPRequestParameterUtility.TryGetValue<string>(((Control)(object)this).Page.Request, "Create");
		targetType = EnsureTargetType(targetType);
		uint tag = TaggingUtilities.ReserveTag(19994441u);
		switch (targetType)
		{
		case "CONVERSATIONS":
			tag = TaggingUtilities.ReserveTag(19994442u);
			break;
		case "CALENDAR":
			tag = TaggingUtilities.ReserveTag(19994443u);
			break;
		case "MEMBERS":
			tag = TaggingUtilities.ReserveTag(19994444u);
			break;
		case "HOME":
			tag = TaggingUtilities.ReserveTag(19994445u);
			break;
		case "SITE":
			tag = TaggingUtilities.ReserveTag(19994446u);
			break;
		case "DETAILS":
			tag = TaggingUtilities.ReserveTag(19994447u);
			break;
		case "DOCUMENTS":
			tag = TaggingUtilities.ReserveTag(19994448u);
			break;
		case "PROFILE":
			tag = TaggingUtilities.ReserveTag(19994449u);
			break;
		case "NOTEBOOK":
			tag = TaggingUtilities.ReserveTag(19994450u);
			break;
		case "PLANNER":
			tag = TaggingUtilities.ReserveTag(21512333u);
			break;
		case "TEAM":
			tag = TaggingUtilities.ReserveTag(37082246u);
			break;
		}
		SPReliabilityMonitorBase.WriteUsageTag(tag, "GroupStatusPage: " + targetType);
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("GroupStatusPage", TaggingUtilities.ReserveTag(5284693u), TaggingUtilities.ReserveTag(5284694u), TaggingUtilities.ReserveTag(5284695u), (SPLogType)0);
		string text2 = null;
		bool flag = true;
		Group val = null;
		try
		{
			if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.GroupsAndSitesLinking) && targetType == "SITEURL")
			{
				Guid siteId = SPRequestParameterUtility.TryGetValue<Guid>(((Control)(object)this).Page.Request, "SiteId");
				Guid webId = SPRequestParameterUtility.TryGetValue<Guid>(((Control)(object)this).Page.Request, "WebId");
				HandleSiteLinkingRedirect(siteId, webId);
				sPReliabilityMonitor.Success();
				return;
			}
			if (guid == Guid.Empty && string.IsNullOrEmpty(text))
			{
				SPWeb web = ((UnsecuredLayoutsPageBase)this).Web;
				if (!SPKillSwitch.IsActivated(TemplateSixtyFourFixKillSwitch, "1/05/2018", "Fix template 64 bug in groupstatus.aspx."))
				{
					if (web != null)
					{
						guid = web.Site.GroupId;
					}
				}
				else if (web != null && web.WebTemplateId == 64)
				{
					guid = web.Site.GroupId;
				}
				if (guid == Guid.Empty)
				{
					ULS.SendTraceTag(4986203u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "GroupStatusPage: Group query string invalid.");
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19248913u), "Group query string invalid.");
					throw new SPException(StringResourceManager.GetString((LocStringId)8366));
				}
				if (targetType == "HOME" || targetType == "SITE")
				{
					EnsureGroupHomepage(web, guid);
					text2 = web.Url;
				}
			}
			if (string.IsNullOrEmpty(text2))
			{
				DirectorySession session = new DirectorySession(ClientType.SharePointGroupStatusPage, (DirectorySessionOptions)262400, (string)null);
				GroupRequestSchema requestSchema = new GroupRequestSchema();
				SetupRequestSchema(targetType, requestSchema);
				bool flag2 = !SPKillSwitch.IsActivated(GroupNotFoundKillSwitch, "02/22/2018", "IgnoreGroupNotFound");
				val = TryGetGroup(guid, text, session, requestSchema, !flag2);
				if (val == null)
				{
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36303168u), "Group not found");
					return;
				}
				GroupsUtility.RedirectToCorrectTenantInstance(((Control)(object)this).Context, "GroupStatus.aspx", SPAlternateUrl.ContextUri.Query, val.TenantInstanceId);
				switch (targetType)
				{
				case "CONVERSATIONS":
				case "CALENDAR":
				case "MEMBERS":
				{
					flag = false;
					using (SPReliabilityMonitor sPReliabilityMonitor2 = new SPReliabilityMonitor("GroupStatusPage.MailboxRedirect", TaggingUtilities.ReserveTag(19170316u), TaggingUtilities.ReserveTag(19170317u), TaggingUtilities.ReserveTag(19170318u), (SPLogType)0))
					{
						switch (targetType)
						{
						case "CONVERSATIONS":
						{
							bool isYammerLink = false;
							if (!SPKillSwitch.IsActivated(YammerResourceKillSwitch, "11/06/2017", "Get and check YammerResources"))
							{
								text2 = GetConversationsUrl(val, out isYammerLink);
								if (HasCreationOption(val.CreationOptions, "yammerprovisioning") && !string.IsNullOrEmpty(text2) && string.Equals(a, "QuickLaunch", StringComparison.OrdinalIgnoreCase))
								{
									GroupFeatureReceiver.UpdateConversationsLink(((UnsecuredLayoutsPageBase)this).Web, text2);
								}
							}
							else
							{
								text2 = val.InboxUrl;
							}
							if (!SPKillSwitch.IsActivated(StopGuestMailboxRedirectKillSwitch, "02/15/2018", "Stop redirecting guest users to the mailbox"))
							{
								SPWeb web2 = ((UnsecuredLayoutsPageBase)this).Web;
								if (!isYammerLink && (web2.CurrentUser == null || web2.CurrentUser.IsShareByEmailGuestUser || web2.CurrentUser.IsShareByLinkGuestUser))
								{
									ULS.SendTraceTag(36300642u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "GroupStatusPage: Stopped guest redirect to group mailbox.");
									text2 = null;
									sPReliabilityMonitor2.Success();
									sPReliabilityMonitor.Success();
									return;
								}
							}
							break;
						}
						case "CALENDAR":
							text2 = val.CalendarUrl;
							break;
						case "MEMBERS":
							text2 = val.PeopleUrl;
							break;
						}
						if (string.IsNullOrEmpty(text2))
						{
							if (!SPKillSwitch.IsActivated(AvoidExchangeNotificationForYammerGroupKillSwitch, "11/28/2017", "Avoid Exchange notification for yammer group") && HasCreationOption(val.CreationOptions, "yammerprovisioning"))
							{
								sPReliabilityMonitor2.UnexpectedFailure(TaggingUtilities.ReserveTag(25809989u), "CreationOptions indicates this is a Yammer group, but YammerResouce does not exist in AAD.");
								break;
							}
							sPReliabilityMonitor2.ExpectedFailure(TaggingUtilities.ReserveTag(19170319u), "Mailbox property not present in AAD");
							if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.NotifyExchangeToCreateGroupMailbox))
							{
								SendExchangeNotification(val);
							}
						}
						else
						{
							sPReliabilityMonitor2.Success();
						}
					}
					break;
				}
				case "PLANNER":
				{
					flag = false;
					using (SPReliabilityMonitor sPReliabilityMonitor3 = new SPReliabilityMonitor("GroupStatusPage.PlannerRedirect", TaggingUtilities.ReserveTag(21512334u), TaggingUtilities.ReserveTag(21512335u), TaggingUtilities.ReserveTag(21512336u), (SPLogType)0))
					{
						text2 = GetPlannerRedirectUrl(guid);
						if (string.IsNullOrEmpty(text2))
						{
							sPReliabilityMonitor3.UnexpectedFailure(TaggingUtilities.ReserveTag(21512337u), "Planner url is not ready");
						}
						else
						{
							sPReliabilityMonitor3.Success();
						}
					}
					break;
				}
				default:
					flag = val != null && string.IsNullOrEmpty(val.SiteUrl);
					if (ShouldRedirectToGroupSite(val))
					{
						switch (targetType)
						{
						case "HOME":
						case "SITE":
							text2 = GetHomeRedirectUrlFromGroup(val);
							break;
						case "DETAILS":
						case "DOCUMENTS":
							text2 = GetDocumentsRedirectUrlFromGroup(val);
							break;
						case "PROFILE":
							text2 = GetProfileRedirectUrlFromGroup(val);
							break;
						case "NOTEBOOK":
							text2 = EnsureNotebookRedirectUrl(val);
							break;
						}
					}
					break;
				}
			}
			if (!string.IsNullOrEmpty(text2))
			{
				RedirectToSite(text2);
			}
			else if (val != null && flag)
			{
				ProvisionSite(val);
			}
			sPReliabilityMonitor.Success();
		}
		catch (ThreadAbortException)
		{
			sPReliabilityMonitor.Success();
			throw;
		}
		catch (Exception ex2)
		{
			sPReliabilityMonitor.UnexpectedFailure(ex2);
			throw;
		}
	}

	protected void EnsureTeamsNavLink(string teamsLinkUrl)
	{
		SPReliabilityMonitor ensureTeamsNavMonitor = new SPReliabilityMonitor("GroupStatusPage.EnsureTeamsNavLink", TaggingUtilities.ReserveTag(37032530u), TaggingUtilities.ReserveTag(37032531u), TaggingUtilities.ReserveTag(37032532u), (SPLogType)0);
		try
		{
			if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.TeamifyV1))
			{
				Helpers.RunWithAllowUnsafeUpdates(((UnsecuredLayoutsPageBase)this).Web, checked(delegate(SPWeb web)
				{
					//IL_0053: Unknown result type (might be due to invalid IL or missing references)
					//IL_0059: Expected O, but got Unknown
					SPNavigation navigation = web.Navigation;
					if (navigation != null && navigation.QuickLaunch != null)
					{
						string localizedString = SPUtility.GetLocalizedString("$Resources:spscore,Teamify_NavName", "core", (uint)web.UICulture.LCID);
						SPNavigationNode val = GroupsUtility.FindNavNodeByTitle(web, localizedString);
						if (val == null)
						{
							val = new SPNavigationNode(localizedString, "$Resources:spscore,Teamify_NavName", teamsLinkUrl);
							string localizedString2 = SPUtility.GetLocalizedString("$Resources:spscore,SiteHeader_ConversationsLink", (string)null, (uint)web.UICulture.LCID);
							SPNavigationNode val2 = GroupsUtility.FindNavNodeByTitle(web, localizedString2);
							if (val2 == null)
							{
								navigation.QuickLaunch.AddAsLast(val);
								ensureTeamsNavMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(37032533u), "Conversations link doesn't exist; adding new node to the end of the list.");
							}
							else
							{
								navigation.QuickLaunch.Add(val, val2);
								ensureTeamsNavMonitor.Success();
							}
						}
						else
						{
							ensureTeamsNavMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(37032534u), "Teams node was already present.");
						}
					}
					else
					{
						ensureTeamsNavMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(37032535u), "No nav present on web.");
					}
				}));
			}
			else
			{
				ensureTeamsNavMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(37032536u), "Teamify flight is off.");
			}
		}
		finally
		{
			if (ensureTeamsNavMonitor != null)
			{
				((IDisposable)ensureTeamsNavMonitor).Dispose();
			}
		}
	}

	private static Group TryGetGroup(Guid groupId, string groupAlias, DirectorySession session, GroupRequestSchema requestSchema, bool throwIfNotFound)
	{
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		Group val = null;
		string empty = string.Empty;
		if (groupId != Guid.Empty)
		{
			val = session.GetGroup(groupId, requestSchema);
			empty = $"GroupStatusPage: Failed to get directory group object with group id: {groupId}.";
		}
		else
		{
			List<KeyValuePair<string, object>> list = new List<KeyValuePair<string, object>>();
			list.Add(new KeyValuePair<string, object>(DirectoryObject.BuiltInSchema.Properties.Alias, groupAlias));
			IEnumerable<Group> groups = session.GetGroups((IEnumerable<KeyValuePair<string, object>>)list, (MatchOption)0, requestSchema);
			if (groups == null)
			{
				ULS.SendTraceTag(6423895u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "GroupStatusPage: Failed to get directory group object with alias: {0}.", groupAlias);
				throw new SPException(StringResourceManager.GetString((LocStringId)8367));
			}
			val = groups.FirstOrDefault();
			empty = $"GroupStatusPage: Group was not found for alias: {groupAlias}.";
		}
		if (val == null && throwIfNotFound)
		{
			ULS.SendTraceTag(4986204u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, empty);
			throw new SPException(StringResourceManager.GetString((LocStringId)8367));
		}
		return val;
	}

	private static void SetupRequestSchema(string targetType, GroupRequestSchema requestSchema)
	{
		((RequestSchema)requestSchema).Properties.Add(((BuiltInProperties)Group.BuiltInSchema.Properties).Alias);
		((RequestSchema)requestSchema).Properties.Add(((BuiltInProperties)Group.BuiltInSchema.Properties).DisplayName);
		((RequestSchema)requestSchema).Properties.Add(Group.BuiltInSchema.Properties.Description);
		((RequestSchema)requestSchema).Properties.Add(Group.BuiltInSchema.Properties.IsPublic);
		((RequestSchema)requestSchema).Properties.Add(Group.BuiltInSchema.Properties.CreationOptions);
		((RequestSchema)requestSchema).Properties.Add(Group.BuiltInSchema.Properties.TenantInstanceId);
		switch (targetType)
		{
		case "CONVERSATIONS":
			((RequestSchema)requestSchema).Resources.Add("InboxUrl");
			if (!SPKillSwitch.IsActivated(YammerResourceKillSwitch, "11/03/2017", "Get and check YammerResources"))
			{
				((RequestSchema)requestSchema).Properties.Add(Group.BuiltInSchema.Properties.YammerResources);
			}
			break;
		case "CALENDAR":
			((RequestSchema)requestSchema).Resources.Add("CalendarUrl");
			break;
		case "MEMBERS":
			((RequestSchema)requestSchema).Resources.Add("PeopleUrl");
			break;
		case "DOCUMENTS":
			((RequestSchema)requestSchema).Resources.Add("SiteUrl");
			((RequestSchema)requestSchema).Resources.Add("DocumentsUrl");
			break;
		case "NOTEBOOK":
			((RequestSchema)requestSchema).Resources.Add("NotebookUrl");
			((RequestSchema)requestSchema).Resources.Add("SiteUrl");
			break;
		case "TEAM":
			if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.TeamifyV1))
			{
				((RequestSchema)requestSchema).Properties.Add(Group.BuiltInSchema.Properties.TeamsResources);
			}
			break;
		case "SITE":
		case "DETAILS":
		case "PROFILE":
		case "HOME":
			((RequestSchema)requestSchema).Resources.Add("SiteUrl");
			break;
		}
	}

	private static string EnsureTargetType(string targetType)
	{
		targetType = ((!string.IsNullOrEmpty(targetType)) ? targetType.ToUpperInvariant() : "SITE");
		return targetType;
	}

	private string EnsureNotebookRedirectUrl(Group group)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("GroupNotebookRedirection", TaggingUtilities.ReserveTag(6632096u), TaggingUtilities.ReserveTag(6632097u), TaggingUtilities.ReserveTag(6632098u), (SPLogType)0);
		string notebookUrl = GroupSiteManager.GetNotebookUrl(group);
		if (string.IsNullOrEmpty(notebookUrl))
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6632128u), "Group Notebook URL is empty");
			return null;
		}
		sPReliabilityMonitor.Success();
		return notebookUrl;
	}

	private static string GetDocumentsRedirectUrlFromGroup(Group group)
	{
		if (!string.IsNullOrEmpty(group.DocumentsUrl))
		{
			return group.DocumentsUrl;
		}
		if (!string.IsNullOrEmpty(group.SiteUrl))
		{
			return CommonGroupsUtils.GetDocumentsUrl(group.SiteUrl);
		}
		return null;
	}

	private static string GetHomeRedirectUrlFromGroup(Group group)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		string text = null;
		text = group.SiteUrl;
		if (!string.IsNullOrEmpty(text))
		{
			SPSite val = new SPSite(text);
			try
			{
				SPWeb rootWeb = val.RootWeb;
				try
				{
					EnsureGroupHomepage(rootWeb, ((DirectoryObject)group).Id);
				}
				finally
				{
					((IDisposable)rootWeb)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		if (string.IsNullOrEmpty(text))
		{
			text = GetDocumentsRedirectUrlFromGroup(group);
		}
		return text;
	}

	private static string GetPlannerRedirectUrl(Guid groupIdGuid)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("GroupStatusPage.getPlannerRedirectUrlMonitor", TaggingUtilities.ReserveTag(21538062u), TaggingUtilities.ReserveTag(21538063u), TaggingUtilities.ReserveTag(21538064u), (SPLogType)0);
		string result = null;
		if (SPContext.Current != null && SPContext.Current.Web != null)
		{
			string environmentSubtype = null;
			string text = null;
			string text2 = null;
			string text3 = null;
			string text4 = null;
			string a = (TryGetEnvironmentSubtype(SPFarm.Local, out environmentSubtype) ? environmentSubtype : null);
			if (groupIdGuid != Guid.Empty)
			{
				text4 = groupIdGuid.ToString("D");
			}
			if (SPContext.Current.Web.UICulture != null)
			{
				text3 = SPContext.Current.Web.UICulture.Name;
			}
			string text5 = null;
			if (SPContext.Current.Web.CurrentUser != null && !string.IsNullOrEmpty(((SPPrincipal)SPContext.Current.Web.CurrentUser).LoginName))
			{
				text5 = ((SPPrincipal)SPContext.Current.Web.CurrentUser).LoginName;
				if (SPContext.Current.Web.Site.WebApplication.UseClaimsAuthentication && SPClaimProviderManager.IsEncodedClaim(text5))
				{
					SPClaim val = SPClaimProviderManager.Local.DecodeClaim(text5);
					if (val != null)
					{
						text = val.Value;
					}
				}
			}
			if (SPContext.Current.Web.Site != null && SPContext.Current.Web.Site.SiteSubscription != null && SPContext.Current.Web.Site.SiteSubscription.Id != (SPSiteSubscriptionIdentifier)null && SPContext.Current.Web.Site.SiteSubscription.Id.Id != Guid.Empty)
			{
				SPTenantStore val2 = SPTenantStore.TryLoadFromSiteSubscriptionId(SPContext.Current.Web.Site.SiteSubscription.Id.Id, true);
				if (val2 != null)
				{
					text2 = val2.CompanyId.ToString("D");
				}
			}
			if (!string.IsNullOrEmpty(text2) && !string.IsNullOrEmpty(text3) && !string.IsNullOrEmpty(text4) && !string.IsNullOrEmpty(text))
			{
				string text6 = (string.Equals(a, "Edog", StringComparison.OrdinalIgnoreCase) ? "tasks.officeppe.com" : "tasks.office.com");
				result = $"https://{text6}/{text2}/{text3}/Home/Group/{text4}?auth_pvr=OrgId&auth_upn={text}";
				sPReliabilityMonitor.Success();
			}
			else
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(21538065u), "Unable to get planner url");
			}
		}
		return result;
	}

	private static string GetConversationsUrl(Group group, out bool isYammerLink)
	{
		string text = null;
		isYammerLink = false;
		if (group.YammerResources != null && group.YammerResources.Count > 0)
		{
			ULS.SendTraceTag(25294802u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Verbose, "YammerResource serialized content: {0}", string.Join(";", group.YammerResources));
			isYammerLink = true;
			text = group.YammerResources["Yammer.FeedURL"];
		}
		else
		{
			text = group.InboxUrl;
		}
		ULS.SendTraceTag(25294803u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Verbose, "The conversations redirect url: {0}", text);
		return text;
	}

	private static bool TryGetEnvironmentSubtype(SPFarm farm, out string environmentSubtype)
	{
		environmentSubtype = null;
		if ((SPPersistedObject)(object)farm != (SPPersistedObject)null && farm.InitializationSettings != null)
		{
			environmentSubtype = farm.InitializationSettings.GetValue<string>("Deployment_TargetEnvironmentSubtype");
			return true;
		}
		return false;
	}

	private static void EnsureGroupHomepage(SPWeb rootWeb, Guid groupId)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected O, but got Unknown
		ElevatedSiteAndWebProcessor val = null;
		SPReliabilityMonitor provisionGroupHomepageMonitor = new SPReliabilityMonitor("ProvisionGroupHomepageOnDemand", TaggingUtilities.ReserveTag(19248915u), TaggingUtilities.ReserveTag(19248916u), TaggingUtilities.ReserveTag(19248917u), (SPLogType)0);
		try
		{
			SPSite site = rootWeb.Site;
			if (val == null)
			{
				val = (ElevatedSiteAndWebProcessor)delegate(SPSite elevatedGroupSite, SPWeb elevatedWeb, bool refreshSite)
				{
					//IL_00bd: Expected O, but got Unknown
					try
					{
						try
						{
							if (elevatedWeb.Features[SitePagesFeatureId] == null)
							{
								elevatedWeb.Features.Add(SitePagesFeatureId);
							}
						}
						catch (DuplicateNameException ex)
						{
							if (elevatedWeb.Features[SitePagesFeatureId] == null)
							{
								provisionGroupHomepageMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19481942u), ex);
								throw;
							}
						}
						try
						{
							if (elevatedWeb.Features[GroupHomepageFeatureId] == null)
							{
								elevatedWeb.Features.Add(GroupHomepageFeatureId);
							}
						}
						catch (DuplicateNameException ex2)
						{
							if (elevatedWeb.Features[GroupHomepageFeatureId] == null)
							{
								provisionGroupHomepageMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19481943u), ex2);
								throw;
							}
						}
						GroupHomepageFeatureReceiver.SetHomePage(elevatedWeb);
						try
						{
							if (GroupFeatureReceiver.SwitchMasterPageToTeamsite(elevatedWeb))
							{
								elevatedWeb.Update();
							}
						}
						catch (SPException ex3)
						{
							SPException ex4 = ex3;
							if (!(((Exception)(object)ex4).InnerException is COMException))
							{
								throw;
							}
							ULS.SendExceptionTag(20248530u, ULSCat.msoulscat_SPS_UserProfiles, (Exception)(object)ex4, "Switch masterpage.");
						}
						ULS.SendTraceTag(19248918u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "Group homepage provisioned for group " + groupId);
						provisionGroupHomepageMonitor.Success();
					}
					catch (Exception ex5)
					{
						string message = string.Concat("Failed to provision group homepage for group ", groupId, ". ", ex5.ToString());
						provisionGroupHomepageMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19248914u), message);
					}
				};
			}
			CommonUtilities.RunWithElevatedSiteAndWebEx(site, rootWeb, true, false, val);
		}
		finally
		{
			if (provisionGroupHomepageMonitor != null)
			{
				((IDisposable)provisionGroupHomepageMonitor).Dispose();
			}
		}
	}

	private static string GetTeamsRedirectUrl()
	{
		string text = "_layouts/15/groupstatus.aspx?Target=TEAM";
		return SPUrlUtility.CombineUrl(SPContext.Current.Web.Url, text);
	}

	private static string GetProfileRedirectUrlFromGroup(Group group)
	{
		string arg = SPRequestParameterUtility.TryGetValue<string>(HttpContext.Current.Request, "Id");
		string text = $"_layouts/15/me.aspx?g={arg}";
		return SPUrlUtility.CombineUrl(SPContext.Current.Web.Url, text);
	}

	private void HandleSiteLinkingRedirect(Guid siteId, Guid webId)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (siteId == Guid.Empty || webId == Guid.Empty)
		{
			ULS.SendTraceTag(16778648u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "GroupStatusPage: Query string for site linking is invalid.");
			throw new SPException();
		}
		string siteUrl = SiteLinkingManager.GetSiteUrl(siteId, webId);
		RedirectToSite(siteUrl);
	}

	private void RedirectToSite(string redirectUrl)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		if (!string.IsNullOrEmpty(redirectUrl))
		{
			SPUtility.Redirect(redirectUrl, (SPRedirectFlags)1, ((Control)(object)this).Context);
			return;
		}
		ULS.SendTraceTag(4986209u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "GroupStatusPage: redirect URL is null or empty.");
		throw new SPException(StringResourceManager.GetString((LocStringId)8368));
	}

	private static void ProvisionSite(Group group)
	{
		string userLogin = null;
		if (SPKillSwitch.IsActivated(UnifiedGroupResourceManager.GetOwnerFromGroupKillSwitch, "11/14/2017", "Get site creation owner from the group") && SPContext.Current != null && SPContext.Current.Web != null && SPContext.Current.Web.CurrentUser != null && !string.IsNullOrEmpty(((SPPrincipal)SPContext.Current.Web.CurrentUser).LoginName))
		{
			userLogin = ((SPPrincipal)SPContext.Current.Web.CurrentUser).LoginName;
		}
		EnqueueAndUseGroupThreadPoolPreprocessingIfEnabled(group, userLogin);
	}

	private static bool ShouldRedirectToGroupSite(Group group)
	{
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Expected O, but got Unknown
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Expected O, but got Unknown
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Expected O, but got Unknown
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		//IL_028e: Expected O, but got Unknown
		Dictionary<string, object> groupId = new Dictionary<string, object> { 
		{
			"GroupID",
			((DirectoryObject)group).Id
		} };
		using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("GroupStatusPageRedirection", TaggingUtilities.ReserveTag(6361673u), TaggingUtilities.ReserveTag(6361674u), TaggingUtilities.ReserveTag(6361675u), (SPLogType)1, groupId))
		{
			try
			{
				if (string.IsNullOrEmpty(group.SiteUrl))
				{
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6361676u), "Urls are empty", groupId);
					return false;
				}
				if (!SPSite.Exists(new Uri(group.SiteUrl)))
				{
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6361677u), "Group site doesn't exist", groupId);
					return false;
				}
				SPSite val = new SPSite(group.SiteUrl);
				try
				{
					if (!val.RootWeb.Exists)
					{
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6361678u), "Group site doesn't have a root web", groupId);
						return false;
					}
					SPReliabilityMonitor groupIdMonitor = new SPReliabilityMonitor("GroupStatusPage CheckGroupId", TaggingUtilities.ReserveTag(7963106u), TaggingUtilities.ReserveTag(7963107u), TaggingUtilities.ReserveTag(7963136u), (SPLogType)1, groupId);
					try
					{
						GrantAdditionalPermissionsInScope val2 = new GrantAdditionalPermissionsInScope((SPBasePermissions)65536);
						try
						{
							if (IsGroupSiteSetupIncomplete(val))
							{
								UnifiedGroupData val3 = new UnifiedGroupData();
								val3.Id = ((DirectoryObject)group).Id;
								val3.Alias = (((IDirectoryObjectAttribute)((DirectoryObject)group).GetProperty(((BuiltInProperties)Group.BuiltInSchema.Properties).Alias)).IsInitialized ? group.Alias : string.Empty);
								val3.DisplayName = (((IDirectoryObjectAttribute)((DirectoryObject)group).GetProperty(((BuiltInProperties)Group.BuiltInSchema.Properties).DisplayName)).IsInitialized ? group.DisplayName : string.Empty);
								val3.Description = (((IDirectoryObjectAttribute)((DirectoryObject)group).GetProperty(Group.BuiltInSchema.Properties.Description)).IsInitialized ? group.Description : string.Empty);
								val3.IsPublic = !((IDirectoryObjectAttribute)((DirectoryObject)group).GetProperty(Group.BuiltInSchema.Properties.IsPublic)).IsInitialized || group.IsPublic;
								val3.CreationOptions = (((IDirectoryObjectAttribute)((DirectoryObject)group).GetProperty(Group.BuiltInSchema.Properties.CreationOptions)).IsInitialized ? group.CreationOptions : new Collection<string>());
								UnifiedGroupData groupData = val3;
								CommonUtilities.RunWithElevatedSiteAndWebEx(val, val.RootWeb, true, false, (ElevatedSiteAndWebProcessor)delegate(SPSite elevatedGroupSite, SPWeb elevatedWeb, bool refreshSite)
								{
									try
									{
										UnifiedGroupResourceManager.SetupGroupSite(elevatedGroupSite, groupData, (SPUser)null);
										groupIdMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(7963137u), "Group site is missing GroupId property", groupId);
									}
									catch (Exception ex2)
									{
										groupIdMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(7963138u), ex2);
									}
								});
							}
							else
							{
								groupIdMonitor.Success();
							}
						}
						finally
						{
							((IDisposable)val2)?.Dispose();
						}
					}
					finally
					{
						if (groupIdMonitor != null)
						{
							((IDisposable)groupIdMonitor).Dispose();
						}
					}
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
			catch (Exception ex)
			{
				string message = $"GroupStatusPage: exception {ex.Message} when trying to figure out if we should redirect to site page at {ex.StackTrace} .";
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(6361681u), message, groupId);
				return false;
			}
			sPReliabilityMonitor.Success(groupId);
		}
		return true;
	}

	private static bool IsGroupSiteSetupIncomplete(SPSite groupSite)
	{
		if (groupSite.RootWeb.AllProperties.Contains(UnifiedGroupResourceManager.IsSetupGroupSiteCompletePropertyName) && groupSite.RootWeb.AllProperties[UnifiedGroupResourceManager.IsSetupGroupSiteCompletePropertyName] != null)
		{
			return groupSite.RootWeb.AllProperties[UnifiedGroupResourceManager.IsSetupGroupSiteCompletePropertyName].ToString() == "false";
		}
		return false;
	}

	private static void SendExchangeNotification(Group group)
	{
		try
		{
			using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("GroupStatusExchangeNotification", TaggingUtilities.ReserveTag(21878925u), TaggingUtilities.ReserveTag(21878926u), TaggingUtilities.ReserveTag(21878927u), (SPLogType)0);
			IResource resource = ((DirectoryObject)group).GetResource(Group.BuiltInSchema.Resources.InboxUrl);
			Resource val = (Resource)(object)((resource is Resource) ? resource : null);
			val.Provision();
			((DirectoryObject)group).Commit();
			sPReliabilityMonitor.Success();
		}
		catch
		{
		}
	}

	private static bool HasCreationOption(ICollection<string> creationOptions, string optionName)
	{
		if (creationOptions == null)
		{
			return false;
		}
		foreach (string creationOption in creationOptions)
		{
			if (string.Equals(creationOption, optionName, StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
		}
		return false;
	}

	private static void CreateGroupSyncFromWorkItemCallBack(object state)
	{
		CreateGroupCallBackParam createGroupCallBackParam = (CreateGroupCallBackParam)state;
		ULS.SendTraceTag(20199183u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "CreateGroupSyncFromWorkItemCallBack: calling Group Provisioning to create site for workItemType: " + createGroupCallBackParam.WorkItemType.ToString() + " with workItemId: " + createGroupCallBackParam.WorkItemId.ToString() + " for User: " + createGroupCallBackParam.UserLogin);
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("GroupThreadPool", TaggingUtilities.ReserveTag(20480088u), TaggingUtilities.ReserveTag(20480089u), TaggingUtilities.ReserveTag(20480090u), (SPLogType)0);
		try
		{
			int num = -1;
			num = (int)((!(createGroupCallBackParam.WorkItemId != Guid.Empty) || createGroupCallBackParam.WorkItemCollection == null || ((SPBaseCollection)createGroupCallBackParam.WorkItemCollection).Count <= 0 || createGroupCallBackParam.WorkItemCollection[0] == null) ? ((SiteProvisioningManager<UnifiedGroupProvisioningContext>)(object)createGroupCallBackParam.ProvMgr).DequeueAndCreateSite(createGroupCallBackParam.WorkItemType) : ((SiteProvisioningManager<UnifiedGroupProvisioningContext>)(object)createGroupCallBackParam.ProvMgr).CreateSite(createGroupCallBackParam.WorkItemCollection));
			ULS.SendTraceTag(20199184u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "CreateGroupSyncFromWorkItemCallBack: returned from Group Provisioning to create site for workItemType: " + createGroupCallBackParam.WorkItemType.ToString() + " with workItemId: " + createGroupCallBackParam.WorkItemId.ToString() + " for User: " + createGroupCallBackParam.UserLogin + ", result = " + num);
			if (num == 0)
			{
				sPReliabilityMonitor.Success();
			}
			else
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20480091u), "Result [" + num + "] is not zero - workitem already in progress");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(20199185u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "CreateGroupSyncFromWorkItemCallBack: exception from Group Provisioning to create site for workItemType: " + createGroupCallBackParam.WorkItemType.ToString() + " with workItemId: " + createGroupCallBackParam.WorkItemId.ToString() + " for User: " + createGroupCallBackParam.UserLogin + ", Exception = " + ex.ToString());
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20480092u), ex);
		}
	}

	internal static void EnqueueAndUseGroupThreadPoolPreprocessingIfEnabled(Group group, string userLogin)
	{
		EnqueueAndUseGroupThreadPoolPreprocessingIfEnabled(group, userLogin, out var _, out var _);
	}

	internal static void EnqueueAndUseGroupThreadPoolPreprocessingIfEnabled(Group group, string userLogin, out Guid workItemType, out Guid workItemId)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected O, but got Unknown
		workItemType = Guid.Empty;
		workItemId = Guid.Empty;
		userLogin = (string.IsNullOrEmpty(userLogin) ? "" : userLogin);
		UnifiedGroupProvisioningManager val = new UnifiedGroupProvisioningManager(((DirectoryObject)group).Id, ((DirectoryObject)group).DirectorySession.SessionContext.TenantContextId, userLogin);
		try
		{
			CreateGroupCallBackParam createGroupCallBackParam = new CreateGroupCallBackParam
			{
				ProvMgr = val,
				NewGroup = group,
				UserLogin = userLogin,
				WorkItemType = Guid.Empty,
				WorkItemCollection = null,
				WorkItemId = Guid.Empty
			};
			bool flag = BaseSiteProvisioningManager.CheckCombineSiteProvWorkItemEnQDeQ();
			ULS.SendTraceTag(20199186u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "Enqueuing Group Site Creation workItem in the ThreadPool: CombineEnQDeQ = " + flag + " for User = " + userLogin);
			if (flag)
			{
				((SiteProvisioningManager<UnifiedGroupProvisioningContext>)(object)val).CreateWorkItem(out createGroupCallBackParam.WorkItemCollection);
				if (createGroupCallBackParam.WorkItemCollection != null && ((SPBaseCollection)createGroupCallBackParam.WorkItemCollection).Count > 0 && createGroupCallBackParam.WorkItemCollection[0] != null)
				{
					createGroupCallBackParam.WorkItemId = createGroupCallBackParam.WorkItemCollection[0].Id;
					createGroupCallBackParam.WorkItemType = createGroupCallBackParam.WorkItemCollection[0].Type;
					workItemId = createGroupCallBackParam.WorkItemId;
					ThreadPool.QueueUserWorkItem(CreateGroupSyncFromWorkItemCallBack, createGroupCallBackParam);
				}
				else
				{
					ULS.SendTraceTag(20199187u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "Not Enqueuing Group Site Creation in the ThreadPool since a workItem already exists: " + workItemId.ToString() + " for User = " + userLogin);
				}
			}
			else
			{
				((SiteProvisioningManager<UnifiedGroupProvisioningContext>)(object)val).EnqueueWorkItem(isInteractive: true, out workItemType);
				createGroupCallBackParam.WorkItemType = workItemType;
				ThreadPool.QueueUserWorkItem(CreateGroupSyncFromWorkItemCallBack, createGroupCallBackParam);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(20199188u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "Error: Could not enqueue Group Site Creation workItem in the ThreadPool: Exception = " + ex.ToString() + " for User = " + userLogin);
		}
	}
}
