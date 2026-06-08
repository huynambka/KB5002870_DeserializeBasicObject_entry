using System.Collections.Generic;
using Microsoft.Office.Server.Search.DelveApi.Utils;

namespace Microsoft.Office.Server.Search.DelveApi;

internal sealed class BoardQueryOptions
{
	public string BoardName { get; set; }

	public List<ulong> ActivityTagIds { get; set; }

	public string Email { get; set; }

	public string LoggedInUserEmails { get; set; }

	public MiddleTierQueryOptions QueryOptions { get; set; }

	public void SetActivityTags(string activityTagIds)
	{
		ulong[] collection = MiddleTierUtils.ConvertQueryStringParameterToArray(activityTagIds, ulong.Parse);
		ActivityTagIds = new List<ulong>(collection);
	}
}
