using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000825 RID: 2085
	[Guid("829994AF-0041-4d7f-9F68-3229E3FCBD85")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal sealed class SPContentAppPoolCredentialDeploymentJobDefinition : SPJobDefinition
	{
		// Token: 0x060055D4 RID: 21972 RVA: 0x00299495 File Offset: 0x00297695
		public SPContentAppPoolCredentialDeploymentJobDefinition()
		{
		}

		// Token: 0x060055D5 RID: 21973 RVA: 0x0029949D File Offset: 0x0029769D
		public SPContentAppPoolCredentialDeploymentJobDefinition(SPApplicationPool pool)
			: base("content-apppool-credentials-" + pool.Name, pool.Parent as SPWebService, null, SPJobLockType.None)
		{
			this.m_ApplicationPool = pool;
			base.SkipOriginatingServer = true;
		}

		// Token: 0x170017F6 RID: 6134
		// (get) Token: 0x060055D6 RID: 21974 RVA: 0x002994D0 File Offset: 0x002976D0
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("ContentAppPoolCredentialDeploymentJobTitle", new object[] { this.m_ApplicationPool.Name });
			}
		}

		// Token: 0x170017F7 RID: 6135
		// (get) Token: 0x060055D7 RID: 21975 RVA: 0x002994FD File Offset: 0x002976FD
		public override string Description
		{
			get
			{
				return SPResource.GetString("ContentAppPoolCredentialDeploymentDescription", new object[0]);
			}
		}

		// Token: 0x060055D8 RID: 21976 RVA: 0x0029950F File Offset: 0x0029770F
		protected override void Validate()
		{
			if (!(base.Schedule is SPOneTimeSchedule))
			{
				throw new SPException(SPResource.GetString("ScheduleNotAllowed", new object[0]));
			}
			base.Validate();
		}

		// Token: 0x060055D9 RID: 21977 RVA: 0x0029953C File Offset: 0x0029773C
		public override void Execute(Guid targetInstanceId)
		{
			ULS.SendTraceTag(926037099U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Entered SPContentAppPoolCredentialDeploymentJobDefinition.Execute({0},{1},{2})", new object[]
			{
				this.Name,
				this.m_ApplicationPool.Name,
				SPServer.Local.DisplayName
			}) });
			SPCredentialDeployment.ProvisionApplicationPoolCredentials(this.m_ApplicationPool);
			ULS.SendTraceTag(926245680U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", new object[] { "Exiting SPContentAppPoolCredentialDeploymentJobDefinition.Execute" });
		}

		// Token: 0x04003480 RID: 13440
		[Persisted]
		private SPApplicationPool m_ApplicationPool;
	}
}
