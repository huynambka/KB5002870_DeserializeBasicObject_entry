using System;
using System.Collections;

namespace Microsoft.SharePoint.UserCode
{
	// Token: 0x02001F72 RID: 8050
	[Serializable]
	internal class SPUserCodeWorkflowActionSandboxExecutionContext : SPUserCodeExecutionContext
	{
		// Token: 0x0400D020 RID: 53280
		public SPUserCodeWorkflowContext Context;

		// Token: 0x0400D021 RID: 53281
		public Hashtable Parameters;

		// Token: 0x0400D022 RID: 53282
		public string AssemblyName;

		// Token: 0x0400D023 RID: 53283
		public string ClassName;

		// Token: 0x0400D024 RID: 53284
		public string FunctionName;
	}
}
