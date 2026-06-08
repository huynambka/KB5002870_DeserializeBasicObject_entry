using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Sharing;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Activities;

[ClientCallableType(ServerTypeId = "7F89078C-7720-4FDE-AD25-2DA924B164D7", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
internal sealed class SPActivityEntity : ActionFacet
{
	private string m_id;

	private ActivityTimeFacet m_times;

	private Principal m_actor;

	private InDocFacet m_inDocFacet;

	private ActionFacet m_actionFacet;

	private ResourceFacet m_resourceFacet;

	private CoalescedFacet m_coalescedFacet;

	[ClientCallable(Name = "id")]
	public string Id => m_id;

	[ClientCallable(Name = "action")]
	public ActionFacet Action => m_actionFacet;

	[ClientCallable(Name = "actor")]
	public Principal Actor => m_actor;

	[ClientCallable(Name = "docDetails")]
	public InDocFacet DocDetails => m_inDocFacet;

	[ClientCallable(Name = "times")]
	public ActivityTimeFacet Times => m_times;

	[ClientCallable(Name = "isCoalesced")]
	public CoalescedFacet Coalesced => m_coalescedFacet;

	[ClientCallable(Name = "resource")]
	public ResourceFacet Resource => m_resourceFacet;

	internal SPActivityEntity(ISPActivity activity, ActivityResource resource = null, ActivityResourceOutputLevel outputLevel = ActivityResourceOutputLevel.Hide)
	{
		m_id = activity.ActivityId;
		m_times = new ActivityTimeFacet();
		m_times.RecordedTime = SPUtility.CreateISO8601DateTimeFromSystemDateTime(activity.RecordedTime);
		DateTime? observedTime = activity.ObservedTime;
		if (observedTime.HasValue)
		{
			m_times.ObservedTime = SPUtility.CreateISO8601DateTimeFromSystemDateTime(observedTime.Value);
		}
		if (activity.IsCoalesced)
		{
			m_coalescedFacet = new CoalescedFacet();
			DateTime? lastRecordedTime = activity.LastRecordedTime;
			if (lastRecordedTime.HasValue)
			{
				m_times.LastRecordedTime = SPUtility.CreateISO8601DateTimeFromSystemDateTime(lastRecordedTime.Value);
			}
			else
			{
				ULS.SendTraceTag(23627668u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Activity Coalesced but have no end time");
			}
		}
		m_actionFacet = new ActionFacet();
		SetAction(m_actionFacet, activity, resource);
		SetAction(this, activity, resource);
		if (activity.IsInDoc)
		{
			m_inDocFacet = new InDocFacet();
			m_inDocFacet.ContentId = activity.InDocContentId;
			m_inDocFacet.NavigationId = activity.InDocNavigationId;
		}
		m_actor = new Principal(activity.ActorUser);
		if (resource != null && outputLevel != ActivityResourceOutputLevel.Hide)
		{
			m_resourceFacet = new ResourceFacet
			{
				ItemUniqueId = resource.UniqueId.ToString(),
				ContentTypeId = resource.ContentTypeId,
				FileSystemObjectType = (resource.IsFolder ? SPFileSystemObjectType.Folder : SPFileSystemObjectType.File),
				Title = resource.Title,
				ServerRelativePath = resource.ServerRelativePath
			};
			if (resource.HaveItemId)
			{
				m_resourceFacet.ItemId = resource.ItemId.ToString();
			}
			if (outputLevel > ActivityResourceOutputLevel.InList)
			{
				m_resourceFacet.ListId = resource.ListId.ToString();
			}
			if (outputLevel == ActivityResourceOutputLevel.Stream)
			{
				m_resourceFacet.WebId = resource.WebId.ToString();
				m_resourceFacet.SiteId = resource.SiteId.ToString();
				m_resourceFacet.OrgId = resource.OrgId.ToString();
			}
		}
	}

	internal static void SetAction(ActionFacet action, ISPActivity activity, ActivityResource resource)
	{
		foreach (SPActivityType activityType in activity.ActivityTypes)
		{
			OutputProperties outputProperties = activity.GetOutputProperties(activityType);
			switch (activityType)
			{
			case SPActivityType.Add:
				action.Create = new CreateFacet();
				break;
			case SPActivityType.Edit:
				action.Edit = new EditFacet();
				break;
			case SPActivityType.ChangeVersion:
				action.Version = new VersionFacet();
				if (activity.UIVersionLabel != null)
				{
					action.Version.NewVersion = activity.UIVersionLabel;
				}
				break;
			case SPActivityType.Rename:
				action.Rename = new RenameFacet();
				if (outputProperties != null)
				{
					action.Rename.OldName = outputProperties("RenameOldName") as string;
				}
				break;
			case SPActivityType.AddComment:
			{
				action.Comment = new GetCommentFacet();
				if (outputProperties == null)
				{
					break;
				}
				object obj = outputProperties("IsReply");
				if (obj != null)
				{
					action.Comment.IsReply = (bool)obj;
				}
				if (outputProperties("CommentAuthor") is ISPActivityUser activityUser)
				{
					action.Comment.ParentAuthor = new Principal(activityUser);
				}
				if (activity is SPActivityObject)
				{
					if (!(outputProperties("CommentSPUserParticipants") is IEnumerable<SPUser> enumerable2) || !enumerable2.Any())
					{
						break;
					}
					action.Comment.Participants = new List<ActivityIdentity>();
					foreach (SPUser item in enumerable2)
					{
						SPUserActivityUser sPUserActivityUser = new SPUserActivityUser(item);
						ActivityIdentity activityIdentity2 = new ActivityIdentity();
						sPUserActivityUser.SetIdentity(activityIdentity2);
						action.Comment.Participants.Add(activityIdentity2);
					}
				}
				else
				{
					if (!(outputProperties("CommentParticipants") is IEnumerable<ISPActivityUser> enumerable3) || !enumerable3.Any())
					{
						break;
					}
					action.Comment.Participants = new List<ActivityIdentity>();
					foreach (SPActivityUser item2 in enumerable3)
					{
						ActivityIdentity activityIdentity3 = new ActivityIdentity();
						item2.SetIdentity(activityIdentity3);
						action.Comment.Participants.Add(activityIdentity3);
					}
				}
				break;
			}
			case SPActivityType.AddAtMention:
				action.Mention = new GetMentionFacet();
				if (outputProperties == null)
				{
					break;
				}
				if (activity is SPActivityObject)
				{
					if (!(outputProperties("MentionSPUserMentionees") is IEnumerable<SPUser> enumerable4) || !enumerable4.Any())
					{
						break;
					}
					action.Mention.Mentionees = new List<ActivityIdentity>();
					foreach (SPUser item3 in enumerable4)
					{
						SPUserActivityUser sPUserActivityUser2 = new SPUserActivityUser(item3);
						ActivityIdentity activityIdentity4 = new ActivityIdentity();
						sPUserActivityUser2.SetIdentity(activityIdentity4);
						action.Mention.Mentionees.Add(activityIdentity4);
					}
				}
				else
				{
					if (!(outputProperties("MentionMentionees") is IEnumerable<ISPActivityUser> enumerable5) || !enumerable5.Any())
					{
						break;
					}
					action.Mention.Mentionees = new List<ActivityIdentity>();
					foreach (SPActivityUser item4 in enumerable5)
					{
						ActivityIdentity activityIdentity5 = new ActivityIdentity();
						item4.SetIdentity(activityIdentity5);
						action.Mention.Mentionees.Add(activityIdentity5);
					}
				}
				break;
			case SPActivityType.DeleteChildItem:
				action.Delete = new DeleteFacet();
				if (outputProperties != null)
				{
					action.Delete.Name = outputProperties("DeleteName") as string;
				}
				break;
			case SPActivityType.Restore:
				action.Restore = new RestoreFacet();
				break;
			case SPActivityType.MoveInto:
				action.Move = new MoveFacet();
				if (outputProperties != null)
				{
					SPResourcePath sPResourcePath2 = outputProperties("MoveIntoFrom") as SPResourcePath;
					if (sPResourcePath2 != null)
					{
						action.Move.From = sPResourcePath2;
					}
				}
				break;
			case SPActivityType.MoveAwayChild:
				action.Move = new MoveFacet();
				if (outputProperties != null)
				{
					SPResourcePath sPResourcePath = outputProperties("MoveAwayChildTo") as SPResourcePath;
					if (sPResourcePath != null)
					{
						action.Move.To = sPResourcePath;
					}
				}
				break;
			case SPActivityType.Share:
			{
				action.Share = new SharingFacet();
				SharingActivityType? sharingActivityType = outputProperties("ShareType") as SharingActivityType?;
				if (sharingActivityType.HasValue)
				{
					action.Share.SharingType = sharingActivityType.Value.ToString();
				}
				if (!(outputProperties("ShareSharedWith") is IEnumerable<ISPActivityUser> enumerable) || !enumerable.Any())
				{
					break;
				}
				action.Share.Recipients = new List<ActivityIdentity>();
				foreach (ISPActivityUser item5 in enumerable)
				{
					ActivityIdentity activityIdentity = new ActivityIdentity();
					item5.SetIdentity(activityIdentity);
					action.Share.Recipients.Add(activityIdentity);
				}
				break;
			}
			case SPActivityType.Checkin:
				action.Checkin = new CheckinFacet();
				break;
			case SPActivityType.Checkout:
				action.Checkout = new CheckoutFacet();
				break;
			case SPActivityType.DiscardCheckout:
				action.DiscardCheckout = new DiscardCheckoutFacet();
				break;
			}
		}
	}

	internal void RemoveFields()
	{
		m_actor = null;
	}
}
