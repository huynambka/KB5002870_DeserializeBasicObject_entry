using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.AdministrationOperation;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A9C RID: 2716
	[Guid("3144ED38-69E9-46ec-B89F-3037F8FFD1A9")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal class SPWatsonHeadlessOptInJobDefinition : SPAdministrationServiceJobDefinition
	{
		// Token: 0x0600739C RID: 29596 RVA: 0x00354261 File Offset: 0x00352461
		public SPWatsonHeadlessOptInJobDefinition()
		{
		}

		// Token: 0x0600739D RID: 29597 RVA: 0x00354269 File Offset: 0x00352469
		public SPWatsonHeadlessOptInJobDefinition(string name, SPService service, SPServer server)
			: base(name, service, server, SPJobLockType.None)
		{
		}

		// Token: 0x17002177 RID: 8567
		// (get) Token: 0x0600739E RID: 29598 RVA: 0x00354275 File Offset: 0x00352475
		public override string Description
		{
			get
			{
				return SPResource.GetString("WatsonHeadlessOptInJobDescription", new object[0]);
			}
		}

		// Token: 0x17002178 RID: 8568
		// (get) Token: 0x0600739F RID: 29599 RVA: 0x00354287 File Offset: 0x00352487
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("WatsonHeadlessOptInTimerJobTitle", new object[0]);
			}
		}

		// Token: 0x060073A0 RID: 29600 RVA: 0x0035429C File Offset: 0x0035249C
		public override void Execute(Guid targetInstanceId)
		{
			try
			{
				bool errorReportingAutomaticUpload = SPDiagnosticsService.Local.ErrorReportingAutomaticUpload;
				if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
				{
					SPAdministrationServiceUtilities.SetWatsonHeadless(errorReportingAutomaticUpload);
				}
				else
				{
					SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
					administrationOperation.DoSetWatsonHeadless(errorReportingAutomaticUpload);
				}
			}
			catch (Exception ex)
			{
				ULSEvent.eventULS5399.Send(SPResource.GetString("UnableToExecuteWatsonHeadlessOptInJob", new object[] { ex.Message }));
				throw;
			}
		}
	}
}
