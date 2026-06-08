using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.Activities;

internal abstract class SPActivityProcessorBase
{
	internal static readonly Guid killSwitchParseCreated = new Guid("32691B5A-B417-4526-A3C0-2B672F9185F2");

	internal static readonly Guid killSwitchValidateClientIdentitiesResource = new Guid("6437C4E3-42DD-492F-B21C-DDA902C84F66");

	internal static void SetCommonActivityClientProps(SPActivityObject activityObj, SPActivityClient activityClient)
	{
		ValidateCommonActivityProps(activityObj);
		if (!string.IsNullOrWhiteSpace(activityObj.RequestId))
		{
			if (!SPKillSwitch.IsActivated(killSwitchParseCreated, "5/30/2017", "Use CreatedTime that does parse"))
			{
				activityClient.SetExternalActivityProps(Guid.Parse(activityObj.RequestId), activityObj.ContentId, activityObj.NavigationId, activityObj.CreatedTime);
			}
			else
			{
				activityClient.SetExternalActivityProps(Guid.Parse(activityObj.RequestId), activityObj.ContentId, activityObj.Created, activityObj.NavigationId);
			}
		}
		activityClient.ActivityTypes = new List<SPActivityType>(activityObj.ActivityTypes);
		activityObj.IsSPActivityClientCommonPropsSet = true;
	}

	internal static void ValidateCommonActivityProps(SPActivityObject activityObj)
	{
		if (activityObj.ActivityTypes.Count == 0)
		{
			throw new SPNoActivityTypeException();
		}
	}

	internal abstract void SetActivityClientProps(SPActivityObject activityObj, SPActivityClient activityClient);

	internal abstract void Validate(SPActivityObject activityObj);

	internal abstract bool SkipNotification(SPActivityObject activityObj);

	internal abstract object GetOutputProperty(SPActivityObject activityObj, string key);
}
