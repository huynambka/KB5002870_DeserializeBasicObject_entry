using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.AdministrationOperation;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000AFD RID: 2813
	[Guid("E704C31C-C25D-49D1-8F31-20C12E06C688")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPRequestManagementServiceInstance : SPServiceInstance
	{
		// Token: 0x060078FB RID: 30971 RVA: 0x0037FA7D File Offset: 0x0037DC7D
		public SPRequestManagementServiceInstance()
		{
		}

		// Token: 0x060078FC RID: 30972 RVA: 0x0037FA85 File Offset: 0x0037DC85
		public SPRequestManagementServiceInstance(string name, SPServer server, SPService parent)
			: base(name, server, parent)
		{
		}

		// Token: 0x1700233C RID: 9020
		// (get) Token: 0x060078FD RID: 30973 RVA: 0x0037FA90 File Offset: 0x0037DC90
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("RequestManagementServiceInstanceDisplayName", new object[0]);
			}
		}

		// Token: 0x1700233D RID: 9021
		// (get) Token: 0x060078FE RID: 30974 RVA: 0x0037FAA2 File Offset: 0x0037DCA2
		public override string TypeName
		{
			get
			{
				return SPResource.GetString("RequestManagementServiceInstanceTypeName", new object[0]);
			}
		}

		// Token: 0x1700233E RID: 9022
		// (get) Token: 0x060078FF RID: 30975 RVA: 0x0037FAB4 File Offset: 0x0037DCB4
		public override string Description
		{
			get
			{
				return SPResource.GetString("RequestManagementServiceInstanceDescription", new object[0]);
			}
		}

		// Token: 0x06007900 RID: 30976 RVA: 0x0037FAC8 File Offset: 0x0037DCC8
		public override void Provision()
		{
			ULS.SendTraceTag(1120158U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Medium, "Request Management Service Instance is being provisioned");
			try
			{
				if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
				{
					SPProvisioningAssistant.ConfigureRequestManagementRegistryValues();
				}
				else
				{
					SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
					administrationOperation.DoConfigureRequestManagementRegistrySettings();
				}
			}
			catch
			{
				ULS.SendTraceTag(2397282U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.High, "Failed to set Request Management service instance registry settings");
			}
			base.Provision();
		}

		// Token: 0x06007901 RID: 30977 RVA: 0x0037FB38 File Offset: 0x0037DD38
		public override void Unprovision()
		{
			ULS.SendTraceTag(1120159U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Medium, "Request Management Service Instance is being unprovisioned");
			try
			{
				if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
				{
					SPProvisioningAssistant.UnconfigureRequestManagementRegistryValues();
				}
				else
				{
					SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
					administrationOperation.DoDisableRequestManagementRegistrySettings();
				}
			}
			catch
			{
				ULS.SendTraceTag(2397283U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.High, "Failed to remove Request Management service instance registry settings");
			}
			base.Unprovision();
		}

		// Token: 0x06007902 RID: 30978 RVA: 0x0037FBA8 File Offset: 0x0037DDA8
		public override bool ShouldProvision(SPServerRole serverRole)
		{
			return SPServerRole.Application == serverRole || SPServerRole.SingleServerFarm == serverRole || SPServerRole.WebFrontEnd == serverRole;
		}
	}
}
