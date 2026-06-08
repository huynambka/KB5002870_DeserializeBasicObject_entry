using System.Collections.Generic;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Portal;

[ClientCallableType(ServerTypeId = "{13A170F0-3D94-4BDD-ABC8-893788151FA5}", ValueObject = true)]
public class LinkedSitesListContract
{
	[ClientCallable]
	public List<LinkedSiteContract> LinkedSites { get; set; }

	[ClientCallable]
	public LinkedSitesListContract()
	{
		LinkedSites = new List<LinkedSiteContract>();
	}

	[ClientCallable]
	public LinkedSitesListContract(List<LinkedSiteContract> linkedSites)
	{
		LinkedSites = linkedSites;
	}
}
