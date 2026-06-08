using System;
using System.ComponentModel;
using System.Linq;
using System.Runtime.InteropServices;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.AnalysisServices.Core;

namespace Microsoft.AnalysisServices;

[Guid("6418C2E4-B678-46c3-8762-DC344F549317")]
[XmlRoot(Namespace = "http://schemas.microsoft.com/analysisservices/2003/engine")]
public sealed class Trace : Trace, IMajorObject, INamedComponent, IModelComponent, IComponent, IDisposable, ITrace, ICloneable
{
	internal static readonly int TraceColumnCount = 1 + Enum.GetValues(typeof(TraceColumn)).Cast<int>().Max();

	private TraceEventsReader traceEventsReader = new TraceEventsReader();

	internal Server ParentOrException
	{
		get
		{
			IModelComponent parent = (IModelComponent)(object)((Trace)this).Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(Server));
			}
			return (Server)(object)parent;
		}
	}

	internal Server ParentOrNull => (Server)(object)((Trace)this).Parent;

	[Browsable(false)]
	[XmlIgnore]
	public Server Parent => ParentOrNull;

	Database IMajorObject.ParentDatabase => null;

	Server IMajorObject.ParentServer => Parent;

	Type IMajorObject.BaseType => ((MajorObject)this).GetBaseType();

	string IMajorObject.Path
	{
		get
		{
			IMajorObject parent = Parent;
			return ((parent == null) ? string.Empty : parent.Path) + "<TraceID>" + ((NamedComponent)this).ID + "</TraceID>";
		}
	}

	ObjectReference IMajorObject.ObjectReference
	{
		get
		{
			ObjectReference objectReference = new ObjectReference();
			objectReference.TraceID = ((NamedComponent)this).ID;
			return objectReference;
		}
	}

	private TraceBody Body => (TraceBody)(object)((MajorObject)this).Body;

	[Browsable(false)]
	[XmlIgnore]
	public bool IsStarted => traceEventsReader.IsWorking;

	[XmlElement(IsNullable = false)]
	public string LogFileName
	{
		get
		{
			return ((TraceBody)Body).logFileName;
		}
		set
		{
			Utils.CheckValidPath(value);
			((TraceBody)Body).logFileName = value;
		}
	}

	[DefaultValue(true)]
	public bool LogFileAppend
	{
		get
		{
			return ((TraceBody)Body).logFileAppend;
		}
		set
		{
			((TraceBody)Body).logFileAppend = value;
		}
	}

	[DefaultValue(0L)]
	public long LogFileSize
	{
		get
		{
			return ((TraceBody)Body).logFileSize;
		}
		set
		{
			if (value < 0)
			{
				throw new ArgumentException(SR.Trace_LogFileSize_InvalidValue(value));
			}
			((TraceBody)Body).logFileSize = value;
		}
	}

	[DefaultValue(false)]
	public bool Audit
	{
		get
		{
			return ((TraceBody)Body).audit;
		}
		set
		{
			((TraceBody)Body).audit = value;
		}
	}

	[DefaultValue(false)]
	public bool LogFileRollover
	{
		get
		{
			return ((TraceBody)Body).logFileRollover;
		}
		set
		{
			((TraceBody)Body).logFileRollover = value;
		}
	}

	[DefaultValue(false)]
	public bool AutoRestart
	{
		get
		{
			return ((TraceBody)Body).autoRestart;
		}
		set
		{
			((TraceBody)Body).autoRestart = value;
		}
	}

	public DateTime StopTime
	{
		get
		{
			return ((TraceBody)Body).stopTime;
		}
		set
		{
			((TraceBody)Body).stopTime = value;
		}
	}

	[Browsable(false)]
	[XmlArrayItem("Event", typeof(TraceEvent))]
	[XmlArray]
	public TraceEventCollection Events => Body.events;

	public XmlNode Filter
	{
		get
		{
			return ((TraceBody)Body).filter;
		}
		set
		{
			((TraceBody)Body).filter = value;
		}
	}

	[XmlElement(Namespace = "http://schemas.microsoft.com/analysisservices/2011/engine/300/300")]
	public XmlNode XEvent
	{
		get
		{
			return ((TraceBody)Body).xEvent;
		}
		set
		{
			((TraceBody)Body).xEvent = value;
		}
	}

	public event TraceEventHandler OnEvent;

	public event TraceStoppedEventHandler Stopped;

	void IMajorObject.WriteRef(XmlWriter writer)
	{
		writer.WriteElementString("TraceID", ((NamedComponent)this).ID);
	}

	void IMajorObject.CreateBody()
	{
		((MajorObject)this).CreateBodyInternal();
	}

	bool IMajorObject.DependsOn(IMajorObject obj)
	{
		if (obj == null)
		{
			return false;
		}
		return Parent == obj;
	}

	internal override Type GetBaseType()
	{
		return typeof(Trace);
	}

	internal override void CreateBodyInternal()
	{
		((MajorObject)this).body = (MajorObjectBody)(object)new TraceBody(this);
	}

	object ICloneable.Clone()
	{
		return CopyTo(new Trace());
	}

	protected internal override MajorObject Clone(bool forceBodyLoading)
	{
		MajorObject val = (MajorObject)(object)new Trace();
		((MajorObject)this).CopyTo(val, forceBodyLoading);
		return val;
	}

	protected internal override void CopyTo(MajorObject destination, bool forceBodyLoading)
	{
		if (destination == null)
		{
			throw new ArgumentNullException("destination");
		}
		if (!(destination is Trace trace))
		{
			throw new ArgumentException(SR.Copy_InvalidDestination, "destination");
		}
		((MajorObject)this).CopyTo(destination, forceBodyLoading);
		if (((MajorObject)this).IsLoaded || forceBodyLoading)
		{
			trace.LogFileName = LogFileName;
			trace.LogFileAppend = LogFileAppend;
			trace.LogFileSize = LogFileSize;
			trace.Audit = Audit;
			trace.LogFileRollover = LogFileRollover;
			trace.AutoRestart = AutoRestart;
			trace.StopTime = StopTime;
			trace.Filter = ((Filter == null) ? null : Filter.Clone());
			trace.XEvent = ((XEvent == null) ? null : XEvent.Clone());
			Events.CopyTo(trace.Events);
		}
	}

	public Trace()
	{
	}

	public Trace(string name, string id)
		: base(name, id)
	{
		((MajorObject)this).body = (MajorObjectBody)(object)new TraceBody(this);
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
			throw new InvalidOperationException(SR.Trace_AlreadyStarted(((NamedComponent)this).Name));
		}
		Server parent = Parent;
		if (parent == null || !((Server)parent).Connected)
		{
			throw new InvalidOperationException(SR.Trace_NoConnectedParentServer(((NamedComponent)this).Name));
		}
		traceEventsReader.Start(this, TraceEventInvoker, TraceStoppedEventInvoker);
	}

	public void Stop()
	{
		traceEventsReader.Stop();
	}

	public Trace CopyTo(Trace obj)
	{
		((MajorObject)this).CopyTo((MajorObject)(object)obj, true);
		return obj;
	}

	public Trace Clone()
	{
		return CopyTo(new Trace());
	}

	internal override bool IsSyntacticallyValidID(string newValue, Type type, out string error)
	{
		return Utils.IsSyntacticallyValidID(newValue, type, ref error);
	}

	internal override bool IsValidName(string newValue, Type type, ModelType modelType, int compatibilityLevel, NamedComponentCollection namedComponentCollection, out string error)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		return Utils.IsValidName(newValue, type, modelType, compatibilityLevel, namedComponentCollection, ref error);
	}
}
