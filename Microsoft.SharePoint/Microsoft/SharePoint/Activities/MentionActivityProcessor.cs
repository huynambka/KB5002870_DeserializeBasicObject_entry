using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.Activities
{
	// Token: 0x0200026C RID: 620
	internal class MentionActivityProcessor : SPActivityProcessorBase
	{
		// Token: 0x06001F85 RID: 8069 RVA: 0x001D4098 File Offset: 0x001D2298
		internal override void Validate(SPActivityObject activityObj)
		{
			if (!activityObj.Properties.ContainsKey("Mentionees"))
			{
				throw new SPNoMentioneeException();
			}
			List<SPUser> list = null;
			ActivityClientIdentity[] array = activityObj.Properties["Mentionees"] as ActivityClientIdentity[];
			if (array == null || array.Length == 0)
			{
				throw new SPNoMentioneeException("Mentionees.Length is zero");
			}
			List<SPActivityUser> list2;
			if (!SPKillSwitch.IsActivated(SPActivityProcessorBase.killSwitchValidateClientIdentitiesResource, "7/14/2017", "Use ActivityResource to ValidateClientIdentities"))
			{
				list2 = ActivityUtils.ValidateActivityClientIdentities(activityObj.Resource, array, SPActivityAccessor.SPActivityPeopleTypeSQL.Mentionee, out list);
			}
			else
			{
				list2 = ActivityUtils.ValidateActivityClientIdentities(activityObj.Item, array, SPActivityAccessor.SPActivityPeopleTypeSQL.Mentionee, out list);
			}
			if (list2.Count > 0)
			{
				activityObj.Properties.Add("Audience", list2);
				activityObj.Properties.Add("ValidatedUsers", list);
				return;
			}
		}

		// Token: 0x06001F86 RID: 8070 RVA: 0x001D414F File Offset: 0x001D234F
		internal override void SetActivityClientProps(SPActivityObject activityObj, SPActivityClient activityClient)
		{
			activityClient.Audience = (activityObj.Properties.ContainsKey("Audience") ? ((List<SPActivityUser>)activityObj.Properties["Audience"]) : null);
		}

		// Token: 0x06001F87 RID: 8071 RVA: 0x001D4184 File Offset: 0x001D2384
		internal override bool SkipNotification(SPActivityObject activityObj)
		{
			INotificationFilter notificationFilter = new SPFileNoticationFilter();
			bool flag = false;
			if (activityObj.Item != null)
			{
				flag = notificationFilter.FilterOutNotification(activityObj.Item);
			}
			if (flag)
			{
				ULS.SendTraceTag(22950918U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "MentionActivityProcessor.SkipNotification: Skipping notifications is true for activity {0}", new object[] { activityObj.RequestId });
				return true;
			}
			return false;
		}

		// Token: 0x06001F88 RID: 8072 RVA: 0x001D41E8 File Offset: 0x001D23E8
		internal override object GetOutputProperty(SPActivityObject activityObj, string key)
		{
			if (key != null)
			{
				if (!(key == "MentionSPUserMentionees"))
				{
					if (key == "MentionMentionees")
					{
						if (activityObj.Properties.ContainsKey("Audience"))
						{
							IList<SPActivityUser> list = activityObj.Properties["Audience"] as IList<SPActivityUser>;
							if (list != null)
							{
								return list.Where<SPActivityUser>((SPActivityUser x) => x.PeopleType == SPActivityAccessor.SPActivityPeopleTypeSQL.Mentionee);
							}
						}
					}
				}
				else if (activityObj.Properties.ContainsKey("ValidatedUsers"))
				{
					return activityObj.Properties["ValidatedUsers"] as List<SPUser>;
				}
			}
			ULS.SendTraceTag(23873348U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "MentionActivityProcessor.GetOutputProperty asked for {0} haven't found value returning null", new object[] { key });
			return null;
		}
	}
}
