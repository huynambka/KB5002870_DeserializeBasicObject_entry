using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Activities;

internal class SharingActivityProcessor : SPActivityProcessorBase
{
	internal override void Validate(SPActivityObject activityObj)
	{
		if (activityObj.Properties.ContainsKey("Share"))
		{
			List<SPUser> list = activityObj.Properties["SharedWithPeople"] as List<SPUser>;
			List<SPActivityUser> list2 = new List<SPActivityUser>();
			if (list != null && list.Count > 0)
			{
				list2 = list.Select((SPUser x) => new SPActivityUser(SPActivityAccessor.SPActivityPeopleTypeSQL.SharedWithPeople, x.ID)).ToList();
			}
			if (activityObj.Properties["SharedWithExternal"] is List<string> { Count: >0 } list3)
			{
				list2.AddRange(list3.Select((string x) => new SPActivityUser(SPActivityAccessor.SPActivityPeopleTypeSQL.SharedWithPeople, SPActivityAccessor.SPActivityPeopleIdTypeSQL.PickerEntity_Email, x)));
			}
			if (list2.Count > 0)
			{
				activityObj.Properties.Add("Audience", list2);
			}
			return;
		}
		throw new SPNoShareWithPeopleException("Activity type doesnt match");
	}

	internal override void SetActivityClientProps(SPActivityObject activityObj, SPActivityClient activityClient)
	{
		activityClient.Audience = (activityObj.Properties.ContainsKey("Audience") ? ((List<SPActivityUser>)activityObj.Properties["Audience"]) : null);
		SharingActivityType result = SharingActivityType.ShareObject;
		if (activityObj.Properties.ContainsKey("SharingType"))
		{
			if (!Enum.TryParse<SharingActivityType>(activityObj.Properties["SharingType"].ToString(), out result))
			{
				ULS.SendTraceTag(23873349u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SharingActivityProcessor.SetActivityClientProps: Unexpected sharetype {0}", activityObj.Properties["SharingType"].ToString());
			}
			activityClient.Int0 = (int)result;
		}
		if (activityObj.Properties.ContainsKey("ShareId") && activityObj.Properties["ShareId"] != null)
		{
			activityClient.Text0 = activityObj.Properties["ShareId"].ToString();
		}
	}

	internal override bool SkipNotification(SPActivityObject activityObj)
	{
		return true;
	}

	internal override object GetOutputProperty(SPActivityObject activityObj, string key)
	{
		string text;
		if ((text = key) != null && text == "ShareSharedWith")
		{
			List<SPUser> list = activityObj.Properties["SharedWithPeople"] as List<SPUser>;
			List<ISPActivityUser> list2 = new List<ISPActivityUser>();
			if (list != null && list.Count > 0)
			{
				foreach (SPUser item in list)
				{
					list2.Add(new SPUserActivityUser(item));
				}
			}
			if (activityObj.Properties["SharedWithExternal"] is List<string> { Count: >0 } list3)
			{
				foreach (string item2 in list3)
				{
					list2.Add(new SPActivityUser(SPActivityAccessor.SPActivityPeopleTypeSQL.SharedWithPeople, SPActivityAccessor.SPActivityPeopleIdTypeSQL.PickerEntity_Email, item2));
				}
			}
			if (list2.Count > 0)
			{
				return list2;
			}
		}
		return null;
	}

	internal static void SetSharingProperties(SPActivityObject activityObj, List<SPUser> internalShareWithPeople, List<string> externalShareWithPeople, SharingActivityType sharingType, Guid? shareId = null)
	{
		activityObj.Properties.Add("Share", SPActivityType.Share);
		activityObj.Properties.Add("SharingType", sharingType);
		activityObj.Properties.Add("ShareId", shareId);
		activityObj.Properties.Add("SharedWithPeople", internalShareWithPeople);
		activityObj.Properties.Add("SharedWithExternal", externalShareWithPeople);
	}
}
