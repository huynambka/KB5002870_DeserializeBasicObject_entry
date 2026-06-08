using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Administration;

internal class SearchServiceApplicationMapProvider : ISPScaleOutDatabaseMapProvider
{
	private SearchServiceApplication _ssa;

	public Guid Id => ((SPPersistedObject)_ssa).Id;

	internal SearchServiceApplicationMapProvider(SearchServiceApplication ssa)
	{
		_ssa = ssa;
	}

	public IList<SPScaleOutDatabaseMapEntry> GetScaleOutDatabaseMap()
	{
		return _ssa.GetServiceApplicationScaleOutDatabaseMap();
	}
}
