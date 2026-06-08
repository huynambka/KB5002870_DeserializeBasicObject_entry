using System;
using System.Collections.Generic;
using System.Linq;

namespace Cobalt;

public class BuildRangeUserAgentPolicy : UserAgentPolicy
{
	private readonly Func<UserAgentClient, bool> _clientPredicate;

	private readonly Func<UserAgentPlatform, bool> _platformPredicate;

	private readonly IEnumerable<Tuple<BuildNumber, BuildNumber>> _disallowedBuildNumberRanges;

	public BuildRangeUserAgentPolicy(Func<UserAgentClient, bool> clientPredicate, Func<UserAgentPlatform, bool> platformPredicate, IEnumerable<Tuple<BuildNumber, BuildNumber>> disallowedBuildNumberRanges)
	{
		if (clientPredicate == null)
		{
			throw new ArgumentNullException("clientPredicate");
		}
		if (platformPredicate == null)
		{
			throw new ArgumentNullException("platformPredicate");
		}
		if (disallowedBuildNumberRanges == null)
		{
			throw new ArgumentNullException("disallowedBuildNumberRanges");
		}
		_clientPredicate = clientPredicate;
		_platformPredicate = platformPredicate;
		_disallowedBuildNumberRanges = disallowedBuildNumberRanges;
	}

	public override bool IsUserAgentAllowed(UserAgent userAgent)
	{
		if (!_clientPredicate(userAgent.Client) || !_platformPredicate(userAgent.Platform))
		{
			return true;
		}
		return !_disallowedBuildNumberRanges.Any((Tuple<BuildNumber, BuildNumber> tuple) => userAgent.ClientBuildNumber >= tuple.Item1 && userAgent.ClientBuildNumber < tuple.Item2);
	}
}
