using System;
using System.Collections.Generic;
using System.Linq;

namespace Cobalt;

public static class UserAgentPolices
{
	private static readonly IEnumerable<UserAgentPolicy> Policies;

	public static bool IsUserAgentAllowed(UserAgent userAgent)
	{
		return Policies.Concat(HostServices.Current.UserAgentPolicies).All((UserAgentPolicy policy) => policy.IsUserAgentAllowed(userAgent));
	}

	static UserAgentPolices()
	{
		Tuple<BuildNumber, BuildNumber> tuple = new Tuple<BuildNumber, BuildNumber>(new BuildNumber(14, 0, 4330, 1000), new BuildNumber(14, 0, 4761, 1000));
		Tuple<BuildNumber, BuildNumber> tuple2 = new Tuple<BuildNumber, BuildNumber>(new BuildNumber(15, 0, 3502, 1000), new BuildNumber(15, 0, 3514, 1000));
		Tuple<BuildNumber, BuildNumber> tuple3 = new Tuple<BuildNumber, BuildNumber>(new BuildNumber(15, 0, 4027, 1000), new BuildNumber(15, 0, 4128, 1007));
		Policies = new List<UserAgentPolicy>
		{
			new BuildRangeUserAgentPolicy((UserAgentClient clientId) => true, (UserAgentPlatform platformId) => platformId == UserAgentPlatform.Known.WinDesktop, new Tuple<BuildNumber, BuildNumber>[1] { tuple }),
			new BuildRangeUserAgentPolicy((UserAgentClient clientId) => clientId != UserAgentClient.Known.OneNote, (UserAgentPlatform platformId) => platformId == UserAgentPlatform.Known.WinDesktop, new Tuple<BuildNumber, BuildNumber>[2] { tuple2, tuple3 })
		};
	}
}
