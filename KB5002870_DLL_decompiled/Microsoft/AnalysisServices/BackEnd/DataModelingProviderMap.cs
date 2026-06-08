namespace Microsoft.AnalysisServices.BackEnd;

internal static class DataModelingProviderMap
{
	private const string ORACLE_PROVIDER = "MSDAORA.1";

	private const string ACCESS_PROVIDER = "Microsoft.Jet.OLEDB.4.0";

	private static readonly string SQL_PROVIDER = "SQLNCLI11";

	internal static string GetDefaultProviderName(DataSourceType dataSourceType)
	{
		return dataSourceType switch
		{
			DataSourceType.SqlServer => SQL_PROVIDER, 
			DataSourceType.Oracle => "MSDAORA.1", 
			DataSourceType.Access => "Microsoft.Jet.OLEDB.4.0", 
			_ => string.Empty, 
		};
	}
}
