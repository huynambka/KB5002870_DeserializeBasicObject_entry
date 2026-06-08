using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Activities
{
	// Token: 0x0200026D RID: 621
	internal class SharingActivityProcessor : SPActivityProcessorBase
	{
		// Token: 0x06001F8B RID: 8075 RVA: 0x001D42D8 File Offset: 0x001D24D8
		internal override void Validate(SPActivityObject activityObj)
		{
			if (!activityObj.Properties.ContainsKey("Share"))
			{
				throw new SPNoShareWithPeopleException("Activity type doesnt match");
			}
			List<SPUser> list = activityObj.Properties["SharedWithPeople"] as List<SPUser>;
			List<SPActivityUser> list2 = new List<SPActivityUser>();
			if (list != null && list.Count > 0)
			{
				list2 = list.Select<SPUser, SPActivityUser>((SPUser x) => new SPActivityUser(SPActivityAccessor.SPActivityPeopleTypeSQL.SharedWithPeople, x.ID)).ToList<SPActivityUser>();
			}
			List<string> list3 = activityObj.Properties["SharedWithExternal"] as List<string>;
			if (list3 != null && list3.Count > 0)
			{
				list2.AddRange(list3.Select<string, SPActivityUser>((string x) => new SPActivityUser(SPActivityAccessor.SPActivityPeopleTypeSQL.SharedWithPeople, SPActivityAccessor.SPActivityPeopleIdTypeSQL.PickerEntity_Email, x)));
			}
			if (list2.Count > 0)
			{
				activityObj.Properties.Add("Audience", list2);
				return;
			}
		}

		// Token: 0x06001F8C RID: 8076 RVA: 0x001D43BC File Offset: 0x001D25BC
		internal override void SetActivityClientProps(SPActivityObject activityObj, SPActivityClient activityClient)
		{
			activityClient.Audience = (activityObj.Properties.ContainsKey("Audience") ? ((List<SPActivityUser>)activityObj.Properties["Audience"]) : null);
			SharingActivityType sharingActivityType = SharingActivityType.ShareObject;
			if (activityObj.Properties.ContainsKey("SharingType"))
			{
				if (!Enum.TryParse<SharingActivityType>(activityObj.Properties["SharingType"].ToString(), out sharingActivityType))
				{
					ULS.SendTraceTag(23873349U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SharingActivityProcessor.SetActivityClientProps: Unexpected sharetype {0}", new object[] { activityObj.Properties["SharingType"].ToString() });
				}
				activityClient.Int0 = (int)sharingActivityType;
			}
			if (activityObj.Properties.ContainsKey("ShareId") && activityObj.Properties["ShareId"] != null)
			{
				activityClient.Text0 = activityObj.Properties["ShareId"].ToString();
			}
		}

		// Token: 0x06001F8D RID: 8077 RVA: 0x001D44A7 File Offset: 0x001D26A7
		internal override bool SkipNotification(SPActivityObject activityObj)
		{
			return true;
		}

		// Token: 0x06001F8E RID: 8078 RVA: 0x001D44AC File Offset: 0x001D26AC
		internal override object GetOutputProperty(SPActivityObject activityObj, string key)
		{
			if (key != null && key == "ShareSharedWith")
			{
				List<SPUser> list = activityObj.Properties["SharedWithPeople"] as List<SPUser>;
				List<ISPActivityUser> list2 = new List<ISPActivityUser>();
				if (list != null && list.Count > 0)
				{
					foreach (SPUser spuser in list)
					{
						list2.Add(new SPUserActivityUser(spuser));
					}
				}
				List<string> list3 = activityObj.Properties["SharedWithExternal"] as List<string>;
				if (list3 != null && list3.Count > 0)
				{
					foreach (string text in list3)
					{
						list2.Add(new SPActivityUser(SPActivityAccessor.SPActivityPeopleTypeSQL.SharedWithPeople, SPActivityAccessor.SPActivityPeopleIdTypeSQL.PickerEntity_Email, text));
					}
				}
				if (list2.Count > 0)
				{
					return list2;
				}
			}
			return null;
		}

		// Token: 0x06001F8F RID: 8079 RVA: 0x001D45B8 File Offset: 0x001D27B8
		internal static void SetSharingProperties(SPActivityObject activityObj, List<SPUser> internalShareWithPeople, List<string> externalShareWithPeople, SharingActivityType sharingType, Guid? shareId = null)
		{
			activityObj.Properties.Add("Share", SPActivityType.Share);
			activityObj.Properties.Add("SharingType", sharingType);
			activityObj.Properties.Add("ShareId", shareId);
			activityObj.Properties.Add("SharedWithPeople", internalShareWithPeople);
			activityObj.Properties.Add("SharedWithExternal", externalShareWithPeople);
		}
	}
}
