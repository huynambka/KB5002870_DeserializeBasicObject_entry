using System;
using System.CodeDom.Compiler;
using System.ServiceModel;

namespace Microsoft.Office.Web.Common.ClipboardServiceApi;

[GeneratedCode("System.ServiceModel", "4.0.0.0")]
[ServiceContract(ConfigurationName = "Office.Web.Common.ClipboardServiceApi.IClipboard")]
public interface IClipboard
{
	[OperationContract(Action = "http://tempuri.org/IClipboard/Ping", ReplyAction = "http://tempuri.org/IClipboard/PingResponse")]
	string Ping(string msg, int waitInMs);

	[OperationContract(AsyncPattern = true, Action = "http://tempuri.org/IClipboard/Ping", ReplyAction = "http://tempuri.org/IClipboard/PingResponse")]
	IAsyncResult BeginPing(string msg, int waitInMs, AsyncCallback callback, object asyncState);

	string EndPing(IAsyncResult result);

	[OperationContract(Action = "http://tempuri.org/IClipboard/Put", ReplyAction = "http://tempuri.org/IClipboard/PutResponse")]
	string Put(Message message);

	[OperationContract(AsyncPattern = true, Action = "http://tempuri.org/IClipboard/Put", ReplyAction = "http://tempuri.org/IClipboard/PutResponse")]
	IAsyncResult BeginPut(Message message, AsyncCallback callback, object asyncState);

	string EndPut(IAsyncResult result);

	[OperationContract(Action = "http://tempuri.org/IClipboard/Get", ReplyAction = "http://tempuri.org/IClipboard/GetResponse")]
	Message Get(string id);

	[OperationContract(AsyncPattern = true, Action = "http://tempuri.org/IClipboard/Get", ReplyAction = "http://tempuri.org/IClipboard/GetResponse")]
	IAsyncResult BeginGet(string id, AsyncCallback callback, object asyncState);

	Message EndGet(IAsyncResult result);

	[OperationContract(Action = "http://tempuri.org/IClipboard/GetWithConversion", ReplyAction = "http://tempuri.org/IClipboard/GetWithConversionResponse")]
	Message GetWithConversion(string id, string contentType);

	[OperationContract(AsyncPattern = true, Action = "http://tempuri.org/IClipboard/GetWithConversion", ReplyAction = "http://tempuri.org/IClipboard/GetWithConversionResponse")]
	IAsyncResult BeginGetWithConversion(string id, string contentType, AsyncCallback callback, object asyncState);

	Message EndGetWithConversion(IAsyncResult result);

	[OperationContract(Action = "http://tempuri.org/IClipboard/GetHistory", ReplyAction = "http://tempuri.org/IClipboard/GetHistoryResponse")]
	History GetHistory(int maxItems);

	[OperationContract(AsyncPattern = true, Action = "http://tempuri.org/IClipboard/GetHistory", ReplyAction = "http://tempuri.org/IClipboard/GetHistoryResponse")]
	IAsyncResult BeginGetHistory(int maxItems, AsyncCallback callback, object asyncState);

	History EndGetHistory(IAsyncResult result);

	[OperationContract(Action = "http://tempuri.org/IClipboard/Clear", ReplyAction = "http://tempuri.org/IClipboard/ClearResponse")]
	string Clear();

	[OperationContract(AsyncPattern = true, Action = "http://tempuri.org/IClipboard/Clear", ReplyAction = "http://tempuri.org/IClipboard/ClearResponse")]
	IAsyncResult BeginClear(AsyncCallback callback, object asyncState);

	string EndClear(IAsyncResult result);
}
