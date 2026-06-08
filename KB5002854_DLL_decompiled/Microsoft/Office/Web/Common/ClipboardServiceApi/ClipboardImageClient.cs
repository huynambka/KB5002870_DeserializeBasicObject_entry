using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.Threading;

namespace Microsoft.Office.Web.Common.ClipboardServiceApi;

[DebuggerStepThrough]
[GeneratedCode("System.ServiceModel", "4.0.0.0")]
public class ClipboardImageClient : ClientBase<IClipboardImage>, IClipboardImage
{
	private BeginOperationDelegate onBeginGetAsImageDelegate;

	private EndOperationDelegate onEndGetAsImageDelegate;

	private SendOrPostCallback onGetAsImageCompletedDelegate;

	private BeginOperationDelegate onBeginHistoryHtmlDelegate;

	private EndOperationDelegate onEndHistoryHtmlDelegate;

	private SendOrPostCallback onHistoryHtmlCompletedDelegate;

	private BeginOperationDelegate onBeginClearJsonDelegate;

	private EndOperationDelegate onEndClearJsonDelegate;

	private SendOrPostCallback onClearJsonCompletedDelegate;

	public event EventHandler<GetAsImageCompletedEventArgs> GetAsImageCompleted;

	public event EventHandler<HistoryHtmlCompletedEventArgs> HistoryHtmlCompleted;

	public event EventHandler<ClearJsonCompletedEventArgs> ClearJsonCompleted;

	public ClipboardImageClient()
	{
	}

	public ClipboardImageClient(string endpointConfigurationName)
		: base(endpointConfigurationName)
	{
	}

	public ClipboardImageClient(string endpointConfigurationName, string remoteAddress)
		: base(endpointConfigurationName, remoteAddress)
	{
	}

	public ClipboardImageClient(string endpointConfigurationName, EndpointAddress remoteAddress)
		: base(endpointConfigurationName, remoteAddress)
	{
	}

	public ClipboardImageClient(Binding binding, EndpointAddress remoteAddress)
		: base(binding, remoteAddress)
	{
	}

	public Stream GetAsImage(string id)
	{
		return base.Channel.GetAsImage(id);
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public IAsyncResult BeginGetAsImage(string id, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginGetAsImage(id, callback, asyncState);
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public Stream EndGetAsImage(IAsyncResult result)
	{
		return base.Channel.EndGetAsImage(result);
	}

	private IAsyncResult OnBeginGetAsImage(object[] inValues, AsyncCallback callback, object asyncState)
	{
		string id = (string)inValues[0];
		return BeginGetAsImage(id, callback, asyncState);
	}

	private object[] OnEndGetAsImage(IAsyncResult result)
	{
		Stream stream = EndGetAsImage(result);
		return new object[1] { stream };
	}

	private void OnGetAsImageCompleted(object state)
	{
		if (this.GetAsImageCompleted != null)
		{
			InvokeAsyncCompletedEventArgs e = (InvokeAsyncCompletedEventArgs)state;
			this.GetAsImageCompleted(this, new GetAsImageCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	public void GetAsImageAsync(string id)
	{
		GetAsImageAsync(id, null);
	}

	public void GetAsImageAsync(string id, object userState)
	{
		if (onBeginGetAsImageDelegate == null)
		{
			onBeginGetAsImageDelegate = OnBeginGetAsImage;
		}
		if (onEndGetAsImageDelegate == null)
		{
			onEndGetAsImageDelegate = OnEndGetAsImage;
		}
		if (onGetAsImageCompletedDelegate == null)
		{
			onGetAsImageCompletedDelegate = OnGetAsImageCompleted;
		}
		InvokeAsync(onBeginGetAsImageDelegate, new object[1] { id }, onEndGetAsImageDelegate, onGetAsImageCompletedDelegate, userState);
	}

	public string HistoryHtml(string maxItems)
	{
		return base.Channel.HistoryHtml(maxItems);
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public IAsyncResult BeginHistoryHtml(string maxItems, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginHistoryHtml(maxItems, callback, asyncState);
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public string EndHistoryHtml(IAsyncResult result)
	{
		return base.Channel.EndHistoryHtml(result);
	}

	private IAsyncResult OnBeginHistoryHtml(object[] inValues, AsyncCallback callback, object asyncState)
	{
		string maxItems = (string)inValues[0];
		return BeginHistoryHtml(maxItems, callback, asyncState);
	}

	private object[] OnEndHistoryHtml(IAsyncResult result)
	{
		string text = EndHistoryHtml(result);
		return new object[1] { text };
	}

	private void OnHistoryHtmlCompleted(object state)
	{
		if (this.HistoryHtmlCompleted != null)
		{
			InvokeAsyncCompletedEventArgs e = (InvokeAsyncCompletedEventArgs)state;
			this.HistoryHtmlCompleted(this, new HistoryHtmlCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	public void HistoryHtmlAsync(string maxItems)
	{
		HistoryHtmlAsync(maxItems, null);
	}

	public void HistoryHtmlAsync(string maxItems, object userState)
	{
		if (onBeginHistoryHtmlDelegate == null)
		{
			onBeginHistoryHtmlDelegate = OnBeginHistoryHtml;
		}
		if (onEndHistoryHtmlDelegate == null)
		{
			onEndHistoryHtmlDelegate = OnEndHistoryHtml;
		}
		if (onHistoryHtmlCompletedDelegate == null)
		{
			onHistoryHtmlCompletedDelegate = OnHistoryHtmlCompleted;
		}
		InvokeAsync(onBeginHistoryHtmlDelegate, new object[1] { maxItems }, onEndHistoryHtmlDelegate, onHistoryHtmlCompletedDelegate, userState);
	}

	public string ClearJson()
	{
		return base.Channel.ClearJson();
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public IAsyncResult BeginClearJson(AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginClearJson(callback, asyncState);
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public string EndClearJson(IAsyncResult result)
	{
		return base.Channel.EndClearJson(result);
	}

	private IAsyncResult OnBeginClearJson(object[] inValues, AsyncCallback callback, object asyncState)
	{
		return BeginClearJson(callback, asyncState);
	}

	private object[] OnEndClearJson(IAsyncResult result)
	{
		string text = EndClearJson(result);
		return new object[1] { text };
	}

	private void OnClearJsonCompleted(object state)
	{
		if (this.ClearJsonCompleted != null)
		{
			InvokeAsyncCompletedEventArgs e = (InvokeAsyncCompletedEventArgs)state;
			this.ClearJsonCompleted(this, new ClearJsonCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	public void ClearJsonAsync()
	{
		ClearJsonAsync(null);
	}

	public void ClearJsonAsync(object userState)
	{
		if (onBeginClearJsonDelegate == null)
		{
			onBeginClearJsonDelegate = OnBeginClearJson;
		}
		if (onEndClearJsonDelegate == null)
		{
			onEndClearJsonDelegate = OnEndClearJson;
		}
		if (onClearJsonCompletedDelegate == null)
		{
			onClearJsonCompletedDelegate = OnClearJsonCompleted;
		}
		InvokeAsync(onBeginClearJsonDelegate, null, onEndClearJsonDelegate, onClearJsonCompletedDelegate, userState);
	}
}
