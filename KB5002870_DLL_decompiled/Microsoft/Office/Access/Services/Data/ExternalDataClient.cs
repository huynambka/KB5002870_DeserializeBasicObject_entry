namespace Microsoft.Office.Access.Services.Data;

internal static class ExternalDataClient
{
	public static IExternalDataQuery ExecuteQuery(QueryInfo qi, int maxRows)
	{
		return qi.ExternalLink.ExecuteQuery(qi, maxRows);
	}
}
