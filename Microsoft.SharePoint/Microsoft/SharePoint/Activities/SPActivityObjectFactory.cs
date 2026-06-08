using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Diagnostics;
using Newtonsoft.Json.Linq;

namespace Microsoft.SharePoint.Activities
{
	// Token: 0x0200025A RID: 602
	internal static class SPActivityObjectFactory
	{
		// Token: 0x06001EDE RID: 7902 RVA: 0x001D2044 File Offset: 0x001D0244
		public static SPActivityObject CreateSPActivityObject(SPActivityRequest activityRequest, SPListItem spListItem)
		{
			if (activityRequest == null)
			{
				throw new ArgumentNullException("activityRequest");
			}
			if (spListItem == null)
			{
				throw new ArgumentNullException("spListItem");
			}
			SPActivityObject spactivityObject = new SPActivityObject(spListItem, activityRequest.Id, activityRequest.Created, activityRequest.ContentId, activityRequest.ContentAction, activityRequest.NavigationId);
			spactivityObject.Actor = spListItem.Web.CurrentUser;
			if (activityRequest.Comment != null)
			{
				spactivityObject.Properties.Add("AddComment", SPActivityType.AddComment);
				spactivityObject.Properties.Add("CommentText", activityRequest.Comment.CommentText);
				spactivityObject.Properties.Add("ParentAuthor", activityRequest.Comment.ParentAuthor);
				spactivityObject.Properties.Add("Participants", activityRequest.Comment.Participants);
				spactivityObject.Properties.Add("IsReply", activityRequest.Comment.ParentAuthor != null);
			}
			if (activityRequest.Mention != null)
			{
				spactivityObject.Properties.Add("AddAtMention", SPActivityType.AddAtMention);
				spactivityObject.Properties.Add("Mentionees", activityRequest.Mention.Mentionees);
			}
			return spactivityObject;
		}

		// Token: 0x06001EDF RID: 7903 RVA: 0x001D2178 File Offset: 0x001D0378
		public static SPActivityObject CreateSPActivityObject(SPActivityRequest activityRequest, ActivityResource resource, ISPActivityUser user)
		{
			if (activityRequest == null)
			{
				throw new ArgumentNullException("activityRequest");
			}
			if (resource == null)
			{
				throw new ArgumentNullException("resource");
			}
			SPActivityObject spactivityObject = new SPActivityObject(resource, false);
			spactivityObject.RequestId = activityRequest.Id.ToString();
			spactivityObject.Created = activityRequest.Created;
			spactivityObject.ContentId = activityRequest.ContentId;
			spactivityObject.ContentAction = activityRequest.ContentAction;
			spactivityObject.NavigationId = activityRequest.NavigationId;
			spactivityObject.ActorActivityUser = user;
			if (activityRequest.Comment != null)
			{
				spactivityObject.Properties.Add("AddComment", SPActivityType.AddComment);
				spactivityObject.Properties.Add("CommentText", activityRequest.Comment.CommentText);
				spactivityObject.Properties.Add("ParentAuthor", activityRequest.Comment.ParentAuthor);
				spactivityObject.Properties.Add("Participants", activityRequest.Comment.Participants);
				spactivityObject.Properties.Add("IsReply", activityRequest.Comment.ParentAuthor != null);
			}
			if (activityRequest.Mention != null)
			{
				spactivityObject.Properties.Add("AddAtMention", SPActivityType.AddAtMention);
				spactivityObject.Properties.Add("Mentionees", activityRequest.Mention.Mentionees);
			}
			return spactivityObject;
		}

		// Token: 0x06001EE0 RID: 7904 RVA: 0x001D22D0 File Offset: 0x001D04D0
		public static SPActivityObject CreateSPActivityObject(JToken wopiActivity, SPListItem spListItem)
		{
			SPActivityObject spactivityObject = new SPActivityObject(spListItem, true);
			try
			{
				if (wopiActivity == null)
				{
					throw new ArgumentNullException("wopiActivity");
				}
				if (spListItem == null)
				{
					throw new ArgumentNullException("spListItem");
				}
				spactivityObject.Actor = spListItem.Web.CurrentUser;
				SPFile file = spListItem.File;
				if (file == null)
				{
					throw new ArgumentNullException("spFile");
				}
				SPWopiActivity.ParseWopiActivity(spactivityObject, wopiActivity, file);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(22688647U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "CreateSPActivityObject - failed to create activity object: {0}", new object[] { ex });
			}
			return spactivityObject;
		}

		// Token: 0x06001EE1 RID: 7905 RVA: 0x001D2368 File Offset: 0x001D0568
		internal static SPActivityObject CreateSPSharingActivityObject(SPListItem spListItem, List<SPUser> internalShareWithPeople, List<string> externalShareWithPeople, SharingActivityType sharingType, Guid? shareId = null)
		{
			SPActivityObject spactivityObject = new SPActivityObject(spListItem, false);
			spactivityObject.Actor = spListItem.Web.CurrentUser;
			SharingActivityProcessor.SetSharingProperties(spactivityObject, internalShareWithPeople, externalShareWithPeople, sharingType, shareId);
			return spactivityObject;
		}
	}
}
