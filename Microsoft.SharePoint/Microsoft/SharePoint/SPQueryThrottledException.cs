using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x020013A7 RID: 5031
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[Serializable]
	public sealed class SPQueryThrottledException : SPException
	{
		// Token: 0x0600C93D RID: 51517 RVA: 0x0050735E File Offset: 0x0050555E
		private SPQueryThrottledException(SerializationInfo si, StreamingContext context)
			: base(si, context)
		{
		}

		// Token: 0x0600C93E RID: 51518 RVA: 0x00507368 File Offset: 0x00505568
		public SPQueryThrottledException()
			: base(SPResource.GetString("ListThrottleText", new object[0]), -2147024860)
		{
		}

		// Token: 0x0600C93F RID: 51519 RVA: 0x00507385 File Offset: 0x00505585
		public SPQueryThrottledException(COMException comEx)
			: base(comEx)
		{
		}

		// Token: 0x0600C940 RID: 51520 RVA: 0x0050738E File Offset: 0x0050558E
		public SPQueryThrottledException(string strMessage, int errorCode)
			: base(strMessage, errorCode)
		{
		}

		// Token: 0x0600C941 RID: 51521 RVA: 0x00507398 File Offset: 0x00505598
		public SPQueryThrottledException(string message)
			: base(message, -2147024860)
		{
		}

		// Token: 0x0600C942 RID: 51522 RVA: 0x005073A6 File Offset: 0x005055A6
		public SPQueryThrottledException(string message, Exception innerException)
			: base(message, innerException)
		{
		}
	}
}
