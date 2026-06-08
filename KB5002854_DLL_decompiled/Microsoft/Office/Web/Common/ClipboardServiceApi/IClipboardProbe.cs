using System;
using System.CodeDom.Compiler;
using System.ServiceModel;

namespace Microsoft.Office.Web.Common.ClipboardServiceApi;

[GeneratedCode("System.ServiceModel", "4.0.0.0")]
[ServiceContract(ConfigurationName = "Office.Web.Common.ClipboardServiceApi.IClipboardProbe")]
public interface IClipboardProbe
{
	[OperationContract(Action = "http://tempuri.org/IClipboardProbe/Probe", ReplyAction = "http://tempuri.org/IClipboardProbe/ProbeResponse")]
	string Probe();

	[OperationContract(AsyncPattern = true, Action = "http://tempuri.org/IClipboardProbe/Probe", ReplyAction = "http://tempuri.org/IClipboardProbe/ProbeResponse")]
	IAsyncResult BeginProbe(AsyncCallback callback, object asyncState);

	string EndProbe(IAsyncResult result);
}
