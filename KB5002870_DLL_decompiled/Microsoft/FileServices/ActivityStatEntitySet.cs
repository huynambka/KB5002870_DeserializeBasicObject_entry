using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Client;

namespace Microsoft.FileServices;

[ClientCallableType(RequiredRight = ResourceRight.None, ServerTypeId = "EE8BCBCC-BA16-4C40-B0CB-6D46E66C8AED", ClientLibraryTargets = ClientLibraryTargets.RESTful, RESTfulQueryResultMethodName = "GetActivityStatsResult", CollectionChildItemType = typeof(ActivityStat), Internal = true)]
internal sealed class ActivityStatEntitySet : IEnumerable<ActivityStat>, IEnumerable
{
	private List<ActivityStat> m_activityStats;

	public ActivityStatEntitySet()
	{
	}

	public ActivityStatEntitySet(List<ActivityStat> activityStats)
	{
		m_activityStats = activityStats;
	}

	public IEnumerator<ActivityStat> GetEnumerator()
	{
		if (m_activityStats != null)
		{
			return m_activityStats.GetEnumerator();
		}
		return Enumerable.Empty<ActivityStat>().GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	internal RESTfulQueryResult<ActivityStat> GetActivityStatsResult(RESTfulQuery query)
	{
		return new RESTfulQueryResult<ActivityStat>(m_activityStats);
	}
}
