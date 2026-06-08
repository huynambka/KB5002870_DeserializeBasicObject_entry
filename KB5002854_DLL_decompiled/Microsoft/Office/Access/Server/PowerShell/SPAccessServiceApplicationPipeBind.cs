using System;
using Microsoft.Office.Access.Server.Administration;
using Microsoft.Office.Access.Server.MossHost;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Access.Server.PowerShell;

internal sealed class SPAccessServiceApplicationPipeBind : SPCmdletPipeBind<AccessServerWebServiceApplication>
{
	private AccessServerWebServiceApplication m_currentObject;

	private Guid m_applicationId = Guid.Empty;

	private string m_applicationName;

	public SPAccessServiceApplicationPipeBind(AccessServerWebServiceApplication applicationObject)
		: base(applicationObject)
	{
		m_currentObject = applicationObject;
	}

	public SPAccessServiceApplicationPipeBind(Guid guid)
	{
		m_applicationId = guid;
	}

	public SPAccessServiceApplicationPipeBind(string name)
	{
		m_applicationName = name;
	}

	public override AccessServerWebServiceApplication Read()
	{
		AccessServerWebServiceApplication accessServerWebServiceApplication = m_currentObject;
		if ((SPPersistedObject)(object)accessServerWebServiceApplication == (SPPersistedObject)null)
		{
			if (Guid.Empty == m_applicationId)
			{
				if (!string.IsNullOrEmpty(m_applicationName))
				{
					accessServerWebServiceApplication = AccessServerWebService.Local.GetWebApplicationByName(m_applicationName);
				}
				if ((SPPersistedObject)(object)accessServerWebServiceApplication == (SPPersistedObject)null)
				{
					try
					{
						Guid applicationId = new Guid(m_applicationName);
						accessServerWebServiceApplication = AccessServerWebService.Local.GetWebApplicationById(applicationId);
					}
					catch (FormatException)
					{
					}
				}
			}
			if ((SPPersistedObject)(object)accessServerWebServiceApplication == (SPPersistedObject)null)
			{
				accessServerWebServiceApplication = ((!(Guid.Empty == m_applicationId)) ? AccessServerWebService.Local.GetWebApplicationById(m_applicationId) : AccessServerWebService.Local.GetWebApplicationByName(m_applicationName));
			}
			if ((SPPersistedObject)(object)accessServerWebServiceApplication == (SPPersistedObject)null)
			{
				throw new SettingException(AccessServerMessageId.SettingApplicationNameNotFound, m_applicationName);
			}
		}
		if ((SPPersistedObject)(object)accessServerWebServiceApplication != (SPPersistedObject)null)
		{
			accessServerWebServiceApplication.DemandAdministrationReadAccess();
		}
		return accessServerWebServiceApplication;
	}

	protected override void Discover(AccessServerWebServiceApplication instance)
	{
	}
}
