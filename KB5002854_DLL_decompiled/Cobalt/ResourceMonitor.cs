using System;
using System.Diagnostics;
using Cobalt.AllMetrics;
using Cobalt.Base.Collections;

namespace Cobalt;

public sealed class ResourceMonitor : PushToCallContext<ResourceMonitor>
{
	private readonly Stopwatch _stopwatch;

	private readonly ThreadResourceCounter _threadResourceCounter;

	private IntegerAccumulator _cpuTimeInNanosecAccumulator;

	private IntegerAccumulator _managedBytesAccumulator;

	private IntegerAccumulator _managedLohBytesAccumulator;

	private IntegerAccumulator _nativeBytesAccumulator;

	public ulong WallClockTimeInMsec => checked((ulong)_stopwatch.ElapsedMilliseconds);

	public ulong WallClockTimeInNanosec => _stopwatch.ElapsedNsec();

	public ulong CpuTimeInMsec => CpuTimeInNanosec / 1000000;

	public ulong CpuTimeInNanosec
	{
		get
		{
			if (_threadResourceCounter == null)
			{
				return 0uL;
			}
			return _cpuTimeInNanosecAccumulator.GetValueUntil(_threadResourceCounter.CpuTimeInNanosec);
		}
	}

	public ulong ManagedBytes
	{
		get
		{
			if (_threadResourceCounter == null)
			{
				return 0uL;
			}
			return _managedBytesAccumulator.GetValueUntil(_threadResourceCounter.ManagedBytes);
		}
	}

	public ulong ManagedLohBytes
	{
		get
		{
			if (_threadResourceCounter == null)
			{
				return 0uL;
			}
			return _managedLohBytesAccumulator.GetValueUntil(_threadResourceCounter.ManagedLohBytes);
		}
	}

	public ulong NativeBytes
	{
		get
		{
			if (_threadResourceCounter == null)
			{
				return 0uL;
			}
			return _nativeBytesAccumulator.GetValueUntil(_threadResourceCounter.NativeBytes);
		}
	}

	public ulong TempBytesInMemory => checked((ulong)Math.Max(0L, PushContext.Current.BytesAllocator.CurrentBytesInMemory));

	public ulong TempBytesOnDisk => checked((ulong)Math.Max(0L, PushContext.Current.BytesAllocator.CurrentBytesOnDisk));

	public ulong TempFileCount => checked((ulong)Math.Max(0, PushContext.Current.BytesAllocator.CurrentBytesOnDiskInstanceCount));

	public ulong SqlBlobReads { get; private set; }

	public ulong SqlBlobWrites { get; private set; }

	public ulong AbsBlobReads { get; private set; }

	public ulong AbsBlobWrites { get; private set; }

	public static ResourceMonitor Create(bool uncontrolledThreadSwitchesPossible = false)
	{
		bool flag = !uncontrolledThreadSwitchesPossible;
		ThreadResourceCounter threadResourceCounter = null;
		if (HostServices.Current != null && flag)
		{
			threadResourceCounter = HostServices.Current.CreateThreadResourceCounter();
		}
		return new ResourceMonitor(Stopwatch.StartNew(), threadResourceCounter);
	}

	public static ResourceMonitor Create(ThreadResourceCounter threadResourceCounter)
	{
		return new ResourceMonitor(Stopwatch.StartNew(), threadResourceCounter);
	}

	public static ResourceMonitor CreateBasedOn(ResourceMonitor relativeTo)
	{
		return new ResourceMonitor(relativeTo._stopwatch, HostServices.Current.CreateThreadResourceCounter());
	}

	private ResourceMonitor(Stopwatch stopwatch, ThreadResourceCounter threadResourceCounter)
	{
		_stopwatch = stopwatch;
		_threadResourceCounter = threadResourceCounter;
		InitializeThreadSpecificResourceCounters();
	}

	public static ResourceMonitor GetFirstBasedOn(ResourceMonitor relativeTo)
	{
		if (relativeTo == null)
		{
			throw new ArgumentNullException("relativeTo");
		}
		ResourceMonitor resourceMonitor = PushToCallContext<ResourceMonitor>.CurrentInstance;
		if (resourceMonitor == null)
		{
			throw new CatastrophicBugException("A ResourceMonitor was provided, but is somehow not on its CallContext stack.");
		}
		ResourceMonitor result = null;
		while (resourceMonitor != relativeTo)
		{
			if (resourceMonitor._stopwatch == relativeTo._stopwatch)
			{
				result = resourceMonitor;
			}
			resourceMonitor = resourceMonitor.Previous;
		}
		return result;
	}

	public ResourceConsumptionMetrics GetAsMetrics()
	{
		ResourceConsumptionMetrics resourceConsumptionMetrics = new ResourceConsumptionMetrics();
		resourceConsumptionMetrics.CpuTimeInNanosec = CpuTimeInNanosec;
		resourceConsumptionMetrics.ManagedBytes = ManagedBytes;
		resourceConsumptionMetrics.ManagedLohBytes = ManagedLohBytes;
		resourceConsumptionMetrics.NativeBytes = NativeBytes;
		resourceConsumptionMetrics.TempBytesInMemory = TempBytesInMemory;
		resourceConsumptionMetrics.TempBytesOnDisk = TempBytesOnDisk;
		resourceConsumptionMetrics.TempFileCount = TempFileCount;
		resourceConsumptionMetrics.WallClockTimeInNanosec = WallClockTimeInNanosec;
		resourceConsumptionMetrics.SqlBlobReads = SqlBlobReads;
		resourceConsumptionMetrics.SqlBlobWrites = SqlBlobWrites;
		resourceConsumptionMetrics.AbsBlobReads = AbsBlobReads;
		resourceConsumptionMetrics.AbsBlobWrites = AbsBlobWrites;
		return resourceConsumptionMetrics;
	}

	public void PauseForThreadSwitch()
	{
		if (_threadResourceCounter != null)
		{
			_cpuTimeInNanosecAccumulator.AccumulateUntil(_threadResourceCounter.CpuTimeInNanosec);
			_managedBytesAccumulator.AccumulateUntil(_threadResourceCounter.ManagedBytes);
			_managedLohBytesAccumulator.AccumulateUntil(_threadResourceCounter.ManagedLohBytes);
			_nativeBytesAccumulator.AccumulateUntil(_threadResourceCounter.NativeBytes);
		}
	}

	public void ResumeAfterThreadSwitch()
	{
		if (_threadResourceCounter != null)
		{
			_cpuTimeInNanosecAccumulator.StartAt(_threadResourceCounter.CpuTimeInNanosec);
			_managedBytesAccumulator.StartAt(_threadResourceCounter.ManagedBytes);
			_managedLohBytesAccumulator.StartAt(_threadResourceCounter.ManagedLohBytes);
			_nativeBytesAccumulator.StartAt(_threadResourceCounter.NativeBytes);
		}
	}

	private void InitializeThreadSpecificResourceCounters()
	{
		if (_threadResourceCounter != null)
		{
			_cpuTimeInNanosecAccumulator.StartAt(_threadResourceCounter.CpuTimeInNanosec);
			_managedBytesAccumulator.StartAt(_threadResourceCounter.ManagedBytes);
			_managedLohBytesAccumulator.StartAt(_threadResourceCounter.ManagedLohBytes);
			_nativeBytesAccumulator.StartAt(_threadResourceCounter.NativeBytes);
		}
	}

	public override StackItem<ResourceMonitor> Clone(ItemManagedStack<ResourceMonitor> stack)
	{
		throw new NotImplementedException();
	}

	public static void AddSqlBlobReads(ulong countOfBlobsRead)
	{
		if (PushToCallContext<ResourceMonitor>.CurrentInstance == null)
		{
			return;
		}
		checked
		{
			foreach (ResourceMonitor item in PushToCallContext<ResourceMonitor>.CurrentInstance.Stack)
			{
				item.SqlBlobReads += countOfBlobsRead;
			}
		}
	}

	public static void AddSqlBlobWrites(ulong countOfBlobsWritten)
	{
		if (PushToCallContext<ResourceMonitor>.CurrentInstance == null)
		{
			return;
		}
		checked
		{
			foreach (ResourceMonitor item in PushToCallContext<ResourceMonitor>.CurrentInstance.Stack)
			{
				item.SqlBlobWrites += countOfBlobsWritten;
			}
		}
	}

	public static void AddAbsBlobReads(ulong countOfBlobsRead)
	{
		if (PushToCallContext<ResourceMonitor>.CurrentInstance == null)
		{
			return;
		}
		checked
		{
			foreach (ResourceMonitor item in PushToCallContext<ResourceMonitor>.CurrentInstance.Stack)
			{
				item.AbsBlobReads += countOfBlobsRead;
			}
		}
	}

	public static void AddAbsBlobWrites(ulong countOfBlobsWritten)
	{
		if (PushToCallContext<ResourceMonitor>.CurrentInstance == null)
		{
			return;
		}
		checked
		{
			foreach (ResourceMonitor item in PushToCallContext<ResourceMonitor>.CurrentInstance.Stack)
			{
				item.AbsBlobWrites += countOfBlobsWritten;
			}
		}
	}
}
