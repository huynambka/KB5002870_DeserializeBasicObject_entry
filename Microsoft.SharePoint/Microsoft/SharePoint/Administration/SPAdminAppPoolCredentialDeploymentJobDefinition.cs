using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000826 RID: 2086
	[Guid("1AB5620D-6C3F-454b-8E13-7C8FC1126B14")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal sealed class SPAdminAppPoolCredentialDeploymentJobDefinition : SPAdministrationServiceJobDefinition
	{
		// Token: 0x060055DA RID: 21978 RVA: 0x002995D6 File Offset: 0x002977D6
		public SPAdminAppPoolCredentialDeploymentJobDefinition()
		{
		}

		// Token: 0x060055DB RID: 21979 RVA: 0x002995DE File Offset: 0x002977DE
		public SPAdminAppPoolCredentialDeploymentJobDefinition(SPFarm farm)
			: base("job-admin-apppool-change", farm.TimerService, null, SPJobLockType.None)
		{
			base.SkipOriginatingServer = true;
		}

		// Token: 0x170017F8 RID: 6136
		// (get) Token: 0x060055DC RID: 21980 RVA: 0x002995FA File Offset: 0x002977FA
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("AdminAppPoolCredentialDeploymentJobTitle", new object[0]);
			}
		}

		// Token: 0x170017F9 RID: 6137
		// (get) Token: 0x060055DD RID: 21981 RVA: 0x0029960C File Offset: 0x0029780C
		public override string Description
		{
			get
			{
				return SPResource.GetString("AdminAppPoolCredentialDeploymentDescription", new object[0]);
			}
		}

		// Token: 0x170017FA RID: 6138
		// (get) Token: 0x060055DE RID: 21982 RVA: 0x0029961E File Offset: 0x0029781E
		// (set) Token: 0x060055DF RID: 21983 RVA: 0x00299626 File Offset: 0x00297826
		public SPManagedAccount Account
		{
			get
			{
				return this.m_Account;
			}
			set
			{
				this.m_Account = value;
			}
		}

		// Token: 0x060055E0 RID: 21984 RVA: 0x0029962F File Offset: 0x0029782F
		protected override void Validate()
		{
			if (!(base.Schedule is SPOneTimeSchedule))
			{
				throw new SPException(SPResource.GetString("ScheduleNotAllowed", new object[0]));
			}
			base.Validate();
		}

		// Token: 0x060055E1 RID: 21985 RVA: 0x0029965C File Offset: 0x0029785C
		public override void Execute(Guid targetInstanceId)
		{
			ULS.SendTraceTag(943208569U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Entered SPAdminAppPoolCredentialDeploymentJobDefinition.Execute({0})", new object[] { SPServer.Local.DisplayName }) });
			bool flag = SPSecurity.CurrentProcessIsTimerService();
			if (!this.m_Account.DeployFarmAdminCredentials(false, flag))
			{
				throw new SPException(SPResource.GetString("AdminAppPoolCredentialDeploymentError", new object[0]));
			}
			ULS.SendTraceTag(926037102U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Exiting SPAdminAppPoolCredentialDeploymentJobDefinition.Execute");
		}

		// Token: 0x04003481 RID: 13441
		internal new const string Name = "job-admin-apppool-change";

		// Token: 0x04003482 RID: 13442
		[Persisted]
		private SPManagedAccount m_Account;
	}
}
