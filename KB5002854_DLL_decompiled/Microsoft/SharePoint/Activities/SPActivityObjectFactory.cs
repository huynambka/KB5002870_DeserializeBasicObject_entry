using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Diagnostics;
using Newtonsoft.Json.Linq;

namespace Microsoft.SharePoint.Activities;

internal static class SPActivityObjectFactory
{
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
		SPActivityObject sPActivityObject = new SPActivityObject(spListItem, activityRequest.Id, activityRequest.Created, activityRequest.ContentId, activityRequest.ContentAction, activityRequest.NavigationId);
		sPActivityObject.Actor = spListItem.Web.CurrentUser;
		if (activityRequest.Comment != null)
		{
			sPActivityObject.Properties.Add("AddComment", SPActivityType.AddComment);
			sPActivityObject.Properties.Add("CommentText", activityRequest.Comment.CommentText);
			sPActivityObject.Properties.Add("ParentAuthor", activityRequest.Comment.ParentAuthor);
			sPActivityObject.Properties.Add("Participants", activityRequest.Comment.Participants);
			sPActivityObject.Properties.Add("IsReply", activityRequest.Comment.ParentAuthor != null);
		}
		if (activityRequest.Mention != null)
		{
			sPActivityObject.Properties.Add("AddAtMention", SPActivityType.AddAtMention);
			sPActivityObject.Properties.Add("Mentionees", activityRequest.Mention.Mentionees);
		}
		return sPActivityObject;
	}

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
		SPActivityObject sPActivityObject = new SPActivityObject(resource);
		sPActivityObject.RequestId = activityRequest.Id.ToString();
		sPActivityObject.Created = activityRequest.Created;
		sPActivityObject.ContentId = activityRequest.ContentId;
		sPActivityObject.ContentAction = activityRequest.ContentAction;
		sPActivityObject.NavigationId = activityRequest.NavigationId;
		sPActivityObject.ActorActivityUser = user;
		if (activityRequest.Comment != null)
		{
			sPActivityObject.Properties.Add("AddComment", SPActivityType.AddComment);
			sPActivityObject.Properties.Add("CommentText", activityRequest.Comment.CommentText);
			sPActivityObject.Properties.Add("ParentAuthor", activityRequest.Comment.ParentAuthor);
			sPActivityObject.Properties.Add("Participants", activityRequest.Comment.Participants);
			sPActivityObject.Properties.Add("IsReply", activityRequest.Comment.ParentAuthor != null);
		}
		if (activityRequest.Mention != null)
		{
			sPActivityObject.Properties.Add("AddAtMention", SPActivityType.AddAtMention);
			sPActivityObject.Properties.Add("Mentionees", activityRequest.Mention.Mentionees);
		}
		return sPActivityObject;
	}

	public static SPActivityObject CreateSPActivityObject(JToken wopiActivity, SPListItem spListItem)
	{
		SPActivityObject sPActivityObject = new SPActivityObject(spListItem);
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
			sPActivityObject.Actor = spListItem.Web.CurrentUser;
			SPFile file = spListItem.File;
			if (file == null)
			{
				throw new ArgumentNullException("spFile");
			}
			SPWopiActivity.ParseWopiActivity(sPActivityObject, wopiActivity, file);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(22688647u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "CreateSPActivityObject - failed to create activity object: {0}", ex);
		}
		return sPActivityObject;
	}

	internal static SPActivityObject CreateSPSharingActivityObject(SPListItem spListItem, List<SPUser> internalShareWithPeople, List<string> externalShareWithPeople, SharingActivityType sharingType, Guid? shareId = null)
	{
		SPActivityObject sPActivityObject = new SPActivityObject(spListItem, emptyExternalProps: false);
		sPActivityObject.Actor = spListItem.Web.CurrentUser;
		SharingActivityProcessor.SetSharingProperties(sPActivityObject, internalShareWithPeople, externalShareWithPeople, sharingType, shareId);
		return sPActivityObject;
	}
}
