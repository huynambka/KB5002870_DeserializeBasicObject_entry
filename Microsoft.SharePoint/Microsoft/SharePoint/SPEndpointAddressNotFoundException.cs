using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x020013A6 RID: 5030
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	public sealed class SPEndpointAddressNotFoundException : SPException
	{
		// Token: 0x0600C939 RID: 51513 RVA: 0x00507339 File Offset: 0x00505539
		public SPEndpointAddressNotFoundException()
		{
		}

		// Token: 0x0600C93A RID: 51514 RVA: 0x00507341 File Offset: 0x00505541
		public SPEndpointAddressNotFoundException(string message)
			: base(message)
		{
		}

		// Token: 0x0600C93B RID: 51515 RVA: 0x0050734A File Offset: 0x0050554A
		public SPEndpointAddressNotFoundException(string message, Exception innerException)
			: base(message, innerException)
		{
		}

		// Token: 0x0600C93C RID: 51516 RVA: 0x00507354 File Offset: 0x00505554
		private SPEndpointAddressNotFoundException(SerializationInfo serializationInfo, StreamingContext context)
			: base(serializationInfo, context)
		{
		}
	}
}
