using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x02000B81 RID: 2945
	[Guid("B1669C8B-B7AD-40c1-AE73-90FE82087531")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class SPTopologyWebService : SPIisWebService
	{
		// Token: 0x06007D1E RID: 32030 RVA: 0x003948FB File Offset: 0x00392AFB
		public SPTopologyWebService()
		{
		}

		// Token: 0x06007D1F RID: 32031 RVA: 0x00394903 File Offset: 0x00392B03
		internal SPTopologyWebService(string name, SPFarm farm)
			: base(farm)
		{
		}

		// Token: 0x17002465 RID: 9317
		// (get) Token: 0x06007D20 RID: 32032 RVA: 0x0039490C File Offset: 0x00392B0C
		public override string TypeName
		{
			get
			{
				return SPResource.GetString("TopologyServiceTypeName", new object[0]);
			}
		}

		// Token: 0x17002466 RID: 9318
		// (get) Token: 0x06007D21 RID: 32033 RVA: 0x0039491E File Offset: 0x00392B1E
		public override string Description
		{
			get
			{
				return SPResource.GetString("TopologyServiceDescription", new object[0]);
			}
		}

		// Token: 0x17002467 RID: 9319
		// (get) Token: 0x06007D22 RID: 32034 RVA: 0x00394930 File Offset: 0x00392B30
		public override bool SystemService
		{
			get
			{
				return true;
			}
		}
	}
}
