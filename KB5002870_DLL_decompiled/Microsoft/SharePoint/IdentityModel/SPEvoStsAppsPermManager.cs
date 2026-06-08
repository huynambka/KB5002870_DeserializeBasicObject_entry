using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.IdentityModel;

internal static class SPEvoStsAppsPermManager
{
	private const string flowResourceProviderSPAuthAppId = "7df0a125-d3be-4c96-aa54-591f83ff541c";

	private static readonly Guid WhitelistGraphForPolicyKillSwitch;

	private static readonly Guid WhitelistPlannerForPolicyKillSwitch;

	private static readonly Guid RemoveUserImpersonationForOdcsmKillSwitch;

	private static readonly Guid RemoveUserImpersonationForOdcsmFairfaxKillSwitch;

	private static Dictionary<string, EvoStsApp> EvoStsApps;

	private static HashSet<string> EvoAllowBypassIP;

	static SPEvoStsAppsPermManager()
	{
		WhitelistGraphForPolicyKillSwitch = new Guid("960404e4-2f47-4259-9574-405fa3b7a3a6");
		WhitelistPlannerForPolicyKillSwitch = new Guid("f00f7415-4960-402f-9946-5b2550829c8c");
		RemoveUserImpersonationForOdcsmKillSwitch = new Guid("8438ee01-723d-4491-937f-7d3cacd21962");
		RemoveUserImpersonationForOdcsmFairfaxKillSwitch = new Guid("bc8bab89-2d90-49b0-9b89-6a0a3badf868");
		EvoStsApps = new Dictionary<string, EvoStsApp>();
		if (SPKillSwitch.IsActivated(WhitelistGraphForPolicyKillSwitch, "2/6/2018", "Whitelist Graph for policy claims"))
		{
			EvoStsApps.Add("00000003-0000-0000-c000-000000000000", new EvoStsApp
			{
				AppId = "00000003-0000-0000-c000-000000000000",
				Scopes = new string[1] { "*" },
				Roles = new string[1] { "*" },
				ClientAppAssertionAllowed = true,
				ClientAppsPolicy = new string[1] { "4345a7b9-9a63-4910-a426-35363201d503" }
			});
		}
		else
		{
			EvoStsApps.Add("00000003-0000-0000-c000-000000000000", new EvoStsApp
			{
				AppId = "00000003-0000-0000-c000-000000000000",
				Scopes = new string[1] { "*" },
				Roles = new string[1] { "*" },
				ClientAppAssertionAllowed = true,
				ClientAppsPolicy = new string[1] { "4345a7b9-9a63-4910-a426-35363201d503" },
				PoliciesImplemented = SPAuthenticationPolicyImplemented.UnmanagedDevicesPolicyImplemented
			});
		}
		EvoStsApps.Add("1dc3210d-facc-40a1-88bc-0aa5df687d30", new EvoStsApp
		{
			AppId = "1dc3210d-facc-40a1-88bc-0aa5df687d30",
			Scopes = new string[5] { "Files.Read", "Files.ReadWrite", "Sites.Search.All", "Sites.ReadWrite.All", "User.Read.All" },
			Roles = new string[1] { "" }
		});
		if (!SPKillSwitch.IsActivated(RemoveUserImpersonationForOdcsmKillSwitch, "4/9/2018", "Remove user impersonation scope for ODCSM"))
		{
			EvoStsApps.Add("9e4a5442-a5c9-4f6f-b03f-5b9fcaaf24b1", new EvoStsApp
			{
				AppId = "9e4a5442-a5c9-4f6f-b03f-5b9fcaaf24b1",
				Scopes = new string[2] { "user.read.all", "Sites.Read.All" },
				Roles = new string[2] { "user.read.all", "Sites.Read.All" }
			});
		}
		else
		{
			EvoStsApps.Add("9e4a5442-a5c9-4f6f-b03f-5b9fcaaf24b1", new EvoStsApp
			{
				AppId = "9e4a5442-a5c9-4f6f-b03f-5b9fcaaf24b1",
				Scopes = new string[3] { "user_impersonation", "user.read.all", "Sites.Read.All" },
				Roles = new string[3] { "user_impersonation", "user.read.all", "Sites.Read.All" }
			});
		}
		if (!SPKillSwitch.IsActivated(RemoveUserImpersonationForOdcsmFairfaxKillSwitch, "4/9/2018", "Remove user impersonation scope for ODCSM Fairfax"))
		{
			EvoStsApps.Add("fdcc4bb8-c7a1-469c-87a5-bce687a5fdf9", new EvoStsApp
			{
				AppId = "fdcc4bb8-c7a1-469c-87a5-bce687a5fdf9",
				Scopes = new string[2] { "user.read.all", "Sites.Read.All" },
				Roles = new string[2] { "user.read.all", "Sites.Read.All" }
			});
		}
		else
		{
			EvoStsApps.Add("fdcc4bb8-c7a1-469c-87a5-bce687a5fdf9", new EvoStsApp
			{
				AppId = "fdcc4bb8-c7a1-469c-87a5-bce687a5fdf9",
				Scopes = new string[3] { "user_impersonation", "user.read.all", "Sites.Read.All" },
				Roles = new string[3] { "user_impersonation", "user.read.all", "Sites.Read.All" }
			});
		}
		EvoStsApps.Add("fe217466-5583-431c-9531-14ff7268b7b3", new EvoStsApp
		{
			AppId = "fe217466-5583-431c-9531-14ff7268b7b3",
			Scopes = new string[1] { "" },
			Roles = new string[1] { "Sites.ReadWrite.All" }
		});
		EvoStsApps.Add("eaf8a961-f56e-47eb-9ffd-936e22a554ef", new EvoStsApp
		{
			AppId = "eaf8a961-f56e-47eb-9ffd-936e22a554ef",
			Scopes = new string[1] { "" },
			Roles = new string[3] { "User.Read.All", "TermStore.Read.All", "Sites.Read.All" },
			PoliciesImplemented = (SPAuthenticationPolicyImplemented.TrustedNetworkPolicyImplemented | SPAuthenticationPolicyImplemented.UnmanagedDevicesPolicyImplemented)
		});
		EvoStsApps.Add("5c34faf7-98ce-4786-a380-5600f1f8e80c", new EvoStsApp
		{
			AppId = "5c34faf7-98ce-4786-a380-5600f1f8e80c",
			Scopes = new string[2] { "Sites.ReadWrite.All", "Sites.Manage.All" },
			Roles = new string[2] { "Sites.ReadWrite.All", "Sites.Manage.All" }
		});
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenLimitedAccessAcceptTeams))
		{
			EvoStsApps.Add("cc15fd57-2c6c-4117-a88c-83b1d56b4bbe", new EvoStsApp
			{
				AppId = "cc15fd57-2c6c-4117-a88c-83b1d56b4bbe",
				Scopes = new string[2] { "Sites.ReadWrite.All", "Sites.Manage.All" },
				Roles = new string[2] { "Sites.ReadWrite.All", "Sites.Manage.All" },
				PoliciesImplemented = SPAuthenticationPolicyImplemented.UnmanagedDevicesPolicyImplemented
			});
			EvoStsApps.Add("5e3ce6c0-2b1f-4285-8d4b-75ee78787346", new EvoStsApp
			{
				AppId = "5e3ce6c0-2b1f-4285-8d4b-75ee78787346",
				Scopes = new string[2] { "Sites.ReadWrite.All", "Sites.Manage.All" },
				Roles = new string[2] { "Sites.ReadWrite.All", "Sites.Manage.All" },
				PoliciesImplemented = SPAuthenticationPolicyImplemented.UnmanagedDevicesPolicyImplemented
			});
		}
		EvoStsApps.Add("166f1b03-5b19-416f-a94b-1d7aa2d247dc", new EvoStsApp
		{
			AppId = "166f1b03-5b19-416f-a94b-1d7aa2d247dc",
			Scopes = new string[1] { "" },
			Roles = new string[1] { "Sites.ReadWrite.All" },
			PoliciesImplemented = (SPAuthenticationPolicyImplemented.TrustedNetworkPolicyImplemented | SPAuthenticationPolicyImplemented.UnmanagedDevicesPolicyImplemented)
		});
		EvoStsApps.Add("b97b6bd4-a49f-4a0c-af18-af507d1da76c", new EvoStsApp
		{
			AppId = "b97b6bd4-a49f-4a0c-af18-af507d1da76c",
			Scopes = new string[2] { "Files.Read", "Sites.Read.All" },
			Roles = new string[1] { "" }
		});
		EvoStsApps.Add("3138fe80-4087-4b04-80a6-8866c738028a", new EvoStsApp
		{
			AppId = "3138fe80-4087-4b04-80a6-8866c738028a",
			Scopes = new string[1] { "" },
			Roles = new string[1] { "Sites.FullControl.All" },
			PoliciesImplemented = (SPAuthenticationPolicyImplemented.TrustedNetworkPolicyImplemented | SPAuthenticationPolicyImplemented.UnmanagedDevicesPolicyImplemented)
		});
		EvoStsApps.Add("05a65629-4c1b-48c1-a78b-804c4abdd4af", new EvoStsApp
		{
			AppId = "05a65629-4c1b-48c1-a78b-804c4abdd4af",
			Scopes = new string[1] { "" },
			Roles = new string[1] { "Sites.FullControl.All" },
			PoliciesImplemented = (SPAuthenticationPolicyImplemented.TrustedNetworkPolicyImplemented | SPAuthenticationPolicyImplemented.UnmanagedDevicesPolicyImplemented)
		});
		EvoStsApps.Add("dcad865d-9257-4521-ad4d-bae3e137b345", new EvoStsApp
		{
			AppId = "dcad865d-9257-4521-ad4d-bae3e137b345",
			Scopes = new string[5] { "Files.ReadWrite", "Sites.ReadWrite.All", "Sites.Search.All", "User.ReadWrite.All", "Sites.Manage.All" },
			Roles = new string[2] { "Sites.Read.All", "User.Read.All" }
		});
		EvoStsApps.Add("94c63fef-13a3-47bc-8074-75af8c65887a", new EvoStsApp
		{
			AppId = "94c63fef-13a3-47bc-8074-75af8c65887a",
			Scopes = new string[6] { "Sites.Search.All", "Sites.Read.All", "MyFiles.Write", "User.ReadWrite", "User.Read", "User.ReadWrite.All" },
			Roles = new string[1] { "" }
		});
		EvoStsApps.Add("394866fc-eedb-4f01-8536-3ff84b16be2a", new EvoStsApp
		{
			AppId = "394866fc-eedb-4f01-8536-3ff84b16be2a",
			Scopes = new string[3] { "Sites.Search.All", "Sites.Read.All", "User.Read.All" },
			Roles = new string[1] { "" }
		});
		EvoStsApps.Add("944f0bd1-117b-4b1c-af26-804ed95e767e", new EvoStsApp
		{
			AppId = "944f0bd1-117b-4b1c-af26-804ed95e767e",
			Scopes = new string[2] { "Sites.ReadWrite.All", "Sites.Manage.All" },
			Roles = new string[2] { "Sites.ReadWrite.All", "Sites.Manage.All" }
		});
		EvoStsApps.Add("0cd196ee-71bf-4fd6-a57c-b491ffd4fb1e", new EvoStsApp
		{
			AppId = "0cd196ee-71bf-4fd6-a57c-b491ffd4fb1e",
			Scopes = new string[2] { "Sites.ReadWrite.All", "Sites.Manage.All" },
			Roles = new string[2] { "Sites.ReadWrite.All", "Sites.Manage.All" }
		});
		EvoStsApps.Add("0bf30f3b-4a52-48df-9a82-234910c4a086", new EvoStsApp
		{
			AppId = "0bf30f3b-4a52-48df-9a82-234910c4a086",
			Scopes = new string[1] { "*" },
			Roles = new string[1] { "*" },
			ClientAppAssertionAllowed = true
		});
		EvoStsApps.Add("475226c6-020e-4fb2-8a90-7a972cbfc1d4", new EvoStsApp
		{
			AppId = "475226c6-020e-4fb2-8a90-7a972cbfc1d4",
			Scopes = new string[1] { "Sites.Manage.All" },
			Roles = new string[1] { "" }
		});
		EvoStsApps.Add("66a88757-258c-4c72-893c-3e8bed4d6899", new EvoStsApp
		{
			AppId = "66a88757-258c-4c72-893c-3e8bed4d6899",
			Scopes = new string[3] { "Sites.Search.All", "Sites.Read.All", "User.Read.All" },
			Roles = new string[1] { "" }
		});
		EvoStsApps.Add("ec156f81-f23a-47bd-b16f-9fb2c66420f9", new EvoStsApp
		{
			AppId = "ec156f81-f23a-47bd-b16f-9fb2c66420f9",
			Scopes = new string[1] { "Sites.Manage.All" },
			Roles = new string[1] { "" }
		});
		EvoStsApps.Add("7df0a125-d3be-4c96-aa54-591f83ff541c", new EvoStsApp
		{
			AppId = "7df0a125-d3be-4c96-aa54-591f83ff541c",
			Scopes = new string[1] { "Sites.Manage.All" },
			Roles = new string[1] { "" }
		});
		EvoStsApps.Add("48af08dc-f6d2-435f-b2a7-069abd99c086", new EvoStsApp
		{
			AppId = "48af08dc-f6d2-435f-b2a7-069abd99c086",
			Scopes = new string[2] { "AccessRequest.Approval", "Sites.Manage.All" },
			Roles = new string[1] { "" }
		});
		EvoStsApps.Add("71a7c376-13e6-4100-968e-92ce98c5d3d2", new EvoStsApp
		{
			AppId = "71a7c376-13e6-4100-968e-92ce98c5d3d2",
			Scopes = new string[2] { "Files.ReadWrite.All", "Sites.ReadWrite.All" },
			Roles = new string[1] { "" }
		});
		EvoStsApps.Add("3c896ded-22c5-450f-91f6-3d1ef0848f6e", new EvoStsApp
		{
			AppId = "3c896ded-22c5-450f-91f6-3d1ef0848f6e",
			Scopes = new string[2] { "Files.ReadWrite.All", "Sites.ReadWrite.All" },
			Roles = new string[1] { "" }
		});
		if (!SPKillSwitch.IsActivated(WhitelistPlannerForPolicyKillSwitch, "3/20/2018", "Whitelist Planner for policy claims"))
		{
			EvoStsApps.Add("09abbdfd-ed23-44ee-a2d9-a627aa1c90f3", new EvoStsApp
			{
				AppId = "09abbdfd-ed23-44ee-a2d9-a627aa1c90f3",
				Scopes = new string[1] { "" },
				Roles = new string[1] { "" },
				PoliciesImplemented = SPAuthenticationPolicyImplemented.UnmanagedDevicesPolicyImplemented
			});
		}
		EvoAllowBypassIP = new HashSet<string>
		{
			"9e4a5442-a5c9-4f6f-b03f-5b9fcaaf24b1", "fdcc4bb8-c7a1-469c-87a5-bce687a5fdf9", "94c63fef-13a3-47bc-8074-75af8c65887a", "475226c6-020e-4fb2-8a90-7a972cbfc1d4", "66a88757-258c-4c72-893c-3e8bed4d6899", "ec156f81-f23a-47bd-b16f-9fb2c66420f9", "7df0a125-d3be-4c96-aa54-591f83ff541c", "48af08dc-f6d2-435f-b2a7-069abd99c086", "71a7c376-13e6-4100-968e-92ce98c5d3d2", "3c896ded-22c5-450f-91f6-3d1ef0848f6e",
			"dcad865d-9257-4521-ad4d-bae3e137b345"
		};
	}

	internal static bool IsAllowedToBypassIP(string appId)
	{
		bool result = false;
		if (EvoAllowBypassIP != null && appId != null && EvoAllowBypassIP.Contains(appId, StringComparer.InvariantCultureIgnoreCase))
		{
			result = true;
		}
		return result;
	}

	internal static bool IsAppAndClientAppAllowedToBypassIP(string appId, string clientAppId)
	{
		bool result = false;
		EvoStsApp value = null;
		if (appId != null && clientAppId != null && EvoStsApps.TryGetValue(appId, out value) && value.ClientAppsPolicy != null && value.ClientAppsPolicy.Contains(clientAppId, StringComparer.InvariantCultureIgnoreCase))
		{
			result = true;
		}
		return result;
	}

	internal static bool IsAllowedScope(string appId, string scope)
	{
		bool result = false;
		EvoStsApp value = null;
		if (EvoStsApps.TryGetValue(appId, out value) && (value.Scopes.Contains("*", StringComparer.InvariantCultureIgnoreCase) || value.Scopes.Contains(scope, StringComparer.InvariantCultureIgnoreCase)))
		{
			result = true;
		}
		return result;
	}

	internal static bool IsAllowedRole(string appId, string role)
	{
		bool result = false;
		EvoStsApp value = null;
		if (EvoStsApps.TryGetValue(appId, out value) && (value.Roles.Contains("*", StringComparer.InvariantCultureIgnoreCase) || value.Roles.Contains(role, StringComparer.InvariantCultureIgnoreCase)))
		{
			result = true;
		}
		return result;
	}

	internal static bool IsWellKnownEvoStsApp(string appId)
	{
		return EvoStsApps.ContainsKey(appId);
	}

	internal static bool IsPolicyImplementedEnhanced(string appId, SPAuthenticationPolicyImplemented policy)
	{
		bool result = false;
		EvoStsApp value = null;
		if (EvoStsApps.TryGetValue(appId, out value) && (value.PoliciesImplemented & policy) != 0)
		{
			result = true;
		}
		return result;
	}

	internal static bool IsClientAppAssertionAllowed(string appId)
	{
		bool result = false;
		EvoStsApp value = null;
		if (EvoStsApps.TryGetValue(appId, out value))
		{
			result = value.ClientAppAssertionAllowed;
		}
		return result;
	}
}
