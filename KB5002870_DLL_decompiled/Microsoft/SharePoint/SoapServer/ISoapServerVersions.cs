namespace Microsoft.SharePoint.SoapServer;

public interface ISoapServerVersions
{
	SoapXmlElement GetVersions(string fileName);

	SoapXmlElement RestoreVersion(string fileName, string fileVersion);

	SoapXmlElement DeleteVersion(string fileName, string fileVersion);

	SoapXmlElement DeleteAllVersions(string fileName);
}
