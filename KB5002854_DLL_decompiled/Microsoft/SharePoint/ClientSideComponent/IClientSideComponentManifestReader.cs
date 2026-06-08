using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.ClientSideComponent;

public interface IClientSideComponentManifestReader
{
	IList<SPClientSideComponentQueryResult> GetClientSideWebParts(SPWeb web, bool includeErrors, bool excludeAppParts = false, bool loadFirstPartyWebParts = true);

	[Obsolete("Use GetClientSideComponentQueryResultCollection directly instead")]
	IEnumerable<SPClientSideComponentQueryResult> GetClientSideComponentQueryResultCollectionItems(Guid[] componentIds, SPWeb web);

	SPClientSideComponentQueryResultCollection GetClientSideComponentQueryResultCollection(Guid[] componentIds, SPWeb web, IClientSideDevCookie devCookie = null);

	SPClientSideComponentQueryResult GetClientSideComponentQueryResult(Guid componentId, IClientSideDevCookie devCookie = null);
}
