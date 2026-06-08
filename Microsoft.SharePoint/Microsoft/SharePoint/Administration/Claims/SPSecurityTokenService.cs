using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001B6B RID: 7019
	[Guid("56161562-EEE6-4905-87F6-72821FA47D1A")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class SPSecurityTokenService : SPIisWebService
	{
		// Token: 0x06011731 RID: 71473 RVA: 0x006C909A File Offset: 0x006C729A
		[EditorBrowsable(EditorBrowsableState.Never)]
		public SPSecurityTokenService()
		{
		}

		// Token: 0x06011732 RID: 71474 RVA: 0x006C90A2 File Offset: 0x006C72A2
		internal SPSecurityTokenService(string name, SPFarm farm)
			: this(farm)
		{
		}

		// Token: 0x06011733 RID: 71475 RVA: 0x006C90AB File Offset: 0x006C72AB
		internal SPSecurityTokenService(SPFarm farm)
			: base(farm)
		{
			this.Name = "SecurityTokenService";
		}

		// Token: 0x1700554E RID: 21838
		// (get) Token: 0x06011734 RID: 71476 RVA: 0x006C90BF File Offset: 0x006C72BF
		public override string TypeName
		{
			get
			{
				return SPResource.GetString("SecurityTokenServiceTypeName", new object[0]);
			}
		}

		// Token: 0x1700554F RID: 21839
		// (get) Token: 0x06011735 RID: 71477 RVA: 0x006C90D1 File Offset: 0x006C72D1
		public override string Description
		{
			get
			{
				return SPResource.GetString("SecurityTokenServiceDescription", new object[0]);
			}
		}

		// Token: 0x17005550 RID: 21840
		// (get) Token: 0x06011736 RID: 71478 RVA: 0x006C90E3 File Offset: 0x006C72E3
		public override bool SystemService
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17005551 RID: 21841
		// (get) Token: 0x06011737 RID: 71479 RVA: 0x006C90E6 File Offset: 0x006C72E6
		public override bool Hidden
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17005552 RID: 21842
		// (get) Token: 0x06011738 RID: 71480 RVA: 0x006C90EC File Offset: 0x006C72EC
		internal static SPSecurityTokenService Local
		{
			get
			{
				SPFarm local = SPFarm.Local;
				if (null == local)
				{
					throw new InvalidOperationException(SPResource.GetString("NoFarmObject", new object[0]));
				}
				SPSecurityTokenService value = local.Services.GetValue<SPSecurityTokenService>("SecurityTokenService");
				if (null == value)
				{
					throw new InvalidOperationException(SPResource.GetString("NoSecurityTokenServiceObject", new object[0]));
				}
				return value;
			}
		}

		// Token: 0x0400B7AE RID: 47022
		internal const string DefaultLocalObjectName = "SecurityTokenService";
	}
}
