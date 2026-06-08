using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.FileServices.SitesApi;
using Microsoft.FileServices.StsomWrappers;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Activities;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.FileServices;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "activityEntity", EntityKeyPropertyNames = "Id", RequiredRight = ResourceRight.None, ServerTypeId = "E103FFE0-F0E3-403C-897F-C4723D0B96AA", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
internal sealed class ActivityEntity
{
	private string m_id;

	private ActivityTimeFacet m_times;

	private string m_relativeTime;

	private IdentitySet m_actor;

	private InDocFacet m_inDocFacet;

	private ActionFacet m_actionFacet;

	private FileSystemItem m_driveItem;

	private ListItem m_listItem;

	private string m_driveItemId;

	private readonly ISPListWrapper m_listWrapper;

	private readonly ISPListItemWrapper m_listItemWrapper;

	private readonly ISPSiteWrapper m_siteWrapper;

	private readonly ISPWebWrapper m_webWrapper;

	private static readonly Guid GetSharePointRelativeTimeKillSwitch = Guid.Parse("{C3A3831C-D4CA-4182-B3A0-C9716C301E06}");

	private static readonly Guid GetDriveIemIdKillSwitch = Guid.Parse("{25B71683-31D9-4391-B802-18D2794C2828}");

	[ClientCallableProperty(Name = "id", RequiredRight = ResourceRight.None, SetProperty = false)]
	public string Id => m_id;

	[ClientCallableProperty(Name = "action", RequiredRight = ResourceRight.None, SetProperty = false)]
	public ActionFacet Action => m_actionFacet;

	[ClientCallableProperty(Name = "actor", RequiredRight = ResourceRight.None, SetProperty = false)]
	public IdentitySet Actor => m_actor;

	[ClientCallableProperty(Name = "driveItemId", RequiredRight = ResourceRight.None, SetProperty = false)]
	public string DriveItemId => m_driveItemId;

	[ClientCallableProperty(Name = "docDetails", RequiredRight = ResourceRight.None, SetProperty = false)]
	public InDocFacet DocDetails => m_inDocFacet;

	[ClientCallableProperty(Name = "times", RequiredRight = ResourceRight.None, SetProperty = false)]
	public ActivityTimeFacet Times => m_times;

	[ClientCallableInstanceAnnotation("sharePoint", "localizedRelativeTime", "SharePoint specific Data - localizedRelativeTime", "oneDrive.activityEntity")]
	public string RelativeTime => m_relativeTime;

	[ClientCallableProperty(Name = "driveItem", RequiredRight = ResourceRight.None, SetProperty = false)]
	public FileSystemItem DriveItem => m_driveItem;

	[ClientCallableProperty(Name = "listItem", RequiredRight = ResourceRight.None, SetProperty = false)]
	public ListItem ListItem => m_listItem;

	private static IdentitySet GetIdentitySet(SPActivityUser activityUser)
	{
		IdentitySet identitySet = new IdentitySet();
		identitySet.User = new Identity();
		if (activityUser != null)
		{
			identitySet.User.Email = activityUser.Email;
			identitySet.User.Name = activityUser.Title;
			if (!string.IsNullOrWhiteSpace(activityUser.LoginName))
			{
				if (SPClaimEncodingManager.IsEncodedClaim(activityUser.LoginName))
				{
					SPClaim val = SPClaimEncodingManager.DecodeClaim(activityUser.LoginName);
					identitySet.User.UserPrincipalName = val.Value;
				}
				if (SPContext.Current != null && SPContext.Current.Web != null && SPContext.Current.Web.CurrentUser != null)
				{
					string loginName = ((SPPrincipal)SPContext.Current.Web.CurrentUser).LoginName;
					if (!string.IsNullOrWhiteSpace(loginName) && loginName.Equals(activityUser.LoginName, StringComparison.InvariantCultureIgnoreCase))
					{
						identitySet.User.Self = new SelfFacet();
					}
				}
			}
		}
		return identitySet;
	}

	private static string GetSharePointRelativeTime(DateTime activityTime, SPWeb currentWeb)
	{
		string result = null;
		if (currentWeb != null)
		{
			result = ((SPContext.Current == null) ? SPRelativeDateTime.GetRelativeDateTimeJavaScriptString(currentWeb, DateTime.UtcNow, currentWeb.RegionalSettings.TimeZone.UTCToLocalTime(activityTime), true) : SPRelativeDateTime.GetRelativeDateTimeJavaScriptString(currentWeb, DateTime.UtcNow, SPContext.Current.RegionalSettings.TimeZone.UTCToLocalTime(activityTime), true));
		}
		return result;
	}

	private static string GetObjectType(SPActivity spActivity)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		SPFileSystemObjectType val = (SPFileSystemObjectType)(spActivity.Int0.HasValue ? spActivity.Int0.Value : (-1));
		return ((object)val).ToString();
	}

	internal ActivityEntity()
	{
	}

	internal ActivityEntity(SPActivity spActivity, SPListItem listItem = null, ActivityQueryScope scope = (ActivityQueryScope)0, SPWeb currentWeb = null)
	{
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Invalid comparison between Unknown and I4
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Expected I4, but got Unknown
		//IL_0660: Unknown result type (might be due to invalid IL or missing references)
		//IL_0666: Unknown result type (might be due to invalid IL or missing references)
		//IL_0668: Invalid comparison between Unknown and I4
		//IL_06b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_06bd: Invalid comparison between Unknown and I4
		m_id = ((object)spActivity.Token).ToString();
		m_times = new ActivityTimeFacet();
		m_times.RecordedTime = SPUtility.CreateISO8601DateTimeFromSystemDateTime(spActivity.Time);
		if (!FeatureHelper.Instance.IsKilled(GetSharePointRelativeTimeKillSwitch, "02/22/2018", "GetSharePointRelativeTimeKillSwitch") && currentWeb != null)
		{
			m_relativeTime = GetSharePointRelativeTime(spActivity.Time, currentWeb);
		}
		if (!FeatureHelper.Instance.IsKilled(GetDriveIemIdKillSwitch, "02/22/2018", "Colab: GetDriveIemIdKillSwitch") && listItem != null && (int)scope == 4)
		{
			m_driveItemId = FileServiceHelper.EncodeId(listItem.Web.Site.ID, listItem.Web.ID, listItem.UniqueId);
		}
		m_actionFacet = new ActionFacet();
		foreach (SPActivityType activityType in spActivity.ActivityTypes)
		{
			SPActivityType val = activityType;
			switch (val - 1)
			{
			case 0:
				m_actionFacet.Create = new CreateFacet();
				break;
			case 1:
				m_actionFacet.Edit = new EditFacet();
				if (spActivity.ExternalTime.HasValue)
				{
					m_times.LastRecordedTime = SPUtility.CreateISO8601DateTimeFromSystemDateTime(spActivity.ExternalTime.Value);
				}
				break;
			case 4:
				m_actionFacet.Version = new VersionFacet();
				m_actionFacet.Version.NewVersion = spActivity.UIVersionLabel;
				break;
			case 3:
				m_actionFacet.Rename = new RenameFacet();
				m_actionFacet.Rename.OldName = spActivity.Text0;
				break;
			case 8:
			{
				m_actionFacet.Comment = new CommentFacet();
				if (spActivity.Int0 == 1)
				{
					m_actionFacet.Comment.IsReply = true;
				}
				SPActivityUser val2 = spActivity.Audience.Find((SPActivityUser x) => (int)x.PeopleType == 1);
				if (val2 != null)
				{
					m_actionFacet.Comment.ParentAuthor = GetIdentitySet(val2);
				}
				IEnumerable<SPActivityUser> enumerable2 = spActivity.Audience.Where((SPActivityUser x) => (int)x.PeopleType == 2);
				if (enumerable2.Any())
				{
					m_actionFacet.Comment.Participants = new List<IdentitySet>();
					foreach (SPActivityUser item in enumerable2)
					{
						m_actionFacet.Comment.Participants.Add(GetIdentitySet(item));
					}
				}
				if (spActivity.ExternalTime.HasValue)
				{
					m_times.ObservedTime = SPUtility.CreateISO8601DateTimeFromSystemDateTime(spActivity.ExternalTime.Value);
				}
				m_inDocFacet = new InDocFacet();
				m_inDocFacet.ContentId = spActivity.ClientContentId;
				m_inDocFacet.NavigationId = spActivity.NavigationId;
				break;
			}
			case 9:
			{
				m_actionFacet.Mention = new MentionFacet();
				IEnumerable<SPActivityUser> enumerable3 = spActivity.Audience.Where((SPActivityUser x) => (int)x.PeopleType == 4);
				if (enumerable3.Any())
				{
					m_actionFacet.Mention.Mentionees = new List<IdentitySet>();
					foreach (SPActivityUser item2 in enumerable3)
					{
						m_actionFacet.Mention.Mentionees.Add(GetIdentitySet(item2));
					}
				}
				if (spActivity.ExternalTime.HasValue)
				{
					m_times.ObservedTime = SPUtility.CreateISO8601DateTimeFromSystemDateTime(spActivity.ExternalTime.Value);
				}
				m_inDocFacet = new InDocFacet();
				m_inDocFacet.ContentId = spActivity.ClientContentId;
				m_inDocFacet.NavigationId = spActivity.NavigationId;
				break;
			}
			case 2:
				m_actionFacet.Delete = new DeleteFacet();
				m_actionFacet.Delete.Name = spActivity.Text0;
				m_actionFacet.Delete.ObjectType = GetObjectType(spActivity);
				break;
			case 5:
				m_actionFacet.Restore = new RestoreFacet();
				break;
			case 6:
				m_actionFacet.Move = new MoveFacet();
				m_actionFacet.Move.To = ((spActivity.Url0 != null) ? SPResourcePath.FromDecodedUrl(spActivity.Url0).DecodedUrl : null);
				m_actionFacet.Move.ObjectType = GetObjectType(spActivity);
				break;
			case 7:
				m_actionFacet.Move = new MoveFacet();
				m_actionFacet.Move.From = ((spActivity.Url0 != null) ? SPResourcePath.FromDecodedUrl(spActivity.Url0).DecodedUrl : null);
				m_actionFacet.Move.ObjectType = GetObjectType(spActivity);
				break;
			case 12:
			{
				m_actionFacet.Share = new SharingFacet();
				IEnumerable<SPActivityUser> enumerable = spActivity.Audience.Where((SPActivityUser x) => (int)x.PeopleType == 8);
				if (!enumerable.Any())
				{
					break;
				}
				m_actionFacet.Share.Recipients = new List<IdentitySet>();
				foreach (SPActivityUser item3 in enumerable)
				{
					m_actionFacet.Share.Recipients.Add(GetIdentitySet(item3));
				}
				break;
			}
			case 15:
				m_actionFacet.Checkin = new CheckinFacet();
				break;
			case 16:
				m_actionFacet.Checkout = new CheckoutFacet();
				break;
			case 17:
				m_actionFacet.DiscardCheckout = new DiscardCheckoutFacet();
				break;
			}
		}
		m_actor = GetIdentitySet(spActivity.Actor);
		if (listItem == null || (int)scope == 0 || (int)scope == 4)
		{
			return;
		}
		m_siteWrapper = new SPSiteWrapper(listItem.Web.Site);
		m_webWrapper = new SPWebWrapper(listItem.Web);
		m_listWrapper = new SPListWrapper(listItem.ParentList);
		m_listItemWrapper = new SPListItemWrapper(listItem);
		if ((int)listItem.ParentList.BaseType == 1)
		{
			m_listItem = null;
			Drive drive = new Drive(m_siteWrapper, m_webWrapper, m_listWrapper, isDefault: false);
			try
			{
				SPList wrappedList = ((SPListWrapper)m_listWrapper).WrappedList;
				SPListItem wrappedListItem = ((SPListItemWrapper)m_listItemWrapper).WrappedListItem;
				m_driveItem = FileServiceHelper.FileSystemItemFromListItem(drive, wrappedList, wrappedListItem, FileServiceHelper.GetStandardId(wrappedListItem, FileSystemItemIdType.CompositeId, null), isRoot: false, null);
				return;
			}
			catch (Exception)
			{
				drive?.Dispose();
				throw;
			}
		}
		m_driveItem = null;
		Site site = new Site(useLegacyBetaBehavior: false, m_siteWrapper, m_webWrapper);
		List list = new List(site, m_listWrapper);
		m_listItem = new ListItem(list, m_listItemWrapper);
	}
}
