using System.Collections.ObjectModel;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPDataRetrievalServicesSettings
{
	private SPWebApplication m_Application;

	public bool ServicesEnabled => m_Application.DataRetrievalProvider.Enabled;

	public int MaxResponseSize => m_Application.DataRetrievalProvider.MaximumResponseSize;

	public bool UpdateAllowed => m_Application.DataRetrievalProvider.UpdateAllowed;

	public int RequestTimeout => m_Application.DataRetrievalProvider.RequestTimeout;

	public bool DataSourceControlEnabled => m_Application.DataRetrievalProvider.DataSourceControlEnabled;

	public string[] EnabledOleDbProviders
	{
		get
		{
			Collection<string> oleDbProviders = m_Application.DataRetrievalProvider.OleDbProviders;
			string[] array = new string[oleDbProviders.Count];
			oleDbProviders.CopyTo(array, 0);
			return array;
		}
	}

	internal SPDataRetrievalServicesSettings(SPWeb spweb)
	{
		m_Application = spweb.Site.WebApplication;
		if (m_Application.InheritDataRetrievalSettings)
		{
			m_Application = SPAdministrationWebApplication.GetInstanceLocalToFarm(m_Application.Farm);
		}
	}
}
