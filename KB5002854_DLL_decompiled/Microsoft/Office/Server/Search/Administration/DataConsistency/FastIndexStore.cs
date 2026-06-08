using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Ceres.CoreServices.Tools.Management.Client;
using Microsoft.Ceres.SearchCore.Admin;

namespace Microsoft.Office.Server.Search.Administration.DataConsistency;

public class FastIndexStore : IContentStore
{
	public enum FastIndexStoreFilter
	{
		Indexed,
		IndexedExternalUrls
	}

	private readonly SystemClient systemClient;

	private readonly string IndexAgentName = "IndexController";

	private readonly long ExternalUrlStartingId = 4294967296L;

	private FastIndexStoreFilter filter;

	public string Name => string.Concat("FastIndex [", filter, "]");

	public long StartId
	{
		get
		{
			if (filter != FastIndexStoreFilter.IndexedExternalUrls)
			{
				return 0L;
			}
			return ExternalUrlStartingId;
		}
	}

	public FastIndexStore(SystemClient systemClient, FastIndexStoreFilter filter)
	{
		this.systemClient = systemClient;
		this.filter = filter;
	}

	public long[] GetDocIds(long fromDocId)
	{
		if (systemClient == null)
		{
			throw new ArgumentException("SystemClient is null");
		}
		if (filter == FastIndexStoreFilter.Indexed)
		{
			if (fromDocId >= ExternalUrlStartingId)
			{
				return new long[0];
			}
			IIndexDiagnostics managementAgentClient = ((AbstractSystemClient)systemClient).GetManagementAgentClient<IIndexDiagnostics>(((AbstractSystemClient)systemClient).NodeName, IndexAgentName);
			List<long> list = new List<long>();
			long[] documentIdentifiers = managementAgentClient.GetDocumentIdentifiers(fromDocId);
			if (documentIdentifiers != null)
			{
				list.AddRange(documentIdentifiers);
				if (list.Count > 0 && list.Last() >= ExternalUrlStartingId)
				{
					list.RemoveAll((long x) => x >= ExternalUrlStartingId);
				}
			}
			return list.ToArray();
		}
		if (filter == FastIndexStoreFilter.IndexedExternalUrls)
		{
			if (fromDocId < ExternalUrlStartingId)
			{
				throw new ArgumentException($"FastServer Index [ {FastIndexStoreFilter.IndexedExternalUrls} ]: FromId {fromDocId} is less than ExternalUrlStartingId");
			}
			IIndexDiagnostics managementAgentClient2 = ((AbstractSystemClient)systemClient).GetManagementAgentClient<IIndexDiagnostics>(((AbstractSystemClient)systemClient).NodeName, IndexAgentName);
			return managementAgentClient2.GetDocumentIdentifiers(fromDocId);
		}
		return new long[0];
	}

	public long[] GetDocIds(long fromDocId, long toDocId)
	{
		throw new NotSupportedException("FastServer Index does not support range queries for getting document identifiers.");
	}
}
