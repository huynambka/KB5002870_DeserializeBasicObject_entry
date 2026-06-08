using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.UserCode
{
	// Token: 0x02001F39 RID: 7993
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[Serializable]
	public sealed class SPUserCodeExecutionPipelineFailedException : SPException
	{
		// Token: 0x06013CB7 RID: 81079 RVA: 0x007ADD43 File Offset: 0x007ABF43
		private SPUserCodeExecutionPipelineFailedException()
		{
		}

		// Token: 0x06013CB8 RID: 81080 RVA: 0x007ADD4B File Offset: 0x007ABF4B
		public SPUserCodeExecutionPipelineFailedException(string message)
			: base(message)
		{
		}

		// Token: 0x06013CB9 RID: 81081 RVA: 0x007ADD54 File Offset: 0x007ABF54
		public SPUserCodeExecutionPipelineFailedException(string message, Exception innerException)
			: base(message, (innerException == null) ? null : new Exception(innerException.ToString()))
		{
		}

		// Token: 0x06013CBA RID: 81082 RVA: 0x007ADD6E File Offset: 0x007ABF6E
		private SPUserCodeExecutionPipelineFailedException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
