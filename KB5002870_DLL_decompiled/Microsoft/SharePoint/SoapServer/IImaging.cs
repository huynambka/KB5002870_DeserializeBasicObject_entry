using System.Xml;

namespace Microsoft.SharePoint.SoapServer;

public interface IImaging
{
	SoapXmlElement ListPictureLibrary();

	SoapXmlElement Upload(string strListName, string strFolder, byte[] bytes, string fileName, bool fOverWriteIfExist);

	SoapXmlElement Delete(string strListName, string strFolder, string[] itemFileNames);

	SoapXmlElement GetItemsXMLData(string strListName, string strFolder, string[] itemFileNames);

	SoapXmlElement GetItemsByIds(string strListName, uint[] ids);

	XmlDocument Download(string strListName, string strFolder, string[] itemFileNames, uint type, bool fFetchOriginalIfNotAvailable);

	SoapXmlElement Edit(string strListName, string strFolder, string itemFileName, XmlElement recipe);

	SoapXmlElement GetListItems(string strListName, string strFolder);

	SoapXmlElement CheckSubwebAndList(string strUrl);

	SoapXmlElement Rename(string strListName, string strFolder, XmlElement request);

	SoapXmlElement CreateNewFolder(string strListName, string strParentFolder);
}
