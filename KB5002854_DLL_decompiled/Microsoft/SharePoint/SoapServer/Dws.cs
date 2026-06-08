using System;
using System.Web.Services;

namespace Microsoft.SharePoint.SoapServer;

[WebService(Namespace = "http://schemas.microsoft.com/sharepoint/soap/dws/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
public class Dws : GenericService, IDws
{
	[WebMethod]
	public string CreateDws(string name, string users, string title, string documents)
	{
		try
		{
			IDws dws = base.Factory.CreateDws();
			return dws.CreateDws(name, users, title, documents);
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public string DeleteDws()
	{
		try
		{
			IDws dws = base.Factory.CreateDws();
			return dws.DeleteDws();
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public string GetDwsMetaData(string document, string id, bool minimal)
	{
		try
		{
			IDws dws = base.Factory.CreateDws();
			return dws.GetDwsMetaData(document, id, minimal);
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public string GetDwsData(string document, string lastUpdate)
	{
		try
		{
			IDws dws = base.Factory.CreateDws();
			return dws.GetDwsData(document, lastUpdate);
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public string UpdateDwsData(string updates, string meetingInstance)
	{
		try
		{
			IDws dws = base.Factory.CreateDws();
			return dws.UpdateDwsData(updates, meetingInstance);
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public string RemoveDwsUser(string id)
	{
		try
		{
			IDws dws = base.Factory.CreateDws();
			return dws.RemoveDwsUser(id);
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public string RenameDws(string title)
	{
		try
		{
			IDws dws = base.Factory.CreateDws();
			return dws.RenameDws(title);
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public string FindDwsDoc(string id)
	{
		try
		{
			IDws dws = base.Factory.CreateDws();
			return dws.FindDwsDoc(id);
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public string CanCreateDwsUrl(string url)
	{
		try
		{
			IDws dws = base.Factory.CreateDws();
			return dws.CanCreateDwsUrl(url);
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public string CreateFolder(string url)
	{
		try
		{
			IDws dws = base.Factory.CreateDws();
			return dws.CreateFolder(url);
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public string DeleteFolder(string url)
	{
		try
		{
			IDws dws = base.Factory.CreateDws();
			return dws.DeleteFolder(url);
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}
}
