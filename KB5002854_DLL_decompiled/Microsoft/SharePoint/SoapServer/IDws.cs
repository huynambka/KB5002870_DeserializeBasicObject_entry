namespace Microsoft.SharePoint.SoapServer;

public interface IDws
{
	string CreateDws(string name, string users, string title, string documents);

	string DeleteDws();

	string GetDwsMetaData(string document, string id, bool minimal);

	string GetDwsData(string document, string lastUpdate);

	string UpdateDwsData(string updates, string meetingInstance);

	string RemoveDwsUser(string id);

	string RenameDws(string title);

	string FindDwsDoc(string id);

	string CanCreateDwsUrl(string url);

	string CreateFolder(string url);

	string DeleteFolder(string url);
}
