using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.Activities
{
	// Token: 0x0200026B RID: 619
	internal class CommentActivityProcessor : SPActivityProcessorBase
	{
		// Token: 0x06001F7E RID: 8062 RVA: 0x001D3C18 File Offset: 0x001D1E18
		internal override void Validate(SPActivityObject activityObj)
		{
			bool flag = activityObj.Properties.ContainsKey("ParentAuthor") && activityObj.Properties["ParentAuthor"] != null && !string.IsNullOrEmpty(activityObj.Properties["ParentAuthor"].ToString());
			if (flag && activityObj.Properties.ContainsKey("IsReply") && activityObj.Properties["IsReply"] != null && !(bool)activityObj.Properties["IsReply"])
			{
				throw new SPIncorrectActivityPropertiesException();
			}
			List<SPActivityUser> list = new List<SPActivityUser>();
			List<SPUser> list2 = null;
			if (flag)
			{
				ActivityClientIdentity activityClientIdentity = (ActivityClientIdentity)activityObj.Properties["ParentAuthor"];
				if (activityClientIdentity != null)
				{
					if (!SPKillSwitch.IsActivated(SPActivityProcessorBase.killSwitchValidateClientIdentitiesResource, "7/14/2017", "Use ActivityResource to ValidateClientIdentities"))
					{
						list = ActivityUtils.ValidateActivityClientIdentities(activityObj.Resource, new ActivityClientIdentity[] { activityClientIdentity }, SPActivityAccessor.SPActivityPeopleTypeSQL.CommentAuthor, out list2);
					}
					else
					{
						list = ActivityUtils.ValidateActivityClientIdentities(activityObj.Item, new ActivityClientIdentity[] { activityClientIdentity }, SPActivityAccessor.SPActivityPeopleTypeSQL.CommentAuthor, out list2);
					}
				}
			}
			if (activityObj.Properties.ContainsKey("Participants"))
			{
				ActivityClientIdentity[] array = activityObj.Properties["Participants"] as ActivityClientIdentity[];
				if (array != null && array.Any<ActivityClientIdentity>())
				{
					if (!SPKillSwitch.IsActivated(SPActivityProcessorBase.killSwitchValidateClientIdentitiesResource, "7/14/2017", "Use ActivityResource to ValidateClientIdentities"))
					{
						list.AddRange(ActivityUtils.ValidateActivityClientIdentities(activityObj.Resource, array, SPActivityAccessor.SPActivityPeopleTypeSQL.CommentParticipant, out list2));
					}
					else
					{
						list.AddRange(ActivityUtils.ValidateActivityClientIdentities(activityObj.File.Item, array, SPActivityAccessor.SPActivityPeopleTypeSQL.CommentParticipant, out list2));
					}
				}
			}
			if (list.Count > 0)
			{
				activityObj.Properties.Add("Audience", list);
				activityObj.Properties.Add("ValidatedUsers", list2);
			}
			if (ActivityUtils.ValidateAction(activityObj.ContentAction) != ContentActions.Create)
			{
				activityObj.ShouldNotRecord = true;
			}
		}

		// Token: 0x06001F7F RID: 8063 RVA: 0x001D3E00 File Offset: 0x001D2000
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

		// Token: 0x06001F80 RID: 8064 RVA: 0x001D3E7C File Offset: 0x001D207C
		internal override bool SkipNotification(SPActivityObject activityObj)
		{
			ContentActions? contentActions = ActivityUtils.ValidateAction(activityObj.ContentAction);
			INotificationFilter notificationFilter = new SPFileNoticationFilter();
			bool flag = contentActions != ContentActions.Create;
			if (activityObj.Item != null)
			{
				flag = flag || notificationFilter.FilterOutNotification(activityObj.Item);
			}
			if (flag)
			{
				ULS.SendTraceTag(22950917U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "CommentActivityProcessor.SkipNotification: Skipping notifications is true for activity {0}", new object[] { activityObj.RequestId });
				return true;
			}
			return false;
		}

		// Token: 0x06001F81 RID: 8065 RVA: 0x001D3F18 File Offset: 0x001D2118
		internal override object GetOutputProperty(SPActivityObject activityObj, string key)
		{
			if (key != null)
			{
				if (!(key == "IsReply"))
				{
					if (!(key == "CommentAuthor"))
					{
						if (!(key == "CommentParticipants"))
						{
							if (key == "CommentSPUserParticipants")
							{
								if (activityObj.Properties.ContainsKey("ValidatedUsers"))
								{
									return activityObj.Properties["ValidatedUsers"] as List<SPUser>;
								}
							}
						}
						else if (activityObj.Properties.ContainsKey("Audience"))
						{
							List<SPActivityUser> list = activityObj.Properties["Audience"] as List<SPActivityUser>;
							if (list != null)
							{
								return list.Where<SPActivityUser>((SPActivityUser x) => x.PeopleType == SPActivityAccessor.SPActivityPeopleTypeSQL.CommentParticipant);
							}
						}
					}
					else if (activityObj.Properties.ContainsKey("Audience"))
					{
						List<SPActivityUser> list2 = activityObj.Properties["Audience"] as List<SPActivityUser>;
						if (list2 != null)
						{
							return list2.Find((SPActivityUser x) => x.PeopleType == SPActivityAccessor.SPActivityPeopleTypeSQL.CommentAuthor);
						}
					}
				}
				else if (activityObj.Properties.ContainsKey("IsReply"))
				{
					return (bool)activityObj.Properties["IsReply"];
				}
			}
			ULS.SendTraceTag(23627679U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "CommentActivityProcessor.GetOutputProperty asked for {0} haven't found value returning null", new object[] { key });
			return null;
		}
	}
}
