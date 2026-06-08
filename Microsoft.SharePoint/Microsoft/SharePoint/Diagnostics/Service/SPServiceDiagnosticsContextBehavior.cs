using System;
using System.Security.Permissions;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Description;
using System.ServiceModel.Dispatcher;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Diagnostics.Service
{
	// Token: 0x020020CE RID: 8398
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPServiceDiagnosticsContextBehavior : IEndpointBehavior, ICallContextInitializer
	{
		// Token: 0x170062AD RID: 25261
		// (get) Token: 0x060149E6 RID: 84454 RVA: 0x007FA950 File Offset: 0x007F8B50
		public static SPServiceDiagnosticsContextBehavior Instance
		{
			get
			{
				return SPServiceDiagnosticsContextBehavior.s_Instance;
			}
		}

		// Token: 0x060149E7 RID: 84455 RVA: 0x007FA957 File Offset: 0x007F8B57
		public void AddBindingParameters(ServiceEndpoint endpoint, BindingParameterCollection bindingParameters)
		{
		}

		// Token: 0x060149E8 RID: 84456 RVA: 0x007FA959 File Offset: 0x007F8B59
		public void ApplyClientBehavior(ServiceEndpoint endpoint, ClientRuntime clientRuntime)
		{
		}

		// Token: 0x060149E9 RID: 84457 RVA: 0x007FA95B File Offset: 0x007F8B5B
		public void Validate(ServiceEndpoint endpoint)
		{
		}

		// Token: 0x060149EA RID: 84458 RVA: 0x007FA960 File Offset: 0x007F8B60
		public void ApplyDispatchBehavior(ServiceEndpoint endpoint, EndpointDispatcher endpointDispatcher)
		{
			foreach (DispatchOperation dispatchOperation in endpointDispatcher.DispatchRuntime.Operations)
			{
				dispatchOperation.CallContextInitializers.Add(this);
			}
		}

		// Token: 0x060149EB RID: 84459 RVA: 0x007FA9B8 File Offset: 0x007F8BB8
		public object BeforeInvoke(InstanceContext instanceContext, IClientChannel channel, Message message)
		{
			return new SPAsyncThreadDiagnosticsContext();
		}

		// Token: 0x060149EC RID: 84460 RVA: 0x007FA9C0 File Offset: 0x007F8BC0
		public void AfterInvoke(object correlationState)
		{
			SPAsyncThreadDiagnosticsContext spasyncThreadDiagnosticsContext = correlationState as SPAsyncThreadDiagnosticsContext;
			if (spasyncThreadDiagnosticsContext != null)
			{
				spasyncThreadDiagnosticsContext.Dispose();
			}
			ULS.SendTraceTag(1075201U, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Verbose, "SPServiceDiagnosticsContextBehavior ws called end Invoke. ");
		}

		// Token: 0x0400D729 RID: 55081
		private static SPServiceDiagnosticsContextBehavior s_Instance = new SPServiceDiagnosticsContextBehavior();
	}
}
