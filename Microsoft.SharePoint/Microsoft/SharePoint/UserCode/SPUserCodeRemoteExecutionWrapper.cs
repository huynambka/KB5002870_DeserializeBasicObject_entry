using System;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.UserCode
{
	// Token: 0x02001F5A RID: 8026
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal abstract class SPUserCodeRemoteExecutionWrapper : SPUserCodeWrapper
	{
		// Token: 0x06013D9D RID: 81309 RVA: 0x007B1024 File Offset: 0x007AF224
		public override object Execute(SPUserCodeExecutionContext executionContext)
		{
			SPUserCodeRemoteExecutionContext spuserCodeRemoteExecutionContext = executionContext as SPUserCodeRemoteExecutionContext;
			if (spuserCodeRemoteExecutionContext == null)
			{
				throw SPUserCodeTracing.TraceExceptionTag(1717908599U, ULSCat.msoulscat_WSS_UserCode, new ArgumentOutOfRangeException("executionContext", SPResource.GetString("WrongArgumentType", new object[] { "SPUserCodeEventHandlerExecutionContext" })), null, new object[0]);
			}
			object obj = null;
			try
			{
				Assembly assembly = Assembly.Load(spuserCodeRemoteExecutionContext.AssemblyName);
				obj = assembly.CreateInstance(spuserCodeRemoteExecutionContext.TypeName);
			}
			catch (Exception ex)
			{
				throw SPUserCodeTracing.TraceExceptionTag(1717908600U, ULSCat.msoulscat_WSS_UserCode, new InvalidOperationException(SPResource.GetString("NoUserCodeObjectException", new object[0]), ex), "this.UserCodeAssemblyGroup.UserCodeAssemblyGroupId = \"{0}\", executionContext.AssemblyName = \"{1}\", executionContext.TypeName = \"{2}\"", new object[]
				{
					base.UserCodeAssemblyGroup.UserCodeAssemblyGroupId,
					spuserCodeRemoteExecutionContext.AssemblyName,
					spuserCodeRemoteExecutionContext.TypeName
				});
			}
			if (obj == null)
			{
				throw SPUserCodeTracing.TraceExceptionTag(1717908601U, ULSCat.msoulscat_WSS_UserCode, new InvalidOperationException(SPResource.GetString("NoUserCodeObjectException", new object[0])), "this.UserCodeAssemblyGroup.UserCodeAssemblyGroupId = \"{0}\", executionContext.AssemblyName = \"{1}\", executionContext.TypeName = \"{2}\"", new object[]
				{
					base.UserCodeAssemblyGroup.UserCodeAssemblyGroupId,
					spuserCodeRemoteExecutionContext.AssemblyName,
					spuserCodeRemoteExecutionContext.TypeName
				});
			}
			return this.ExecuteInternal(obj, spuserCodeRemoteExecutionContext);
		}

		// Token: 0x06013D9E RID: 81310
		internal abstract object ExecuteInternal(object userCodeObject, SPUserCodeRemoteExecutionContext executionContext);
	}
}
