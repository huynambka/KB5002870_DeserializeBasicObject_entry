namespace Microsoft.SharePoint.WebPartPages;

public interface IConnectionData
{
	bool GetRequiresData();

	void GetData();
}
