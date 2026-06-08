using System;
using System.Reflection;
using System.Runtime.Remoting.Messaging;
using System.Runtime.Remoting.Proxies;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Workflow;

internal sealed class TypeAuthorizerProxy : RealProxy
{
	private static readonly Type typeAuthorizerInterface = Type.GetType("System.Workflow.ComponentModel.Serialization.ITypeAuthorizer, System.Workflow.ComponentModel, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35", throwOnError: true);

	private static readonly MethodInfo isTypeAuthorizedInterfaceMethod = typeAuthorizerInterface.GetMethod("IsTypeAuthorized", new Type[1] { typeof(Type) });

	public TypeAuthorizerProxy()
		: base(typeAuthorizerInterface)
	{
		if (isTypeAuthorizedInterfaceMethod == null)
		{
			ULS.SendTraceTag(505185801u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Unexpected, "ITypeAuthorizer.IsTypeAuthorized method not found.");
		}
	}

	public override IMessage Invoke(IMessage msg)
	{
		IMethodCallMessage methodCallMessage = (IMethodCallMessage)msg;
		object ret = ((!(methodCallMessage.MethodBase == isTypeAuthorizedInterfaceMethod)) ? methodCallMessage.MethodBase.Invoke(this, methodCallMessage.Args) : ((object)TypeAuthorizer.IsTypeAuthorized((Type)methodCallMessage.Args[0])));
		return new ReturnMessage(ret, null, 0, methodCallMessage.LogicalCallContext, methodCallMessage);
	}
}
