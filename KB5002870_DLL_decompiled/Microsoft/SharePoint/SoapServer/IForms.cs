namespace Microsoft.SharePoint.SoapServer;

public interface IForms
{
	string GetFormCollection(string ListName);

	string GetForm(string ListName, string FormName);
}
