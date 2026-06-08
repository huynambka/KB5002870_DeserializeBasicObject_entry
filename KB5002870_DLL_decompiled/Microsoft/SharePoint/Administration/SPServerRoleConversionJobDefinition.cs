using System;
using System.Globalization;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration;

[Guid("A457DBB0-211F-461F-A1D5-0D9D785A66F0")]
internal sealed class SPServerRoleConversionJobDefinition : SPAdministrationServiceJobDefinition
{
	[Persisted]
	private Guid m_JobResultsId;

	[Persisted]
	private SPServerRole m_NewServerRole;

	internal static uint ErrorTag = TaggingUtilities.ReserveTag(8765955u);

	public override string DisplayName => SPResource.GetString(CultureInfo.CurrentUICulture, "ServerRoleConversionJob_DisplayName");

	public override string Description => SPResource.GetString(CultureInfo.CurrentUICulture, "ServerRoleConversionJob_Description");

	public SPServerRoleConversionJobDefinition()
	{
	}

	public SPServerRoleConversionJobDefinition(SPServer server, SPServerRole newRole, SPServerRoleConversionJobResults jobResults)
		: base(SPServerRoleConversionUtil.GetTimerJobName(server), SPFarm.Local.TimerService, server, SPJobLockType.None)
	{
		if (!SPServerRoleConversionUtil.IsNewRoleValidForServer(server, newRole))
		{
			throw new ArgumentException("The specified role is not valid for the server.");
		}
		m_NewServerRole = newRole;
		m_JobResultsId = ((jobResults == null) ? Guid.Empty : jobResults.Id);
	}

	public override void Execute(Guid targetInstanceId)
	{
		SPServer localOrThrow = SPServer.LocalOrThrow;
		if (localOrThrow.Role == m_NewServerRole)
		{
			ULS.SendTraceTag(8447106u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Server '{0}' already has the role '{1}'", localOrThrow.Name, m_NewServerRole);
			return;
		}
		SPServerRole role = localOrThrow.Role;
		try
		{
			ULS.SendTraceTag(8447107u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Beginning to convert server '{0}' from '{1}' to '{2}' role.", localOrThrow.Name, localOrThrow.Role, m_NewServerRole);
			localOrThrow.Role = m_NewServerRole;
			localOrThrow.Update();
			SPServerRoleManager.LocalOrThrow.ConfigureServer();
			ULS.SendTraceTag(8447108u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Completed role conversion for server '{0}'", localOrThrow.Name);
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(ErrorTag, ULSCat.msoulscat_WSS_Topology, ex, "Failed converting server '{0}' from '{1}' to '{2}' role.", localOrThrow.Name, localOrThrow.Role, m_NewServerRole);
			RevertServerRoleBack(localOrThrow, role);
			if (m_JobResultsId != Guid.Empty)
			{
				SPServerRoleConversionJobResults sPServerRoleConversionJobResults = SPFarm.LocalOrThrow.GetObject(m_JobResultsId) as SPServerRoleConversionJobResults;
				if (sPServerRoleConversionJobResults != null)
				{
					sPServerRoleConversionJobResults.Succeeded = false;
					sPServerRoleConversionJobResults.Update();
				}
			}
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "ServerRoleConversionJob_ErrorsInJob"));
		}
	}

	private void RevertServerRoleBack(SPServer server, SPServerRole oldServerRole)
	{
		try
		{
			ULS.SendTraceTag(8447110u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Trying to revert server role back to '{0}' for '{1}'", oldServerRole, server.Name);
			server.Role = oldServerRole;
			server.Update();
			ULS.SendTraceTag(8447111u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Server role reverted back to '{0}' for '{1}'", oldServerRole, server.Name);
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(8447112u, ULSCat.msoulscat_WSS_Topology, ex, "FAILED to revert server role back  to '{0}' for '{1}'", oldServerRole, server.Name);
		}
	}
}
