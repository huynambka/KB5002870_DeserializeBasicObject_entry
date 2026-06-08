namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint;

internal interface IPreviewUrlBuilder
{
	string BuildPreviewUrl(string siteId, string webId, string uniqueId, ulong docId, string token, string path);
}
