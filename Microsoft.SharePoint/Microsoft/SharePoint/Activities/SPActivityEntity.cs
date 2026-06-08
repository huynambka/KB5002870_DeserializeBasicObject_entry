using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Sharing;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Activities
{
	// Token: 0x02000218 RID: 536
	[ClientCallableType(ServerTypeId = "7F89078C-7720-4FDE-AD25-2DA924B164D7", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal sealed class SPActivityEntity : ActionFacet
	{
		// Token: 0x06001CC6 RID: 7366 RVA: 0x001C5B04 File Offset: 0x001C3D04
		internal SPActivityEntity(ISPActivity activity, ActivityResource resource = null, ActivityResourceOutputLevel outputLevel = ActivityResourceOutputLevel.Hide)
		{
			this.m_id = activity.ActivityId;
			this.m_times = new ActivityTimeFacet();
			this.m_times.RecordedTime = SPUtility.CreateISO8601DateTimeFromSystemDateTime(activity.RecordedTime);
			DateTime? observedTime = activity.ObservedTime;
			if (observedTime != null)
			{
				this.m_times.ObservedTime = SPUtility.CreateISO8601DateTimeFromSystemDateTime(observedTime.Value);
			}
			if (activity.IsCoalesced)
			{
				this.m_coalescedFacet = new CoalescedFacet();
				DateTime? lastRecordedTime = activity.LastRecordedTime;
				if (lastRecordedTime != null)
				{
					this.m_times.LastRecordedTime = SPUtility.CreateISO8601DateTimeFromSystemDateTime(lastRecordedTime.Value);
				}
				else
				{
					ULS.SendTraceTag(23627668U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Activity Coalesced but have no end time");
				}
			}
			this.m_actionFacet = new ActionFacet();
			SPActivityEntity.SetAction(this.m_actionFacet, activity, resource);
			SPActivityEntity.SetAction(this, activity, resource);
			if (activity.IsInDoc)
			{
				this.m_inDocFacet = new InDocFacet();
				this.m_inDocFacet.ContentId = activity.InDocContentId;
				this.m_inDocFacet.NavigationId = activity.InDocNavigationId;
			}
			this.m_actor = new Microsoft.SharePoint.Sharing.Principal(activity.ActorUser);
			if (resource != null && outputLevel != ActivityResourceOutputLevel.Hide)
			{
				this.m_resourceFacet = new ResourceFacet
				{
					ItemUniqueId = resource.UniqueId.ToString(),
					ContentTypeId = resource.ContentTypeId,
					FileSystemObjectType = (resource.IsFolder ? SPFileSystemObjectType.Folder : SPFileSystemObjectType.File),
					Title = resource.Title,
					ServerRelativePath = resource.ServerRelativePath
				};
				if (resource.HaveItemId)
				{
					this.m_resourceFacet.ItemId = resource.ItemId.ToString();
				}
				if (outputLevel > ActivityResourceOutputLevel.InList)
				{
					this.m_resourceFacet.ListId = resource.ListId.ToString();
				}
				if (outputLevel == ActivityResourceOutputLevel.Stream)
				{
					this.m_resourceFacet.WebId = resource.WebId.ToString();
					this.m_resourceFacet.SiteId = resource.SiteId.ToString();
					this.m_resourceFacet.OrgId = resource.OrgId.ToString();
				}
			}
		}

		// Token: 0x06001CC7 RID: 7367 RVA: 0x001C5D38 File Offset: 0x001C3F38
		internal static void SetAction(ActionFacet action, ISPActivity activity, ActivityResource resource)
		{
			foreach (SPActivityType spactivityType in activity.ActivityTypes)
			{
				OutputProperties outputProperties = activity.GetOutputProperties(spactivityType);
				switch (spactivityType)
				{
				case SPActivityType.Add:
					action.Create = new CreateFacet();
					continue;
				case SPActivityType.Edit:
					action.Edit = new EditFacet();
					continue;
				case SPActivityType.DeleteChildItem:
					goto IL_03A5;
				case SPActivityType.Rename:
					action.Rename = new RenameFacet();
					if (outputProperties != null)
					{
						action.Rename.OldName = outputProperties("RenameOldName") as string;
						continue;
					}
					continue;
				case SPActivityType.ChangeVersion:
					action.Version = new VersionFacet();
					if (activity.UIVersionLabel != null)
					{
						action.Version.NewVersion = activity.UIVersionLabel;
						continue;
					}
					continue;
				case SPActivityType.Restore:
					action.Restore = new RestoreFacet();
					continue;
				case SPActivityType.MoveAwayChild:
				{
					action.Move = new MoveFacet();
					if (outputProperties == null)
					{
						continue;
					}
					SPResourcePath spresourcePath = outputProperties("MoveAwayChildTo") as SPResourcePath;
					if (spresourcePath != null)
					{
						action.Move.To = spresourcePath;
						continue;
					}
					continue;
				}
				case SPActivityType.MoveInto:
				{
					action.Move = new MoveFacet();
					if (outputProperties == null)
					{
						continue;
					}
					SPResourcePath spresourcePath2 = outputProperties("MoveIntoFrom") as SPResourcePath;
					if (spresourcePath2 != null)
					{
						action.Move.From = spresourcePath2;
						continue;
					}
					continue;
				}
				case SPActivityType.AddComment:
				{
					action.Comment = new GetCommentFacet();
					if (outputProperties == null)
					{
						continue;
					}
					object obj = outputProperties("IsReply");
					if (obj != null)
					{
						action.Comment.IsReply = (bool)obj;
					}
					ISPActivityUser ispactivityUser = outputProperties("CommentAuthor") as ISPActivityUser;
					if (ispactivityUser != null)
					{
						action.Comment.ParentAuthor = new Microsoft.SharePoint.Sharing.Principal(ispactivityUser);
					}
					if (activity is SPActivityObject)
					{
						IEnumerable<SPUser> enumerable = outputProperties("CommentSPUserParticipants") as IEnumerable<SPUser>;
						if (enumerable == null || !enumerable.Any<SPUser>())
						{
							continue;
						}
						action.Comment.Participants = new List<ActivityIdentity>();
						using (IEnumerator<SPUser> enumerator2 = enumerable.GetEnumerator())
						{
							while (enumerator2.MoveNext())
							{
								SPUser spuser = enumerator2.Current;
								SPUserActivityUser spuserActivityUser = new SPUserActivityUser(spuser);
								ActivityIdentity activityIdentity = new ActivityIdentity();
								spuserActivityUser.SetIdentity(activityIdentity);
								action.Comment.Participants.Add(activityIdentity);
							}
							continue;
						}
					}
					IEnumerable<ISPActivityUser> enumerable2 = outputProperties("CommentParticipants") as IEnumerable<ISPActivityUser>;
					if (enumerable2 == null || !enumerable2.Any<ISPActivityUser>())
					{
						continue;
					}
					action.Comment.Participants = new List<ActivityIdentity>();
					using (IEnumerator<ISPActivityUser> enumerator3 = enumerable2.GetEnumerator())
					{
						while (enumerator3.MoveNext())
						{
							ISPActivityUser ispactivityUser2 = enumerator3.Current;
							SPActivityUser spactivityUser = (SPActivityUser)ispactivityUser2;
							ActivityIdentity activityIdentity2 = new ActivityIdentity();
							spactivityUser.SetIdentity(activityIdentity2);
							action.Comment.Participants.Add(activityIdentity2);
						}
						continue;
					}
					break;
				}
				case SPActivityType.AddAtMention:
					break;
				case SPActivityType.AddHashtag:
				case SPActivityType.DeleteHashtag:
				case SPActivityType.AddCommentOnItem:
				case SPActivityType.AddRevisionSet:
					continue;
				case SPActivityType.Share:
				{
					action.Share = new SharingFacet();
					SharingActivityType? sharingActivityType = outputProperties("ShareType") as SharingActivityType?;
					if (sharingActivityType != null)
					{
						action.Share.SharingType = sharingActivityType.Value.ToString();
					}
					IEnumerable<ISPActivityUser> enumerable3 = outputProperties("ShareSharedWith") as IEnumerable<ISPActivityUser>;
					if (enumerable3 != null && enumerable3.Any<ISPActivityUser>())
					{
						action.Share.Recipients = new List<ActivityIdentity>();
						using (IEnumerator<ISPActivityUser> enumerator4 = enumerable3.GetEnumerator())
						{
							while (enumerator4.MoveNext())
							{
								ISPActivityUser ispactivityUser3 = enumerator4.Current;
								ActivityIdentity activityIdentity3 = new ActivityIdentity();
								ispactivityUser3.SetIdentity(activityIdentity3);
								action.Share.Recipients.Add(activityIdentity3);
							}
							continue;
						}
						goto IL_0533;
					}
					continue;
				}
				case SPActivityType.Checkin:
					goto IL_0533;
				case SPActivityType.Checkout:
					action.Checkout = new CheckoutFacet();
					continue;
				case SPActivityType.DiscardCheckout:
					action.DiscardCheckout = new DiscardCheckoutFacet();
					continue;
				default:
					continue;
				}
				action.Mention = new GetMentionFacet();
				if (outputProperties == null)
				{
					continue;
				}
				if (activity is SPActivityObject)
				{
					IEnumerable<SPUser> enumerable4 = outputProperties("MentionSPUserMentionees") as IEnumerable<SPUser>;
					if (enumerable4 == null || !enumerable4.Any<SPUser>())
					{
						continue;
					}
					action.Mention.Mentionees = new List<ActivityIdentity>();
					using (IEnumerator<SPUser> enumerator5 = enumerable4.GetEnumerator())
					{
						while (enumerator5.MoveNext())
						{
							SPUser spuser2 = enumerator5.Current;
							SPUserActivityUser spuserActivityUser2 = new SPUserActivityUser(spuser2);
							ActivityIdentity activityIdentity4 = new ActivityIdentity();
							spuserActivityUser2.SetIdentity(activityIdentity4);
							action.Mention.Mentionees.Add(activityIdentity4);
						}
						continue;
					}
				}
				IEnumerable<ISPActivityUser> enumerable5 = outputProperties("MentionMentionees") as IEnumerable<ISPActivityUser>;
				if (enumerable5 == null || !enumerable5.Any<ISPActivityUser>())
				{
					continue;
				}
				action.Mention.Mentionees = new List<ActivityIdentity>();
				using (IEnumerator<ISPActivityUser> enumerator6 = enumerable5.GetEnumerator())
				{
					while (enumerator6.MoveNext())
					{
						ISPActivityUser ispactivityUser4 = enumerator6.Current;
						SPActivityUser spactivityUser2 = (SPActivityUser)ispactivityUser4;
						ActivityIdentity activityIdentity5 = new ActivityIdentity();
						spactivityUser2.SetIdentity(activityIdentity5);
						action.Mention.Mentionees.Add(activityIdentity5);
					}
					continue;
				}
				IL_03A5:
				action.Delete = new DeleteFacet();
				if (outputProperties != null)
				{
					action.Delete.Name = outputProperties("DeleteName") as string;
					continue;
				}
				continue;
				IL_0533:
				action.Checkin = new CheckinFacet();
			}
		}

		// Token: 0x170006B2 RID: 1714
		// (get) Token: 0x06001CC8 RID: 7368 RVA: 0x001C634C File Offset: 0x001C454C
		[ClientCallable(Name = "id")]
		public string Id
		{
			get
			{
				return this.m_id;
			}
		}

		// Token: 0x170006B3 RID: 1715
		// (get) Token: 0x06001CC9 RID: 7369 RVA: 0x001C6354 File Offset: 0x001C4554
		[ClientCallable(Name = "action")]
		public ActionFacet Action
		{
			get
			{
				return this.m_actionFacet;
			}
		}

		// Token: 0x170006B4 RID: 1716
		// (get) Token: 0x06001CCA RID: 7370 RVA: 0x001C635C File Offset: 0x001C455C
		[ClientCallable(Name = "actor")]
		public Microsoft.SharePoint.Sharing.Principal Actor
		{
			get
			{
				return this.m_actor;
			}
		}

		// Token: 0x170006B5 RID: 1717
		// (get) Token: 0x06001CCB RID: 7371 RVA: 0x001C6364 File Offset: 0x001C4564
		[ClientCallable(Name = "docDetails")]
		public InDocFacet DocDetails
		{
			get
			{
				return this.m_inDocFacet;
			}
		}

		// Token: 0x170006B6 RID: 1718
		// (get) Token: 0x06001CCC RID: 7372 RVA: 0x001C636C File Offset: 0x001C456C
		[ClientCallable(Name = "times")]
		public ActivityTimeFacet Times
		{
			get
			{
				return this.m_times;
			}
		}

		// Token: 0x170006B7 RID: 1719
		// (get) Token: 0x06001CCD RID: 7373 RVA: 0x001C6374 File Offset: 0x001C4574
		[ClientCallable(Name = "isCoalesced")]
		public CoalescedFacet Coalesced
		{
			get
			{
				return this.m_coalescedFacet;
			}
		}

		// Token: 0x170006B8 RID: 1720
		// (get) Token: 0x06001CCE RID: 7374 RVA: 0x001C637C File Offset: 0x001C457C
		[ClientCallable(Name = "resource")]
		public ResourceFacet Resource
		{
			get
			{
				return this.m_resourceFacet;
			}
		}

		// Token: 0x06001CCF RID: 7375 RVA: 0x001C6384 File Offset: 0x001C4584
		internal void RemoveFields()
		{
			this.m_actor = null;
		}

		// Token: 0x040013AF RID: 5039
		private string m_id;

		// Token: 0x040013B0 RID: 5040
		private ActivityTimeFacet m_times;

		// Token: 0x040013B1 RID: 5041
		private Microsoft.SharePoint.Sharing.Principal m_actor;

		// Token: 0x040013B2 RID: 5042
		private InDocFacet m_inDocFacet;

		// Token: 0x040013B3 RID: 5043
		private ActionFacet m_actionFacet;

		// Token: 0x040013B4 RID: 5044
		private ResourceFacet m_resourceFacet;

		// Token: 0x040013B5 RID: 5045
		private CoalescedFacet m_coalescedFacet;
	}
}
