using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.Activities
{
	// Token: 0x0200026A RID: 618
	internal abstract class SPActivityProcessorBase
	{
		// Token: 0x06001F76 RID: 8054 RVA: 0x001D3B44 File Offset: 0x001D1D44
		internal static void SetCommonActivityClientProps(SPActivityObject activityObj, SPActivityClient activityClient)
		{
			SPActivityProcessorBase.ValidateCommonActivityProps(activityObj);
			if (!string.IsNullOrWhiteSpace(activityObj.RequestId))
			{
				if (!SPKillSwitch.IsActivated(SPActivityProcessorBase.killSwitchParseCreated, "5/30/2017", "Use CreatedTime that does parse"))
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

		// Token: 0x06001F77 RID: 8055 RVA: 0x001D3BDA File Offset: 0x001D1DDA
		internal static void ValidateCommonActivityProps(SPActivityObject activityObj)
		{
			if (activityObj.ActivityTypes.Count == 0)
			{
				throw new SPNoActivityTypeException();
			}
		}

		// Token: 0x06001F78 RID: 8056
		internal abstract void SetActivityClientProps(SPActivityObject activityObj, SPActivityClient activityClient);

		// Token: 0x06001F79 RID: 8057
		internal abstract void Validate(SPActivityObject activityObj);

		// Token: 0x06001F7A RID: 8058
		internal abstract bool SkipNotification(SPActivityObject activityObj);

		// Token: 0x06001F7B RID: 8059
		internal abstract object GetOutputProperty(SPActivityObject activityObj, string key);

		// Token: 0x0400158F RID: 5519
		internal static readonly Guid killSwitchParseCreated = new Guid("32691B5A-B417-4526-A3C0-2B672F9185F2");

		// Token: 0x04001590 RID: 5520
		internal static readonly Guid killSwitchValidateClientIdentitiesResource = new Guid("6437C4E3-42DD-492F-B21C-DDA902C84F66");
	}
}
