using System;
using System.CodeDom.Compiler;
using System.Security.Permissions;
using System.ServiceModel;
using System.ServiceModel.Channels;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.RemoteApp;

[GeneratedCode("System.ServiceModel", "3.0.0.0")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public interface IRemoteEventServiceChannel : IRemoteEventService, IClientChannel, IContextChannel, IChannel, ICommunicationObject, IExtensibleObject<IContextChannel>, IDisposable
{
}
