using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001B77 RID: 7031
	[Guid("9086F16B-2D39-46e5-B199-943BDC7F06E2")]
	internal sealed class SPSecurityTokenServiceInstance : SPIisWebServiceInstance
	{
		// Token: 0x060117C7 RID: 71623 RVA: 0x006CBC46 File Offset: 0x006C9E46
		[EditorBrowsable(EditorBrowsableState.Never)]
		public SPSecurityTokenServiceInstance()
		{
		}

		// Token: 0x060117C8 RID: 71624 RVA: 0x006CBC4E File Offset: 0x006C9E4E
		internal SPSecurityTokenServiceInstance(string name, SPServer server, SPSecurityTokenService service)
			: this(server, service)
		{
		}

		// Token: 0x060117C9 RID: 71625 RVA: 0x006CBC58 File Offset: 0x006C9E58
		internal SPSecurityTokenServiceInstance(SPServer server, SPSecurityTokenService service)
			: base(server, service)
		{
			this.Name = "SecurityTokenServiceInstance";
		}

		// Token: 0x060117CA RID: 71626 RVA: 0x006CBC6D File Offset: 0x006C9E6D
		internal void InternalUnprovision()
		{
			base.Unprovision();
		}

		// Token: 0x060117CB RID: 71627 RVA: 0x006CBC75 File Offset: 0x006C9E75
		internal void InternalDelete()
		{
			base.Delete();
		}

		// Token: 0x1700557E RID: 21886
		// (get) Token: 0x060117CC RID: 71628 RVA: 0x006CBC7D File Offset: 0x006C9E7D
		public override string TypeName
		{
			get
			{
				return SPResource.GetString("SecurityTokenServiceTypeName", new object[0]);
			}
		}

		// Token: 0x060117CD RID: 71629 RVA: 0x006CBC8F File Offset: 0x006C9E8F
		public override void Unprovision()
		{
			throw new InvalidOperationException(SPResource.GetString("SystemServiceInstanceCannotBeDeleted", new object[0]));
		}

		// Token: 0x060117CE RID: 71630 RVA: 0x006CBCA6 File Offset: 0x006C9EA6
		public override void Delete()
		{
			throw new InvalidOperationException(SPResource.GetString("SystemServiceInstanceCannotBeDeleted", new object[0]));
		}

		// Token: 0x060117CF RID: 71631 RVA: 0x006CBCBD File Offset: 0x006C9EBD
		public override bool ShouldProvision(SPServerRole serverRole)
		{
			if (serverRole == SPServerRole.Invalid)
			{
				ULS.SendTraceTag(8753539U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Security Token Service cannot be provisioned on non-SharePoint server. Return false for ShouldProvision().");
				return false;
			}
			return true;
		}

		// Token: 0x1700557F RID: 21887
		// (get) Token: 0x060117D0 RID: 71632 RVA: 0x006CBCDB File Offset: 0x006C9EDB
		internal static SPSecurityTokenServiceInstance Local
		{
			get
			{
				return SPServer.Local.ServiceInstances.GetValue<SPSecurityTokenServiceInstance>("SecurityTokenServiceInstance");
			}
		}

		// Token: 0x0400B7E1 RID: 47073
		internal const string DefaultLocalObjectName = "SecurityTokenServiceInstance";
	}
}
