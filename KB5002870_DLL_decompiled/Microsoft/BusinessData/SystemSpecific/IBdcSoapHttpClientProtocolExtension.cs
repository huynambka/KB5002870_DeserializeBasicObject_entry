using System;
using System.Threading;

namespace Microsoft.BusinessData.SystemSpecific;

public interface IBdcSoapHttpClientProtocolExtension
{
	object[] Invoke(string methodName, object[] parameters);

	IAsyncResult BeginInvoke(string methodName, object[] parameters, AsyncCallback callback, object asyncState);

	object[] EndInvoke(IAsyncResult asyncResult);

	void InvokeAsync(string methodName, object[] parameters, SendOrPostCallback callback);

	void InvokeAsync(string methodName, object[] parameters, SendOrPostCallback callback, object userState);
}
