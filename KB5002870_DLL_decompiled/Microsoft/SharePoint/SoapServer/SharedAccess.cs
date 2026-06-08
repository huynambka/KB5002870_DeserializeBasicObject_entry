using System;
using System.Web.Services;

namespace Microsoft.SharePoint.SoapServer;

[WebService(Namespace = "http://schemas.microsoft.com/sharepoint/soap/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
public class SharedAccess : GenericService, ISharedAccess
{
	private ISharedAccess m_SharedAccessImpl;

	public SharedAccess()
	{
		m_SharedAccessImpl = base.Factory.CreateSharedAccess();
	}

	[WebMethod]
	public bool IsOnlyClient(Guid id)
	{
		try
		{
			return m_SharedAccessImpl.IsOnlyClient(id);
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}
}
