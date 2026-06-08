using System;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.UserCode;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal abstract class SPUserCodeRemoteExecutionWrapper : SPUserCodeWrapper
{
	public override object Execute(SPUserCodeExecutionContext executionContext)
	{
		if (!(executionContext is SPUserCodeRemoteExecutionContext sPUserCodeRemoteExecutionContext))
		{
			throw SPUserCodeTracing.TraceExceptionTag(1717908599u, ULSCat.msoulscat_WSS_UserCode, new ArgumentOutOfRangeException("executionContext", SPResource.GetString("WrongArgumentType", "SPUserCodeEventHandlerExecutionContext")), null);
		}
		object obj = null;
		object obj2 = null;
		try
		{
			Assembly assembly = Assembly.Load(sPUserCodeRemoteExecutionContext.AssemblyName);
			obj2 = assembly.CreateInstance(sPUserCodeRemoteExecutionContext.TypeName);
		}
		catch (Exception innerException)
		{
			throw SPUserCodeTracing.TraceExceptionTag(1717908600u, ULSCat.msoulscat_WSS_UserCode, new InvalidOperationException(SPResource.GetString("NoUserCodeObjectException"), innerException), "this.UserCodeAssemblyGroup.UserCodeAssemblyGroupId = \"{0}\", executionContext.AssemblyName = \"{1}\", executionContext.TypeName = \"{2}\"", base.UserCodeAssemblyGroup.UserCodeAssemblyGroupId, sPUserCodeRemoteExecutionContext.AssemblyName, sPUserCodeRemoteExecutionContext.TypeName);
		}
		if (obj2 == null)
		{
			throw SPUserCodeTracing.TraceExceptionTag(1717908601u, ULSCat.msoulscat_WSS_UserCode, new InvalidOperationException(SPResource.GetString("NoUserCodeObjectException")), "this.UserCodeAssemblyGroup.UserCodeAssemblyGroupId = \"{0}\", executionContext.AssemblyName = \"{1}\", executionContext.TypeName = \"{2}\"", base.UserCodeAssemblyGroup.UserCodeAssemblyGroupId, sPUserCodeRemoteExecutionContext.AssemblyName, sPUserCodeRemoteExecutionContext.TypeName);
		}
		return ExecuteInternal(obj2, sPUserCodeRemoteExecutionContext);
	}

	internal abstract object ExecuteInternal(object userCodeObject, SPUserCodeRemoteExecutionContext executionContext);
}
