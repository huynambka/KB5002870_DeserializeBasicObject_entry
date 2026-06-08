using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.UserCode
{
	// Token: 0x02001F3B RID: 7995
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[Serializable]
	public sealed class SPUserCodeSolutionExecutionFailedException : SPException
	{
		// Token: 0x06013CBF RID: 81087 RVA: 0x007ADD9D File Offset: 0x007ABF9D
		private SPUserCodeSolutionExecutionFailedException()
		{
		}

		// Token: 0x06013CC0 RID: 81088 RVA: 0x007ADDA5 File Offset: 0x007ABFA5
		public SPUserCodeSolutionExecutionFailedException(string message, SPUserCodeSolutionProxiedException innerException)
			: base(message, innerException)
		{
		}

		// Token: 0x06013CC1 RID: 81089 RVA: 0x007ADDAF File Offset: 0x007ABFAF
		private SPUserCodeSolutionExecutionFailedException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
