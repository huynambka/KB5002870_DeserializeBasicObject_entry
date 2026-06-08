using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.IdentityModel;

internal static class SPAcsAppsManager
{
	private static Dictionary<string, SPAcsApp> AcsApps;

	static SPAcsAppsManager()
	{
		AcsApps = new Dictionary<string, SPAcsApp>();
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenLimitedAccessAcceptExchange))
		{
			AcsApps.Add("00000002-0000-0ff1-ce00-000000000000", new SPAcsApp
			{
				AppId = "00000002-0000-0ff1-ce00-000000000000",
				PoliciesImplemented = (SPAuthenticationPolicyImplemented.TrustedNetworkPolicyImplemented | SPAuthenticationPolicyImplemented.UnmanagedDevicesPolicyImplemented)
			});
		}
		else
		{
			AcsApps.Add("00000002-0000-0ff1-ce00-000000000000", new SPAcsApp
			{
				AppId = "00000002-0000-0ff1-ce00-000000000000",
				PoliciesImplemented = SPAuthenticationPolicyImplemented.TrustedNetworkPolicyImplemented
			});
		}
		AcsApps.Add("00000006-0000-0ff1-ce00-000000000000", new SPAcsApp
		{
			AppId = "00000006-0000-0ff1-ce00-000000000000",
			PoliciesImplemented = SPAuthenticationPolicyImplemented.TrustedNetworkPolicyImplemented
		});
		AcsApps.Add("00000005-0000-0ff1-ce00-000000000000", new SPAcsApp
		{
			AppId = "00000005-0000-0ff1-ce00-000000000000",
			PoliciesImplemented = SPAuthenticationPolicyImplemented.TrustedNetworkPolicyImplemented
		});
		AcsApps.Add("00000005-0000-0000-c000-000000000000", new SPAcsApp
		{
			AppId = "00000005-0000-0000-c000-000000000000",
			PoliciesImplemented = SPAuthenticationPolicyImplemented.TrustedNetworkPolicyImplemented
		});
		AcsApps.Add("67e3df25-268a-4324-a550-0de1c7f97287", new SPAcsApp
		{
			AppId = "67e3df25-268a-4324-a550-0de1c7f97287",
			PoliciesImplemented = (SPAuthenticationPolicyImplemented.TrustedNetworkPolicyImplemented | SPAuthenticationPolicyImplemented.UnmanagedDevicesPolicyImplemented)
		});
		AcsApps.Add("00000007-0000-0000-c000-000000000000", new SPAcsApp
		{
			AppId = "00000007-0000-0000-c000-000000000000",
			PoliciesImplemented = SPAuthenticationPolicyImplemented.NoPolicyImplemented
		});
		AcsApps.Add("00000015-0000-0000-c000-000000000000", new SPAcsApp
		{
			AppId = "00000015-0000-0000-c000-000000000000",
			PoliciesImplemented = SPAuthenticationPolicyImplemented.NoPolicyImplemented
		});
		AcsApps.Add("00000007-0000-0ff1-ce00-000000000000", new SPAcsApp
		{
			AppId = "00000007-0000-0ff1-ce00-000000000000",
			PoliciesImplemented = SPAuthenticationPolicyImplemented.NoPolicyImplemented
		});
		AcsApps.Add("2d4d3d8e-2be3-4bef-9f87-7875a61c29de", new SPAcsApp
		{
			AppId = "2d4d3d8e-2be3-4bef-9f87-7875a61c29de",
			PoliciesImplemented = SPAuthenticationPolicyImplemented.NoPolicyImplemented
		});
		AcsApps.Add("80ccca67-54bd-44ab-8625-4b79c4dc7775", new SPAcsApp
		{
			AppId = "80ccca67-54bd-44ab-8625-4b79c4dc7775",
			PoliciesImplemented = SPAuthenticationPolicyImplemented.NoPolicyImplemented
		});
		AcsApps.Add("00000009-0000-0000-c000-000000000000", new SPAcsApp
		{
			AppId = "00000009-0000-0000-c000-000000000000",
			PoliciesImplemented = SPAuthenticationPolicyImplemented.UnmanagedDevicesPolicyImplemented
		});
		if (!SPKillSwitch.IsActivated(new Guid("{E29DE57B-3CE3-468C-9491-00B5443030AE}"), "3/3/2017", "Use well known app principal for PowerBI Fairfax"))
		{
			AcsApps.Add("fc4979e5-0aa5-429f-b13a-5d1365be5566", new SPAcsApp
			{
				AppId = "fc4979e5-0aa5-429f-b13a-5d1365be5566",
				PoliciesImplemented = SPAuthenticationPolicyImplemented.NoPolicyImplemented
			});
		}
		AcsApps.Add("00000004-0000-0ff1-ce00-000000000000", new SPAcsApp
		{
			AppId = "00000004-0000-0ff1-ce00-000000000000",
			PoliciesImplemented = SPAuthenticationPolicyImplemented.NoPolicyImplemented
		});
	}

	internal static bool IsPolicyTracked(string appId)
	{
		return AcsApps.ContainsKey(appId);
	}

	internal static bool IsPolicyImplementedEnhanced(string appId, SPAuthenticationPolicyImplemented policy)
	{
		bool result = false;
		SPAcsApp value = null;
		if (AcsApps.TryGetValue(appId, out value) && (value.PoliciesImplemented & policy) != 0)
		{
			result = true;
		}
		return result;
	}
}
