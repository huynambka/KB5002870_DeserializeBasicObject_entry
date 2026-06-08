using System;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.AppManagement
{
	// Token: 0x020038A6 RID: 14502
	[Guid("b70aefcb-5592-4f8b-917b-0a83af9789a6")]
	internal class AppManagementServiceInstance : SPIisWebServiceInstance
	{
		// Token: 0x060219AA RID: 137642 RVA: 0x00BBA216 File Offset: 0x00BB8416
		[EditorBrowsable(EditorBrowsableState.Never)]
		public AppManagementServiceInstance()
		{
		}

		// Token: 0x060219AB RID: 137643 RVA: 0x00BBA21E File Offset: 0x00BB841E
		internal AppManagementServiceInstance(SPServer server, AppManagementService service)
			: base(server, service)
		{
		}

		// Token: 0x060219AC RID: 137644 RVA: 0x00BBA228 File Offset: 0x00BB8428
		internal AppManagementServiceInstance(string name, SPServer server, AppManagementService service)
			: base(server, service)
		{
			this.Name = name;
		}

		// Token: 0x1700A8DB RID: 43227
		// (get) Token: 0x060219AD RID: 137645 RVA: 0x00BBA239 File Offset: 0x00BB8439
		public override string TypeName
		{
			get
			{
				return SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementServiceTypeName", new object[0]);
			}
		}

		// Token: 0x060219AE RID: 137646 RVA: 0x00BBA250 File Offset: 0x00BB8450
		public override bool ShouldProvision(SPServerRole serverRole)
		{
			return SPServerRole.SingleServerFarm == serverRole || SPServerRole.WebFrontEnd == serverRole || SPServerRole.Application == serverRole;
		}
	}
}
