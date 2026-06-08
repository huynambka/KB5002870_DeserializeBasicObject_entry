using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint;

internal class SPConnectedServiceApplicationCollection : SPPersistedChildCollection<SPConnectedServiceApplication>
{
	public SPConnectedServiceApplicationCollection(SPTopologyWebServiceApplicationProxy proxy)
		: base((SPPersistedObject)proxy)
	{
	}
}
