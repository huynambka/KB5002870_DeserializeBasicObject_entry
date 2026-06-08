using System;
using System.Collections.Generic;
using Microsoft.Ceres.SearchCore.Services.Query;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService;

internal interface IRefinerManager : IDisposable
{
	bool SetRefinerSpecs(IEnumerable<string> specs);

	string GetAggregationSpec();

	bool SetAggregationData(IEnumerable<byte[]> data);

	IList<RefinerResult> GetResults();
}
