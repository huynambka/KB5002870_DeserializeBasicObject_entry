using System;
using Microsoft.Office.Access.Services.MossHost;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Access.Services.PowerShell;

internal sealed class AccessServicesDatabaseServerPipeBind : SPCmdletPipeBind<AccessServicesDatabaseServer>
{
	private Guid m_serverReferenceId;

	private string m_serverName;

	internal SPServiceContext ServiceContext { get; set; }

	internal Microsoft.Office.Access.Services.MossHost.AccessServicesDatabaseServerGroup DatabaseServerGroup { get; set; }

	public AccessServicesDatabaseServerPipeBind(AccessServicesDatabaseServer applicationServer)
		: base(applicationServer)
	{
	}

	public AccessServicesDatabaseServerPipeBind(Guid serverReferenceId)
	{
		m_serverReferenceId = serverReferenceId;
	}

	public AccessServicesDatabaseServerPipeBind(string serverName)
	{
		if (!Guid.TryParse(serverName, out m_serverReferenceId))
		{
			m_serverName = serverName;
		}
	}

	public override AccessServicesDatabaseServer Read()
	{
		if (ServiceContext == (SPServiceContext)null)
		{
			throw new InvalidOperationException("ServiceContext must be set.");
		}
		if ((SPPersistedObject)(object)DatabaseServerGroup == (SPPersistedObject)null)
		{
			throw new InvalidOperationException("ServiceContext must be set.");
		}
		Microsoft.Office.Access.Services.MossHost.AccessServicesDatabaseServer accessServicesDatabaseServer = null;
		if (m_serverReferenceId == Guid.Empty && string.IsNullOrWhiteSpace(m_serverName))
		{
			throw new InvalidOperationException(StringManager.GetString(StringManager.StringId.Powershell_AccessServicesDatabaseServerPipeBind_ApplicationServer_NotSupplied));
		}
		string serverName = m_serverName;
		if (!string.IsNullOrWhiteSpace(m_serverName))
		{
			accessServicesDatabaseServer = DatabaseServerGroup.DatabaseServers.GetServerByPrimaryName(m_serverName);
		}
		else if (m_serverReferenceId != Guid.Empty)
		{
			accessServicesDatabaseServer = DatabaseServerGroup.DatabaseServers.GetByRefId(m_serverReferenceId);
		}
		if ((SPPersistedObject)(object)accessServicesDatabaseServer == (SPPersistedObject)null)
		{
			throw new InvalidOperationException(StringManager.GetString(StringManager.StringId.Powershell_AccessServicesDatabaseServerPipeBind_ApplicationServer_NotFound, serverName));
		}
		return new AccessServicesDatabaseServer(ServiceContext, DatabaseServerGroup, accessServicesDatabaseServer);
	}

	protected override void Discover(AccessServicesDatabaseServer instance)
	{
		m_serverReferenceId = instance.ServerReferenceId;
	}
}
