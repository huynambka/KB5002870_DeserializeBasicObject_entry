namespace Microsoft.Office.Server.Search.Administration.Query;

public interface IDatacenterInfoProvider
{
	string GetDatacenterEnvironment();

	string GetEndpointFqdn(string farmLabel);
}
