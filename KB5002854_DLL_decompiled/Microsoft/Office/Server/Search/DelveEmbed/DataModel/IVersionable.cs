namespace Microsoft.Office.Server.Search.DelveEmbed.DataModel;

public interface IVersionable<T>
{
	T ToVersion(int version);
}
