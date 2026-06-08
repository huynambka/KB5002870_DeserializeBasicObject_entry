using System;

namespace Microsoft.Vroom.Helpers;

internal class RankedPerson
{
	internal string DisplayName { get; set; }

	internal string Email { get; set; }

	internal string JobTitle { get; set; }

	internal DateTimeOffset? LastViewedDateTime { get; set; }

	internal double RankScore { get; set; }

	internal int RelevanceWeight { get; set; }

	internal PersonRole Roles { get; set; }

	internal string UserAADId { get; set; }
}
