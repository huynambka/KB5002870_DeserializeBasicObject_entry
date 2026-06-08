using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Taxonomy.Internal;

[ClientServiceProcessingHandler]
public sealed class TaxonomyCsomProcessingHandler : ClientServiceProcessingHandler
{
	protected override void Initialize(ClientServiceHost serviceHost)
	{
		ULS.SendTraceTag(2195921u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Begin: TaxonomyCsomProcessingHandler.Initialize");
		CommonUtilities.ConfirmNotNull(serviceHost, "serviceHost");
		base.Initialize(serviceHost);
		serviceHost.RequestExecuted += ClientServiceHost_RequestExecuted;
		ULS.SendTraceTag(2195922u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "End: TaxonomyCsomProcessingHandler.Initialize");
	}

	public void ClientServiceHost_RequestExecuted(object sender, ClientServiceEventArgs e)
	{
		ULS.SendTraceTag(2195923u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Begin: TaxonomyCsomProcessingHandler.ClientServiceHost_RequestExecuted");
		CommonUtilities.ConfirmNotNull(e, "e");
		Dictionary<Guid, TermStore> dictionary = new Dictionary<Guid, TermStore>();
		foreach (object requestedObject in e.RequestedObjects)
		{
			if (requestedObject is TaxonomyItem taxonomyItem && !dictionary.ContainsKey(taxonomyItem.TermStore.Id))
			{
				dictionary.Add(taxonomyItem.TermStore.Id, taxonomyItem.TermStore);
			}
		}
		foreach (TermStore value in dictionary.Values)
		{
			if (value.Sandbox.HasAnyItems)
			{
				value.CommitAll();
			}
		}
		ULS.SendTraceTag(2195924u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "End: TaxonomyCsomProcessingHandler.ClientServiceHost_RequestExecuted");
	}
}
