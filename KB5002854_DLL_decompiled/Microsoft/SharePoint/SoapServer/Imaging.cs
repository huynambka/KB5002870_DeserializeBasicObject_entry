using System;
using System.Web.Services;
using System.Xml;

namespace Microsoft.SharePoint.SoapServer;

[WebService(Namespace = "http://schemas.microsoft.com/sharepoint/soap/ois/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
public class Imaging : GenericService, IImaging
{
	[WebMethod]
	public SoapXmlElement ListPictureLibrary()
	{
		try
		{
			IImaging imaging = base.Factory.CreateImaging();
			return imaging.ListPictureLibrary();
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public SoapXmlElement Upload(string strListName, string strFolder, byte[] bytes, string fileName, bool fOverWriteIfExist)
	{
		try
		{
			IImaging imaging = base.Factory.CreateImaging();
			return imaging.Upload(strListName, strFolder, bytes, fileName, fOverWriteIfExist);
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public SoapXmlElement GetItemsXMLData(string strListName, string strFolder, string[] itemFileNames)
	{
		try
		{
			IImaging imaging = base.Factory.CreateImaging();
			return imaging.GetItemsXMLData(strListName, strFolder, itemFileNames);
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public SoapXmlElement GetItemsByIds(string strListName, uint[] ids)
	{
		try
		{
			IImaging imaging = base.Factory.CreateImaging();
			return imaging.GetItemsByIds(strListName, ids);
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public SoapXmlElement Delete(string strListName, string strFolder, string[] itemFileNames)
	{
		try
		{
			IImaging imaging = base.Factory.CreateImaging();
			return imaging.Delete(strListName, strFolder, itemFileNames);
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public XmlDocument Download(string strListName, string strFolder, string[] itemFileNames, uint type, bool fFetchOriginalIfNotAvailable)
	{
		try
		{
			IImaging imaging = base.Factory.CreateImaging();
			return imaging.Download(strListName, strFolder, itemFileNames, type, fFetchOriginalIfNotAvailable);
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public SoapXmlElement Edit(string strListName, string strFolder, string itemFileName, XmlElement recipe)
	{
		try
		{
			IImaging imaging = base.Factory.CreateImaging();
			return imaging.Edit(strListName, strFolder, itemFileName, recipe);
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public SoapXmlElement GetListItems(string strListName, string strFolder)
	{
		try
		{
			IImaging imaging = base.Factory.CreateImaging();
			return imaging.GetListItems(strListName, strFolder);
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public SoapXmlElement CheckSubwebAndList(string strUrl)
	{
		try
		{
			IImaging imaging = base.Factory.CreateImaging();
			return imaging.CheckSubwebAndList(strUrl);
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public SoapXmlElement Rename(string strListName, string strFolder, XmlElement request)
	{
		try
		{
			IImaging imaging = base.Factory.CreateImaging();
			return imaging.Rename(strListName, strFolder, request);
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public SoapXmlElement CreateNewFolder(string strListName, string strParentFolder)
	{
		try
		{
			IImaging imaging = base.Factory.CreateImaging();
			return imaging.CreateNewFolder(strListName, strParentFolder);
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}
}
