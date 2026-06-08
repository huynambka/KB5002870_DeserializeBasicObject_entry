using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000AFC RID: 2812
	[Guid("7A8F700B-5D72-4478-AC34-1A9B5337BE7B")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPRequestManagementService : SPService
	{
		// Token: 0x17002338 RID: 9016
		// (get) Token: 0x060078F3 RID: 30963 RVA: 0x0037F9F6 File Offset: 0x0037DBF6
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("RequestManagementServiceDisplayName", new object[0]);
			}
		}

		// Token: 0x17002339 RID: 9017
		// (get) Token: 0x060078F4 RID: 30964 RVA: 0x0037FA08 File Offset: 0x0037DC08
		public override string TypeName
		{
			get
			{
				return SPResource.GetString("RequestManagementServiceTypeName", new object[0]);
			}
		}

		// Token: 0x1700233A RID: 9018
		// (get) Token: 0x060078F5 RID: 30965 RVA: 0x0037FA1A File Offset: 0x0037DC1A
		public override string Description
		{
			get
			{
				return SPResource.GetString("RequestManagementServiceDescription", new object[0]);
			}
		}

		// Token: 0x1700233B RID: 9019
		// (get) Token: 0x060078F6 RID: 30966 RVA: 0x0037FA2C File Offset: 0x0037DC2C
		public override bool Hidden
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060078F7 RID: 30967 RVA: 0x0037FA2F File Offset: 0x0037DC2F
		public SPRequestManagementService()
		{
		}

		// Token: 0x060078F8 RID: 30968 RVA: 0x0037FA37 File Offset: 0x0037DC37
		public SPRequestManagementService(string name, SPFarm farm)
			: base(name, farm)
		{
		}

		// Token: 0x060078F9 RID: 30969 RVA: 0x0037FA41 File Offset: 0x0037DC41
		public override void Provision()
		{
			ULS.SendTraceTag(1120156U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Medium, "Request Management Service is being provisioned");
			base.Provision();
		}

		// Token: 0x060078FA RID: 30970 RVA: 0x0037FA5F File Offset: 0x0037DC5F
		public override void Unprovision()
		{
			ULS.SendTraceTag(1120157U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Medium, "Request Management Service is being unprovisioned");
			base.Unprovision();
		}
	}
}
