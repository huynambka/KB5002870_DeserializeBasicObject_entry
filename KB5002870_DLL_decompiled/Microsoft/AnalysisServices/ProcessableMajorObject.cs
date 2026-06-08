using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using Microsoft.AnalysisServices.Core;

namespace Microsoft.AnalysisServices;

[Guid("922D3056-3E96-45ee-834D-DB48DDE8F7AF")]
public abstract class ProcessableMajorObject : MajorObject, IProcessable
{
	private DateTime lastProcessed = DateTime.MinValue;

	private AnalysisState state = AnalysisState.Unprocessed;

	DateTime IProcessable.LastProcessed => LastProcessed;

	AnalysisState IProcessable.State => State;

	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_ProcessableMajorObject_LastProcessed")]
	[ReadOnly(true)]
	public DateTime LastProcessed
	{
		get
		{
			return lastProcessed;
		}
		set
		{
			lastProcessed = value;
		}
	}

	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_ProcessableMajorObject_State")]
	[ReadOnly(true)]
	public AnalysisState State
	{
		get
		{
			return state;
		}
		set
		{
			state = value;
		}
	}

	protected internal override void CopyTo(MajorObject destination, bool forceBodyLoading)
	{
		if (destination == null)
		{
			throw new ArgumentNullException("destination");
		}
		if (!(destination is ProcessableMajorObject processableMajorObject))
		{
			throw new ArgumentException(SR.Copy_InvalidDestination, "destination");
		}
		base.CopyTo(destination, forceBodyLoading);
		processableMajorObject.LastProcessed = LastProcessed;
		processableMajorObject.State = State;
	}

	protected ProcessableMajorObject()
	{
	}

	protected ProcessableMajorObject(string name)
		: base(name)
	{
	}

	protected ProcessableMajorObject(string name, string id)
		: base(name, id)
	{
	}

	public abstract bool CanProcess(ProcessType processType);

	public void Process()
	{
		Process(ProcessType.ProcessDefault, null, null);
	}

	public void Process(ProcessType processType)
	{
		Process(processType, null, null);
	}

	public void Process(ProcessType processType, ErrorConfiguration errorConfiguration)
	{
		Process(processType, errorConfiguration, null);
	}

	public void Process(ProcessType processType, WriteBackTableCreation writebackOption)
	{
		Process(processType, null, writebackOption, null);
	}

	public void Process(ProcessType processType, ErrorConfiguration errorConfiguration, XmlaWarningCollection warnings)
	{
		if (!CanProcess(processType))
		{
			throw new InvalidOperationException(SR.InvalidProcessType(processType.ToString(), GetType().Name));
		}
		Server.SendProcess((IMajorObject)this, processType, null, errorConfiguration, WriteBackTableCreation.UseExisting, warnings, null, analyzeImpactOnly: false);
	}

	public void Process(ProcessType processType, ErrorConfiguration errorConfiguration, XmlaWarningCollection warnings, ImpactDetailCollection impactResult)
	{
		Process(processType, errorConfiguration, warnings, impactResult, analyzeImpactOnly: false);
	}

	public void Process(ProcessType processType, ErrorConfiguration errorConfiguration, XmlaWarningCollection warnings, ImpactDetailCollection impactResult, bool analyzeImpactOnly)
	{
		if (!CanProcess(processType))
		{
			throw new InvalidOperationException(SR.InvalidProcessType(processType.ToString(), GetType().Name));
		}
		if (impactResult == null)
		{
			throw new ArgumentNullException("impactResult");
		}
		Server.SendProcess((IMajorObject)this, processType, null, errorConfiguration, WriteBackTableCreation.UseExisting, warnings, impactResult, analyzeImpactOnly);
	}

	private void Process(ProcessType type, ErrorConfiguration errorConfig, WriteBackTableCreation writebackOption, XmlaWarningCollection warnings)
	{
		if (!CanProcess(type))
		{
			throw new InvalidOperationException(SR.InvalidProcessType(type.ToString(), GetType().Name));
		}
		Server.SendProcess((IMajorObject)this, type, null, errorConfig, writebackOption, warnings, null, analyzeImpactOnly: false);
	}

	public void Process(ProcessType type, IBinding source)
	{
		if (!CanProcess(type))
		{
			throw new InvalidOperationException(SR.InvalidProcessType(type.ToString(), GetType().Name));
		}
		Server.SendProcess((IMajorObject)this, type, source, null, WriteBackTableCreation.UseExisting, null, null, analyzeImpactOnly: false);
	}
}
