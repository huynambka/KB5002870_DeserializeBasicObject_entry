using System;
using System.Management.Automation;
using Microsoft.Office.Access.Services.Database;
using Microsoft.Office.Access.Services.Host;
using Microsoft.Office.Access.Services.MossHost;
using Microsoft.SharePoint;

namespace Microsoft.Office.Access.Services.PowerShell;

[CLSCompliant(false)]
public sealed class AccessServicesDatabaseServer
{
	private bool m_databaseServerCredentialSet;

	private PSCredential m_databaseServerCredential;

	internal SPServiceContext ServiceContext { get; private set; }

	internal Microsoft.Office.Access.Services.MossHost.AccessServicesDatabaseServerGroup DatabaseServerGroup { get; private set; }

	internal Microsoft.Office.Access.Services.MossHost.AccessServicesDatabaseServer DatabaseServer { get; private set; }

	public bool AvailableForCreate => DatabaseServer.AvailableForCreate;

	public Guid ServerReferenceId => DatabaseServer.ServerReferenceId;

	public string GroupName
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Expected O, but got Unknown
			SPServiceContextScope val = new SPServiceContextScope(ServiceContext);
			try
			{
				return DatabaseServerGroup.GroupName;
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
	}

	public string ServerName
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Expected O, but got Unknown
			SPServiceContextScope val = new SPServiceContextScope(ServiceContext);
			try
			{
				return DatabaseServer.PrimaryServerName;
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
	}

	public string SecondaryServerName
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Expected O, but got Unknown
			SPServiceContextScope val = new SPServiceContextScope(ServiceContext);
			try
			{
				return DatabaseServer.SecondaryServerName;
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
	}

	public PSCredential DatabaseServerCredential
	{
		get
		{
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Expected O, but got Unknown
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Expected O, but got Unknown
			if (!m_databaseServerCredentialSet)
			{
				SPServiceContextScope val = new SPServiceContextScope(ServiceContext);
				try
				{
					using (new RequestCache())
					{
						if (DatabaseServer.ServerSecretId != null)
						{
							LoginConfiguration secureStoreLogin = RequestCache.GetSecureStoreLogin(DatabaseServer.ServerSecretId, LoginType.ServerLogin);
							m_databaseServerCredential = new PSCredential(secureStoreLogin.UserName, secureStoreLogin.SecurePassword);
						}
					}
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
				m_databaseServerCredentialSet = true;
			}
			return m_databaseServerCredential;
		}
	}

	public bool Encrypt
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Expected O, but got Unknown
			SPServiceContextScope val = new SPServiceContextScope(ServiceContext);
			try
			{
				return DatabaseServer.Encrypt;
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
	}

	public bool TrustServerCertificate
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Expected O, but got Unknown
			SPServiceContextScope val = new SPServiceContextScope(ServiceContext);
			try
			{
				return DatabaseServer.TrustServerCertificate;
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
	}

	public bool Failover
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Expected O, but got Unknown
			SPServiceContextScope val = new SPServiceContextScope(ServiceContext);
			try
			{
				return DatabaseServer.Failover;
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
	}

	internal string UserDomain
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Expected O, but got Unknown
			SPServiceContextScope val = new SPServiceContextScope(ServiceContext);
			try
			{
				return DatabaseServer.UserDomain;
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
	}

	public LoginType LoginType
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Expected O, but got Unknown
			SPServiceContextScope val = new SPServiceContextScope(ServiceContext);
			try
			{
				return DatabaseServer.LoginType;
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
	}

	public DatabaseServerStates State => DatabaseServer.State;

	public ServerStateOwner StateOwner => DatabaseServer.StateOwner;

	private AccessServicesDatabaseServer()
	{
	}

	internal AccessServicesDatabaseServer(SPServiceContext serviceContext, Microsoft.Office.Access.Services.MossHost.AccessServicesDatabaseServerGroup databaseServerGroup, Microsoft.Office.Access.Services.MossHost.AccessServicesDatabaseServer databaseServer)
	{
		ServiceContext = serviceContext;
		DatabaseServerGroup = databaseServerGroup;
		DatabaseServer = databaseServer;
	}

	public override string ToString()
	{
		return ServerName;
	}
}
