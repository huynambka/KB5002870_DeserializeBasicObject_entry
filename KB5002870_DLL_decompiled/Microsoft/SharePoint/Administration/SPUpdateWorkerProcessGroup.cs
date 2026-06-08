using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security;
using Microsoft.SharePoint.AdministrationOperation;

namespace Microsoft.SharePoint.Administration;

[Guid("37A28482-9BAE-4f83-AB96-F53E0094BD6F")]
[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal class SPUpdateWorkerProcessGroup : SPAdministrationServiceJobDefinition
{
	[Persisted]
	private string[] m_LoginsToAdd;

	[Persisted]
	private string[] m_LoginsToRemove;

	[Persisted]
	private SPProvisioningAssistant.SPGroupsEnum m_GroupToUpdate = SPProvisioningAssistant.SPGroupsEnum.WSS_ADMIN_WPG;

	public override string DisplayName => SPResource.GetString("UpdateWorkerProcessGroupJobTitle");

	public override string Description => SPResource.GetString("SPUpdateWorkerProcessGroupJobDescription");

	internal SPProvisioningAssistant.SPGroupsEnum GroupToUpdate
	{
		get
		{
			return m_GroupToUpdate;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_GroupToUpdate = value;
		}
	}

	public SPUpdateWorkerProcessGroup()
	{
	}

	public SPUpdateWorkerProcessGroup(SPTimerService timerService, string[] loginsToAdd, string[] loginsToRemove)
		: base(SPResource.GetString("UpdateWorkerProcessGroupJobTitle") + Guid.NewGuid().ToString(), timerService, null, SPJobLockType.None)
	{
		m_LoginsToAdd = loginsToAdd;
		m_LoginsToRemove = loginsToRemove;
		base.Retry = true;
	}

	public override void Execute(Guid targetInstanceId)
	{
		if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
		{
			SPProvisioningAssistant.UpdateGroupMembers(m_LoginsToAdd, m_LoginsToRemove, GroupToUpdate);
		}
		else
		{
			SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
			administrationOperation.DoUpdateGroupMembers(m_LoginsToAdd, m_LoginsToRemove, (int)GroupToUpdate);
		}
		SPFarm.ClearAdministratorsCache();
	}
}
