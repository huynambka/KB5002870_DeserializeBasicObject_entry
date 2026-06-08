using System;
using System.CodeDom.Compiler;
using System.IO;
using System.ServiceModel;

namespace Microsoft.Office.Web.Common.ClipboardServiceApi;

[GeneratedCode("System.ServiceModel", "4.0.0.0")]
[ServiceContract(ConfigurationName = "Office.Web.Common.ClipboardServiceApi.IClipboardImage")]
public interface IClipboardImage
{
	[OperationContract(Action = "http://tempuri.org/IClipboardImage/GetAsImage", ReplyAction = "http://tempuri.org/IClipboardImage/GetAsImageResponse")]
	Stream GetAsImage(string id);

	[OperationContract(AsyncPattern = true, Action = "http://tempuri.org/IClipboardImage/GetAsImage", ReplyAction = "http://tempuri.org/IClipboardImage/GetAsImageResponse")]
	IAsyncResult BeginGetAsImage(string id, AsyncCallback callback, object asyncState);

	Stream EndGetAsImage(IAsyncResult result);

	[OperationContract(Action = "http://tempuri.org/IClipboardImage/HistoryHtml", ReplyAction = "http://tempuri.org/IClipboardImage/HistoryHtmlResponse")]
	string HistoryHtml(string maxItems);

	[OperationContract(AsyncPattern = true, Action = "http://tempuri.org/IClipboardImage/HistoryHtml", ReplyAction = "http://tempuri.org/IClipboardImage/HistoryHtmlResponse")]
	IAsyncResult BeginHistoryHtml(string maxItems, AsyncCallback callback, object asyncState);

	string EndHistoryHtml(IAsyncResult result);

	[OperationContract(Action = "http://tempuri.org/IClipboardImage/ClearJson", ReplyAction = "http://tempuri.org/IClipboardImage/ClearJsonResponse")]
	string ClearJson();

	[OperationContract(AsyncPattern = true, Action = "http://tempuri.org/IClipboardImage/ClearJson", ReplyAction = "http://tempuri.org/IClipboardImage/ClearJsonResponse")]
	IAsyncResult BeginClearJson(AsyncCallback callback, object asyncState);

	string EndClearJson(IAsyncResult result);
}
