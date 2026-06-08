using System;
using System.Reflection;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001B36 RID: 6966
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[Serializable]
	public sealed class SPClaimProviderException : Exception
	{
		// Token: 0x060114F5 RID: 70901 RVA: 0x006BB7C0 File Offset: 0x006B99C0
		public SPClaimProviderException()
			: this(SPResource.GetString("ClaimProviderExceptionDefaultMessage", new object[0]))
		{
		}

		// Token: 0x060114F6 RID: 70902 RVA: 0x006BB7D8 File Offset: 0x006B99D8
		public SPClaimProviderException(string message)
			: this(message, null)
		{
		}

		// Token: 0x060114F7 RID: 70903 RVA: 0x006BB7E2 File Offset: 0x006B99E2
		public SPClaimProviderException(string message, Exception exception)
			: base(message, exception)
		{
			base.Source = Assembly.GetAssembly(base.GetType()).GetName().Name;
		}

		// Token: 0x060114F8 RID: 70904 RVA: 0x006BB807 File Offset: 0x006B9A07
		private SPClaimProviderException(SerializationInfo information, StreamingContext context)
			: base(information, context)
		{
		}
	}
}
