using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.Activities;

internal class CommentActivityProcessor : SPActivityProcessorBase
{
	internal override void Validate(SPActivityObject activityObj)
	{
		bool flag = activityObj.Properties.ContainsKey("ParentAuthor") && activityObj.Properties["ParentAuthor"] != null && !string.IsNullOrEmpty(activityObj.Properties["ParentAuthor"].ToString());
		if (flag && activityObj.Properties.ContainsKey("IsReply") && activityObj.Properties["IsReply"] != null && !(bool)activityObj.Properties["IsReply"])
		{
			throw new SPIncorrectActivityPropertiesException();
		}
		List<SPActivityUser> list = new List<SPActivityUser>();
		List<SPUser> validatedSPUserList = null;
		if (flag)
		{
			ActivityClientIdentity activityClientIdentity = (ActivityClientIdentity)activityObj.Properties["ParentAuthor"];
			if (activityClientIdentity != null)
			{
				list = (SPKillSwitch.IsActivated(SPActivityProcessorBase.killSwitchValidateClientIdentitiesResource, "7/14/2017", "Use ActivityResource to ValidateClientIdentities") ? ActivityUtils.ValidateActivityClientIdentities(activityObj.Item, new ActivityClientIdentity[1] { activityClientIdentity }, SPActivityAccessor.SPActivityPeopleTypeSQL.CommentAuthor, out validatedSPUserList) : ActivityUtils.ValidateActivityClientIdentities(activityObj.Resource, new ActivityClientIdentity[1] { activityClientIdentity }, SPActivityAccessor.SPActivityPeopleTypeSQL.CommentAuthor, out validatedSPUserList));
			}
		}
		if (activityObj.Properties.ContainsKey("Participants") && activityObj.Properties["Participants"] is ActivityClientIdentity[] array && array.Any())
		{
			if (!SPKillSwitch.IsActivated(SPActivityProcessorBase.killSwitchValidateClientIdentitiesResource, "7/14/2017", "Use ActivityResource to ValidateClientIdentities"))
			{
				list.AddRange(ActivityUtils.ValidateActivityClientIdentities(activityObj.Resource, array, SPActivityAccessor.SPActivityPeopleTypeSQL.CommentParticipant, out validatedSPUserList));
			}
			else
			{
				list.AddRange(ActivityUtils.ValidateActivityClientIdentities(activityObj.File.Item, array, SPActivityAccessor.SPActivityPeopleTypeSQL.CommentParticipant, out validatedSPUserList));
			}
		}
		if (list.Count > 0)
		{
			activityObj.Properties.Add("Audience", list);
			activityObj.Properties.Add("ValidatedUsers", validatedSPUserList);
		}
		ContentActions? contentActions = ActivityUtils.ValidateAction(activityObj.ContentAction);
		ContentActions? contentActions2 = contentActions;
		if (contentActions2.GetValueOrDefault() != ContentActions.Create || !contentActions2.HasValue)
		{
			activityObj.ShouldNotRecord = true;
		}
	}

	internal override void SetActivityClientProps(SPActivityObject activityObj, SPActivityClient activityClient)
	{
		if (activityObj.Properties.ContainsKey("IsReply"))
		{
			activityClient.Int0 = (((bool)activityObj.Properties["IsReply"]) ? 1 : 0);
		}
		else
		{
			activityClient.Int0 = 0;
		}
		activityClient.Audience = (activityObj.Properties.ContainsKey("Audience") ? ((List<SPActivityUser>)activityObj.Properties["Audience"]) : null);
	}

	internal override bool SkipNotification(SPActivityObject activityObj)
	{
		ContentActions? contentActions = ActivityUtils.ValidateAction(activityObj.ContentAction);
		INotificationFilter notificationFilter = new SPFileNoticationFilter();
		ContentActions? contentActions2 = contentActions;
		bool flag = contentActions2.GetValueOrDefault() != ContentActions.Create || !contentActions2.HasValue;
		if (activityObj.Item != null)
		{
			flag = flag || notificationFilter.FilterOutNotification(activityObj.Item);
		}
		if (flag)
		{
			ULS.SendTraceTag(22950917u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "CommentActivityProcessor.SkipNotification: Skipping notifications is true for activity {0}", activityObj.RequestId);
			return true;
		}
		return false;
	}

	internal override object GetOutputProperty(SPActivityObject activityObj, string key)
	{
		switch (key)
		{
		case "IsReply":
			if (activityObj.Properties.ContainsKey("IsReply"))
			{
				return (bool)activityObj.Properties["IsReply"];
			}
			break;
		case "CommentAuthor":
			if (activityObj.Properties.ContainsKey("Audience") && activityObj.Properties["Audience"] is List<SPActivityUser> list)
			{
				return list.Find((SPActivityUser x) => x.PeopleType == SPActivityAccessor.SPActivityPeopleTypeSQL.CommentAuthor);
			}
			break;
		case "CommentParticipants":
			if (activityObj.Properties.ContainsKey("Audience") && activityObj.Properties["Audience"] is List<SPActivityUser> source)
			{
				return source.Where((SPActivityUser x) => x.PeopleType == SPActivityAccessor.SPActivityPeopleTypeSQL.CommentParticipant);
			}
			break;
		case "CommentSPUserParticipants":
			if (activityObj.Properties.ContainsKey("ValidatedUsers"))
			{
				return activityObj.Properties["ValidatedUsers"] as List<SPUser>;
			}
			break;
		}
		ULS.SendTraceTag(23627679u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "CommentActivityProcessor.GetOutputProperty asked for {0} haven't found value returning null", key);
		return null;
	}
}
