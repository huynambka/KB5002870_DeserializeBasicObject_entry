using System;
using Microsoft.Office.Access.Services.MossHost;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Access.Services.PowerShell;

internal sealed class AccessServicesDatabaseServerGroupPipeBind : SPCmdletPipeBind<AccessServicesDatabaseServerGroup>
{
	private string m_groupName;

	private Guid m_groupId;

	internal SPServiceContext ServiceContext { get; set; }

	internal bool AutoCreate { get; set; }

	public AccessServicesDatabaseServerGroupPipeBind(AccessServicesDatabaseServerGroup applicationServerGroup)
		: base(applicationServerGroup)
	{
	}

	public AccessServicesDatabaseServerGroupPipeBind(string groupName)
	{
		m_groupName = groupName;
	}

	public override AccessServicesDatabaseServerGroup Read()
	{
		if (ServiceContext == (SPServiceContext)null)
		{
			throw new InvalidOperationException("ServiceContext must be set.");
		}
		if (string.IsNullOrWhiteSpace(m_groupName) && m_groupId == Guid.Empty)
		{
			throw new InvalidOperationException(StringManager.GetString(StringManager.StringId.Powershell_AccessServicesDatabaseServerGroupPipeBind_ApplicationServer_NotSupplied));
		}
		AccessServicesWebServiceApplication local = AccessServicesWebServiceApplication.Local;
		Microsoft.Office.Access.Services.MossHost.AccessServicesDatabaseServerGroup accessServicesDatabaseServerGroup;
		if (!string.IsNullOrWhiteSpace(m_groupName))
		{
			accessServicesDatabaseServerGroup = local.DatabaseServerGroups.GetByGroupName(m_groupName, AutoCreate);
			if ((SPPersistedObject)(object)accessServicesDatabaseServerGroup == (SPPersistedObject)null)
			{
				throw new InvalidOperationException(StringManager.GetString(StringManager.StringId.Powershell_AccessServicesDatabaseServerGroupPipeBind_ApplicationServer_NotFound, m_groupName));
			}
		}
		else
		{
			accessServicesDatabaseServerGroup = ((SPPersistedObjectCollection<Microsoft.Office.Access.Services.MossHost.AccessServicesDatabaseServerGroup>)(object)local.DatabaseServerGroups)[m_groupId];
			if ((SPPersistedObject)(object)accessServicesDatabaseServerGroup == (SPPersistedObject)null)
			{
				throw new InvalidOperationException(StringManager.GetString(StringManager.StringId.Powershell_AccessServicesDatabaseServerGroupPipeBind_ApplicationServer_NotFound, m_groupId));
			}
		}
		return new AccessServicesDatabaseServerGroup(ServiceContext, accessServicesDatabaseServerGroup);
	}

	protected override void Discover(AccessServicesDatabaseServerGroup instance)
	{
		m_groupId = ((SPPersistedObject)instance.DatabaseServerGroup).Id;
	}
}
