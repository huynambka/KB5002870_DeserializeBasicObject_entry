using System;

namespace Microsoft.Office.Web.Common.ClipboardServiceApi;

public interface IClipboardServiceClient
{
	void Connect();

	void Close();

	IAsyncResult BeginGetClipboardItem(string id, AsyncCallback callback, object asyncState);

	ClipboardServiceResponse EndGetClipboardItem(IAsyncResult asyncResult);

	IAsyncResult BeginPutClipboardItem(ClipboardItem item, AsyncCallback callback, object asyncState);

	ClipboardServiceResponse EndPutClipboardItem(IAsyncResult asyncResult);
}
