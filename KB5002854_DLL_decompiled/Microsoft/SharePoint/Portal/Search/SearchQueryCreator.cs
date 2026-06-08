namespace Microsoft.SharePoint.Portal.Search;

internal class SearchQueryCreator
{
	public static string FreeTextPropertyWeights = "  WITH (\r\n\"DAV:contentclass\":0,\r\n\"urn:schemas.microsoft.com:fulltextqueryinfo:description\":0,\r\n\"urn:schemas.microsoft.com:fulltextqueryinfo:sourcegroup\":0,\r\n\"urn:schemas.microsoft.com:fulltextqueryinfo:cataloggroup\":0,\r\n\"urn:schemas-microsoft-com:office:office#Keywords\":1.0,\r\n\"urn:schemas-microsoft-com:office:office#Title\":0.9,\r\n\"DAV:displayname\":0.9,\r\n\"urn:schemas-microsoft-com:publishing:Category\":0.8,\r\n\"urn:schemas-microsoft-com:office:office#Subject\":0.8,\r\n\"urn:schemas-microsoft-com:office:office#Author\":0.7,\r\n\"urn:schemas-microsoft-com:office:office#Description\":0.5,\r\n\"urn:schemas-microsoft-com:sharepoint:portal:profile:PreferredName\":0.2,\r\ncontents:0.1,\r\n*:0.05\r\n) AS #WeightedProps \r\n".Replace("\r", string.Empty).Replace("\n", string.Empty);

	public static string FreeTextOptimizedPropertyWeights = " WITH (\r\n\"DAV:displayname\":0.9,\r\n\"urn:schemas-microsoft-com:publishing:Category\":0.8,\r\n\"urn:schemas-microsoft-com:office:office#Keywords\":1.0,\r\n\"urn:schemas-microsoft-com:office:office#Subject\":0.8,\r\n\"urn:schemas-microsoft-com:office:office#Title\":0.9,\r\n\"urn:schemas-microsoft-com:office:office#Author\":0.7,\r\n\"urn:schemas-microsoft-com:office:office#Description\":0.5,\r\n\"urn:schemas-microsoft-com:sharepoint:portal:profile:PreferredName\":0.2\r\n) AS #WeightedProps \r\n".Replace("\r", string.Empty).Replace("\n", string.Empty);

	public static string GenerateMonarchQuery(string QueryInfo, bool fOptimize)
	{
		if (fOptimize)
		{
			return FreeTextOptimizedPropertyWeights + QueryInfo;
		}
		return FreeTextPropertyWeights + QueryInfo;
	}
}
