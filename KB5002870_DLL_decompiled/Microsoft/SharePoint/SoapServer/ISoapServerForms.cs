namespace Microsoft.SharePoint.SoapServer;

public interface ISoapServerForms
{
	SoapXmlElement GetFormCollection(string ListName);

	SoapXmlElement GetForm(string ListName, string FormName);
}
