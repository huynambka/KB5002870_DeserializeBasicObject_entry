using System.Collections.Generic;

namespace Microsoft.PerformancePoint.Scorecards.WebControls;

internal static class ClientProviderRecordList
{
	public static ClientProviderRecord Find(List<ClientProviderRecord> list, string webPartId)
	{
		return list.Find((ClientProviderRecord record) => record.Id == webPartId);
	}
}
