using System;
using System.Reflection;
using System.Runtime.Remoting.Messaging;
using System.Runtime.Remoting.Proxies;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x0200252B RID: 9515
	internal sealed class TypeAuthorizerProxy : RealProxy
	{
		// Token: 0x060175C1 RID: 95681 RVA: 0x008EB626 File Offset: 0x008E9826
		public TypeAuthorizerProxy()
			: base(TypeAuthorizerProxy.typeAuthorizerInterface)
		{
			if (TypeAuthorizerProxy.isTypeAuthorizedInterfaceMethod == null)
			{
				ULS.SendTraceTag(505185801U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Unexpected, "ITypeAuthorizer.IsTypeAuthorized method not found.");
			}
		}

		// Token: 0x060175C2 RID: 95682 RVA: 0x008EB658 File Offset: 0x008E9858
		public override IMessage Invoke(IMessage msg)
		{
			IMethodCallMessage methodCallMessage = (IMethodCallMessage)msg;
			object obj;
			if (methodCallMessage.MethodBase == TypeAuthorizerProxy.isTypeAuthorizedInterfaceMethod)
			{
				obj = TypeAuthorizer.IsTypeAuthorized((Type)methodCallMessage.Args[0]);
			}
			else
			{
				obj = methodCallMessage.MethodBase.Invoke(this, methodCallMessage.Args);
			}
			return new ReturnMessage(obj, null, 0, methodCallMessage.LogicalCallContext, methodCallMessage);
		}

		// Token: 0x0400F16F RID: 61807
		private static readonly Type typeAuthorizerInterface = Type.GetType("System.Workflow.ComponentModel.Serialization.ITypeAuthorizer, System.Workflow.ComponentModel, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35", true);

		// Token: 0x0400F170 RID: 61808
		private static readonly MethodInfo isTypeAuthorizedInterfaceMethod = TypeAuthorizerProxy.typeAuthorizerInterface.GetMethod("IsTypeAuthorized", new Type[] { typeof(Type) });
	}
}
