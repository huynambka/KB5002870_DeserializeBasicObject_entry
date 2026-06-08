using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.Activities;

internal class MentionActivityProcessor : SPActivityProcessorBase
{
	internal override void Validate(SPActivityObject activityObj)
	{
		if (activityObj.Properties.ContainsKey("Mentionees"))
		{
			List<SPUser> validatedSPUserList = null;
			if (!(activityObj.Properties["Mentionees"] is ActivityClientIdentity[] array) || array.Length == 0)
			{
				throw new SPNoMentioneeException("Mentionees.Length is zero");
			}
			List<SPActivityUser> list = (SPKillSwitch.IsActivated(SPActivityProcessorBase.killSwitchValidateClientIdentitiesResource, "7/14/2017", "Use ActivityResource to ValidateClientIdentities") ? ActivityUtils.ValidateActivityClientIdentities(activityObj.Item, array, SPActivityAccessor.SPActivityPeopleTypeSQL.Mentionee, out validatedSPUserList) : ActivityUtils.ValidateActivityClientIdentities(activityObj.Resource, array, SPActivityAccessor.SPActivityPeopleTypeSQL.Mentionee, out validatedSPUserList));
			if (list.Count > 0)
			{
				activityObj.Properties.Add("Audience", list);
				activityObj.Properties.Add("ValidatedUsers", validatedSPUserList);
			}
			return;
		}
		throw new SPNoMentioneeException();
	}

	internal override void SetActivityClientProps(SPActivityObject activityObj, SPActivityClient activityClient)
	{
		activityClient.Audience = (activityObj.Properties.ContainsKey("Audience") ? ((List<SPActivityUser>)activityObj.Properties["Audience"]) : null);
	}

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
			ULS.SendTraceTag(22950918u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "MentionActivityProcessor.SkipNotification: Skipping notifications is true for activity {0}", activityObj.RequestId);
			return true;
		}
		return false;
	}

	internal override object GetOutputProperty(SPActivityObject activityObj, string key)
	{
		switch (key)
		{
		case "MentionSPUserMentionees":
			if (activityObj.Properties.ContainsKey("ValidatedUsers"))
			{
				return activityObj.Properties["ValidatedUsers"] as List<SPUser>;
			}
			break;
		case "MentionMentionees":
			if (activityObj.Properties.ContainsKey("Audience") && activityObj.Properties["Audience"] is IList<SPActivityUser> source)
			{
				return source.Where((SPActivityUser x) => x.PeopleType == SPActivityAccessor.SPActivityPeopleTypeSQL.Mentionee);
			}
			break;
		}
		ULS.SendTraceTag(23873348u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "MentionActivityProcessor.GetOutputProperty asked for {0} haven't found value returning null", key);
		return null;
	}
}
