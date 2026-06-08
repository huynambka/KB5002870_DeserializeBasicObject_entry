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
public class ClipboardProbeClient : ClientBase<IClipboardProbe>, IClipboardProbe
{
	private BeginOperationDelegate onBeginProbeDelegate;

	private EndOperationDelegate onEndProbeDelegate;

	private SendOrPostCallback onProbeCompletedDelegate;

	public event EventHandler<ProbeCompletedEventArgs> ProbeCompleted;

	public ClipboardProbeClient()
	{
	}

	public ClipboardProbeClient(string endpointConfigurationName)
		: base(endpointConfigurationName)
	{
	}

	public ClipboardProbeClient(string endpointConfigurationName, string remoteAddress)
		: base(endpointConfigurationName, remoteAddress)
	{
	}

	public ClipboardProbeClient(string endpointConfigurationName, EndpointAddress remoteAddress)
		: base(endpointConfigurationName, remoteAddress)
	{
	}

	public ClipboardProbeClient(Binding binding, EndpointAddress remoteAddress)
		: base(binding, remoteAddress)
	{
	}

	public string Probe()
	{
		return base.Channel.Probe();
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public IAsyncResult BeginProbe(AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginProbe(callback, asyncState);
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public string EndProbe(IAsyncResult result)
	{
		return base.Channel.EndProbe(result);
	}

	private IAsyncResult OnBeginProbe(object[] inValues, AsyncCallback callback, object asyncState)
	{
		return BeginProbe(callback, asyncState);
	}

	private object[] OnEndProbe(IAsyncResult result)
	{
		string text = EndProbe(result);
		return new object[1] { text };
	}

	private void OnProbeCompleted(object state)
	{
		if (this.ProbeCompleted != null)
		{
			InvokeAsyncCompletedEventArgs e = (InvokeAsyncCompletedEventArgs)state;
			this.ProbeCompleted(this, new ProbeCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	public void ProbeAsync()
	{
		ProbeAsync(null);
	}

	public void ProbeAsync(object userState)
	{
		if (onBeginProbeDelegate == null)
		{
			onBeginProbeDelegate = OnBeginProbe;
		}
		if (onEndProbeDelegate == null)
		{
			onEndProbeDelegate = OnEndProbe;
		}
		if (onProbeCompletedDelegate == null)
		{
			onProbeCompletedDelegate = OnProbeCompleted;
		}
		InvokeAsync(onBeginProbeDelegate, null, onEndProbeDelegate, onProbeCompletedDelegate, userState);
	}
}
