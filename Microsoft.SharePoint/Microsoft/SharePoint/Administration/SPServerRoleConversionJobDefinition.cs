using System;
using System.Globalization;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020009B9 RID: 2489
	[Guid("A457DBB0-211F-461F-A1D5-0D9D785A66F0")]
	internal sealed class SPServerRoleConversionJobDefinition : SPAdministrationServiceJobDefinition
	{
		// Token: 0x06006714 RID: 26388 RVA: 0x00308791 File Offset: 0x00306991
		public SPServerRoleConversionJobDefinition()
		{
		}

		// Token: 0x06006715 RID: 26389 RVA: 0x0030879C File Offset: 0x0030699C
		public SPServerRoleConversionJobDefinition(SPServer server, SPServerRole newRole, SPServerRoleConversionJobResults jobResults)
			: base(SPServerRoleConversionUtil.GetTimerJobName(server), SPFarm.Local.TimerService, server, SPJobLockType.None)
		{
			if (!SPServerRoleConversionUtil.IsNewRoleValidForServer(server, newRole))
			{
				throw new ArgumentException("The specified role is not valid for the server.");
			}
			this.m_NewServerRole = newRole;
			this.m_JobResultsId = ((jobResults == null) ? Guid.Empty : jobResults.Id);
		}

		// Token: 0x17001D50 RID: 7504
		// (get) Token: 0x06006716 RID: 26390 RVA: 0x003087F8 File Offset: 0x003069F8
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString(CultureInfo.CurrentUICulture, "ServerRoleConversionJob_DisplayName", new object[0]);
			}
		}

		// Token: 0x17001D51 RID: 7505
		// (get) Token: 0x06006717 RID: 26391 RVA: 0x0030880F File Offset: 0x00306A0F
		public override string Description
		{
			get
			{
				return SPResource.GetString(CultureInfo.CurrentUICulture, "ServerRoleConversionJob_Description", new object[0]);
			}
		}

		// Token: 0x06006718 RID: 26392 RVA: 0x00308828 File Offset: 0x00306A28
		public override void Execute(Guid targetInstanceId)
		{
			SPServer localOrThrow = SPServer.LocalOrThrow;
			if (localOrThrow.Role == this.m_NewServerRole)
			{
				ULS.SendTraceTag(8447106U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Server '{0}' already has the role '{1}'", new object[] { localOrThrow.Name, this.m_NewServerRole });
				return;
			}
			SPServerRole role = localOrThrow.Role;
			try
			{
				ULS.SendTraceTag(8447107U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Beginning to convert server '{0}' from '{1}' to '{2}' role.", new object[] { localOrThrow.Name, localOrThrow.Role, this.m_NewServerRole });
				localOrThrow.Role = this.m_NewServerRole;
				localOrThrow.Update();
				SPServerRoleManager.LocalOrThrow.ConfigureServer();
				ULS.SendTraceTag(8447108U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Completed role conversion for server '{0}'", new object[] { localOrThrow.Name });
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(SPServerRoleConversionJobDefinition.ErrorTag, ULSCat.msoulscat_WSS_Topology, ex, "Failed converting server '{0}' from '{1}' to '{2}' role.", new object[] { localOrThrow.Name, localOrThrow.Role, this.m_NewServerRole });
				this.RevertServerRoleBack(localOrThrow, role);
				if (this.m_JobResultsId != Guid.Empty)
				{
					SPServerRoleConversionJobResults spserverRoleConversionJobResults = SPFarm.LocalOrThrow.GetObject(this.m_JobResultsId) as SPServerRoleConversionJobResults;
					if (spserverRoleConversionJobResults != null)
					{
						spserverRoleConversionJobResults.Succeeded = false;
						spserverRoleConversionJobResults.Update();
					}
				}
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "ServerRoleConversionJob_ErrorsInJob", new object[0]));
			}
		}

		// Token: 0x06006719 RID: 26393 RVA: 0x003089D8 File Offset: 0x00306BD8
		private void RevertServerRoleBack(SPServer server, SPServerRole oldServerRole)
		{
			try
			{
				ULS.SendTraceTag(8447110U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Trying to revert server role back to '{0}' for '{1}'", new object[] { oldServerRole, server.Name });
				server.Role = oldServerRole;
				server.Update();
				ULS.SendTraceTag(8447111U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Server role reverted back to '{0}' for '{1}'", new object[] { oldServerRole, server.Name });
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(8447112U, ULSCat.msoulscat_WSS_Topology, ex, "FAILED to revert server role back  to '{0}' for '{1}'", new object[] { oldServerRole, server.Name });
			}
		}

		// Token: 0x04003D6D RID: 15725
		[Persisted]
		private Guid m_JobResultsId;

		// Token: 0x04003D6E RID: 15726
		[Persisted]
		private SPServerRole m_NewServerRole;

		// Token: 0x04003D6F RID: 15727
		internal static uint ErrorTag = TaggingUtilities.ReserveTag(8765955U);
	}
}
