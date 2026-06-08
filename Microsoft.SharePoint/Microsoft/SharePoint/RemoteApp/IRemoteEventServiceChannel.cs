using System;
using System.CodeDom.Compiler;
using System.Security.Permissions;
using System.ServiceModel;
using System.ServiceModel.Channels;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.RemoteApp
{
	// Token: 0x02001392 RID: 5010
	[GeneratedCode("System.ServiceModel", "3.0.0.0")]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public interface IRemoteEventServiceChannel : IRemoteEventService, IClientChannel, IContextChannel, IChannel, ICommunicationObject, IExtensibleObject<IContextChannel>, IDisposable
	{
	}
}
