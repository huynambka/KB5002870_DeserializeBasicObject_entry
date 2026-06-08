using System;
using System.Reflection;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.UserCode;

internal class SPUserCodeWorkflowActionWrapper : SPUserCodeWrapper
{
	public static string WorkflowContextParameterName = "context";

	public override object Execute(SPUserCodeExecutionContext executionContext)
	{
		if (executionContext == null)
		{
			throw new ArgumentNullException("executionContext");
		}
		if (!(executionContext is SPUserCodeWorkflowActionSandboxExecutionContext sPUserCodeWorkflowActionSandboxExecutionContext))
		{
			string text = SPResource.GetString("UserCodeWorkflowActionWrapperPassedInvalidDataType", typeof(SPUserCodeWorkflowActionSandboxExecutionContext).FullName, executionContext.GetType().FullName);
			ULS.SendTraceTag(1664707437u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, text);
			throw new ArgumentException(text, "executionContext");
		}
		object obj = base.UserCodeAssemblyGroup.Activate(sPUserCodeWorkflowActionSandboxExecutionContext.AssemblyName, sPUserCodeWorkflowActionSandboxExecutionContext.ClassName);
		MethodInfo method;
		try
		{
			method = obj.GetType().GetMethod(sPUserCodeWorkflowActionSandboxExecutionContext.FunctionName);
		}
		catch (AmbiguousMatchException innerException)
		{
			string text2 = SPResource.GetString("UserCodeWorkflowActionWrapperPassedAmbiguousMethodName", sPUserCodeWorkflowActionSandboxExecutionContext.ClassName, sPUserCodeWorkflowActionSandboxExecutionContext.FunctionName);
			ULS.SendTraceTag(1664707438u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, text2);
			throw new InvalidOperationException(text2, innerException);
		}
		if (null == method)
		{
			string text3 = SPResource.GetString("UserCodeWorkflowActionWrapperPassedMethodNameThatDoesNotExist", sPUserCodeWorkflowActionSandboxExecutionContext.ClassName, sPUserCodeWorkflowActionSandboxExecutionContext.FunctionName);
			ULS.SendTraceTag(1664707439u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, text3);
			throw new InvalidOperationException(text3);
		}
		ParameterInfo[] parameters = method.GetParameters();
		object[] array = new object[parameters.Length];
		for (int i = 0; i < parameters.Length; i++)
		{
			ParameterInfo parameterInfo = parameters[i];
			if (parameterInfo.Name.Equals(WorkflowContextParameterName) && parameterInfo.ParameterType.Equals(typeof(SPUserCodeWorkflowContext)))
			{
				array[i] = sPUserCodeWorkflowActionSandboxExecutionContext.Context;
				continue;
			}
			if (sPUserCodeWorkflowActionSandboxExecutionContext.Parameters.ContainsKey(parameterInfo.Name))
			{
				array[i] = sPUserCodeWorkflowActionSandboxExecutionContext.Parameters[parameterInfo.Name];
				continue;
			}
			string text4 = SPResource.GetString("UserCodeWorkflowActionWrapperMissingMethodCallParameterValue", sPUserCodeWorkflowActionSandboxExecutionContext.ClassName, sPUserCodeWorkflowActionSandboxExecutionContext.FunctionName, parameterInfo.Name);
			ULS.SendTraceTag(1664707440u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, text4);
			throw new InvalidOperationException(text4);
		}
		return method.Invoke(obj, array);
	}
}
