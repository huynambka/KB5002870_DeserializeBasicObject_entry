using System;
using System.Collections.Generic;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.Planning;
using Microsoft.Ceres.SearchCore.Services.Query;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService;

internal interface IQueryDispatchRouter
{
	IIndexCellSelection LookupIndexSystemSources(Guid tenantId, IList<ConstellationInfo> targets, string indexScope, RequestLoadMap loadMap);
}
