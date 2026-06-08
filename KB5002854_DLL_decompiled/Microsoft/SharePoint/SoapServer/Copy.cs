using System;
using System.Web.Services;

namespace Microsoft.SharePoint.SoapServer;

[WebService(Namespace = "http://schemas.microsoft.com/sharepoint/soap/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
public class Copy : GenericService, ICopy
{
	private ICopy m_CopyImpl;

	public Copy()
	{
		m_CopyImpl = base.Factory.CreateCopy();
	}

	[WebMethod]
	public uint CopyIntoItemsLocal(string SourceUrl, DestinationUrlCollection DestinationUrls, out CopyResultCollection Results)
	{
		try
		{
			return m_CopyImpl.CopyIntoItemsLocal(SourceUrl, DestinationUrls, out Results);
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public uint CopyIntoItems(string SourceUrl, DestinationUrlCollection DestinationUrls, FieldInformationCollection Fields, byte[] Stream, out CopyResultCollection Results)
	{
		try
		{
			return m_CopyImpl.CopyIntoItems(SourceUrl, DestinationUrls, Fields, Stream, out Results);
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public uint GetItem(string Url, out FieldInformationCollection Fields, out byte[] Stream)
	{
		try
		{
			return m_CopyImpl.GetItem(Url, out Fields, out Stream);
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}
}
