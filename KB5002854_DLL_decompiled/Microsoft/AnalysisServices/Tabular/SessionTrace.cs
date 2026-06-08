using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Xml.Serialization;
using Microsoft.AnalysisServices.Core;

namespace Microsoft.AnalysisServices.Tabular;

[Guid("84CF5C3D-7BD9-40a5-A4AC-18A1E2A32E15")]
public sealed class SessionTrace : ITrace
{
	private TraceEventsReader traceEventsReader = new TraceEventsReader();

	internal Server parent;

	[Browsable(false)]
	[XmlIgnore]
	public Server Parent => parent;

	[Browsable(false)]
	[XmlIgnore]
	public bool IsStarted => traceEventsReader.IsWorking;

	public event TraceEventHandler OnEvent;

	public event TraceStoppedEventHandler Stopped;

	internal SessionTrace(Server parent)
	{
		if (parent == null)
		{
			throw new ArgumentNullException();
		}
		this.parent = parent;
	}

	private void TraceEventInvoker(object sender, TraceEventArgs e)
	{
		if (this.OnEvent != null)
		{
			this.OnEvent(sender, e);
		}
	}

	private void TraceStoppedEventInvoker(ITrace sender, TraceStoppedEventArgs e)
	{
		if (this.Stopped != null)
		{
			this.Stopped(sender, e);
		}
	}

	public void Start()
	{
		if (IsStarted)
		{
			throw new InvalidOperationException(SR.SessionTrace_AlreadyStarted);
		}
		if (parent == null || !((Server)parent).Connected)
		{
			throw new InvalidOperationException(SR.SessionTrace_NoConnectedParentServer);
		}
		traceEventsReader.Start(this, TraceEventInvoker, TraceStoppedEventInvoker);
	}

	public void Stop()
	{
		traceEventsReader.Stop();
	}
}
