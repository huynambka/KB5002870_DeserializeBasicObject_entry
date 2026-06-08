using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A37 RID: 2615
	[Guid("1D5BAFE6-12C0-4100-8641-494EEAB64F20")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPTracingService : SPWindowsService
	{
		// Token: 0x06006D28 RID: 27944 RVA: 0x00333B50 File Offset: 0x00331D50
		public SPTracingService()
		{
		}

		// Token: 0x06006D29 RID: 27945 RVA: 0x00333B58 File Offset: 0x00331D58
		public SPTracingService(SPFarm farm)
			: base(SPConstants.TraceServiceName, farm)
		{
			base.ProcessIdentity.IsCredentialUpdateEnabled = false;
			this.AutoProvision = true;
		}

		// Token: 0x17001EE8 RID: 7912
		// (get) Token: 0x06006D2A RID: 27946 RVA: 0x00333B79 File Offset: 0x00331D79
		public override string TypeName
		{
			get
			{
				return SPResource.GetString("TracingServiceInstanceTypeName", new object[0]);
			}
		}

		// Token: 0x17001EE9 RID: 7913
		// (get) Token: 0x06006D2B RID: 27947 RVA: 0x00333B8B File Offset: 0x00331D8B
		public override string Description
		{
			get
			{
				return SPResource.GetString("TracingServiceDescription", new object[0]);
			}
		}

		// Token: 0x17001EEA RID: 7914
		// (get) Token: 0x06006D2C RID: 27948 RVA: 0x00333B9D File Offset: 0x00331D9D
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("TracingServiceDisplayName", new object[0]);
			}
		}

		// Token: 0x17001EEB RID: 7915
		// (get) Token: 0x06006D2D RID: 27949 RVA: 0x00333BAF File Offset: 0x00331DAF
		public override bool Hidden
		{
			get
			{
				return true;
			}
		}
	}
}
