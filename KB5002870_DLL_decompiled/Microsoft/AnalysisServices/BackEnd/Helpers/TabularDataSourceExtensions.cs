using System;
using Microsoft.AnalysisServices.Tabular;

namespace Microsoft.AnalysisServices.BackEnd.Helpers;

public static class TabularDataSourceExtensions
{
	public static ProviderDataSource GetProviderDataSource(this DataSource dataSource)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)dataSource.Type == 1)
		{
			return (ProviderDataSource)(object)((dataSource is ProviderDataSource) ? dataSource : null);
		}
		throw new InvalidOperationException("DataSource was not of the provider type.");
	}
}
