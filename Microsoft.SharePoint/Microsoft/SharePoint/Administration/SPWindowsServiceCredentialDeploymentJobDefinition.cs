using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000824 RID: 2084
	[Guid("7B7A5238-BD7E-4408-98BC-2C65C46A542C")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal sealed class SPWindowsServiceCredentialDeploymentJobDefinition : SPJobDefinition
	{
		// Token: 0x060055CE RID: 21966 RVA: 0x0029935C File Offset: 0x0029755C
		public SPWindowsServiceCredentialDeploymentJobDefinition()
		{
		}

		// Token: 0x060055CF RID: 21967 RVA: 0x00299364 File Offset: 0x00297564
		public SPWindowsServiceCredentialDeploymentJobDefinition(SPWindowsService service)
			: base("windows-service-credentials-" + service.Name, service, null, SPJobLockType.None)
		{
			base.SkipOriginatingServer = true;
		}

		// Token: 0x170017F4 RID: 6132
		// (get) Token: 0x060055D0 RID: 21968 RVA: 0x00299388 File Offset: 0x00297588
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("WindowsServiceCredentialDeploymentJobTitle", new object[] { base.Service.Name });
			}
		}

		// Token: 0x170017F5 RID: 6133
		// (get) Token: 0x060055D1 RID: 21969 RVA: 0x002993B5 File Offset: 0x002975B5
		public override string Description
		{
			get
			{
				return SPResource.GetString("WindowsServiceCredentialDeploymentJobDescription", new object[0]);
			}
		}

		// Token: 0x060055D2 RID: 21970 RVA: 0x002993C7 File Offset: 0x002975C7
		protected override void Validate()
		{
			if (!(base.Schedule is SPOneTimeSchedule))
			{
				throw new SPException(SPResource.GetString("ScheduleNotAllowed", new object[0]));
			}
			base.Validate();
		}

		// Token: 0x060055D3 RID: 21971 RVA: 0x002993F4 File Offset: 0x002975F4
		public override void Execute(Guid targetInstanceId)
		{
			ULS.SendTraceTag(926037097U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Entered SPWindowsServiceCredentialDeploymentJobDefinition.Execute({0},{1},{2})", new object[]
			{
				this.Name,
				base.Service.Name,
				SPServer.Local.DisplayName
			}) });
			SPWindowsService spwindowsService = base.Service as SPWindowsService;
			SPCredentialDeployment.ProvisionWindowsServiceCredentials(spwindowsService);
			ULS.SendTraceTag(926245498U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", new object[] { "Exiting SPWindowsServiceCredentialDeploymentJobDefinition.Execute" });
		}
	}
}
