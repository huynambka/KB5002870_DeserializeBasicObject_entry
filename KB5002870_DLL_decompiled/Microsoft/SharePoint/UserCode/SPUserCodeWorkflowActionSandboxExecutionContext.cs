using System;
using System.Collections;

namespace Microsoft.SharePoint.UserCode;

[Serializable]
internal class SPUserCodeWorkflowActionSandboxExecutionContext : SPUserCodeExecutionContext
{
	public SPUserCodeWorkflowContext Context;

	public Hashtable Parameters;

	public string AssemblyName;

	public string ClassName;

	public string FunctionName;
}
