using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.Threading;

namespace Microsoft.Office.Web.Common.ClipboardServiceApi;

[DebuggerStepThrough]
[GeneratedCode("System.ServiceModel", "4.0.0.0")]
public class ClipboardClient : ClientBase<IClipboard>, IClipboard
{
	private BeginOperationDelegate onBeginPingDelegate;

	private EndOperationDelegate onEndPingDelegate;

	private SendOrPostCallback onPingCompletedDelegate;

	private BeginOperationDelegate onBeginPutDelegate;

	private EndOperationDelegate onEndPutDelegate;

	private SendOrPostCallback onPutCompletedDelegate;

	private BeginOperationDelegate onBeginGetDelegate;

	private EndOperationDelegate onEndGetDelegate;

	private SendOrPostCallback onGetCompletedDelegate;

	private BeginOperationDelegate onBeginGetWithConversionDelegate;

	private EndOperationDelegate onEndGetWithConversionDelegate;

	private SendOrPostCallback onGetWithConversionCompletedDelegate;

	private BeginOperationDelegate onBeginGetHistoryDelegate;

	private EndOperationDelegate onEndGetHistoryDelegate;

	private SendOrPostCallback onGetHistoryCompletedDelegate;

	private BeginOperationDelegate onBeginClearDelegate;

	private EndOperationDelegate onEndClearDelegate;

	private SendOrPostCallback onClearCompletedDelegate;

	public event EventHandler<PingCompletedEventArgs> PingCompleted;

	public event EventHandler<PutCompletedEventArgs> PutCompleted;

	public event EventHandler<GetCompletedEventArgs> GetCompleted;

	public event EventHandler<GetWithConversionCompletedEventArgs> GetWithConversionCompleted;

	public event EventHandler<GetHistoryCompletedEventArgs> GetHistoryCompleted;

	public event EventHandler<ClearCompletedEventArgs> ClearCompleted;

	public ClipboardClient()
	{
	}

	public ClipboardClient(string endpointConfigurationName)
		: base(endpointConfigurationName)
	{
	}

	public ClipboardClient(string endpointConfigurationName, string remoteAddress)
		: base(endpointConfigurationName, remoteAddress)
	{
	}

	public ClipboardClient(string endpointConfigurationName, EndpointAddress remoteAddress)
		: base(endpointConfigurationName, remoteAddress)
	{
	}

	public ClipboardClient(Binding binding, EndpointAddress remoteAddress)
		: base(binding, remoteAddress)
	{
	}

	public string Ping(string msg, int waitInMs)
	{
		return base.Channel.Ping(msg, waitInMs);
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public IAsyncResult BeginPing(string msg, int waitInMs, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginPing(msg, waitInMs, callback, asyncState);
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public string EndPing(IAsyncResult result)
	{
		return base.Channel.EndPing(result);
	}

	private IAsyncResult OnBeginPing(object[] inValues, AsyncCallback callback, object asyncState)
	{
		string msg = (string)inValues[0];
		int waitInMs = (int)inValues[1];
		return BeginPing(msg, waitInMs, callback, asyncState);
	}

	private object[] OnEndPing(IAsyncResult result)
	{
		string text = EndPing(result);
		return new object[1] { text };
	}

	private void OnPingCompleted(object state)
	{
		if (this.PingCompleted != null)
		{
			InvokeAsyncCompletedEventArgs e = (InvokeAsyncCompletedEventArgs)state;
			this.PingCompleted(this, new PingCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	public void PingAsync(string msg, int waitInMs)
	{
		PingAsync(msg, waitInMs, null);
	}

	public void PingAsync(string msg, int waitInMs, object userState)
	{
		if (onBeginPingDelegate == null)
		{
			onBeginPingDelegate = OnBeginPing;
		}
		if (onEndPingDelegate == null)
		{
			onEndPingDelegate = OnEndPing;
		}
		if (onPingCompletedDelegate == null)
		{
			onPingCompletedDelegate = OnPingCompleted;
		}
		InvokeAsync(onBeginPingDelegate, new object[2] { msg, waitInMs }, onEndPingDelegate, onPingCompletedDelegate, userState);
	}

	public string Put(Message message)
	{
		return base.Channel.Put(message);
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public IAsyncResult BeginPut(Message message, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginPut(message, callback, asyncState);
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public string EndPut(IAsyncResult result)
	{
		return base.Channel.EndPut(result);
	}

	private IAsyncResult OnBeginPut(object[] inValues, AsyncCallback callback, object asyncState)
	{
		Message message = (Message)inValues[0];
		return BeginPut(message, callback, asyncState);
	}

	private object[] OnEndPut(IAsyncResult result)
	{
		string text = EndPut(result);
		return new object[1] { text };
	}

	private void OnPutCompleted(object state)
	{
		if (this.PutCompleted != null)
		{
			InvokeAsyncCompletedEventArgs e = (InvokeAsyncCompletedEventArgs)state;
			this.PutCompleted(this, new PutCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	public void PutAsync(Message message)
	{
		PutAsync(message, null);
	}

	public void PutAsync(Message message, object userState)
	{
		if (onBeginPutDelegate == null)
		{
			onBeginPutDelegate = OnBeginPut;
		}
		if (onEndPutDelegate == null)
		{
			onEndPutDelegate = OnEndPut;
		}
		if (onPutCompletedDelegate == null)
		{
			onPutCompletedDelegate = OnPutCompleted;
		}
		InvokeAsync(onBeginPutDelegate, new object[1] { message }, onEndPutDelegate, onPutCompletedDelegate, userState);
	}

	public Message Get(string id)
	{
		return base.Channel.Get(id);
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public IAsyncResult BeginGet(string id, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginGet(id, callback, asyncState);
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public Message EndGet(IAsyncResult result)
	{
		return base.Channel.EndGet(result);
	}

	private IAsyncResult OnBeginGet(object[] inValues, AsyncCallback callback, object asyncState)
	{
		string id = (string)inValues[0];
		return BeginGet(id, callback, asyncState);
	}

	private object[] OnEndGet(IAsyncResult result)
	{
		Message message = EndGet(result);
		return new object[1] { message };
	}

	private void OnGetCompleted(object state)
	{
		if (this.GetCompleted != null)
		{
			InvokeAsyncCompletedEventArgs e = (InvokeAsyncCompletedEventArgs)state;
			this.GetCompleted(this, new GetCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	public void GetAsync(string id)
	{
		GetAsync(id, null);
	}

	public void GetAsync(string id, object userState)
	{
		if (onBeginGetDelegate == null)
		{
			onBeginGetDelegate = OnBeginGet;
		}
		if (onEndGetDelegate == null)
		{
			onEndGetDelegate = OnEndGet;
		}
		if (onGetCompletedDelegate == null)
		{
			onGetCompletedDelegate = OnGetCompleted;
		}
		InvokeAsync(onBeginGetDelegate, new object[1] { id }, onEndGetDelegate, onGetCompletedDelegate, userState);
	}

	public Message GetWithConversion(string id, string contentType)
	{
		return base.Channel.GetWithConversion(id, contentType);
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public IAsyncResult BeginGetWithConversion(string id, string contentType, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginGetWithConversion(id, contentType, callback, asyncState);
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public Message EndGetWithConversion(IAsyncResult result)
	{
		return base.Channel.EndGetWithConversion(result);
	}

	private IAsyncResult OnBeginGetWithConversion(object[] inValues, AsyncCallback callback, object asyncState)
	{
		string id = (string)inValues[0];
		string contentType = (string)inValues[1];
		return BeginGetWithConversion(id, contentType, callback, asyncState);
	}

	private object[] OnEndGetWithConversion(IAsyncResult result)
	{
		Message message = EndGetWithConversion(result);
		return new object[1] { message };
	}

	private void OnGetWithConversionCompleted(object state)
	{
		if (this.GetWithConversionCompleted != null)
		{
			InvokeAsyncCompletedEventArgs e = (InvokeAsyncCompletedEventArgs)state;
			this.GetWithConversionCompleted(this, new GetWithConversionCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	public void GetWithConversionAsync(string id, string contentType)
	{
		GetWithConversionAsync(id, contentType, null);
	}

	public void GetWithConversionAsync(string id, string contentType, object userState)
	{
		if (onBeginGetWithConversionDelegate == null)
		{
			onBeginGetWithConversionDelegate = OnBeginGetWithConversion;
		}
		if (onEndGetWithConversionDelegate == null)
		{
			onEndGetWithConversionDelegate = OnEndGetWithConversion;
		}
		if (onGetWithConversionCompletedDelegate == null)
		{
			onGetWithConversionCompletedDelegate = OnGetWithConversionCompleted;
		}
		InvokeAsync(onBeginGetWithConversionDelegate, new object[2] { id, contentType }, onEndGetWithConversionDelegate, onGetWithConversionCompletedDelegate, userState);
	}

	public History GetHistory(int maxItems)
	{
		return base.Channel.GetHistory(maxItems);
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public IAsyncResult BeginGetHistory(int maxItems, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginGetHistory(maxItems, callback, asyncState);
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public History EndGetHistory(IAsyncResult result)
	{
		return base.Channel.EndGetHistory(result);
	}

	private IAsyncResult OnBeginGetHistory(object[] inValues, AsyncCallback callback, object asyncState)
	{
		int maxItems = (int)inValues[0];
		return BeginGetHistory(maxItems, callback, asyncState);
	}

	private object[] OnEndGetHistory(IAsyncResult result)
	{
		History history = EndGetHistory(result);
		return new object[1] { history };
	}

	private void OnGetHistoryCompleted(object state)
	{
		if (this.GetHistoryCompleted != null)
		{
			InvokeAsyncCompletedEventArgs e = (InvokeAsyncCompletedEventArgs)state;
			this.GetHistoryCompleted(this, new GetHistoryCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	public void GetHistoryAsync(int maxItems)
	{
		GetHistoryAsync(maxItems, null);
	}

	public void GetHistoryAsync(int maxItems, object userState)
	{
		if (onBeginGetHistoryDelegate == null)
		{
			onBeginGetHistoryDelegate = OnBeginGetHistory;
		}
		if (onEndGetHistoryDelegate == null)
		{
			onEndGetHistoryDelegate = OnEndGetHistory;
		}
		if (onGetHistoryCompletedDelegate == null)
		{
			onGetHistoryCompletedDelegate = OnGetHistoryCompleted;
		}
		InvokeAsync(onBeginGetHistoryDelegate, new object[1] { maxItems }, onEndGetHistoryDelegate, onGetHistoryCompletedDelegate, userState);
	}

	public string Clear()
	{
		return base.Channel.Clear();
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public IAsyncResult BeginClear(AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginClear(callback, asyncState);
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public string EndClear(IAsyncResult result)
	{
		return base.Channel.EndClear(result);
	}

	private IAsyncResult OnBeginClear(object[] inValues, AsyncCallback callback, object asyncState)
	{
		return BeginClear(callback, asyncState);
	}

	private object[] OnEndClear(IAsyncResult result)
	{
		string text = EndClear(result);
		return new object[1] { text };
	}

	private void OnClearCompleted(object state)
	{
		if (this.ClearCompleted != null)
		{
			InvokeAsyncCompletedEventArgs e = (InvokeAsyncCompletedEventArgs)state;
			this.ClearCompleted(this, new ClearCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	public void ClearAsync()
	{
		ClearAsync(null);
	}

	public void ClearAsync(object userState)
	{
		if (onBeginClearDelegate == null)
		{
			onBeginClearDelegate = OnBeginClear;
		}
		if (onEndClearDelegate == null)
		{
			onEndClearDelegate = OnEndClear;
		}
		if (onClearCompletedDelegate == null)
		{
			onClearCompletedDelegate = OnClearCompleted;
		}
		InvokeAsync(onBeginClearDelegate, null, onEndClearDelegate, onClearCompletedDelegate, userState);
	}
}
