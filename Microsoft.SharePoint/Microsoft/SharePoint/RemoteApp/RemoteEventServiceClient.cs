using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Security.Permissions;
using System.ServiceModel;
using System.ServiceModel.Channels;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.RemoteApp
{
	// Token: 0x02001393 RID: 5011
	[GeneratedCode("System.ServiceModel", "3.0.0.0")]
	[DebuggerStepThrough]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public class RemoteEventServiceClient : ClientBase<IRemoteEventService>, IRemoteEventService
	{
		// Token: 0x0600C8E6 RID: 51430 RVA: 0x00506642 File Offset: 0x00504842
		public RemoteEventServiceClient()
		{
		}

		// Token: 0x0600C8E7 RID: 51431 RVA: 0x0050664A File Offset: 0x0050484A
		public RemoteEventServiceClient(string endpointConfigurationName)
			: base(endpointConfigurationName)
		{
		}

		// Token: 0x0600C8E8 RID: 51432 RVA: 0x00506653 File Offset: 0x00504853
		public RemoteEventServiceClient(string endpointConfigurationName, string remoteAddress)
			: base(endpointConfigurationName, remoteAddress)
		{
		}

		// Token: 0x0600C8E9 RID: 51433 RVA: 0x0050665D File Offset: 0x0050485D
		public RemoteEventServiceClient(string endpointConfigurationName, EndpointAddress remoteAddress)
			: base(endpointConfigurationName, remoteAddress)
		{
		}

		// Token: 0x0600C8EA RID: 51434 RVA: 0x00506667 File Offset: 0x00504867
		public RemoteEventServiceClient(Binding binding, EndpointAddress remoteAddress)
			: base(binding, remoteAddress)
		{
		}

		// Token: 0x0600C8EB RID: 51435 RVA: 0x00506671 File Offset: 0x00504871
		public SPRemoteEventResult ProcessEvent(SPRemoteEventProperties properties)
		{
			return base.Channel.ProcessEvent(properties);
		}

		// Token: 0x0600C8EC RID: 51436 RVA: 0x0050667F File Offset: 0x0050487F
		public void ProcessOneWayEvent(SPRemoteEventProperties properties)
		{
			base.Channel.ProcessOneWayEvent(properties);
		}
	}
}
