using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B44 RID: 2884
	[Guid("38293FA6-22D3-4BAC-8EAD-7E3D6B7CF927")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public abstract class SPIisWebServiceInstance : SPServiceInstance
	{
		// Token: 0x06007B75 RID: 31605 RVA: 0x0038BBA2 File Offset: 0x00389DA2
		protected SPIisWebServiceInstance()
		{
		}

		// Token: 0x06007B76 RID: 31606 RVA: 0x0038BBAA File Offset: 0x00389DAA
		protected SPIisWebServiceInstance(SPServer server, SPIisWebService service)
			: base(SPConstants.DefaultLocalObjectName, server, service)
		{
		}

		// Token: 0x170023ED RID: 9197
		// (get) Token: 0x06007B77 RID: 31607 RVA: 0x0038BBB9 File Offset: 0x00389DB9
		private SPIisWebServiceSettings ServiceSettings
		{
			get
			{
				return ((SPIisWebService)base.Service).Settings;
			}
		}

		// Token: 0x06007B78 RID: 31608 RVA: 0x0038BBCC File Offset: 0x00389DCC
		public override void Provision()
		{
			this.VerifyLocalMachine();
			this.ServiceSettings.ProvisionLocal();
			foreach (IServiceApplicationAdministration serviceApplicationAdministration in (base.Service as SPIisWebService).Applications)
			{
				if (serviceApplicationAdministration != null)
				{
					serviceApplicationAdministration.ProvisionLocal(this);
				}
			}
			base.Provision();
		}

		// Token: 0x06007B79 RID: 31609 RVA: 0x0038BC40 File Offset: 0x00389E40
		public override void Unprovision()
		{
			this.VerifyLocalMachine();
			foreach (IServiceApplicationAdministration serviceApplicationAdministration in (base.Service as SPIisWebService).Applications)
			{
				if (serviceApplicationAdministration != null)
				{
					serviceApplicationAdministration.UnprovisionLocal(this);
				}
			}
			base.Unprovision();
		}

		// Token: 0x06007B7A RID: 31610 RVA: 0x0038BCA8 File Offset: 0x00389EA8
		private void VerifyLocalMachine()
		{
			SPServer local = SPServer.Local;
			if (null == local || local.Id != base.Server.Id)
			{
				throw new InvalidOperationException();
			}
		}
	}
}
