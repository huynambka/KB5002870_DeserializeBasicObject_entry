using System;
using System.Reflection;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.UserCode
{
	// Token: 0x02001F73 RID: 8051
	internal class SPUserCodeWorkflowActionWrapper : SPUserCodeWrapper
	{
		// Token: 0x06013DDE RID: 81374 RVA: 0x007B2690 File Offset: 0x007B0890
		public override object Execute(SPUserCodeExecutionContext executionContext)
		{
			if (executionContext == null)
			{
				throw new ArgumentNullException("executionContext");
			}
			SPUserCodeWorkflowActionSandboxExecutionContext spuserCodeWorkflowActionSandboxExecutionContext = executionContext as SPUserCodeWorkflowActionSandboxExecutionContext;
			if (spuserCodeWorkflowActionSandboxExecutionContext == null)
			{
				string @string = SPResource.GetString("UserCodeWorkflowActionWrapperPassedInvalidDataType", new object[]
				{
					typeof(SPUserCodeWorkflowActionSandboxExecutionContext).FullName,
					executionContext.GetType().FullName
				});
				ULS.SendTraceTag(1664707437U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, @string);
				throw new ArgumentException(@string, "executionContext");
			}
			object obj = base.UserCodeAssemblyGroup.Activate(spuserCodeWorkflowActionSandboxExecutionContext.AssemblyName, spuserCodeWorkflowActionSandboxExecutionContext.ClassName);
			MethodInfo method;
			try
			{
				method = obj.GetType().GetMethod(spuserCodeWorkflowActionSandboxExecutionContext.FunctionName);
			}
			catch (AmbiguousMatchException ex)
			{
				string string2 = SPResource.GetString("UserCodeWorkflowActionWrapperPassedAmbiguousMethodName", new object[] { spuserCodeWorkflowActionSandboxExecutionContext.ClassName, spuserCodeWorkflowActionSandboxExecutionContext.FunctionName });
				ULS.SendTraceTag(1664707438U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, string2);
				throw new InvalidOperationException(string2, ex);
			}
			if (null == method)
			{
				string string3 = SPResource.GetString("UserCodeWorkflowActionWrapperPassedMethodNameThatDoesNotExist", new object[] { spuserCodeWorkflowActionSandboxExecutionContext.ClassName, spuserCodeWorkflowActionSandboxExecutionContext.FunctionName });
				ULS.SendTraceTag(1664707439U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, string3);
				throw new InvalidOperationException(string3);
			}
			ParameterInfo[] parameters = method.GetParameters();
			object[] array = new object[parameters.Length];
			for (int i = 0; i < parameters.Length; i++)
			{
				ParameterInfo parameterInfo = parameters[i];
				if (parameterInfo.Name.Equals(SPUserCodeWorkflowActionWrapper.WorkflowContextParameterName) && parameterInfo.ParameterType.Equals(typeof(SPUserCodeWorkflowContext)))
				{
					array[i] = spuserCodeWorkflowActionSandboxExecutionContext.Context;
				}
				else
				{
					if (!spuserCodeWorkflowActionSandboxExecutionContext.Parameters.ContainsKey(parameterInfo.Name))
					{
						string string4 = SPResource.GetString("UserCodeWorkflowActionWrapperMissingMethodCallParameterValue", new object[] { spuserCodeWorkflowActionSandboxExecutionContext.ClassName, spuserCodeWorkflowActionSandboxExecutionContext.FunctionName, parameterInfo.Name });
						ULS.SendTraceTag(1664707440U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, string4);
						throw new InvalidOperationException(string4);
					}
					array[i] = spuserCodeWorkflowActionSandboxExecutionContext.Parameters[parameterInfo.Name];
				}
			}
			return method.Invoke(obj, array);
		}

		// Token: 0x0400D025 RID: 53285
		public static string WorkflowContextParameterName = "context";
	}
}
