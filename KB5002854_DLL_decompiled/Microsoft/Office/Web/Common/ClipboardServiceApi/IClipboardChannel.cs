using System;
using System.CodeDom.Compiler;
using System.ServiceModel;
using System.ServiceModel.Channels;

namespace Microsoft.Office.Web.Common.ClipboardServiceApi;

[GeneratedCode("System.ServiceModel", "4.0.0.0")]
public interface IClipboardChannel : IClipboard, IClientChannel, IContextChannel, IChannel, ICommunicationObject, IExtensibleObject<IContextChannel>, IDisposable
{
}
