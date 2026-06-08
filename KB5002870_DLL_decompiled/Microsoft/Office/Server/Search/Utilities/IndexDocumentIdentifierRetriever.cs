using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Ceres.CoreServices.Tools.Management.Client;
using Microsoft.Ceres.SearchCore.Admin;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Administration.Topology;

namespace Microsoft.Office.Server.Search.Utilities;

public sealed class IndexDocumentIdentifierRetriever
{
	private readonly SearchServiceApplication searchApp;

	public IndexDocumentIdentifierRetriever(SearchServiceApplication searchApp)
	{
		this.searchApp = searchApp;
	}

	public bool CheckIfDocumentIdentifierExistsInIndex(long documentIdentifier)
	{
		foreach (ISearchTopology activeTopology in searchApp.ActiveTopologies)
		{
			SystemClient client = activeTopology.GetSystemClient();
			try
			{
				List<Uri> source = ((AbstractSystemClient)client).SystemManagerLocations.ToList();
				ULS.SendTraceTag(23389320u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "[RetrieveDocumentIdentifiersHelper][{0}]: Manager locations: {1}", activeTopology.ConstellationName, string.Join(", ", source.Select((Uri l) => l.ToString())));
				List<IIndexDiagnostics> list = (from l in source
					select client.GetManagementClient(l) into c
					select ((AbstractManagementClient)c).GetManagementAgent<IIndexDiagnostics>("IndexController")).ToList();
				ULS.SendTraceTag(23389321u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "[RetrieveDocumentIdentifiersHelper][{0}]: Number of index controllers: {1}", activeTopology.ConstellationName, list.Count);
				foreach (IIndexDiagnostics item in list)
				{
					long[] documentIdentifiers = item.GetDocumentIdentifiers(documentIdentifier);
					if (documentIdentifiers != null && documentIdentifiers.Length > 0 && documentIdentifiers[0] == documentIdentifier)
					{
						return true;
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(23389322u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "[RetrieveDocumentIdentifiersHelper][{0}]: Failed with exception. Will continue. Exception: {1}", activeTopology.ConstellationName, ex.ToString());
			}
			finally
			{
				try
				{
					((AbstractSystemClient)client).Disconnect();
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(23389323u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "[RetrieveDocumentIdentifiersHelper][{0}]: Failed to close client: {1}", activeTopology.ConstellationName, ex2.ToString());
				}
			}
		}
		return false;
	}

	public long[] RetrieveDocumentIdentifiers(long firstIdentifier)
	{
		return RetrieveDocumentIdentifiersHelper(firstIdentifier, null);
	}

	public long[] RetrieveDocumentIdentifiers(long firstIdentifier, Guid tenant)
	{
		return RetrieveDocumentIdentifiersHelper(firstIdentifier, tenant);
	}

	private long[] RetrieveDocumentIdentifiersHelper(long firstIdentifier, Guid? tenant)
	{
		List<long> list = new List<long>();
		foreach (ISearchTopology activeTopology in searchApp.ActiveTopologies)
		{
			SystemClient client = activeTopology.GetSystemClient();
			try
			{
				List<Uri> source = ((AbstractSystemClient)client).SystemManagerLocations.ToList();
				ULS.SendTraceTag(23389324u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "[RetrieveDocumentIdentifiersHelper][{0}]: Manager locations: {1}", activeTopology.ConstellationName, string.Join(", ", source.Select((Uri l) => l.ToString())));
				List<IIndexDiagnostics> list2 = (from l in source
					select client.GetManagementClient(l) into c
					select ((AbstractManagementClient)c).GetManagementAgent<IIndexDiagnostics>("IndexController")).ToList();
				ULS.SendTraceTag(23389325u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "[RetrieveDocumentIdentifiersHelper][{0}]: Number of index controllers: {1}", activeTopology.ConstellationName, list2.Count);
				foreach (IIndexDiagnostics item in list2)
				{
					long[] array = (tenant.HasValue ? item.GetDocumentIdentifiersPerTenant(firstIdentifier, tenant.Value) : item.GetDocumentIdentifiers(firstIdentifier));
					if (array != null)
					{
						list.AddRange(array);
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(23389326u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "[RetrieveDocumentIdentifiersHelper][{0}]: Failed with exception. Will continue. Exception: {1}", activeTopology.ConstellationName, ex.ToString());
			}
			finally
			{
				try
				{
					((AbstractSystemClient)client).Disconnect();
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(23389327u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "[RetrieveDocumentIdentifiersHelper][{0}]: Failed to close client: {1}", activeTopology.ConstellationName, ex2.ToString());
				}
			}
		}
		return list.ToArray();
	}
}
