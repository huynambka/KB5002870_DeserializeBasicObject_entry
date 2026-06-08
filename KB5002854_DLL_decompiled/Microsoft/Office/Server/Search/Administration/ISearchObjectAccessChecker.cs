namespace Microsoft.Office.Server.Search.Administration;

internal interface ISearchObjectAccessChecker
{
	bool CheckChildFarmRights(SearchObjectOwner owner, SearchObjectRight right, bool throwException);
}
