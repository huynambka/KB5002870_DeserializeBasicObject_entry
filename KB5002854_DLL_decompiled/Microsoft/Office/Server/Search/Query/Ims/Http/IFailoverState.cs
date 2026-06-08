namespace Microsoft.Office.Server.Search.Query.Ims.Http;

public interface IFailoverState
{
	bool IsPrimary();

	string PrimaryLocation();
}
