using System;
using System.Net;
using Microsoft.Office.Access.Services.Host;
using Microsoft.Office.Access.Services.OM;
using Microsoft.SharePoint;

namespace Microsoft.Office.Access.Services.PowerShell;

public sealed class AccessServicesDatabase
{
	private RequestApplication m_requestApplication;

	private bool m_isCredentialsSet;

	private NetworkCredential m_dboCredential;

	private NetworkCredential m_customCredential;

	private Application m_application;

	internal Application Application
	{
		get
		{
			if (m_application == null)
			{
				m_application = new Application(m_requestApplication);
			}
			return m_application;
		}
	}

	public Uri Url { get; private set; }

	public Guid ServerReferenceId { get; private set; }

	public string DatabaseName { get; private set; }

	public string DatabaseServer { get; private set; }

	public DateTime? LastAccessedDate { get; private set; }

	public string StorageState { get; private set; }

	public NetworkCredential DboCredential
	{
		get
		{
			EnsureCredentials();
			return m_dboCredential;
		}
	}

	public NetworkCredential CustomCredential
	{
		get
		{
			EnsureCredentials();
			return m_customCredential;
		}
	}

	private void EnsureCredentials()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected O, but got Unknown
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		if (!m_isCredentialsSet)
		{
			SPSite val = new SPSite(Url.AbsoluteUri);
			try
			{
				SPServiceContextScope val2 = new SPServiceContextScope(SPServiceContext.GetContext(val));
				try
				{
					m_dboCredential = Application.DatabaseConfiguration.DatabaseLogin;
					m_customCredential = Application.DatabaseConfiguration.DatabaseCustomLogin;
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		m_isCredentialsSet = true;
	}

	internal AccessServicesDatabase(RequestApplication requestApplication)
	{
		m_requestApplication = requestApplication;
		ServerReferenceId = requestApplication.ServerReferenceId;
		DatabaseName = requestApplication.DatabaseName;
		Url = requestApplication.Url;
		LastAccessedDate = requestApplication.LastAccessedDate;
		StorageState = requestApplication.StorageState;
		IDatabaseServer serverConfiguration = ApplicationHost.SessionHostInstance.GetServerConfiguration(requestApplication.ServerReferenceId);
		if (serverConfiguration != null)
		{
			DatabaseServer = serverConfiguration.ServerName;
		}
		else
		{
			DatabaseServer = null;
		}
	}

	public override string ToString()
	{
		return DatabaseName;
	}
}
