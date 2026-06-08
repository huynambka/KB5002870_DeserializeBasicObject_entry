using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.UserCode
{
	// Token: 0x02001F38 RID: 7992
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[Serializable]
	public sealed class SPUserCodeExecutionPipelineTerminallyFailedException : SPException
	{
		// Token: 0x06013CB3 RID: 81075 RVA: 0x007ADD1E File Offset: 0x007ABF1E
		private SPUserCodeExecutionPipelineTerminallyFailedException()
		{
		}

		// Token: 0x06013CB4 RID: 81076 RVA: 0x007ADD26 File Offset: 0x007ABF26
		public SPUserCodeExecutionPipelineTerminallyFailedException(string message)
			: base(message)
		{
		}

		// Token: 0x06013CB5 RID: 81077 RVA: 0x007ADD2F File Offset: 0x007ABF2F
		public SPUserCodeExecutionPipelineTerminallyFailedException(string message, Exception innerException)
			: base(message, innerException)
		{
		}

		// Token: 0x06013CB6 RID: 81078 RVA: 0x007ADD39 File Offset: 0x007ABF39
		private SPUserCodeExecutionPipelineTerminallyFailedException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
