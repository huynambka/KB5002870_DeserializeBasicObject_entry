using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using Cobalt.AllMetrics;
using Cobalt.Base.Collections;

namespace Cobalt.PerformanceTracing;

public sealed class ComponentTracer : PushToCallContext<ComponentTracer>
{
	private readonly bool _shouldRecordEvent;

	private readonly bool _shouldLogPerfData;

	private readonly TraceEventGenerator _eventGenerator;

	private readonly LogScope _logScope;

	public static ComponentTracer Create(ComponentId componentId, [CallerMemberName] string memberName = "", [CallerFilePath] string sourceFilePath = "", [CallerLineNumber] int sourceLineNumber = 0)
	{
		if (ThreadTracer.IsPerformanceTraceKillSwitchActivated || componentId == ComponentId.Nil)
		{
			return null;
		}
		try
		{
			if (!IsActive(componentId, null))
			{
				return null;
			}
			string callingMethodDescription = GetCallingMethodDescription(memberName, sourceFilePath, sourceLineNumber);
			return new ComponentTracer(componentId, callingMethodDescription, null, Log.LogFlags.Nil, null, uncontrolledThreadSwitchesPossible: false);
		}
		catch (Exception ex)
		{
			Log.WriteTag(23900431u, ComponentId.PerformanceTracing, Log.Level.Error, "Error creating ComponentTracer: {0}", ex);
			return null;
		}
	}

	public static ComponentTracer CreateWithDescriptionFormat(ComponentId componentId, string description, params object[] descriptionArgs)
	{
		if (ThreadTracer.IsPerformanceTraceKillSwitchActivated)
		{
			return null;
		}
		try
		{
			if (!IsActive(componentId, null))
			{
				return null;
			}
			string traceDescription = string.Format(description, descriptionArgs);
			return new ComponentTracer(componentId, traceDescription, null, Log.LogFlags.Nil, null, uncontrolledThreadSwitchesPossible: false);
		}
		catch (Exception ex)
		{
			Log.WriteTag(23900432u, ComponentId.PerformanceTracing, Log.Level.Error, "Error creating ComponentTracer: {0}", ex);
			return null;
		}
	}

	public static ComponentTracer Create(ComponentId componentId, Log.Level logVerbosity, [CallerMemberName] string memberName = "", [CallerFilePath] string sourceFilePath = "", [CallerLineNumber] int sourceLineNumber = 0)
	{
		if (ThreadTracer.IsPerformanceTraceKillSwitchActivated)
		{
			return null;
		}
		try
		{
			if (!IsActive(componentId, logVerbosity))
			{
				return null;
			}
			string callingMethodDescription = GetCallingMethodDescription(memberName, sourceFilePath, sourceLineNumber);
			return new ComponentTracer(componentId, callingMethodDescription, logVerbosity, Log.LogFlags.Nil, callingMethodDescription, uncontrolledThreadSwitchesPossible: false);
		}
		catch (Exception ex)
		{
			Log.WriteTag(23900433u, ComponentId.PerformanceTracing, Log.Level.Error, "Error creating ComponentTracer: {0}", ex);
			return null;
		}
	}

	public static ComponentTracer CreateWithDescriptionFormat(ComponentId componentId, Log.Level logVerbosity, string description, params object[] descriptionArgs)
	{
		if (ThreadTracer.IsPerformanceTraceKillSwitchActivated)
		{
			return null;
		}
		try
		{
			if (!IsActive(componentId, logVerbosity))
			{
				return null;
			}
			string text = string.Format(description, descriptionArgs);
			return new ComponentTracer(componentId, text, logVerbosity, Log.LogFlags.Nil, text, uncontrolledThreadSwitchesPossible: false);
		}
		catch (Exception ex)
		{
			Log.WriteTag(23900434u, ComponentId.PerformanceTracing, Log.Level.Error, "Error creating ComponentTracer: {0}", ex);
			return null;
		}
	}

	public static ComponentTracer Create(ComponentId componentId, VerbosityMessage logVerbosityMessage, [CallerMemberName] string memberName = "", [CallerFilePath] string sourceFilePath = "", [CallerLineNumber] int sourceLineNumber = 0)
	{
		if (ThreadTracer.IsPerformanceTraceKillSwitchActivated)
		{
			return null;
		}
		try
		{
			if (!IsActive(componentId, logVerbosityMessage.Verbosity))
			{
				return null;
			}
			string callingMethodDescription = GetCallingMethodDescription(memberName, sourceFilePath, sourceLineNumber);
			return new ComponentTracer(componentId, callingMethodDescription, logVerbosityMessage.Verbosity, logVerbosityMessage.LogFlags, logVerbosityMessage.Message, uncontrolledThreadSwitchesPossible: false);
		}
		catch (Exception ex)
		{
			Log.WriteTag(23900435u, ComponentId.PerformanceTracing, Log.Level.Error, "Error creating ComponentTracer: {0}", ex);
			return null;
		}
	}

	public static ComponentTracer CreateThreadSwitchesPossible(ComponentId componentId, Log.Level? logVerbosity, string description, params object[] descriptionArgs)
	{
		if (ThreadTracer.IsPerformanceTraceKillSwitchActivated)
		{
			return null;
		}
		try
		{
			if (!IsActive(componentId, logVerbosity))
			{
				return null;
			}
			string text = string.Format(description, descriptionArgs);
			return new ComponentTracer(componentId, text, logVerbosity, Log.LogFlags.Nil, text, uncontrolledThreadSwitchesPossible: true);
		}
		catch (Exception ex)
		{
			Log.WriteTag(23900436u, ComponentId.PerformanceTracing, Log.Level.Error, "Error creating ComponentTracer: {0}", ex);
			return null;
		}
	}

	private ComponentTracer(ComponentId componentId, string traceDescription, Log.Level? logVerbosity, Log.LogFlags logFlags, string logMessage, bool uncontrolledThreadSwitchesPossible)
	{
		_shouldRecordEvent = ThreadTracer.IsTracingEnabledForComponent(componentId);
		bool flag = logVerbosity.HasValue && Log.IsEnabled(componentId, logVerbosity.Value);
		_shouldLogPerfData = flag && Log.IsEnabled(componentId, Log.Level.Verbose);
		if (_shouldRecordEvent || _shouldLogPerfData)
		{
			_eventGenerator = new TraceEventGenerator(componentId, traceDescription, uncontrolledThreadSwitchesPossible);
		}
		if (flag)
		{
			_logScope = new LogScope(componentId, logVerbosity.Value, logFlags, logMessage);
		}
	}

	private void AddSwitchedOut(ResourceConsumptionMetrics resources)
	{
		if (_eventGenerator != null)
		{
			_eventGenerator.AddSwitchedOut(resources);
		}
	}

	public override StackItem<ComponentTracer> Clone(ItemManagedStack<ComponentTracer> stack)
	{
		throw new NotSupportedException();
	}

	protected override void OnBeforePop()
	{
		PerformanceTraceEvent performanceTraceEvent = null;
		try
		{
			if (_eventGenerator != null)
			{
				performanceTraceEvent = _eventGenerator.CreateEvent();
			}
		}
		catch (OverflowException)
		{
			Log.WriteTag(23621700u, ComponentId.PerformanceTracing, Log.Level.Error, "OverflowException in CreateEvent for ComponentTracer");
			performanceTraceEvent = null;
		}
		if (_shouldRecordEvent && performanceTraceEvent != null)
		{
			ThreadTracer.RecordEvent(performanceTraceEvent);
		}
		if (_logScope != null && _shouldLogPerfData && performanceTraceEvent != null)
		{
			if (performanceTraceEvent.InclusiveResources.WallClockTimeInMsec() != 0)
			{
				_logScope.PropertiesBuilder["Wall"] = new UInt64PropertyValue(performanceTraceEvent.InclusiveResources.WallClockTimeInMsec());
			}
			if (performanceTraceEvent.InclusiveResources.CpuTimeInMsec() != 0)
			{
				_logScope.PropertiesBuilder["Cpu"] = new UInt64PropertyValue(performanceTraceEvent.InclusiveResources.CpuTimeInMsec());
			}
			if (performanceTraceEvent.InclusiveResources.ManagedBytes != 0)
			{
				_logScope.PropertiesBuilder["Bytes"] = new UInt64PropertyValue(performanceTraceEvent.InclusiveResources.ManagedBytes);
			}
			if (performanceTraceEvent.InclusiveResources.ManagedLohBytes != 0)
			{
				_logScope.PropertiesBuilder["LargeBytes"] = new UInt64PropertyValue(performanceTraceEvent.InclusiveResources.ManagedLohBytes);
			}
			if (performanceTraceEvent.InclusiveResources.NativeBytes != 0)
			{
				_logScope.PropertiesBuilder["NativeBytes"] = new UInt64PropertyValue(performanceTraceEvent.InclusiveResources.NativeBytes);
			}
			if (performanceTraceEvent.InclusiveResources.TempBytesInMemory != 0)
			{
				_logScope.PropertiesBuilder["TempBytesInMemory"] = new UInt64PropertyValue(performanceTraceEvent.InclusiveResources.TempBytesInMemory);
			}
			if (performanceTraceEvent.InclusiveResources.TempBytesOnDisk != 0)
			{
				_logScope.PropertiesBuilder["TempBytesOnDisk"] = new UInt64PropertyValue(performanceTraceEvent.InclusiveResources.TempBytesOnDisk);
			}
			if (performanceTraceEvent.InclusiveResources.TempFileCount != 0)
			{
				_logScope.PropertiesBuilder["TempFileCount"] = new UInt64PropertyValue(performanceTraceEvent.InclusiveResources.TempFileCount);
			}
			if (performanceTraceEvent.InclusiveResources.SqlBlobReads != 0)
			{
				_logScope.PropertiesBuilder["SqlBlobReads"] = new UInt64PropertyValue(performanceTraceEvent.InclusiveResources.SqlBlobReads);
			}
			if (performanceTraceEvent.InclusiveResources.SqlBlobWrites != 0)
			{
				_logScope.PropertiesBuilder["SqlBlobWrites"] = new UInt64PropertyValue(performanceTraceEvent.InclusiveResources.SqlBlobWrites);
			}
			if (performanceTraceEvent.InclusiveResources.AbsBlobReads != 0)
			{
				_logScope.PropertiesBuilder["AbsBlobReads"] = new UInt64PropertyValue(performanceTraceEvent.InclusiveResources.AbsBlobReads);
			}
			if (performanceTraceEvent.InclusiveResources.AbsBlobWrites != 0)
			{
				_logScope.PropertiesBuilder["AbsBlobWrites"] = new UInt64PropertyValue(performanceTraceEvent.InclusiveResources.AbsBlobWrites);
			}
		}
		if (base.Previous != null && performanceTraceEvent != null)
		{
			base.Previous.AddSwitchedOut(performanceTraceEvent.InclusiveResources);
		}
		if (_logScope != null)
		{
			_logScope.Dispose();
		}
		if (_eventGenerator != null)
		{
			_eventGenerator.Dispose();
		}
	}

	public static IList<PerformanceTraceEvent> GetOutstandingEvents()
	{
		List<PerformanceTraceEvent> list = new List<PerformanceTraceEvent>();
		if (PushToCallContext<ComponentTracer>.CurrentInstance == null)
		{
			return list;
		}
		ResourceConsumptionMetrics resourceConsumptionMetrics = new ResourceConsumptionMetrics();
		foreach (ComponentTracer item in PushToCallContext<ComponentTracer>.CurrentInstance.Stack)
		{
			PerformanceTraceEvent performanceTraceEvent = item._eventGenerator.CreateEvent(resourceConsumptionMetrics);
			resourceConsumptionMetrics.AddFrom(performanceTraceEvent.InclusiveResources);
			list.Add(performanceTraceEvent);
		}
		return list;
	}

	private static bool IsActive(ComponentId componentId, Log.Level? logVerbosity)
	{
		if (componentId == ComponentId.Nil)
		{
			return false;
		}
		bool flag = ThreadTracer.IsTracingEnabledForComponent(componentId);
		bool result = logVerbosity.HasValue && Log.IsEnabled(componentId, logVerbosity.Value);
		if (!flag)
		{
			return result;
		}
		return true;
	}

	private static string GetCallingMethodDescription(string memberName, string sourceFilePath, int sourceLineNumber)
	{
		string arg = ((sourceFilePath != null) ? Path.GetFileName(sourceFilePath) : "<unknown>");
		return $"{arg}({sourceLineNumber}):{memberName}";
	}
}
