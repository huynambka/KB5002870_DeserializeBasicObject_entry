using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Management.Automation;
using System.Net;
using Microsoft.Office.Access.Services.Database;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Access.Services.PowerShell;

[Cmdlet("Copy", "SPAccessServicesDatabaseCredentials", SupportsShouldProcess = false)]
[SPCmdlet(RequireLocalFarmExist = true)]
internal sealed class CopySPAccessServicesDatabaseCredentials : SPCmdlet
{
	private string m_url;

	private string m_sourceServer;

	private string m_targetServer;

	private NetworkCredential m_serverCredential;

	[Parameter(Mandatory = true, Position = 0)]
	public string AppUrl
	{
		get
		{
			return m_url;
		}
		set
		{
			m_url = value;
		}
	}

	[Parameter(Mandatory = true, ValueFromPipeline = true)]
	public SPServiceContextPipeBind ServiceContext { get; set; }

	[Parameter(Mandatory = true)]
	public string SourceServer
	{
		get
		{
			return m_sourceServer;
		}
		set
		{
			m_sourceServer = value;
		}
	}

	[Parameter(Mandatory = true)]
	public string TargetServer
	{
		get
		{
			return m_targetServer;
		}
		set
		{
			m_targetServer = value;
		}
	}

	[Parameter(Mandatory = true)]
	public NetworkCredential ServerCredential
	{
		get
		{
			return m_serverCredential;
		}
		set
		{
			m_serverCredential = value;
		}
	}

	protected override void InternalProcessRecord()
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Expected O, but got Unknown
		ULS.SendTraceTag(2487239u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "Copying database credentials from Source : '{0}' to Target : '{1}'", m_sourceServer, m_targetServer);
		if (m_sourceServer.Equals(m_targetServer))
		{
			throw new InvalidOperationException("Target server cannot be same as the source server");
		}
		SPServiceContext val = ServiceContext.Resolve();
		if (val == (SPServiceContext)null)
		{
			((SPCmdlet)this).SkipProcessCurrentRecord();
			return;
		}
		SPServiceContextScope val2 = new SPServiceContextScope(val);
		try
		{
			using (new RequestCache())
			{
				ULS.SendTraceTag(2487240u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "Retrieving database information for '{0}'", m_url);
				AccessServicesDatabasePipeBind accessServicesDatabasePipeBind = new AccessServicesDatabasePipeBind(m_url);
				AccessServicesDatabase accessServicesDatabase = ((SPCmdletPipeBind<AccessServicesDatabase>)accessServicesDatabasePipeBind).Read();
				try
				{
					IDatabaseConfiguration databaseConfiguration = accessServicesDatabase.Application.DatabaseConfiguration;
					NetworkCredential databaseLogin = databaseConfiguration.DatabaseLogin;
					NetworkCredential databaseCustomLogin = databaseConfiguration.DatabaseCustomLogin;
					using IServer server = SqlServerFactory.Create(databaseConfiguration, GetConnection(m_sourceServer));
					using IServer server2 = SqlServerFactory.Create(databaseConfiguration, GetConnection(m_targetServer));
					if (!server.Logins.Exists(databaseLogin.UserName))
					{
						throw new InvalidOperationException("Login " + databaseLogin.UserName + " does not exist on the source server");
					}
					if (!server.Logins.Exists(databaseCustomLogin.UserName))
					{
						throw new InvalidOperationException("Login " + databaseCustomLogin.UserName + " does not exist on the source server");
					}
					ULS.SendTraceTag(2487241u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "Copying credentials.");
					IDictionary<string, byte[]> identifiers = server.Logins.GetIdentifiers(new List<string> { databaseLogin.UserName, databaseCustomLogin.UserName });
					server2.Logins.Recreate(new List<NetworkCredential> { databaseLogin, databaseCustomLogin }, identifiers);
				}
				catch (Exception ex)
				{
					ULS.SendExceptionTag(2487242u, ULSCat.msoulscat_ACCSRV_Administration, ex);
					throw;
				}
			}
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
	}

	private SecureSqlConnection GetConnection(string sourceServer)
	{
		SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder();
		sqlConnectionStringBuilder.DataSource = sourceServer;
		sqlConnectionStringBuilder.InitialCatalog = "master";
		sqlConnectionStringBuilder.UserID = m_serverCredential.UserName;
		sqlConnectionStringBuilder.Password = m_serverCredential.Password;
		ULS.SendTraceTag(2487244u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "Acquiring connection to '{0}'", sourceServer);
		SecureSqlConnection secureSqlConnection = new SecureSqlConnection(sqlConnectionStringBuilder.ConnectionString);
		secureSqlConnection.Open();
		return secureSqlConnection;
	}
}
