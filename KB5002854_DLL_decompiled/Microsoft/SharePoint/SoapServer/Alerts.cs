using System;
using System.Web.Services;

namespace Microsoft.SharePoint.SoapServer;

[WebService(Namespace = "http://schemas.microsoft.com/sharepoint/soap/2002/1/alerts/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
public class Alerts : GenericService, IAlerts
{
	private IAlerts m_AlertsImpl;

	public Alerts()
	{
		m_AlertsImpl = base.Factory.CreateAlerts();
	}

	[WebMethod]
	public AlertInfo GetAlerts()
	{
		try
		{
			return m_AlertsImpl.GetAlerts();
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public DeleteFailure[] DeleteAlerts(string[] IDs)
	{
		try
		{
			return m_AlertsImpl.DeleteAlerts(IDs);
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}
}
