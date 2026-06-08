using System;
using System.Web.Services;

namespace Microsoft.SharePoint.SoapServer;

[WebService(Namespace = "http://schemas.microsoft.com/sharepoint/soap/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
public class Forms : GenericService, ISoapServerForms
{
	private IForms m_FormsImpl;

	public Forms()
	{
		m_FormsImpl = base.Factory.CreateForms();
	}

	[WebMethod]
	public SoapXmlElement GetFormCollection(string listName)
	{
		try
		{
			return SoapXml.String2SoapXmlElement(m_FormsImpl.GetFormCollection(listName));
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public SoapXmlElement GetForm(string listName, string formUrl)
	{
		try
		{
			return SoapXml.String2SoapXmlElement(m_FormsImpl.GetForm(listName, formUrl));
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}
}
