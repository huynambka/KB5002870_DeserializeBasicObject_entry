using System.Net;
using System.Security.Cryptography.X509Certificates;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Connector.BDC.Notes;

public class NotesSystemUtility : StructuredRepositorySystemUtility<NotesWebApplicationProxy>
{
	private static NotesWebApplicationProxy GetApplicationProxy()
	{
		NotesWebApplicationProxy val = null;
		SPFarm local = SPFarm.Local;
		if ((SPPersistedObject)(object)local != (SPPersistedObject)null)
		{
			NotesWebServiceProxy value = ((SPPersistedObjectCollection<SPServiceProxy>)(object)local.ServiceProxies).GetValue<NotesWebServiceProxy>();
			if ((SPPersistedObject)(object)value != (SPPersistedObject)null)
			{
				val = ((SPPersistedObjectCollection<SPServiceApplicationProxy>)(object)((SPServiceProxy)value).ApplicationProxies).GetValue<NotesWebApplicationProxy>(StringResourceManager.GetString(LocStringId.LotusNotesConnectorWebServiceName));
				if ((SPPersistedObject)(object)val == (SPPersistedObject)null)
				{
					foreach (SPServiceApplicationProxy item in (SPPersistedObjectCollection<SPServiceApplicationProxy>)(object)((SPServiceProxy)value).ApplicationProxies)
					{
						val = (NotesWebApplicationProxy)(object)((item is NotesWebApplicationProxy) ? item : null);
						if ((SPPersistedObject)(object)val != (SPPersistedObject)null)
						{
							break;
						}
					}
				}
			}
		}
		return val;
	}

	protected override NotesWebApplicationProxy CreateProxy()
	{
		return GetApplicationProxy();
	}

	protected override void DisposeProxy(NotesWebApplicationProxy proxy)
	{
	}

	protected override void SetConnectionString(NotesWebApplicationProxy proxy, string connectionString)
	{
	}

	protected override void SetCredentials(NotesWebApplicationProxy proxy, string userName, string passWord)
	{
	}

	protected override void SetCookies(NotesWebApplicationProxy proxy, CookieContainer cookies)
	{
	}

	protected override void SetCertificates(NotesWebApplicationProxy proxy, X509CertificateCollection certificates)
	{
	}

	protected override void SetProxyServerInfo(NotesWebApplicationProxy proxy, string proxyServerName, string bypassList, bool bypassProxyForLocalAddress)
	{
	}
}
