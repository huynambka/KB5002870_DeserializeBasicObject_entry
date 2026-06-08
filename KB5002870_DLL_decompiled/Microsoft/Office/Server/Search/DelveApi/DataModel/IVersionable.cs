namespace Microsoft.Office.Server.Search.DelveApi.DataModel;

public interface IVersionable<T>
{
	T ToVersion(int version);
}
