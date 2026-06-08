using System.Collections.Generic;

namespace Microsoft.Office.Web.Common;

public interface IEdgeClient
{
	IEnumerable<string> GetEdgeFlights(string clientId, string marketFilter, string trafficTypeFilter, string dataLocationFilter, string applicationFilter, string ownerId, string firstRelease);
}
